using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public class MilkshakeMixerTests : WorkshopRunTestIsolation
    {
        [Test]public void MixerFollowsToaster_AndExistingToasterWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<13;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,13);
            Assert.That(WorkshopLevelProgress.IsUnlocked("retro-diner-002"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(13));
            Assert.That(WorkshopLevelProgress.IsCompleted("retro-diner-002"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(14));
            Assert.That(WorkshopLevels.Next("retro-diner-001").Scene,Is.EqualTo(ThreeDBoardNavigation.MilkshakeMixer));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopToasterMixerTests.Solve(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopToasterMixerTests.LoseAndRetry(false);yield return new ExitPlayMode();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
