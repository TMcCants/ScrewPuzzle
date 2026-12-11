using System;
using UnityEngine;

namespace ScrewPuzzle
{
    public static class WorkshopRunSave
    {
        [Serializable]
        public sealed class Run
        {
            public int version = 1;
            public string signature;
            public int[] actions;
            public int layoutSeed;
            public string attemptId;
            public string levelId;
        }
        public static string Key(string board) { WorkshopLevelProgress.EnsureMigrated(); return WorkshopLevelProgress.RunKey(board); }
        public static bool HasRun(string board)
        {
            var run = Read(board);
            return run != null && run.actions != null && (run.actions.Length > 0 || !string.IsNullOrEmpty(run.attemptId));
        }
        public static Run Read(string board)
        {
            if (!PlayerPrefs.HasKey(Key(board))) return null;
            try
            {
                var run = JsonUtility.FromJson<Run>(PlayerPrefs.GetString(Key(board)));
                if (run != null && run.version == 1 && !string.IsNullOrEmpty(run.signature) && run.actions != null &&
                    (string.IsNullOrEmpty(run.levelId) || run.levelId==WorkshopLevels.Identity(board))) return run;
            }
            catch (ArgumentException) { }
            Clear(board);
            return null;
        }
        public static void Write(string board, string signature, int[] actions, int layoutSeed = 0, string attemptId = null)
        {
            string identity=WorkshopLevels.Identity(board);
            PlayerPrefs.SetString(Key(identity), JsonUtility.ToJson(new Run { signature = signature, actions = actions, layoutSeed = layoutSeed, attemptId = attemptId, levelId=identity }));
            if(!WorkshopExperiments.IsExperiment(identity))PlayerPrefs.SetString(WorkshopPlayerProfile.LastBoardKey, identity);
            PlayerPrefs.Save();
        }
        public static void Clear(string board) { PlayerPrefs.DeleteKey(Key(board)); PlayerPrefs.Save(); }
    }
}
