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
    public class PinballTests : WorkshopRunTestIsolation
    {
        [Test]public void PinballFollowsSoda_AndExistingSodaWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<18;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,18);
            Assert.That(WorkshopLevelProgress.IsUnlocked("vintage-arcade-001"),Is.True);
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(18));
            Assert.That(WorkshopLevelProgress.IsCompleted("vintage-arcade-001"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(19));
            Assert.That(WorkshopLevels.Next("retro-diner-006").Scene,Is.EqualTo(ThreeDBoardNavigation.Pinball));
        }

        [UnityTest]public IEnumerator EarlyBaseScrews_FillRack_CostOneLife_AndRetryPreservesOtherLevel()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            yield return WorkshopPinballPlanningTests.LoseAndRetry();yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator ArcadePlayButton_ReceivesPointer_AndLoadsRegisteredScene()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ArcadeSelector);
            yield return new EnterPlayMode();yield return null;yield return null;
            Assert.That(Application.CanStreamedLevelBeLoaded(ThreeDBoardNavigation.Pinball),Is.True,"The normal build list must contain the pinball; Editor fallback must not hide omissions.");
            Object.FindFirstObjectByType<ScrollRect>().verticalNormalizedPosition=0;
            yield return null;Canvas.ForceUpdateCanvases();
            var button=GameObject.Find("Start Pinball Machine").GetComponent<Button>();
            Assert.That(button.interactable,Is.True);
            var events=UnityEngine.EventSystems.EventSystem.current;
            var pointer=new UnityEngine.EventSystems.PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject));
            UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.Pinball));
            Assert.That(Object.FindFirstObjectByType<Radio3DInteraction>().TotalCount,Is.EqualTo(120));
            yield return new ExitPlayMode();
        }

        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
