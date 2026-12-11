using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class ToasterTests : WorkshopRunTestIsolation
    {
        [Test]public void ToasterFollowsCarousel_AndExistingToyShopWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<12;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,12);
            Assert.That(WorkshopLevelProgress.IsUnlocked("retro-diner-001"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(12));
            Assert.That(WorkshopLevelProgress.IsCompleted("retro-diner-001"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(13));
            Assert.That(WorkshopLevels.Next("toy-shop-018").Scene,Is.EqualTo(ThreeDBoardNavigation.Toaster));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopToasterMixerTests.Solve(true);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopToasterMixerTests.LoseAndRetry(true);yield return new ExitPlayMode();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
