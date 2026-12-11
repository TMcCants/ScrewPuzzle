using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopMonetizationTests:WorkshopRunTestIsolation
 {
  private string entitlement,cadence;private bool hadEntitlement,hadCadence;
  [SetUp] public void Fresh()
  {
   hadEntitlement=PlayerPrefs.HasKey(WorkshopMonetizationState.EntitlementKey);entitlement=PlayerPrefs.GetInt(WorkshopMonetizationState.EntitlementKey,0).ToString();
   hadCadence=PlayerPrefs.HasKey(WorkshopMonetizationState.CadenceKey);cadence=PlayerPrefs.GetString(WorkshopMonetizationState.CadenceKey,"");
   PlayerPrefs.DeleteKey(WorkshopMonetizationState.EntitlementKey);PlayerPrefs.DeleteKey(WorkshopMonetizationState.CadenceKey);
   PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":47,\"brooms\":2,\"magnets\":3,\"drills\":4,\"bonusPolicy\":2}");
  }
  [TearDown] public void Clean()
  {
   if(hadEntitlement)PlayerPrefs.SetInt(WorkshopMonetizationState.EntitlementKey,int.Parse(entitlement));else PlayerPrefs.DeleteKey(WorkshopMonetizationState.EntitlementKey);
   if(hadCadence)PlayerPrefs.SetString(WorkshopMonetizationState.CadenceKey,cadence);else PlayerPrefs.DeleteKey(WorkshopMonetizationState.CadenceKey);
  }
  [TestCase(WorkshopBilling.BroomsId,WorkshopBooster.Broom)]
  [TestCase(WorkshopBilling.MagnetsId,WorkshopBooster.Magnet)]
  [TestCase(WorkshopBilling.DrillsId,WorkshopBooster.Drill)]
  public void ToolPackDeliversThreeExactlyOnceAndCanBeBoughtAgain(string id,WorkshopBooster kind)
  {
   int before=WorkshopEconomy.Stock(kind);
   Assert.That(WorkshopMonetizationState.Deliver(id,"pack-a"),Is.True);
   Assert.That(WorkshopMonetizationState.Deliver(id,"pack-a"),Is.True);
   Assert.That(WorkshopEconomy.Stock(kind),Is.EqualTo(before+3));
   Assert.That(WorkshopMonetizationState.Deliver(id,"pack-b"),Is.True);
   Assert.That(WorkshopEconomy.Stock(kind),Is.EqualTo(before+6));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(47));
  }
  [Test] public void CatalogHasFourConsumablesAndOnePermanentPurchase()
  {var products=WorkshopBilling.Catalog();Assert.That(products.Count,Is.EqualTo(5));Assert.That(products.Count(p=>p.type==UnityEngine.Purchasing.ProductType.Consumable),Is.EqualTo(4));Assert.That(products.Select(p=>p.id).Distinct().Count(),Is.EqualTo(5));}
  [Test] public void ThirdCompletionIsDueAndDuplicateCallbackDoesNotAdvance()
  {
   Assert.That(WorkshopMonetizationState.RecordCompletion("one"),Is.False);
   Assert.That(WorkshopMonetizationState.RecordCompletion("one"),Is.False);
   Assert.That(WorkshopMonetizationState.RecordCompletion("two"),Is.False);
   Assert.That(WorkshopMonetizationState.RecordCompletion("three"),Is.True);
   Assert.That(WorkshopMonetizationState.RecordCompletion("three"),Is.False);
   Assert.That(WorkshopMonetizationState.RecordCompletion("four"),Is.False);
  }
  [Test] public void PurchasedRemoveAdsSuppressesEveryAutomaticOpportunity()
  {
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.RemoveAdsId,"signed-receipt"),Is.True);
   for(int i=0;i<10;i++)Assert.That(WorkshopMonetizationState.RecordCompletion("board:"+i),Is.False);
   Assert.That(WorkshopMonetizationState.AutomaticAdsRemoved,Is.True);
  }
  [Test] public void RepeatedBundleReceiptNeverDuplicatesToolsOrCoins()
  {
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.BundleId,"receipt-1"),Is.True);
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.BundleId,"receipt-1"),Is.True);
   Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(7));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(8));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(9));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(47));
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.BundleId,"receipt-2"),Is.True);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(12));
  }
  [Test] public void FullInventoryDefersAllThreeToolTypesAndCanRetry()
  {
   PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":47,\"brooms\":2147483647,\"magnets\":3,\"drills\":4,\"bonusPolicy\":2}");
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.BundleId,"receipt-1"),Is.False);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(3));
   PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":47,\"brooms\":2,\"magnets\":3,\"drills\":4,\"bonusPolicy\":2}");
   Assert.That(WorkshopMonetizationState.Deliver(WorkshopBilling.BundleId,"receipt-1"),Is.True);
  }
  [TestCase("unknown","receipt")][TestCase(WorkshopBilling.BundleId,"")][TestCase(WorkshopBilling.RemoveAdsId,null)]
  public void InvalidDeliveryDoesNotChangeWalletOrEntitlement(string product,string receipt)
  {Assert.That(WorkshopMonetizationState.Deliver(product,receipt),Is.False);Assert.That(WorkshopMonetizationState.AutomaticAdsRemoved,Is.False);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(2));}
  [Test] public void StoreEntitlementIsNotRestoredFromCloudSnapshot()
  {
   WorkshopMonetizationState.SetRemoveAds(true);
   var keys=WorkshopLocalSaveBackup.KnownKeys();Assert.That(keys.ContainsKey(WorkshopMonetizationState.EntitlementKey),Is.False);
   Assert.That(keys.ContainsKey(WorkshopMonetizationState.CadenceKey),Is.False);
   string snapshot=JsonUtility.ToJson(WorkshopLocalSaveBackup.Capture());Assert.That(snapshot.Contains(WorkshopMonetizationState.EntitlementKey),Is.False);
  }
  [Test] public void StoreRefundRefreshCanRemoveCachedEntitlement(){WorkshopMonetizationState.SetRemoveAds(true);WorkshopMonetizationState.SetRemoveAds(false);Assert.That(WorkshopMonetizationState.AutomaticAdsRemoved,Is.False);}
  [Test] public void MissingAdNeverBlocksTransition(){int calls=0;WorkshopAutomaticAds.Transition(false,()=>calls++);Assert.That(calls,Is.EqualTo(1));}
  [Test] public void AndroidBillingConfigurationSelectsTheRealGooglePlayStore()
  {
   Assert.That(Resources.Load<TextAsset>("BillingMode"),Is.Not.Null,"A missing Android store resource silently selects FakeStore.");
   var helper=typeof(UnityEngine.Purchasing.UnityIAPServices).Assembly.GetType("UnityEngine.Purchasing.SelectedAndroidStoreHelper",true);
   var selected=helper.GetMethod("GetSelectedAndroidStoreName",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);
   Assert.That(selected,Is.EqualTo("GooglePlay"));
  }
  private class Rewarded:IWorkshopRewardedAdProvider
  {public bool IsAvailable=>true;public void Show(string p,string id,Action<WorkshopAdResult> done){done(WorkshopAdResult.Completed);}}
  [Test] public void RemoveAdsKeepsOptionalRewardedAdsAvailable()
  {
   var previous=WorkshopRewardedAds.Provider;try{
    WorkshopMonetizationState.SetRemoveAds(true);WorkshopRewardedAds.Provider=new Rewarded();
    Assert.That(WorkshopRewardedAds.IsAvailable,Is.True);WorkshopAdResult result=WorkshopAdResult.Failed;
    WorkshopRewardedAds.Show("bonus","request",r=>result=r);Assert.That(result,Is.EqualTo(WorkshopAdResult.Completed));
   }finally{WorkshopRewardedAds.Provider=previous;}
  }
 }
}
