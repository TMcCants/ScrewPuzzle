using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class TelephoneTests:WorkshopRunTestIsolation
    {
        [Test]public void TelephoneFollowsJack_AndOldRepeatUnlocksCannotSkipTheJack()
        {
            LevelTestPreferences.Fresh();
            for(int i=0;i<6;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.UniqueToysKey);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,13);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-014"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(7));
            WorkshopLevelProgress.Complete("toy-shop-013");
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-014"),Is.True);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(8));
            Assert.That(WorkshopLevels.Next("toy-shop-013").Scene,Is.EqualTo(ThreeDBoardNavigation.Telephone));
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-014"),Is.False);
        }
        [UnityTest]public IEnumerator Parts_PhysicallyUncoverMechanism_ResumeAndWinWithTwoTrays()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJackPhoneTests.Solve(false);yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator EarlyWaitingColors_FillRack_CostOneLife_AndRetryPreservesOtherLevel()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJackPhoneTests.LoseAndRetry(false);yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator PreviousPhoneBuildSave_StartsChangedPuzzleWithoutLosingProfile()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJackPhoneTests.PreviousPhoneSave();yield return new ExitPlayMode();
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
