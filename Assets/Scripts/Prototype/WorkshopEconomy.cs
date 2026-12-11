using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public enum WorkshopBooster { Broom, Magnet, Drill }
    public static class WorkshopEconomy
    {
        public const string Key="ScrewPuzzle.Player.Economy.v1";
        public const string LegacyBackupKey=Key+".BeforeAttemptBonuses";
        public const string InventoryBackupKey=Key+".BeforePersistentInventory";
        public const int ReplayDiscoveryReward=8;
        public const int BroomPrice=200,MagnetPrice=250,DrillPrice=150,FirstClearReward=15,ReplayReward=3;
        [Serializable]private sealed class Data
        {
            public int coins,brooms,magnets,drills,bonusPolicy;
            public List<string> levels=new List<string>(),wins=new List<string>(),gifts=new List<string>(),uses=new List<string>();
            public List<string> drillGifts=new List<string>();
            public List<string> replayVariations=new List<string>();
        }
        private static Data cached;
        private static string cachedJson;
        private static Data Read()
        {
            string json=PlayerPrefs.GetString(Key,"");if(cached!=null && json==cachedJson)return cached;
            Data data=null;
            if(!string.IsNullOrEmpty(json))try{data=JsonUtility.FromJson<Data>(json);}catch(ArgumentException){}
            if(data==null)
            {
                data=new Data{bonusPolicy=2};
                foreach(var level in WorkshopLevels.All)if(WorkshopLevelProgress.IsCompleted(level.Id))
                {data.levels.Add(level.Id);data.coins+=FirstClearReward;}
                Save(data);
            }
            data.levels=data.levels??new List<string>();data.wins=data.wins??new List<string>();data.gifts=data.gifts??new List<string>();data.uses=data.uses??new List<string>();
            data.drillGifts=data.drillGifts??new List<string>();
            data.replayVariations=data.replayVariations??new List<string>();
            data.coins=Mathf.Max(0,data.coins);data.brooms=Mathf.Max(0,data.brooms);data.magnets=Mathf.Max(0,data.magnets);data.drills=Mathf.Max(0,data.drills);
            if(data.bonusPolicy<2)
            {
                if(!PlayerPrefs.HasKey(InventoryBackupKey))PlayerPrefs.SetString(InventoryBackupKey,json);
                if(data.bonusPolicy<1 && !PlayerPrefs.HasKey(LegacyBackupKey))PlayerPrefs.SetString(LegacyBackupKey,json);
                var levels=new List<WorkshopLevel>(WorkshopLevels.All);levels.Add(WorkshopExperiments.Challenge);
                foreach(var level in levels)
                {
                    foreach(WorkshopBooster kind in Enum.GetValues(typeof(WorkshopBooster)))
                        AddStock(data,kind,WorkshopAttemptBonuses.LegacyStock(level.Id,kind));
                }
                // The wallet and migration marker share one JSON write. Old records remain a backup.
                data.bonusPolicy=2;Save(data);
            }
            cached=data;cachedJson=PlayerPrefs.GetString(Key,"");return data;
        }
        private static void Save(Data data,bool flush=true){cached=data;cachedJson=JsonUtility.ToJson(data);PlayerPrefs.SetString(Key,cachedJson);if(flush)PlayerPrefs.Save();}
        public static void Ensure(){Read();WorkshopBonusJournal.RecoverCoinPurchases();WorkshopBonusShop.Recover();}
        public static int Coins=>Read().coins;
        internal static void EnsureInventory()=>Read();
        private static bool Valid(WorkshopBooster kind)=>kind>=WorkshopBooster.Broom && kind<=WorkshopBooster.Drill;
        private static int Count(Data d,WorkshopBooster kind)=>kind==WorkshopBooster.Broom?d.brooms:kind==WorkshopBooster.Magnet?d.magnets:d.drills;
        private static void AddStock(Data d,WorkshopBooster kind,int amount)
        {int value=(int)Math.Min(int.MaxValue,(long)Count(d,kind)+Math.Max(0,amount));if(kind==WorkshopBooster.Broom)d.brooms=value;else if(kind==WorkshopBooster.Magnet)d.magnets=value;else d.drills=value;}
        public static int Stock(WorkshopBooster kind)=>Valid(kind)?Count(Read(),kind):0;
        internal static void CreditOnce(int amount,string receipt)
        {
            if(amount<=0 || string.IsNullOrEmpty(receipt))return;var d=Read();string token="coin-credit:"+receipt;
            if(d.uses.Contains(token))return;d.coins=(int)Math.Min(int.MaxValue,(long)d.coins+amount);d.uses.Add(token);Save(d);
        }
        internal static void RefillTestTools()
        {var d=Read();d.brooms=Math.Max(3,d.brooms);d.magnets=Math.Max(3,d.magnets);d.drills=Math.Max(3,d.drills);Save(d);}
        public static bool GrantTools(WorkshopBooster kind,int amount,string receipt)
        {
            if(!Valid(kind)||amount<=0||string.IsNullOrEmpty(receipt))return false;
            var d=Read();string token="stock-grant:"+kind+":"+receipt;
            if(d.uses.Contains(token))return true;
            if((long)Count(d,kind)+amount>int.MaxValue)return false;
            AddStock(d,kind,amount);d.uses.Add(token);Save(d);return true;
        }
        // Bundle stock and its receipt commit together; interrupted delivery can safely retry.
        internal static bool GrantBonusPackage(string receipt)
        {
            if(string.IsNullOrEmpty(receipt))return false;
            var d=Read();string token="test-bundle:"+WorkshopBonusShop.ProductId+":"+receipt;
            if(d.uses.Contains(token))return true;
            const int amount=WorkshopBonusShop.Quantity;
            if((long)d.brooms+amount>int.MaxValue || (long)d.magnets+amount>int.MaxValue || (long)d.drills+amount>int.MaxValue)return false;
            d.brooms+=amount;d.magnets+=amount;d.drills+=amount;d.uses.Add(token);Save(d);return true;
        }
        internal static bool GrantStoreBundle(string receipt)
        {
            if(string.IsNullOrEmpty(receipt))return false;
            var d=Read();string token="play-bundle:"+receipt;
            if(d.uses.Contains(token))return true;
            const int amount=WorkshopBonusShop.Quantity;
            if((long)d.brooms+amount>int.MaxValue || (long)d.magnets+amount>int.MaxValue || (long)d.drills+amount>int.MaxValue)return false;
            d.brooms+=amount;d.magnets+=amount;d.drills+=amount;d.uses.Add(token);Save(d);return true;
        }
        internal static bool GrantStoreToolPack(WorkshopBooster kind,string receipt)
        {
            if(!Valid(kind) || string.IsNullOrEmpty(receipt))return false;
            var d=Read();string token="play-tool-pack:"+kind+":"+receipt;
            if(d.uses.Contains(token))return true;
            if((long)Count(d,kind)+3>int.MaxValue)return false;
            AddStock(d,kind,3);d.uses.Add(token);Save(d);return true;
        }
        internal static bool ConsumeTool(WorkshopBooster kind,string transaction)
        {
            if(!Valid(kind)||string.IsNullOrEmpty(transaction))return false;
            var d=Read();string token="stock-use:"+kind+":"+transaction;
            if(d.uses.Contains("stock-return:"+kind+":"+transaction))return false;
            if(d.uses.Contains(token))return true;
            if(Count(d,kind)<=0)return false;
            if(kind==WorkshopBooster.Broom)d.brooms--;else if(kind==WorkshopBooster.Magnet)d.magnets--;else d.drills--;
            d.uses.Add(token);Save(d);return true;
        }
        internal static bool UsedTool(WorkshopBooster kind,string transaction)=>Read().uses.Contains("stock-use:"+kind+":"+transaction);
        internal static bool ReturnTool(WorkshopBooster kind,string transaction)
        {
            var d=Read();string token="stock-return:"+kind+":"+transaction;
            if(!UsedTool(kind,transaction)||d.uses.Contains(token))return false;
            AddStock(d,kind,1);d.uses.Add(token);Save(d);return true;
        }
        public static int RefillPlaytestCoins()=>WorkshopTestCoins.Enabled?RefillTestWallet():Coins;
        internal static int RefillTestWallet()
        {
            var d=Read();if(d.coins<WorkshopTestCoins.Balance){d.coins=WorkshopTestCoins.Balance;Save(d);}return d.coins;
        }
        public static int Price(WorkshopBooster kind)=>kind==WorkshopBooster.Broom?BroomPrice:kind==WorkshopBooster.Magnet?MagnetPrice:DrillPrice;
        public static int TrayPrice(int alreadyOpen)=>alreadyOpen==0?150:alreadyOpen==1?250:0;
        public static bool SpendCoins(int price,string transaction,bool deferSave=false)
        {
            if(price<=0 || string.IsNullOrEmpty(transaction))return false;
            var d=Read();string token="coins:"+transaction;
            if(d.uses.Contains("refund:"+transaction))return false;
            if(d.uses.Contains(token))return true;
            if(d.coins<price)return false;d.coins-=price;d.uses.Add(token);Save(d,!deferSave);return true;
        }
        internal static bool WasPaid(string transaction)=>Read().uses.Contains("coins:"+transaction);
        internal static bool RefundOnce(int price,string transaction)
        {
            var d=Read();string token="refund:"+transaction;
            if(price<=0 || !d.uses.Contains("coins:"+transaction) || d.uses.Contains(token))return false;
            d.coins=(int)Math.Min(int.MaxValue,(long)d.coins+price);d.uses.Add(token);Save(d);return true;
        }
        public static bool GrantAttemptGift(string board,string attempt,out string message)
        {
            message="";var level=WorkshopLevels.Find(WorkshopLevels.Identity(board));if(level==null)return false;
            if(level.Number!=0 && level.Number!=6 && level.Number!=12 && level.Number!=16 && level.Number!=18 && level.Number!=19)return false;
            if(!WorkshopAttemptBonuses.Begin(level.Id,attempt))return false;
            var d=Read();bool original=!d.gifts.Contains(level.Id),drill=!d.drillGifts.Contains(level.Id);
            if(!original && !drill)return false;
            if(original)
            {
                AddStock(d,WorkshopBooster.Broom,1);AddStock(d,WorkshopBooster.Magnet,1);d.gifts.Add(level.Id);
            }
            if(drill){AddStock(d,WorkshopBooster.Drill,1);d.drillGifts.Add(level.Id);}
            message=original?"Gift added: 1 broom, 1 magnet + 1 drill. Unused tools stay with you.":"Gift added: 1 drill. Unused tools stay with you.";
            Save(d);return true;
        }
        public static bool HasCompletedCarReplay(int seed)=>WorkshopCarReplay.IsVariant(seed) && Read().replayVariations.Contains(WorkshopCarReplay.RewardKey(seed));
        internal static bool HasRecordedWin(string board,string attempt)=>!string.IsNullOrEmpty(attempt) && Read().wins.Contains(WorkshopLevels.Identity(board)+":"+attempt);
        public static int RewardWin(string board,string attempt,int replaySeed=0)
        {
            var level=WorkshopLevels.Find(WorkshopLevels.Identity(board));if(level==null || level.Number==0 || string.IsNullOrEmpty(attempt))return 0;
            var d=Read();string token=level.Id+":"+attempt;if(d.wins.Contains(token))return 0;
            d.wins.Add(token);int reward=d.levels.Contains(level.Id)?ReplayReward:FirstClearReward;
            if(level.Id==WorkshopCarReplay.LevelId && WorkshopCarReplay.IsVariant(replaySeed))
            {
                string variation=WorkshopCarReplay.RewardKey(replaySeed);
                reward=d.replayVariations.Contains(variation)?ReplayReward:ReplayDiscoveryReward;
                if(!d.replayVariations.Contains(variation))d.replayVariations.Add(variation);
            }
            if(!d.levels.Contains(level.Id))d.levels.Add(level.Id);
            d.coins=(int)Math.Min(int.MaxValue,(long)d.coins+reward);Save(d);return reward;
        }
    }
}
