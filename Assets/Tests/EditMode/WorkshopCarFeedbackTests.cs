using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopCarFeedbackTests : WorkshopRunTestIsolation
    {
        [UnityTest] public IEnumerator HoldingPanelsDoesNotFadeAnything_AndBlockedFeedbackStillWorks()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return CheckCar();yield return new ExitPlayMode();
        }
        private static IEnumerator CheckCar()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            WorkshopRunSave.Clear("toy-shop-002");ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(input.DullBlockedFeedback,Is.True);Assert.That(input.GetComponents<MonoBehaviour>().Any(c=>c.GetType().Name.Contains("Peek")),Is.False);
            Assert.That(GameObject.Find("Turn Toy Tip").GetComponent<UnityEngine.UI.Text>().text,Does.Not.Contain("PEEK"));
            var materials=input.Radio.GetComponentsInChildren<Renderer>().ToDictionary(r=>r,r=>r.sharedMaterial);
            var visibility=materials.Keys.ToDictionary(r=>r,r=>r.enabled);
            for(int part=0;part<2;part++)
            {
                input.Radio.rotation=Quaternion.FromToRotation(part==0?Vector3.up:Vector3.back,-input.View.transform.forward);Physics.SyncTransforms();
                Vector2 point=input.View.WorldToScreenPoint(input.Radio.TransformPoint(part==0?new Vector3(1.38f,.68f,.25f):new Vector3(-.3f,.1f,-.92f)));
                input.BeginPointer(point);yield return new WaitForSecondsRealtime(.65f);input.MovePointer(point);yield return null;
                foreach(var pair in materials){Assert.That(pair.Key.sharedMaterial,Is.SameAs(pair.Value));Assert.That(pair.Key.enabled,Is.EqualTo(visibility[pair.Key]));}
                input.EndPointer(point);Assert.That(puzzle.RemovedCount,Is.Zero);
            }
            var target=GameObject.Find("Nose 1").GetComponent<Radio3DScrew>();var hood=GameObject.Find("Hood");var head=target.transform.Find("Head Visual").GetComponent<Renderer>();var block=new MaterialPropertyBlock();
            Assert.That(target.IsAccessible,Is.False);head.GetPropertyBlock(block);Color dull=block.GetColor("_Color");
            PlayerPrefs.SetInt("SoundEnabled",0);Assert.That(puzzle.TryAdd(target),Is.False);Assert.That(input.GetComponent<AudioSource>().mute,Is.True);
            PlayerPrefs.SetInt("SoundEnabled",1);Assert.That(puzzle.TryAdd(target),Is.False);Assert.That(input.GetComponent<AudioSource>().mute,Is.False);
            hood.SetActive(false);Physics.SyncTransforms();Assert.That(target.IsAccessible,Is.True);yield return null;
            head.GetPropertyBlock(block);Assert.That(block.GetColor("_Color").maxColorComponent,Is.GreaterThan(dull.maxColorComponent));
            hood.SetActive(true);Physics.SyncTransforms();Assert.That(target.IsAccessible,Is.False);Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            input.ResetView();Vector2 center=new Vector2(Screen.width*.5f,Screen.height*.54f);var initial=input.Radio.rotation;
            input.BeginPointer(center);input.MovePointer(center+Vector2.right*70);input.EndPointer(center+Vector2.right*70);Assert.That(Quaternion.Angle(initial,input.Radio.rotation),Is.GreaterThan(1));input.CancelPointer();
        }
        [UnityTearDown] public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
