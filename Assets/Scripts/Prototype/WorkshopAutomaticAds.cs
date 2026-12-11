using System;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using UnityEngine;
namespace ScrewPuzzle
{
 public sealed class WorkshopAutomaticAds:MonoBehaviour
 {
  private static WorkshopAutomaticAds instance;
  private readonly ConcurrentQueue<Action> events=new ConcurrentQueue<Action>();
  private InterstitialAd ready,showing;private bool loading,initialized,disposed;private int generation;
  private float retryAt,deadline,loadedAt,savedScale;private bool savedAudio;private Action continuation;
  [Serializable] private class Config {public bool testAdsEnabled,liveAdsEnabled;}
  public static void Prepare()
  {
   if(instance!=null || Application.isBatchMode)return;
   var config=JsonUtility.FromJson<Config>(Resources.Load<TextAsset>("WorkshopAds")?.text??"{}");
   if(!WorkshopGoogleRewardedAds.TestAdsAllowed(config.testAdsEnabled,config.liveAdsEnabled))return;
   WorkshopGoogleRewardedAds.Prepare();
   instance=new GameObject("Automatic Ads").AddComponent<WorkshopAutomaticAds>();DontDestroyOnLoad(instance.gameObject);
  }
  private void Update()
  {
   while(events.TryDequeue(out var action))action();
   if(!initialized){initialized=WorkshopGoogleRewardedAds.Initialized;if(!initialized)return;}
   if(WorkshopMonetizationState.AutomaticAdsRemoved){ready?.Destroy();ready=null;return;}
   float now=Time.realtimeSinceStartup;
   if(loading && now>deadline){loading=false;generation++;retryAt=now+30;}
   if(ready!=null && now-loadedAt>3300){ready.Destroy();ready=null;}
   if(!loading && ready==null && showing==null && now>=retryAt)Load();
  }
  private void Load()
  {
   loading=true;deadline=Time.realtimeSinceStartup+30;int request=++generation;
   string unit=Application.platform==RuntimePlatform.IPhonePlayer?"ca-app-pub-3940256099942544/4411468910":"ca-app-pub-3940256099942544/1033173712";
   InterstitialAd.Load(unit,new AdRequest(),(ad,error)=>events.Enqueue(()=>{
    if(disposed || generation!=request){ad?.Destroy();return;}loading=false;
    if(error!=null || ad==null || WorkshopMonetizationState.AutomaticAdsRemoved){ad?.Destroy();retryAt=Time.realtimeSinceStartup+30;return;}
    ready=ad;loadedAt=Time.realtimeSinceStartup;
   }));
  }
  public static void Transition(bool due,Action next)
  {
   Prepare();var ads=instance;
   if(ads!=null && ads.continuation!=null)return;
   if(!due || WorkshopMonetizationState.AutomaticAdsRemoved || WorkshopBilling.PurchaseInProgress || WorkshopGoogleRewardedAds.IsShowing || ads==null || ads.ready==null || !ads.ready.CanShowAd()){next();return;}
   ads.showing=ads.ready;ads.ready=null;ads.continuation=next;ads.savedScale=Time.timeScale;ads.savedAudio=AudioListener.pause;
   Time.timeScale=0;AudioListener.pause=true;
   ads.showing.OnAdFullScreenContentClosed+=()=>ads.events.Enqueue(ads.Finish);
   ads.showing.OnAdFullScreenContentFailed+=error=>ads.events.Enqueue(ads.Finish);
   try{ads.showing.Show();}catch{ads.Finish();}
  }
  private void Finish()
  {
   var next=continuation;if(next==null)return;continuation=null;
   Time.timeScale=savedScale;AudioListener.pause=savedAudio;showing?.Destroy();showing=null;retryAt=Time.realtimeSinceStartup+1;next();
  }
  private void OnDestroy(){disposed=true;generation++;ready?.Destroy();if(continuation!=null)Finish();if(instance==this)instance=null;}
 }
}
