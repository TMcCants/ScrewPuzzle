using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
namespace ScrewPuzzle.Tests
{
    public class SodaFountainTests : WorkshopRunTestIsolation
    {
        [Test]public void FountainFollowsJukebox_AndExistingJukeboxWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<17;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,17);
            Assert.That(WorkshopLevelProgress.IsUnlocked("retro-diner-006"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(17));
            Assert.That(WorkshopLevelProgress.IsCompleted("retro-diner-006"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(18));
            Assert.That(WorkshopLevels.Next("retro-diner-005").Scene,Is.EqualTo(ThreeDBoardNavigation.SodaFountain));
        }

        [UnityTest]public IEnumerator UpdatedBoard_RealTapsResumeAndWinWithTwoTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJukeboxSodaTests.Solve(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator OverflowFailure_RetryPreservesOtherLevel()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return WorkshopJukeboxSodaTests.LoseAndRetry(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator DinerPlayButton_ReceivesPointer_AndLoadsRegisteredScene()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.DinerSelector);
            yield return new EnterPlayMode();yield return null;yield return null;
            Assert.That(Application.CanStreamedLevelBeLoaded(ThreeDBoardNavigation.SodaFountain),Is.True,"The normal build list must contain the fountain; Editor fallback must not hide omissions.");
            Object.FindFirstObjectByType<ScrollRect>().verticalNormalizedPosition=0;
            yield return null;Canvas.ForceUpdateCanvases();
            var button=GameObject.Find("Start Soda Fountain").GetComponent<Button>();
            Assert.That(button.interactable,Is.True);
            var events=UnityEngine.EventSystems.EventSystem.current;
            var pointer=new UnityEngine.EventSystems.PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject));
            UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.SodaFountain));
            Assert.That(Object.FindFirstObjectByType<Radio3DInteraction>().TotalCount,Is.EqualTo(114));
            yield return new ExitPlayMode();
        }

        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();PlayerPrefs.DeleteKey(WorkshopLevels.SelectedKey);}
    }
}
