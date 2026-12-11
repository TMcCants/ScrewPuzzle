using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class JackInTheBoxTests:WorkshopRunTestIsolation
    {
        [Test]public void JackLevelSeven_UnlocksAfterSix_AndKeepsTheOriginalRegistry()
        {
            LevelTestPreferences.Fresh();
            for(int i=0;i<6;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            // Simulate the old six-level install's capped unlock value.
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,6);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-013"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(6));
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-013"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Id,Is.EqualTo("toy-shop-013"));
            Assert.That(WorkshopLevels.All[0].BoardId,Is.EqualTo(ThreeDBoardProgress.Radio));
            Assert.That(WorkshopLevels.Next("toy-shop-006").Scene,Is.EqualTo(ThreeDBoardNavigation.JackInTheBox));
        }
        [UnityTest]public IEnumerator Parts_PhysicallyUncoverMechanism_ResumeAndWinWithTwoTrays()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJackPhoneTests.Solve(true);yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator EarlyWaitingColors_FillRack_CostOneLife_AndRetryPreservesOtherLevel()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJackPhoneTests.LoseAndRetry(true);yield return new ExitPlayMode();
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
