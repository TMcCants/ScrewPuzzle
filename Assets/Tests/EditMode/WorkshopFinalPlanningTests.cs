using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopFinalPlanningTests:WorkshopRunTestIsolation
    {
        [UnityTest]public IEnumerator EveryScrewHasATappableViewAcrossTheNaturalPartRoute()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return InspectViews();yield return new ExitPlayMode();
        }
        private static IEnumerator InspectViews()
        {
            var failures=new List<string>();
            foreach(bool plane in new[]{true,false})
            {
                string id=plane?"toy-shop-005":"toy-shop-006";WorkshopRunSave.Clear(id);if(id=="toy-shop-005")WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");else WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");PlayerPrefs.DeleteKey(WorkshopLives.Key);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var heads=parts.SelectMany(p=>p.Fasteners).ToDictionary(s=>s.name);
                foreach(string name in plane?ToyPlane3DPrototypeBootstrap.Solution:Gumball3DPrototypeBootstrap.Solution)
                {
                    var screw=heads[name];
                    if(!screw.IsAccessible || !input.FrameScrewForHint(screw))failures.Add(id+" "+name+": "+screw.LockReason);
                    screw.gameObject.SetActive(false);
                    foreach(var part in parts)if(part.gameObject.activeSelf && part.Fasteners.All(s=>!s.gameObject.activeSelf))part.gameObject.SetActive(false);
                }
            }
            Assert.That(failures,Is.Empty);
        }
        [TestCase(true)][TestCase(false)]public void RecipesUseFiveColorsAndFinishEveryTray(bool plane)
        {
            var recipe=new WorkshopFinalToyRecipe(plane);Assert.That(recipe.Counts.Sum(),Is.EqualTo(plane?126:114));
            CollectionAssert.AreEquivalent(new[]{0,1,2,3,4},recipe.Colors[0].Distinct());
            foreach(int c in Enumerable.Range(0,5))Assert.That(recipe.Colors.SelectMany(a=>a).Count(v=>v==c),Is.EqualTo(recipe.Orders.Count(v=>v==c)*3));
            Assert.That(recipe.Colors[0].Count(c=>c>=2),Is.EqualTo(4));
        }
        [UnityTest]public IEnumerator PoorChoicesFillOverflow_DeclineAndRetryResetBothBoards()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyPlane);yield return new EnterPlayMode();yield return null;
            foreach(string id in new[]{"toy-shop-005","toy-shop-006"})
            {
                PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear(id);if(id=="toy-shop-005")WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");else WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=12;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
                var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible && !puzzle.HasMatchingTray(s.ColorId)).Take(5).ToArray();Assert.That(waiting.Length,Is.EqualTo(5));
                foreach(var screw in waiting){Assert.That(puzzle.TryAdd(screw),Is.True);while(puzzle.IsBusy)yield return null;}
                Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));puzzle.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));input.ResetExperiment();Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));
            }
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator Plane_FiveColors_AllSides_FreeRoute_ResumeAndRestart(){return Play(true);}
        [UnityTest]public IEnumerator Gumball_FiveColors_AllSides_FreeRoute_ResumeAndRestart(){return Play(false);}
        private static IEnumerator Play(bool plane)
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(plane?ThreeDBoardNavigation.ToyPlane:ThreeDBoardNavigation.Gumball);yield return new EnterPlayMode();yield return null;
            string id=plane?"toy-shop-005":"toy-shop-006";WorkshopRunSave.Clear(id);if(id=="toy-shop-005")WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");else WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=12;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();
            Assert.That(heads.Length,Is.EqualTo(plane?126:114));Assert.That(heads.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            foreach(var color in heads.GroupBy(s=>s.ColorId))Assert.That(color.Count()%3,Is.Zero);
            Assert.That(input.DullBlockedFeedback,Is.True);Assert.That(GameObject.Find(plane?"Spring 0":"Crank 0").GetComponent<Radio3DScrew>().IsAccessible,Is.False);
            foreach(var tray in puzzle.Trays.Take(2))Assert.That(heads.Count(s=>s.IsAccessible && s.ColorId==tray.Color),Is.EqualTo(plane?11:8),"The final starting-color matches must be underneath the actual shell.");
            Capture(plane?"PlanePlanningFront":"GumballPlanningFront");
            var route=plane?ToyPlane3DPrototypeBootstrap.Solution:Gumball3DPrototypeBootstrap.Solution;int peak=0;
            for(int n=0;n<route.Length;n++)
            {
                var screw=GameObject.Find(route[n]).GetComponent<Radio3DScrew>();Assert.That(screw.IsAccessible,Is.True,n+" "+screw.name+": "+screw.LockReason);
                var normal=input.Radio.InverseTransformDirection(screw.transform.up);input.Radio.rotation=Quaternion.FromToRotation(normal,-input.View.transform.forward);Physics.SyncTransforms();
                if(plane)Assert.That(input.FrameScrewForHint(screw),Is.True,"Can frame "+screw.name);var point=input.View.WorldToScreenPoint(screw.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(screw),"Tap "+n+" "+screw.name);
                input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True,screw.name);float end=Time.realtimeSinceStartup+8;while(puzzle.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(puzzle.IsBusy,Is.False);
                peak=Mathf.Max(peak,puzzle.Rack.Count);Assert.That(puzzle.Rack.Count,Is.LessThan(5));
                if(n==route.Length/2)
                {
                    var colors=heads.ToDictionary(s=>s.name,s=>s.ColorId);string attempt=puzzle.AttemptId;
                    ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(n+1));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));foreach(var h in heads)Assert.That(h.ColorId,Is.EqualTo(colors[h.name]));
                }
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(peak,Is.EqualTo(4));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(9));Assert.That(puzzle.Trays[2].IsOpen||puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            input.ResetExperiment();Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(GameObject.Find(plane?"Spring 0":"Crank 0").GetComponent<Radio3DScrew>().IsAccessible,Is.False);
            yield return new ExitPlayMode();
        }
        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        [UnityTest]public IEnumerator InspectNaturalGeometry_AndCapturePhone()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyPlane);yield return new EnterPlayMode();yield return null;
            foreach(bool plane in new[]{true,false})
            {
                string id=plane?"toy-shop-005":"toy-shop-006";WorkshopRunSave.Clear(id);if(id=="toy-shop-005")WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");else WorkshopRunSave.Write("toy-shop-006","legacy-rebuild",new int[0],0,"legacy");PlayerPrefs.DeleteKey(WorkshopEconomy.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var plates=input.Radio.GetComponentsInChildren<Radio3DPlate>();var nodes=new List<Node>();
                string label=plane?"PlanePlanning":"GumballPlanning";Capture(label+"Front");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(0,150,0);Capture(label+"Rear");input.Radio.rotation=Quaternion.Euler(80,0,0);Capture(label+"Under");input.Radio.rotation=rotation;
                var allHeads=plates.SelectMany(p=>p.Fasteners).ToArray();
                foreach(var part in plates)part.gameObject.SetActive(false);foreach(var head in allHeads)head.gameObject.SetActive(false);
                for(int f=0;f<plates.Length;f++)foreach(var screw in plates[f].Fasteners)
                {
                    screw.gameObject.SetActive(true);var node=new Node{name=screw.name,group=f,baseline=screw.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                    for(int p=0;p<plates.Length;p++){plates[p].gameObject.SetActive(true);if(!screw.IsAccessible)covers.Add(p);plates[p].gameObject.SetActive(false);}
                    for(int h=0;h<allHeads.Length;h++){if(allHeads[h]==screw)continue;allHeads[h].gameObject.SetActive(true);if(!screw.IsAccessible)screwCovers.Add(h);allHeads[h].gameObject.SetActive(false);}
                    node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);screw.gameObject.SetActive(false);
                }
                foreach(var part in plates)part.gameObject.SetActive(true);foreach(var head in allHeads)head.gameObject.SetActive(true);
                System.IO.File.WriteAllText(Output+label+"Geometry.json",JsonUtility.ToJson(new Geometry{names=plates.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
                Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty,"Screws must not overlap");
                Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"An assembly must not block its own screw");
            }
            yield return new ExitPlayMode();
        }
        private const string Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        private static void Capture(string name)
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Radio3DInteraction>().View;var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}


