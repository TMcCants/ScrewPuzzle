using System;
using UnityEngine;
namespace ScrewPuzzle
{
    // Store entitlements are deliberately excluded from cloud-save payloads.
    // The platform store, not an imported game save, restores permanent purchases.
    public static class WorkshopMonetizationState
    {
        internal const string EntitlementKey="ScrewPuzzle.Store.RemoveAutomaticAds.v1";
        internal const string CadenceKey="ScrewPuzzle.Ads.Completions.v1";
        [Serializable] private class Cadence {public int count;public string last;}
        public static bool AutomaticAdsRemoved=>PlayerPrefs.GetInt(EntitlementKey,0)==1;
        internal static void SetRemoveAds(bool owned){PlayerPrefs.SetInt(EntitlementKey,owned?1:0);PlayerPrefs.Save();}
        internal static bool RecordCompletion(string completion)
        {
            if(string.IsNullOrEmpty(completion))return false;
            Cadence c=null;try{c=JsonUtility.FromJson<Cadence>(PlayerPrefs.GetString(CadenceKey,""));}catch(ArgumentException){}
            c=c??new Cadence();if(c.last==completion)return false;
            c.count=(Math.Max(0,c.count)%3)+1;c.last=completion;
            PlayerPrefs.SetString(CadenceKey,JsonUtility.ToJson(c));PlayerPrefs.Save();
            return c.count==3 && !AutomaticAdsRemoved;
        }
        internal static bool Deliver(string product,string receipt)
        {
            if(string.IsNullOrEmpty(receipt))return false;
            if(product==WorkshopBilling.RemoveAdsId){SetRemoveAds(true);return true;}
            if(product==WorkshopBilling.BroomsId)return WorkshopEconomy.GrantStoreToolPack(WorkshopBooster.Broom,receipt);
            if(product==WorkshopBilling.MagnetsId)return WorkshopEconomy.GrantStoreToolPack(WorkshopBooster.Magnet,receipt);
            if(product==WorkshopBilling.DrillsId)return WorkshopEconomy.GrantStoreToolPack(WorkshopBooster.Drill,receipt);
            return product==WorkshopBilling.BundleId && WorkshopEconomy.GrantStoreBundle(receipt);
        }
    }
}
