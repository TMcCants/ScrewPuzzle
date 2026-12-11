using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle
{
    public static class WorkshopCarReplay
    {
        public const string LevelId="toy-shop-002", SelectionKey="ScrewPuzzle.CarReplay.Selection.v1";
        [Serializable] private class Selection { public int seed; public string attempt; }
        public static bool IsCompact(int seed)=>seed>=200 && seed<=203;
        public static bool IsVariant(int seed)=>(seed>=101 && seed<=103) || (seed>=201 && seed<=203) || (seed>=401 && seed<=403);
        public static int Number(int seed)=>IsVariant(seed)?seed%100:0;
        internal static string RewardKey(int seed)=>"car-v1-"+(100+Number(seed));
        public static int CompletedCount=>Enumerable.Range(101,3).Count(WorkshopEconomy.HasCompletedCarReplay);
        public static string Status=>string.Join("  •  ",Enumerable.Range(101,3).Select(s=>Number(s)+(WorkshopEconomy.HasCompletedCarReplay(s)?" DONE":" +8")));
        private static Selection Read()
        {
            try { return JsonUtility.FromJson<Selection>(PlayerPrefs.GetString(SelectionKey,""))??new Selection(); }
            catch(ArgumentException) { return new Selection(); }
        }
        public static int Preview()
        {
            var run=WorkshopRunSave.Read(LevelId);
            if(run!=null)return IsVariant(run.layoutSeed) || IsCompact(run.layoutSeed) || WorkshopCar72Layout.UsesLayout(run.layoutSeed)?run.layoutSeed:Mathf.Clamp(run.layoutSeed,0,5);
            if(!WorkshopLevelProgress.IsCompleted(LevelId))return 400;
            var selected=Read();
            if(IsVariant(selected.seed) && !WorkshopEconomy.HasRecordedWin(LevelId,selected.attempt))return 400+Number(selected.seed);
            int previous=Number(selected.seed);
            for(int offset=1;offset<=3;offset++)
            {
                int next=401+(previous+offset-1)%3;
                if(!WorkshopEconomy.HasCompletedCarReplay(next))return next;
            }
            return 401+previous%3;
        }
        public static int Select()
        {
            int seed=Preview();
            if(IsVariant(seed))
            {
                var selected=Read();
                if(selected.seed!=seed)Save(new Selection{seed=seed});
            }
            return seed;
        }
        private static void Save(Selection value){PlayerPrefs.SetString(SelectionKey,JsonUtility.ToJson(value));PlayerPrefs.Save();}
        internal static void Remember(int seed,string attempt){if(IsVariant(seed))Save(new Selection{seed=seed,attempt=attempt});}
        public static int Reward(int seed)=>WorkshopEconomy.HasCompletedCarReplay(seed)?WorkshopEconomy.ReplayReward:WorkshopEconomy.ReplayDiscoveryReward;
    }

    // Persist even before the first move. Retry keeps this recipe; a completed replay advances.
    public sealed class WorkshopCarReplayPresentation:MonoBehaviour
    {
        private Radio3DPuzzle puzzle; private Text label; private GameObject panel;
        public void Configure(RectTransform layout,Radio3DPuzzle board)
        {
            puzzle=board;
            panel=new GameObject("Car Replay Status",typeof(RectTransform),typeof(Image));panel.transform.SetParent(layout,false);
            PrototypeLevelBuilder.SetRect(panel.GetComponent<RectTransform>(),Vector2.one*.5f,Vector2.one*.5f,new Vector2(0,770),new Vector2(900,72));
            var backing=panel.GetComponent<Image>();backing.color=new Color(.08f,.16f,.19f,.88f);backing.raycastTarget=false;
            label=PrototypeLevelBuilder.CreateText("Car Replay Progress",panel.transform,"",24,TextAnchor.MiddleCenter,new Color(.96f,.94f,.86f));
            PrototypeLevelBuilder.SetRect(label.rectTransform,Vector2.one*.5f,Vector2.one*.5f,Vector2.zero,new Vector2(890,68));
            label.raycastTarget=false;
            puzzle.Restarted+=Bind; Bind();
        }
        private void Bind(){WorkshopCarReplay.Remember(puzzle.LayoutSeed,puzzle.AttemptId);puzzle.PersistAttempt();}
        private void LateUpdate()
        {
            panel.SetActive(puzzle.State==Radio3DPuzzle.PuzzleState.Playing);
            label.text="REPLAY "+WorkshopCarReplay.Number(puzzle.LayoutSeed)+" • CLEAR +"+WorkshopCarReplay.Reward(puzzle.LayoutSeed)+" COINS\n"+WorkshopCarReplay.Status;
        }
        private void OnDestroy(){if(puzzle!=null)puzzle.Restarted-=Bind;}
    }
}
