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
  private WorkshopAdSettings config;
  private bool PrivacyAllowsAds=>config==null || !config.UsesLiveInventory || WorkshopAdPrivacy.CanRequestAds;
  public static void Prepare()
  {
   if(instance!=null || Application.isBatchMode)return;
   var config=WorkshopAdSettings.Read();
   if(!config.Enabled)return;
   WorkshopGoogleRewardedAds.Prepare();
   instance=new GameObject("Automatic Ads").AddComponent<WorkshopAutomaticAds>();DontDestroyOnLoad(instance.gameObject);
   instance.config=config;
  }
  private void Update()
  {
   while(events.TryDequeue(out var action))action();
   if(!PrivacyAllowsAds){generation++;loading=false;ready?.Destroy();ready=null;return;}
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
   if(config!=null && config.UsesLiveInventory)unit=Application.platform==RuntimePlatform.IPhonePlayer?config.iosInterstitialUnit:config.androidInterstitialUnit;
   InterstitialAd.Load(unit,new AdRequest(),(ad,error)=>events.Enqueue(()=>{
    if(disposed || generation!=request || !PrivacyAllowsAds){ad?.Destroy();return;}loading=false;
    if(error!=null || ad==null || WorkshopMonetizationState.AutomaticAdsRemoved){ad?.Destroy();retryAt=Time.realtimeSinceStartup+30;return;}
    ready=ad;loadedAt=Time.realtimeSinceStartup;
   }));
  }
  public static void Transition(bool due,Action next)
  {
   Prepare();var ads=instance;
   if(ads!=null && ads.continuation!=null)return;
   if(!due || WorkshopMonetizationState.AutomaticAdsRemoved || WorkshopBilling.PurchaseInProgress || WorkshopGoogleRewardedAds.IsShowing || ads==null || !ads.PrivacyAllowsAds || ads.ready==null || !ads.ready.CanShowAd()){next();return;}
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
