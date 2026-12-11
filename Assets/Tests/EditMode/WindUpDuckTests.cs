using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class WindUpDuckTests : WorkshopRunTestIsolation
    {
        [Test]public void DuckFollowsTelephone_AndExistingPhoneWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<8;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,8);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-015"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(8));
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-015"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(9));
            Assert.That(WorkshopLevels.Next("toy-shop-014").Scene,Is.EqualTo(ThreeDBoardNavigation.WindUpDuck));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopDuckFerrisTests.Solve(true);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopDuckFerrisTests.LoseAndRetry(true);yield return new ExitPlayMode();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
