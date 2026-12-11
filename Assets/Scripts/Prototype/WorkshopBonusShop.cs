using System;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Local purchase simulation only. No billing service or real payment is connected.</summary>
    public static class WorkshopBonusShop
    {
        public const string ProductId="bonus_bundle_5_each";
        public const string Key="ScrewPuzzle.TestShop.Purchase.v1";
        public const int Quantity=5;
        public const string Price="$5.99 USD";
        public enum State { Pending,Approved,Delivered,Cancelled,Failed }
        [Serializable]public sealed class Purchase
        {public string id,product;public bool testOnly;public State state;}
        [Serializable]private sealed class Settings {public bool testShopEnabled,livePurchasesEnabled;}
        public static bool Enabled=>true;
        public static bool ConfigurationAllows(string json)
        {
            if(string.IsNullOrEmpty(json))return false;
            try{var c=JsonUtility.FromJson<Settings>(json);return c!=null && c.testShopEnabled && !c.livePurchasesEnabled;}
            catch(ArgumentException){return false;}
        }
        public static Purchase Current
        {
            get
            {
                try
                {
                    var p=JsonUtility.FromJson<Purchase>(PlayerPrefs.GetString(Key,""));
                    return p!=null && p.testOnly && p.product==ProductId && Guid.TryParseExact(p.id,"N",out _) &&
                        Enum.IsDefined(typeof(State),p.state)?p:null;
                }catch(ArgumentException){return null;}
            }
        }
        private static void Save(Purchase p){PlayerPrefs.SetString(Key,JsonUtility.ToJson(p));PlayerPrefs.Save();}
        public static string Begin()
        {
            if(!Enabled)return null;Recover();var p=Current;
            if(p!=null && (p.state==State.Pending || p.state==State.Approved))return p.id;
            p=new Purchase{id=Guid.NewGuid().ToString("N"),product=ProductId,testOnly=true,state=State.Pending};Save(p);return p.id;
        }
        public static bool Complete(string id)
        {
            if(!Enabled)return false;var p=Current;
            if(p==null || p.id!=id || p.state==State.Cancelled || p.state==State.Failed)return false;
            if(p.state==State.Delivered)return true;
            p.state=State.Approved;Save(p); // Durable approval precedes inventory delivery.
            Recover();return Current?.state==State.Delivered;
        }
        public static bool Cancel(string id)=>End(id,State.Cancelled);
        public static bool Fail(string id)=>End(id,State.Failed);
        private static bool End(string id,State state)
        {
            var p=Current;if(p==null || p.id!=id || p.state!=State.Pending)return false;
            p.state=state;Save(p);return true;
        }
        public static void Recover()
        {
            var p=Current;if(p==null || p.state!=State.Approved)return;
            if(!WorkshopEconomy.GrantBonusPackage(p.id))return;
            p.state=State.Delivered;Save(p);
        }
    }
}
