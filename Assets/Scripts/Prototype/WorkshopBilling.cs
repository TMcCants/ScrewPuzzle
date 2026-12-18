using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;
namespace ScrewPuzzle
{
 public sealed class WorkshopBilling:MonoBehaviour
 {
  public const string BundleId="bonus_bundle_5_each",RemoveAdsId="remove_automatic_ads",BroomsId="brooms_3",MagnetsId="magnets_3",DrillsId="drills_3";
  internal static bool IsConsumable(string id)=>id==BundleId || id==BroomsId || id==MagnetsId || id==DrillsId;
  internal static List<ProductDefinition> Catalog()=>new List<ProductDefinition>{new ProductDefinition(BundleId,ProductType.Consumable),new ProductDefinition(BroomsId,ProductType.Consumable),new ProductDefinition(MagnetsId,ProductType.Consumable),new ProductDefinition(DrillsId,ProductType.Consumable),new ProductDefinition(RemoveAdsId,ProductType.NonConsumable)};
  [Serializable] private class Config {public string googlePlayPublicKey;}
  private static WorkshopBilling instance;
  private StoreController store;private Config config;private bool busy,connecting;private float retryAt;
  private readonly Dictionary<string,PendingOrder> confirmations=new Dictionary<string,PendingOrder>();
  private readonly Dictionary<string,PendingOrder> deliveryRetries=new Dictionary<string,PendingOrder>();
  private const string OwnerKey="ScrewPuzzle.Store.PendingOwner.v1";
  private string Owner=>WorkshopAccountSession.Instance.Flow.Account?.UserId??"guest";
  public static bool PurchaseInProgress=>instance!=null && (instance.busy || instance.confirmations.Count>0);
  public string Status {get;private set;}="Connecting to Google Play…";
  public static WorkshopBilling Instance {get{Prepare();return instance;}}
  public static void Prepare()
  {
   if(WorkshopPlatformFeatures.LocalOnlyBeta || instance!=null || Application.isBatchMode)return;
   instance=new GameObject("Workshop Store").AddComponent<WorkshopBilling>();DontDestroyOnLoad(instance.gameObject);
   instance.config=JsonUtility.FromJson<Config>(Resources.Load<TextAsset>("WorkshopBilling")?.text??"{}");instance.Connect();
  }
  private bool ValidKey=>!string.IsNullOrWhiteSpace(config?.googlePlayPublicKey);
  public bool CanBuy(string id)=>(id!=RemoveAdsId || !WorkshopAdSettings.Read().UsesLiveInventory || WorkshopAdPrivacy.AdultConfirmed) && !PurchaseInProgress && deliveryRetries.Count==0 && !connecting && !WorkshopAccountSession.HasDeletionLock && !WorkshopRestoreCommit.RecoveryBlocked && store?.GetProductById(id)?.availableToPurchase==true && ValidKey;
  public string Price(string id)=>store?.GetProductById(id)?.metadata?.localizedPriceString??"Price unavailable";
  private async void Connect()
  {
#if UNITY_ANDROID && !UNITY_EDITOR
   if(connecting)return;connecting=true;
   try {
    if(store==null) {
     // Do not let an absent BillingMode resource select Unity's fake store on Android.
     store=UnityIAPServices.StoreController(GooglePlay.Name);
     if(store.GooglePlayStoreExtendedService==null)throw new InvalidOperationException("Google Play billing service is required.");
     store.ProcessPendingOrdersOnPurchasesFetched(false);
     store.OnProductsFetched+=products=>{connecting=false;Status=ValidKey?"Store ready.":"Purchases are not available yet.";store.FetchPurchases();};
     store.OnProductsFetchFailed+=failure=>{connecting=false;Status="Store unavailable. Tap Retry Store.";};
     store.OnStoreDisconnected+=failure=>{connecting=false;busy=false;Status="Store disconnected. Tap Retry Store.";};
     store.OnPurchasePending+=Pending;
     store.OnPurchaseFailed+=order=>{busy=false;Status="Purchase cancelled or unsuccessful. No items added.";};
     store.OnPurchaseDeferred+=order=>{busy=false;Status="Payment pending. Items arrive after store approval.";};
     store.OnPurchaseConfirmed+=Confirmed;
     store.OnPurchasesFetched+=Fetched;
     store.OnPurchasesFetchFailed+=failure=>{busy=false;Status="Could not check purchases. Try again online.";};
    }
    await store.Connect();
    store.FetchProducts(Catalog());
   }catch{connecting=false;busy=false;Status="Store unavailable. Tap Retry Store.";}
#else
   Status="Purchases are available in the Google Play build.";
   await System.Threading.Tasks.Task.CompletedTask;
#endif
  }
  public void Retry(){Connect();}
  public void Buy(string product)
  {
   if(!CanBuy(product) || !IsConsumable(product) && product!=RemoveAdsId)return;
   var account=WorkshopAccountSession.Instance;
   if(IsConsumable(product) && account.Flow.Account!=null && account.Automatic?.CurrentSnapshotConfirmed(account.Flow.Account.UserId)!=true)
   {Status="Finish syncing your saved game before buying tools.";account.RequestAutomaticSave(true);return;}
   if(product==RemoveAdsId && WorkshopMonetizationState.AutomaticAdsRemoved)return;
   PlayerPrefs.SetString(OwnerKey,Owner);PlayerPrefs.Save();busy=true;Status="Waiting for Google Play…";
   try{store.PurchaseProduct(product);}catch{busy=false;Status="Purchase could not start. Try again.";}
  }
  private bool Validate(Order order,string expected,out string receiptId)
  {
   receiptId=null;
#if UNITY_ANDROID && !UNITY_EDITOR
   try {
    if(!ValidKey || order?.Info==null)return false;
    var entries=new CrossPlatformValidator(Convert.FromBase64String(config.googlePlayPublicKey),Application.identifier).Validate(order.Info.Receipt);
    var valid=entries.OfType<GooglePlayReceipt>().Where(r=>r.productID==expected && r.purchaseState==GooglePurchaseState.Purchased && !string.IsNullOrEmpty(r.purchaseToken)).ToArray();
    if(valid.Length!=1)return false;
    receiptId=WorkshopInitialCloudBackup.Digest(valid[0].purchaseToken);return true;
   }catch{return false;}
#else
   return false;
#endif
  }
  private string ProductId(Order order)
  {
   var items=order?.CartOrdered?.Items()?.ToArray();
   return items?.Length==1 && items[0].Quantity==1?items[0].Product?.definition?.id:null;
  }
  private void Pending(PendingOrder order)
  {
   busy=false;string product=ProductId(order);
   if(!Validate(order,product,out string receipt) || !IsConsumable(product) && product!=RemoveAdsId){Status="Purchase could not be verified. No items added; contact support.";return;}
   deliveryRetries[receipt]=order;
   if(WorkshopAccountSession.HasDeletionLock || WorkshopRestoreCommit.RecoveryBlocked){Status="Purchase delivery paused until account recovery finishes.";return;}
   var account=WorkshopAccountSession.Instance;
   if(account.Flow.IsBusy || account.Restore.IsBusy){Status="Checking your saved game before purchase delivery…";return;}
   if(PlayerPrefs.HasKey(OwnerKey) && PlayerPrefs.GetString(OwnerKey)!=Owner){Status="Sign into the game account that started this purchase to finish delivery.";return;}
   if(IsConsumable(product) && account.Flow.Account!=null && account.Automatic?.CurrentSnapshotConfirmed(account.Flow.Account.UserId)!=true)
   {Status="Continue or sync your saved game before receiving purchased tools.";account.RequestAutomaticSave(true);return;}
   if(!WorkshopMonetizationState.Deliver(product,receipt)){Status="Delivery pending. Inventory is full; contact support.";return;}
   deliveryRetries.Remove(receipt);
   confirmations[receipt]=order;WorkshopAccountSession.Instance.RequestAutomaticSave(true);Confirm(receipt,order);
  }
  private void Confirm(string receipt,PendingOrder order)
  {
   var account=WorkshopAccountSession.Instance;
   if(WorkshopAccountSession.HasDeletionLock || PlayerPrefs.HasKey(OwnerKey) && PlayerPrefs.GetString(OwnerKey)!=Owner)return;
   if(IsConsumable(ProductId(order)) && account.Flow.Account!=null && account.Automatic?.CurrentSnapshotConfirmed(account.Flow.Account.UserId)!=true)
   {Status="Tools delivered on this device. Finishing cloud backup before confirming purchase…";account.RequestAutomaticSave(true);return;}
   try{store.ConfirmPurchase(order);Status="Purchase delivered. Confirming with Google Play…";}
   catch{Status="Purchase delivered; store confirmation will retry.";}
  }
  private void Update()
  {
   if(Time.realtimeSinceStartup<retryAt)return;retryAt=Time.realtimeSinceStartup+15;
   foreach(var row in deliveryRetries.ToArray())Pending(row.Value);
   foreach(var row in confirmations.ToArray())Confirm(row.Key,row.Value);
  }
  private void Confirmed(Order order)
  {
   busy=false;
   if(!(order is ConfirmedOrder)){Status="Purchase saved; store confirmation will retry.";return;}
   string product=ProductId(order);
   foreach(var row in confirmations.Where(r=>ProductId(r.Value)==product).ToArray())confirmations.Remove(row.Key);
   if(confirmations.Count==0){PlayerPrefs.DeleteKey(OwnerKey);PlayerPrefs.Save();}
   Status="Purchase complete.";
  }
  private void Fetched(Orders orders)
  {
   if(!ValidKey){Status="Purchases are not available yet.";return;}
   bool owned=orders.ConfirmedOrders.Any(o=>ProductId(o)==RemoveAdsId && Validate(o,RemoveAdsId,out _));
   bool pendingOwnership=orders.PendingOrders.Any(o=>ProductId(o)==RemoveAdsId && Validate(o,RemoveAdsId,out _));
   if(!WorkshopAccountSession.HasDeletionLock)WorkshopMonetizationState.SetRemoveAds(owned || pendingOwnership);
   foreach(var pending in orders.PendingOrders)Pending(pending);
   busy=false;Status=owned || pendingOwnership?"Automatic ads removed. Optional bonus ads remain available.":"Purchase check complete. Consumable tools recover through your saved game.";
  }
  public void RestorePurchases()
  {
   if(store==null || connecting){Connect();return;}
   busy=true;Status="Checking purchases with Google Play…";
   try{store.FetchPurchases();}catch{busy=false;Status="Could not check purchases. Try again online.";}
  }
  private void OnApplicationFocus(bool focused){if(focused && store!=null && !busy && !connecting)RestorePurchases();}
  private void OnDestroy(){if(instance==this)instance=null;}
 }
}
