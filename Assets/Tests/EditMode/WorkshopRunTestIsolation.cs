using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public class WorkshopRunTestIsolation
    {
        [SetUp]
        public void StartWithoutUnfinishedRuns()
        {
            PlayerPrefs.DeleteKey(WorkshopProgressionPaths.Key);
            PlayerPrefs.DeleteKey(WorkshopLives.Key);
            PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);
            WorkshopLevelProgress.EnsureMigrated();
            // Geometry/regression fixtures may inspect any approved board directly.
            // Fresh-player progression is exercised separately with this key removed.
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,WorkshopLevels.All.Count);
            foreach (var level in WorkshopLevels.All)
            {
                PlayerPrefs.DeleteKey(WorkshopRunSave.Key(level.Id));
                PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(level.Id));
                PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(level.Id));
            }
            PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(WorkshopExperiments.Challenge.Id));
            PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(WorkshopExperiments.Challenge.Id));
            PlayerPrefs.DeleteKey(WorkshopEconomy.Key);
            PlayerPrefs.SetString(WorkshopProgressionPaths.Key,"{\"version\":2,\"unlocked\":[\"retro-diner-007\",\"retro-diner-008\",\"retro-diner-009\",\"retro-diner-010\",\"retro-diner-011\",\"retro-diner-012\",\"vintage-arcade-007\",\"vintage-arcade-008\",\"vintage-arcade-009\",\"vintage-arcade-010\",\"vintage-arcade-011\",\"vintage-arcade-012\"]}");
            PlayerPrefs.Save();
        }
    }
}



