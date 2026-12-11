using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class CashRegisterTests : WorkshopRunTestIsolation
    {
        [Test]public void RegisterFollowsCoffee_AndExistingCoffeeWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<15;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,15);
            Assert.That(WorkshopLevelProgress.IsUnlocked("retro-diner-004"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(15));
            Assert.That(WorkshopLevelProgress.IsCompleted("retro-diner-004"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(16));
            Assert.That(WorkshopLevels.Next("retro-diner-003").Scene,Is.EqualTo(ThreeDBoardNavigation.CashRegister));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopCoffeeRegisterTests.Solve(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopCoffeeRegisterTests.LoseAndRetry(false);yield return new ExitPlayMode();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
