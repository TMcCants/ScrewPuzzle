using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class CarouselTests : WorkshopRunTestIsolation
    {
        [Test]public void CarouselFollowsRocket_AndExistingRocketWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<11;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,11);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-018"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(11));
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-018"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(12));
            Assert.That(WorkshopLevels.Next("toy-shop-017").Scene,Is.EqualTo(ThreeDBoardNavigation.Carousel));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopRocketCarouselTests.Solve(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopRocketCarouselTests.LoseAndRetry(false);yield return new ExitPlayMode();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
