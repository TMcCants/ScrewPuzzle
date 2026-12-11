using System;
using UnityEngine;

namespace ScrewPuzzle
{
    public static class WorkshopLevelProgress
    {
        public const string MigrationKey="ScrewPuzzle.Levels.Migrated.v1";
        public const string UnlockKey="ScrewPuzzle.Levels.UnlockedThrough.v1";
        public const string LastLevelKey="ScrewPuzzle.Player.LastLevel.v1";
        public const string UniqueToysKey="ScrewPuzzle.Levels.UniqueToys.v1";
        public static string CompletionKey(string id)=>"ScrewPuzzle.Level.Completed.v1."+WorkshopLevels.Identity(id);
        public static string RunKey(string id)=>"ScrewPuzzle.Level.Run.v1."+WorkshopLevels.Identity(id);

        public static void EnsureMigrated()
        {
            if(PlayerPrefs.GetInt(MigrationKey,0)==1){NormalizeUniqueSequence();UnlockCompletedSuccessors();WorkshopProgressionPaths.Ensure();return;}
            int unlocked=Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey,1),1,WorkshopProgressionPaths.LegacyCount);
            foreach(var level in WorkshopLevels.All)
            {
                // Legacy board saves belong only to the original six levels.
                if(level.Number>6)continue;
                if(PlayerPrefs.GetInt("ScrewPuzzle.Workshop3D.Completed.v1."+level.BoardId,0)==1)
                {
                    if(!PlayerPrefs.HasKey(CompletionKey(level.Id)))PlayerPrefs.SetInt(CompletionKey(level.Id),1);
                    unlocked=Mathf.Max(unlocked,Mathf.Min(WorkshopProgressionPaths.LegacyCount,level.Number+1));
                }
                if(level.Number<=WorkshopProgressionPaths.LegacyCount && PlayerPrefs.GetInt(CompletionKey(level.Id),0)==1)
                    unlocked=Mathf.Max(unlocked,Mathf.Min(WorkshopProgressionPaths.LegacyCount,level.Number+1));
                string legacyRun="ScrewPuzzle.Workshop3D.Run.v1."+level.BoardId;
                if(PlayerPrefs.HasKey(legacyRun))
                {
                    WorkshopRunSave.Run run=null;
                    try{run=JsonUtility.FromJson<WorkshopRunSave.Run>(PlayerPrefs.GetString(legacyRun));}
                    catch(ArgumentException){}
                    if(run!=null && run.version==1 && !string.IsNullOrEmpty(run.signature) && run.actions!=null && run.actions.Length>0)
                    {
                        if(!PlayerPrefs.HasKey(RunKey(level.Id)))
                        {run.levelId=level.Id;PlayerPrefs.SetString(RunKey(level.Id),JsonUtility.ToJson(run));}
                        unlocked=Mathf.Max(unlocked,level.Number);
                    }
                }
                string oldVariant="ScrewPuzzle.ReplayVariant.v1."+level.BoardId;
                string newVariant="ScrewPuzzle.ReplayVariant.v1."+level.Id;
                if(PlayerPrefs.HasKey(oldVariant) && !PlayerPrefs.HasKey(newVariant))
                    PlayerPrefs.SetInt(newVariant,PlayerPrefs.GetInt(oldVariant));
            }
            var last=WorkshopLevels.ForBoard(PlayerPrefs.GetString("ScrewPuzzle.Player.LastRun.v1",""));
            if(last!=null && !PlayerPrefs.HasKey(LastLevelKey))PlayerPrefs.SetString(LastLevelKey,last.Id);
            PlayerPrefs.SetInt(UnlockKey,unlocked);
            PlayerPrefs.SetInt(MigrationKey,1);
            PlayerPrefs.Save();
            NormalizeUniqueSequence();UnlockCompletedSuccessors();WorkshopProgressionPaths.Ensure();
        }
        private static void NormalizeUniqueSequence()
        {
            if(PlayerPrefs.GetInt(UniqueToysKey,0)==1)return;
            // Old repeat-board builds had unlock values up to 13. They must not
            // unlock the telephone before the actual jack has been completed.
            PlayerPrefs.SetInt(UnlockKey,Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey,1),1,7));
            PlayerPrefs.SetInt(UniqueToysKey,1);PlayerPrefs.Save();
        }
        private static void UnlockCompletedSuccessors()
        {
            int old=PlayerPrefs.GetInt(UnlockKey,1),unlocked=Mathf.Clamp(old,1,WorkshopProgressionPaths.LegacyCount);
            foreach(var level in WorkshopLevels.All)
                if(level.Number<=WorkshopProgressionPaths.LegacyCount && PlayerPrefs.GetInt(CompletionKey(level.Id),0)==1)
                    unlocked=Mathf.Max(unlocked,Mathf.Min(WorkshopProgressionPaths.LegacyCount,level.Number+1));
            // Collection expansion unlocks Level 7 for existing Level 6 winners.
            if(unlocked!=old){PlayerPrefs.SetInt(UnlockKey,unlocked);PlayerPrefs.Save();}
        }
        public static bool IsCompleted(string id)
        {EnsureMigrated();return PlayerPrefs.GetInt(CompletionKey(id),0)==1;}
        public static bool IsUnlocked(string id)
        {
            EnsureMigrated();var level=WorkshopLevels.Find(WorkshopLevels.Identity(id));
            if(level!=null && level.Number==0)return IsUnlocked("vintage-arcade-001");
            return level!=null && WorkshopProgressionPaths.Contains(level.Id);
        }
        public static void Complete(string id)
        {
            EnsureMigrated();var level=WorkshopLevels.Find(WorkshopLevels.Identity(id));
            if(level==null)return;
            PlayerPrefs.SetInt(CompletionKey(level.Id),1);
            if(level.Number==0 || level.Number>WorkshopProgressionPaths.LegacyCount){PlayerPrefs.Save();WorkshopProgressionPaths.Ensure();return;}
            PlayerPrefs.SetInt(UnlockKey,Mathf.Max(Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey,1),1,WorkshopProgressionPaths.LegacyCount),Mathf.Min(WorkshopProgressionPaths.LegacyCount,level.Number+1)));
            PlayerPrefs.Save();WorkshopProgressionPaths.Ensure();
        }
        public static int CompletedCount
        {
            get{EnsureMigrated();int count=0;foreach(var level in WorkshopLevels.All)if(IsCompleted(level.Id))count++;return count;}
        }
        public static WorkshopLevel ContinueLevel
        {
            get
            {
                EnsureMigrated();var last=WorkshopLevels.Find(WorkshopLevels.Identity(PlayerPrefs.GetString(LastLevelKey,"")));
                if(last!=null && IsUnlocked(last.Id) && WorkshopRunSave.HasRun(last.Id))return last;
                foreach(var level in WorkshopLevels.All)if(IsUnlocked(level.Id) && WorkshopRunSave.HasRun(level.Id))return level;
                return null;
            }
        }
        public static WorkshopLevel NextPlayable
        {
            get
            {
                var pending=ContinueLevel;if(pending!=null)return pending;
                foreach(var level in WorkshopLevels.All)if(IsUnlocked(level.Id) && !IsCompleted(level.Id))return level;
                return null;
            }
        }
    }
}

