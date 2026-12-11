using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopStarterRefreshTests
    {
        [UnityTest]public IEnumerator RadioPhone_CompletesThirtyScrewsWithTwoFreeTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Play("toy-shop-001",30);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator CarPhone_CompletesSeventyTwoScrewsWithTwoFreeTrays()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyCar);yield return new EnterPlayMode();yield return Play("toy-shop-002",72);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator RadioTablet_CompletesThirtyScrewsWithTwoFreeTrays()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Play("toy-shop-001",30);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator CarTablet_CompletesSeventyTwoScrewsWithTwoFreeTrays()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyCar);yield return new EnterPlayMode();yield return Play("toy-shop-002",72);yield return new ExitPlayMode();}
        private static IEnumerator Play(string id,int total)
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopEconomy.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            foreach(var level in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
            WorkshopRunSave.Clear(id);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=8;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(input.TotalCount,Is.EqualTo(total));Assert.That(GameObject.Find("Compact Level Title"),Is.Not.Null);
            Assert.That(GameObject.Find("Zoom Slider").GetComponent<Slider>().direction,Is.EqualTo(Slider.Direction.BottomToTop));
            int peak=0;var route=new System.Collections.Generic.List<string>();
            for(int n=0;n<total;n++)
            {
                var screw=input.FindHint();
                Assert.That(screw,Is.Not.Null,"At "+n+": "+string.Join("; ",Object.FindObjectsByType<Radio3DScrew>(FindObjectsSortMode.None).Where(s=>!s.IsRemoved).Select(s=>s.name+" "+s.ColorId+" "+s.LockReason)));
                route.Add(screw.name);Physics.SyncTransforms();Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                Assert.That(input.PickTapScrew(point),Is.EqualTo(screw),screw.name+" cannot be tapped");
                Assert.That(point.x,Is.InRange(0f,(float)Screen.width),screw.name);Assert.That(point.y,Is.InRange(0f,(float)Screen.height),screw.name);
                input.BeginPointer(point);input.EndPointer(point+Vector2.right*2);Assert.That(screw.IsRemoved,Is.True,screw.name+" touch failed");float end=Time.realtimeSinceStartup+15;
                while(puzzle.IsBusy && Time.realtimeSinceStartup<end)yield return null;
                Assert.That(puzzle.State,Is.Not.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(puzzle.State,Is.Not.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
                peak=Mathf.Max(peak,puzzle.Rack.Count);
                if(n==5){ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();Assert.That(puzzle.RemovedCount,Is.EqualTo(6));}
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.ClearedCount,Is.EqualTo(total));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(puzzle.TotalPlateCount));
            Assert.That(puzzle.Trays[2].IsOpen,Is.False);Assert.That(puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Debug.Log(id+" refreshed solution peak overflow: "+peak);Debug.Log(id+" ROUTE: "+string.Join("|",route));
            Assert.That(peak,Is.InRange(id=="toy-shop-001"?0:1,id=="toy-shop-001"?0:4));
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}



