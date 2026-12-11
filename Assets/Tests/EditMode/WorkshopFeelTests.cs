using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopFeelTests
    {
        [UnityTest] public IEnumerator RotationCoastsBriefly_AndNewTouchResetAndCancelStopIt()
        {
            EditorSceneManager.OpenScene(WorkshopExperiments.Scene); yield return new EnterPlayMode(); yield return Fresh();
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var front = GameObject.Find("Front Speaker Panel 0").transform;
            Vector2 point = input.View.WorldToScreenPoint(front.position);
            input.BeginPointer(point); input.MovePointer(point + Vector2.right * 90); input.EndPointer(point + Vector2.right * 90);
            var released = input.Radio.rotation;
            yield return new WaitForSecondsRealtime(.16f);
            float coast = Quaternion.Angle(released, input.Radio.rotation);
            Assert.That(coast, Is.GreaterThan(.1f)); Assert.That(coast, Is.LessThan(7f));
            Assert.That(input.RemovedCount, Is.Zero);
            input.CancelPointer(); var stopped = input.Radio.rotation;
            yield return new WaitForSecondsRealtime(.15f); Assert.That(Quaternion.Angle(stopped,input.Radio.rotation),Is.LessThan(.001f));
            input.BeginPointer(point); input.MovePointer(point+Vector2.right*90); input.EndPointer(point+Vector2.right*90);
            input.ResetView(); stopped=input.Radio.rotation;
            yield return new WaitForSecondsRealtime(.15f); Assert.That(Quaternion.Angle(stopped,input.Radio.rotation),Is.LessThan(.001f));
            input.BeginPointer(point); input.MovePointer(point+Vector2.right*90); input.EndPointer(point+Vector2.right*90);
            input.BeginPointer(point); stopped=input.Radio.rotation;
            yield return new WaitForSecondsRealtime(.15f); Assert.That(Quaternion.Angle(stopped,input.Radio.rotation),Is.LessThan(.001f));
            input.CancelPointer(); yield return new ExitPlayMode();
        }
        [UnityTest] public IEnumerator ToolFeedbackOnlyAfterSuccess_RespectsMute_AndRestoresLayoutOnRestart()
        {
            EditorSceneManager.OpenScene(WorkshopExperiments.Scene); yield return new EnterPlayMode();
            yield return ToolFlow(); yield return new ExitPlayMode();
        }
        private static IEnumerator ToolFlow()
        {
            yield return Fresh();
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>(); var feedback=Object.FindFirstObjectByType<Radio3DFeedback>();
            var rack=GameObject.Find("Holding Rack").transform; var scale=rack.localScale; var pos=rack.localPosition;
            var glyph=GameObject.Find("Drill Symbol").transform; var glyphScale=glyph.localScale;
            int uses=0; puzzle.BoosterUsed+=(kind,target)=>uses++;
            Assert.That(puzzle.TryDrill(t=>false),Is.False); Assert.That(uses,Is.Zero);
            PlayerPrefs.SetInt("SoundEnabled",0);
            Assert.That(puzzle.TryDrill(t=>true),Is.True); Assert.That(uses,Is.EqualTo(1));
            Assert.That(feedback.GetComponent<AudioSource>().mute,Is.True);
            yield return new WaitForSecondsRealtime(.12f);
            Assert.That(glyph.localScale.x,Is.GreaterThan(glyphScale.x)); Assert.That(rack.localPosition,Is.EqualTo(pos));
            puzzle.Restart(); Assert.That(glyph.localScale,Is.EqualTo(glyphScale)); Assert.That(rack.localScale,Is.EqualTo(scale));
            PlayerPrefs.SetInt("SoundEnabled",1);
            Assert.That(puzzle.TryMagnet(t=>true),Is.True); Assert.That(uses,Is.EqualTo(2));
            Assert.That(feedback.GetComponent<AudioSource>().mute,Is.False);
            while(puzzle.IsBusy)yield return null;
            yield return new WaitForSecondsRealtime(.4f);
            Assert.That(rack.localScale,Is.EqualTo(scale));
        }
        [UnityTest] public IEnumerator ScrewArrivalPulsesDestinationOnce_WithoutChangingProgressOrLayout()
        {
            EditorSceneManager.OpenScene(WorkshopExperiments.Scene); yield return new EnterPlayMode();
            yield return ArrivalFlow(); yield return new ExitPlayMode();
        }
        private static IEnumerator ArrivalFlow()
        {
            yield return Fresh();
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>(); int arrivals=0; puzzle.ScrewArrived+=(tray,hole)=>arrivals++;
            var rack=GameObject.Find("Holding Rack").transform; var position=rack.localPosition; var scale=rack.localScale;
            var screw=GameObject.Find("Front Speaker Panel 1").GetComponent<Radio3DScrew>();
            Assert.That(puzzle.TryAdd(screw),Is.True); while(puzzle.IsBusy)yield return null;
            Assert.That(arrivals,Is.EqualTo(1)); Assert.That(puzzle.Rack.Count,Is.EqualTo(1)); Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            yield return new WaitForSecondsRealtime(.4f);
            Assert.That(rack.localPosition,Is.EqualTo(position)); Assert.That(rack.localScale,Is.EqualTo(scale));
            Assert.That(GameObject.Find("Holding Socket 0").transform.localScale.x,Is.EqualTo(.78f).Within(.001f));
        }
        private static IEnumerator Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopEconomy.Key); WorkshopRunSave.Clear(WorkshopExperiments.Challenge.Id);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;
        }
        [UnityTearDown] public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}
