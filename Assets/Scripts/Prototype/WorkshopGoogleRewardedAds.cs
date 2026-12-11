using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Internal test-ad integration. No production IDs or live-ad path are enabled.</summary>
    public sealed class WorkshopGoogleRewardedAds : MonoBehaviour,IWorkshopRewardedAdProvider
    {
        public const string AndroidTestUnit="ca-app-pub-3940256099942544/5224354917";
        public const string IosTestUnit="ca-app-pub-3940256099942544/1712485313";
        [Serializable] private sealed class Settings {public bool testAdsEnabled;public bool liveAdsEnabled;public string intendedAudience;}
        private readonly ConcurrentQueue<Action> events=new ConcurrentQueue<Action>();
        private RewardedAd ready,showing;
        private WorkshopRewardedAdSession session;
        private bool initializing,initialized,loading,disposed;
        private int generation;
        private float retryAt,deadline,loadedAt,savedTimeScale;
        private bool savedAudioPause;
        public static bool Initialized=>(WorkshopRewardedAds.Provider as WorkshopGoogleRewardedAds)?.initialized==true;
        public static bool IsShowing=>(WorkshopRewardedAds.Provider as WorkshopGoogleRewardedAds)?.session!=null;
        public bool IsAvailable=>!disposed && session==null && ready!=null && ready.CanShowAd();
        public string Status=>initializing || loading?"AD LOADING…":"AD UNAVAILABLE • TRY LATER";
        public static bool TestAdsAllowed(bool testAdsEnabled,bool liveAdsEnabled)=>testAdsEnabled && !liveAdsEnabled;
        public static void Prepare()
        {
            if(WorkshopRewardedAds.Provider!=null || Application.isBatchMode)return;
            var asset=Resources.Load<TextAsset>("WorkshopAds");if(asset==null)return;
            var config=JsonUtility.FromJson<Settings>(asset.text);
            if(config==null || !TestAdsAllowed(config.testAdsEnabled,config.liveAdsEnabled))return;
            var provider=new GameObject("Rewarded Test Ads").AddComponent<WorkshopGoogleRewardedAds>();
            DontDestroyOnLoad(provider.gameObject);WorkshopRewardedAds.Provider=provider;
            provider.Initialize();
        }
        private void Initialize()
        {
            int request=++generation;
            initializing=true;deadline=Time.realtimeSinceStartup+30;
            // Conservative test configuration; production consent/audience setup remains a launch task.
            MobileAds.SetRequestConfiguration(new RequestConfiguration {
                MaxAdContentRating=MaxAdContentRating.PG,
                AgeRestrictedTreatment=AgeRestrictedTreatment.Child });
            MobileAds.Initialize(status=>events.Enqueue(()=>{
                if(disposed || !initializing || request!=generation)return;
                initializing=false;initialized=status!=null;
                if(initialized)Load();else retryAt=Time.realtimeSinceStartup+30;
            }));
        }
        private void Load()
        {
            if(disposed || loading || session!=null || !initialized)return;
            int request=++generation;
            loading=true;deadline=Time.realtimeSinceStartup+30;
            string unit=Application.platform==RuntimePlatform.IPhonePlayer?IosTestUnit:AndroidTestUnit;
            RewardedAd.Load(unit,new AdRequest(),(ad,error)=>events.Enqueue(()=>{
                if(disposed || !loading || request!=generation){ad?.Destroy();return;}
                loading=false;
                if(error!=null || ad==null){ad?.Destroy();retryAt=Time.realtimeSinceStartup+30;return;}
                ready=ad;loadedAt=Time.realtimeSinceStartup;
            }));
        }
        private void Update()
        {
            while(events.TryDequeue(out var action))action();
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
