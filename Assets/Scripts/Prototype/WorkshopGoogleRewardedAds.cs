using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Rewarded ads gated by local adult confirmation and Google's privacy choices.</summary>
    public sealed class WorkshopGoogleRewardedAds : MonoBehaviour,IWorkshopRewardedAdProvider
    {
        public const string AndroidTestUnit="ca-app-pub-3940256099942544/5224354917";
        public const string IosTestUnit="ca-app-pub-3940256099942544/1712485313";
        private WorkshopAdSettings settings;
        private bool PrivacyAllowsAds => settings == null || !settings.UsesLiveInventory || WorkshopAdPrivacy.CanRequestAds;
        private readonly ConcurrentQueue<Action> events=new ConcurrentQueue<Action>();
        private RewardedAd ready,showing;
        private WorkshopRewardedAdSession session;
        private bool initializing,initialized,loading,disposed;
        private int generation;
        private float retryAt,deadline,loadedAt,savedTimeScale;
        private bool savedAudioPause;
        public static bool Initialized=>(WorkshopRewardedAds.Provider as WorkshopGoogleRewardedAds)?.initialized==true;
        public static bool IsShowing=>(WorkshopRewardedAds.Provider as WorkshopGoogleRewardedAds)?.session!=null;
        public bool IsAvailable=>PrivacyAllowsAds && !disposed && session==null && ready!=null && ready.CanShowAd();
        public string Status=>!PrivacyAllowsAds?"ADS ARE OFF":initializing || loading?"AD LOADING…":"AD UNAVAILABLE • TRY LATER";
        public static bool TestAdsAllowed(bool testAdsEnabled,bool liveAdsEnabled)=>testAdsEnabled && !liveAdsEnabled;
        public static void Prepare()
        {
            if(WorkshopRewardedAds.Provider!=null || Application.isBatchMode)return;
            var config=WorkshopAdSettings.Read();
            if(!config.Enabled)return;
            WorkshopAdPrivacy.Prepare();
            var provider=new GameObject("Rewarded Ads").AddComponent<WorkshopGoogleRewardedAds>();
            provider.settings=config;
            DontDestroyOnLoad(provider.gameObject);WorkshopRewardedAds.Provider=provider;
            if(provider.PrivacyAllowsAds)provider.Initialize();
        }
        private void Initialize()
        {
            int request=++generation;
            initializing=true;deadline=Time.realtimeSinceStartup+30;
            if(!PrivacyAllowsAds)return;
            MobileAds.SetRequestConfiguration(new RequestConfiguration {
                MaxAdContentRating=MaxAdContentRating.PG,
                AgeRestrictedTreatment=settings!=null && settings.UsesLiveInventory
                    ?AgeRestrictedTreatment.Unspecified:AgeRestrictedTreatment.Child });
            MobileAds.Initialize(status=>events.Enqueue(()=>{
                if(disposed || !initializing || request!=generation)return;
                initializing=false;initialized=status!=null;
                if(initialized)Load();else retryAt=Time.realtimeSinceStartup+30;
            }));
        }
        private void Load()
        {
            if(disposed || loading || session!=null || !initialized || !PrivacyAllowsAds)return;
            int request=++generation;
            loading=true;deadline=Time.realtimeSinceStartup+30;
            string unit=Application.platform==RuntimePlatform.IPhonePlayer?IosTestUnit:AndroidTestUnit;
            if(settings!=null && settings.UsesLiveInventory)unit=Application.platform==RuntimePlatform.IPhonePlayer?settings.iosRewardedUnit:settings.androidRewardedUnit;
            RewardedAd.Load(unit,new AdRequest(),(ad,error)=>events.Enqueue(()=>{
                if(disposed || !loading || request!=generation || !PrivacyAllowsAds){ad?.Destroy();loading=false;return;}
                loading=false;
                if(error!=null || ad==null){ad?.Destroy();retryAt=Time.realtimeSinceStartup+30;return;}
                ready=ad;loadedAt=Time.realtimeSinceStartup;
            }));
        }
        private void Update()
        {
            while(events.TryDequeue(out var action))action();
            if(!PrivacyAllowsAds)
            {
                generation++;loading=initializing=false;ready?.Destroy();ready=null;return;
            }
            float now=Time.realtimeSinceStartup;
            if((loading || initializing) && now>deadline){loading=initializing=false;retryAt=now+30;}
            if(ready!=null && now-loadedAt>3300){ready.Destroy();ready=null;}
            if(!loading && !initializing && ready==null && session==null && now>=retryAt)
            {if(initialized)Load();else Initialize();}
        }
        public void Show(string placement,string requestId,Action<WorkshopAdResult> result)
        {
            if(!IsAvailable){result(WorkshopAdResult.Unavailable);return;}
            showing=ready;ready=null;session=new WorkshopRewardedAdSession(result);
            var active=session;
            savedTimeScale=Time.timeScale;savedAudioPause=AudioListener.pause;
            Time.timeScale=0;AudioListener.pause=true;
            showing.OnAdFullScreenContentClosed+=()=>events.Enqueue(()=>Finish(active,false));
            showing.OnAdFullScreenContentFailed+=error=>events.Enqueue(()=>Finish(active,true));
            try
            {
                showing.Show(reward=>events.Enqueue(()=>{if(session==active)active.Reward();}));
#if UNITY_EDITOR
                // The SDK's Editor placeholder otherwise renders beneath the bonus dialog.
                foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                    if(canvas.name=="768x1024(Clone)" || canvas.name=="1024x768(Clone)")
                    {canvas.overrideSorting=true;canvas.sortingOrder=32760;}
#endif
            }
            catch(Exception){Finish(active,true);}
        }
        private void Finish(WorkshopRewardedAdSession active,bool failed)
        {
            if(session!=active)return;
            try{active.Close(failed);}
            finally
            {
                session=null;Time.timeScale=savedTimeScale;AudioListener.pause=savedAudioPause;
                showing?.Destroy();showing=null;retryAt=Time.realtimeSinceStartup+1;
            }
        }
        private void OnDestroy()
        {
            disposed=true;if(session!=null)Finish(session,true);
            ready?.Destroy();ready=null;
            if(ReferenceEquals(WorkshopRewardedAds.Provider,this))WorkshopRewardedAds.Provider=null;
        }
    }
}
