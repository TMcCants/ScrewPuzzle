using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Attempt guards for tool actions; unused stock belongs to the player's wallet.</summary>
    public static class WorkshopAttemptBonuses
    {
        [Serializable] private sealed class Data
        {
            public string attempt;
            public bool ended;
            public int brooms,magnets,drills;
            public List<string> grants=new List<string>(),uses=new List<string>();
        }
        public static string Key(string board)=>"ScrewPuzzle.BonusAttempt.v1."+WorkshopLevels.Identity(board);
        private static Data Read(string board)
        {
            try { return JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key(board),"")); }
            catch(ArgumentException){return null;}
        }
        private static void Save(string board,Data data,bool flush)
        {PlayerPrefs.SetString(Key(board),JsonUtility.ToJson(data));if(flush)PlayerPrefs.Save();}
        public static bool Begin(string board,string attempt)
        {
            if(string.IsNullOrEmpty(board)||string.IsNullOrEmpty(attempt))return false;
            WorkshopEconomy.EnsureInventory();
            var data=Read(board);
            if(data!=null && data.attempt==attempt)return !data.ended;
            Save(board,new Data{attempt=attempt},true);return true;
        }
        private static bool Matches(Data data,string attempt)=>data!=null && !data.ended && !string.IsNullOrEmpty(attempt) && data.attempt==attempt;
        public static int Stock(string board,string attempt,WorkshopBooster kind)
            =>WorkshopEconomy.Stock(kind);
        internal static int LegacyStock(string board,WorkshopBooster kind)
        {var data=Read(board);return data==null || data.ended?0:Mathf.Max(0,kind==WorkshopBooster.Broom?data.brooms:kind==WorkshopBooster.Magnet?data.magnets:data.drills);}
        internal static bool LegacyGranted(string board,string attempt,WorkshopBooster kind,string receipt)
        {var data=Read(board);return data!=null && data.attempt==attempt && data.grants!=null && data.grants.Contains(kind+":"+receipt);}
        internal static bool LegacyUsed(string board,string attempt,WorkshopBooster kind,string transaction)
        {var data=Read(board);return data!=null && data.attempt==attempt && data.uses!=null && data.uses.Contains(kind+":"+transaction);}
        internal static string UseKey(string board,string attempt,string transaction)=>WorkshopLevels.Identity(board)+":"+attempt+":"+transaction;
        public static bool GrantOne(string board,string attempt,WorkshopBooster kind,string receipt,bool flush=true)
        {
            WorkshopEconomy.EnsureInventory();
            var data=Read(board);if(!Matches(data,attempt)||string.IsNullOrEmpty(receipt))return false;
            return WorkshopEconomy.GrantTools(kind,1,"attempt:"+UseKey(board,attempt,receipt));
        }
        public static bool Consume(string board,string attempt,WorkshopBooster kind,string transaction,bool flush=true)
        {
            var data=Read(board);if(!Matches(data,attempt)||string.IsNullOrEmpty(transaction))return false;
            return WorkshopEconomy.ConsumeTool(kind,UseKey(board,attempt,transaction));
        }
        internal static bool WasUsed(string board,string attempt,WorkshopBooster kind,string transaction)
        =>WorkshopEconomy.UsedTool(kind,UseKey(board,attempt,transaction)) || LegacyUsed(board,attempt,kind,transaction);
        public static void End(string board,string attempt,bool flush=true)
        {
            if(string.IsNullOrEmpty(board)||string.IsNullOrEmpty(attempt))return;
            WorkshopEconomy.EnsureInventory();
            var data=Read(board);if(!Matches(data,attempt))return;
            data.ended=true;Save(board,data,flush);
        }
    }
}
