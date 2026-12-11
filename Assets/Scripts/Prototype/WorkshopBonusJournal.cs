using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Durable intent precedes payment; action proof is committed with the saved run.</summary>
    public static class WorkshopBonusJournal
    {
        [Serializable] public sealed class Purchase
        {
            public string attempt,transaction,receipt;
            public int product,payment,price,actionIndex;
            public bool applied;
            public bool inventory;
        }
        public static string Key(string board)=>"ScrewPuzzle.BonusPurchase.v1."+WorkshopLevels.Identity(board);
        private static Purchase Read(string board)
        {try{return JsonUtility.FromJson<Purchase>(PlayerPrefs.GetString(Key(board),""));}catch(ArgumentException){return null;}}
        private static void Save(string board,Purchase value,bool flush)
        {PlayerPrefs.SetString(Key(board),JsonUtility.ToJson(value));if(flush)PlayerPrefs.Save();}
        public static void Prepare(string board,Purchase value)
        {Save(board,value,true);}
        public static void Clear(string board)
        {PlayerPrefs.DeleteKey(Key(board));PlayerPrefs.Save();}
        private static bool Matches(int product,int action)=>product==0?action==-100:product==1?action<=-1000 && action>=-1003:product==2?action==-101:product>=12 && product<=13 && action==-(product-10)-1;
        private static bool Saved(string board,Purchase value)
        {
            if(value.applied)return true;
            var run=WorkshopRunSave.Read(board);
            return run!=null && run.attemptId==value.attempt && value.actionIndex>=0 && value.actionIndex<run.actions.Length && Matches(value.product,run.actions[value.actionIndex]);
        }
        public static void ConfirmAction(string board,string attempt,int index,int action)
        {
            if(string.IsNullOrEmpty(board))return;var value=Read(board);
            if(value==null || value.attempt!=attempt || value.actionIndex!=index || !Matches(value.product,action))return;
            value.applied=true;Save(board,value,true);
        }
        public static void RecoverCoinPurchases()
        {
            var levels=new List<WorkshopLevel>(WorkshopLevels.All);levels.Add(WorkshopExperiments.Challenge);
            foreach(var level in levels)
            {
                var value=Read(level.Id);if(value==null)continue;
                if(value.product<3 && value.payment!=1){RecoverTool(level.Id,value);Clear(level.Id);continue;}
                if(value.payment!=1)continue;
                if(!Saved(level.Id,value))WorkshopEconomy.RefundOnce(value.price,value.transaction);
                Clear(level.Id);
            }
        }
        // Only extra color trays still need activation on the same attempt.
        // Interrupted tool uses return to persistent inventory instead.
        public static Purchase Recover(string board,string attempt)
        {
            var value=Read(board);if(value==null)return null;
            if(Saved(board,value)){Clear(board);return null;}
            if(value.payment==1){WorkshopEconomy.RefundOnce(value.price,value.transaction);Clear(board);return null;}
            if(value.product<3){RecoverTool(board,value);Clear(board);return null;}
            if(value.attempt!=attempt || !WorkshopAttemptBonuses.Begin(board,attempt)){Clear(board);return null;}
            if(value.payment==2)return value;
            Clear(board);return null;
        }
        public static void ExpireUnused(string board,string attempt)
        {
            if(string.IsNullOrEmpty(board))return;var value=Read(board);
            if(value==null || value.attempt!=attempt)return;
            if(value.product<3 && value.payment!=1){RecoverTool(board,value);Clear(board);}
            else if(value.payment!=1 && !value.applied)Clear(board);
        }
        private static void RecoverTool(string board,Purchase value)
        {
            if(Saved(board,value) || value.product<0 || value.product>2)return;
            var kind=(WorkshopBooster)value.product;
            if(value.inventory)
            {
                if(value.payment==2)WorkshopEconomy.GrantTools(kind,1,value.receipt);
                WorkshopEconomy.ReturnTool(kind,WorkshopAttemptBonuses.UseKey(board,value.attempt,value.transaction));
            }
            else if(WorkshopAttemptBonuses.WasUsed(board,value.attempt,kind,value.transaction))
            {
                string use=WorkshopAttemptBonuses.UseKey(board,value.attempt,value.transaction);
                if(WorkshopEconomy.UsedTool(kind,use))WorkshopEconomy.ReturnTool(kind,use);
                else
                    WorkshopEconomy.GrantTools(kind,1,"legacy-return:"+WorkshopAttemptBonuses.UseKey(board,value.attempt,value.transaction));
            }
            else if(value.payment==2 && !WorkshopAttemptBonuses.LegacyGranted(board,value.attempt,kind,value.receipt))
                WorkshopEconomy.GrantTools(kind,1,"legacy-earned:"+WorkshopAttemptBonuses.UseKey(board,value.attempt,value.receipt));
        }
    }
}
