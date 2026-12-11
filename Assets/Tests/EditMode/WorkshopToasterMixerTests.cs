using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopToasterMixerTests:WorkshopRunTestIsolation
    {
        [TestCase(true)][TestCase(false)]public void RecipeUsesFiveColorsAndWholeTrays(bool toaster)
        {
            var r=new WorkshopToasterMixerRecipe(toaster);Assert.That(r.Counts.Sum(),Is.EqualTo(toaster?150:144));Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(r.Counts.Sum()));
            CollectionAssert.AreEquivalent(Enumerable.Range(0,5),r.Colors.SelectMany(a=>a).Distinct());
            foreach(int c in Enumerable.Range(0,5))Assert.That(r.Colors.SelectMany(a=>a).Count(v=>v==c),Is.EqualTo(r.Orders.Count(v=>v==c)*3));
            
        }
        [UnityTest]public IEnumerator EveryScrewHasATappableView()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Views();yield return new ExitPlayMode();}
        private static IEnumerator Views()
        {
            var failures=new List<string>();
            foreach(bool toaster in new[]{true,false})
            {
                yield return Fresh(toaster);var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var heads=parts.SelectMany(p=>p.Fasteners).ToDictionary(s=>s.name);
                foreach(var part in parts)for(int a=0;a<part.Fasteners.Length;a++)for(int b=a+1;b<part.Fasteners.Length;b++)
                {
                    var first=part.Fasteners[a];var second=part.Fasteners[b];
                    if(Vector3.Dot(first.transform.up,second.transform.up)>.95f)
                        Assert.That(Vector3.Distance(first.transform.localPosition,second.transform.localPosition),Is.GreaterThan(.202f),first.name+" overlaps "+second.name);
                }
                foreach(string name in new WorkshopToasterMixerRecipe(toaster).Solution)
                {
                    var s=heads[name];input.Radio.rotation=Quaternion.FromToRotation(input.Radio.InverseTransformDirection(s.transform.up),-input.View.transform.forward);Physics.SyncTransforms();
                    if(!s.IsAccessible || !input.FrameScrewForHint(s))failures.Add((toaster?"Toaster ":"Mixer ")+name+": "+s.LockReason);
                    s.gameObject.SetActive(false);foreach(var p in parts)if(p.gameObject.activeSelf && p.Fasteners.All(h=>!h.gameObject.activeSelf))p.gameObject.SetActive(false);
                }
            }
            Assert.That(failures,Is.Empty);
        }
        [UnityTest]public IEnumerator ToasterPhone(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator MixerPhone(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator ToasterTablet(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true,true);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator MixerTablet(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false,true);yield return new ExitPlayMode();}
        internal static IEnumerator Solve(bool toaster,bool useHints=false)
        {
            yield return Fresh(toaster);Time.timeScale=12;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopToasterMixerRecipe(toaster);
            var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();var palette=heads.ToDictionary(s=>s.name,s=>s.ColorId);string id=puzzle.ProgressId;int peak=0;bool savedRack=false,savedDeep=false;
            foreach(var tray in puzzle.Trays.Take(2))Assert.That(heads.Count(s=>s.IsAccessible && s.ColorId==tray.Color),Is.EqualTo(8),"Starting matches require opening a real part.");
            Assert.That(heads.Length,Is.EqualTo(toaster?150:144));Assert.That(puzzle.TotalPlateCount,Is.EqualTo(toaster?8:9));Assert.That(heads.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            
            Assert.That(input.Radio.GetComponentsInChildren<Transform>().Any(t=>t.name.StartsWith("Advanced Retainer")),Is.False);Capture((toaster?"ToasterPlanning":"MixerPlanning")+"Front");
            for(int n=0;n<r.Solution.Length;n++)
            {
                var s=useHints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();Assert.That(s,Is.Not.Null,"Hint at "+n);Assert.That(s.IsAccessible,Is.True,n+" "+s.name+": "+s.LockReason);Assert.That(input.FrameScrewForHint(s),Is.True,"Can frame "+s.name);
                var point=input.View.WorldToScreenPoint(s.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(s),s.name);input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,"Tap "+n+" "+s.name);yield return Settle(puzzle);
                peak=Mathf.Max(peak,puzzle.Rack.Count);Assert.That(puzzle.Rack.Count,Is.LessThan(5));
                if(!savedRack && puzzle.Rack.Count==4 || !savedDeep && n==r.Solution.Length/2)
                {
                    if(puzzle.Rack.Count==4)savedRack=true;if(n==r.Solution.Length/2)savedDeep=true;int stored=puzzle.Rack.Count;string attempt=puzzle.AttemptId;
                    ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();Assert.That(puzzle.RemovedCount,Is.EqualTo(n+1));Assert.That(puzzle.Rack.Count,Is.EqualTo(stored));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));
                    foreach(var h in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(h.ColorId,Is.EqualTo(palette[h.name]));
                }
            }
            Assert.That(savedRack && savedDeep,Is.True);Assert.That(peak,Is.EqualTo(4));Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.Trays[2].IsOpen||puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(puzzle.TotalPlateCount));Assert.That(input.Radio.GetComponentsInChildren<Renderer>(),Is.Empty);
            input.ResetExperiment();Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(input.Radio.GetComponentsInChildren<Radio3DScrew>().Length,Is.EqualTo(r.Counts.Sum()));
        }
        internal static IEnumerator Settle(Radio3DPuzzle p){float end=Time.realtimeSinceStartup+10;while(p.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(p.IsBusy,Is.False);yield return null;}
        internal static IEnumerator LoseAndRetry(bool toaster)
        {
            yield return Fresh(toaster);Time.timeScale=12;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();WorkshopRunSave.Write("toy-shop-003","unrelated",new[]{0},0,"other-attempt");
            var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible && !p.HasMatchingTray(s.ColorId)).Take(5).ToArray();Assert.That(waiting.Length,Is.EqualTo(5));
            foreach(var s in waiting){Assert.That(p.TryAdd(s),Is.True,s.name);yield return Settle(p);}
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(p.CanDrill,Is.False);p.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);
            Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.Rack.Count,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(WorkshopRunSave.Read("toy-shop-003").attemptId,Is.EqualTo("other-attempt"));
            
        }
        [UnityTest]public IEnumerator PreviousLayoutsRestartWithoutLosingProgressOrCurrency()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return PreviousLayouts();yield return new ExitPlayMode();}
        private static IEnumerator PreviousLayouts()
        {
            foreach(bool toaster in new[]{true,false})
            {
                yield return Fresh(toaster);string id=toaster?"retro-diner-001":"retro-diner-002";WorkshopLevelProgress.Complete("toy-shop-014");int coins=WorkshopEconomy.Coins;
                WorkshopRunSave.Write(id,"previous-three-color-layout",new[]{0,1,2},0,"old-attempt");
                ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                var p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
                Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(coins));Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-014"),Is.True);
                Time.timeScale=12;string name=new WorkshopToasterMixerRecipe(toaster).Solution[0];Assert.That(p.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True);yield return Settle(p);
                string attempt=p.AttemptId;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.RemovedCount,Is.EqualTo(1));Assert.That(p.AttemptId,Is.EqualTo(attempt));
            }
        }
        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        [UnityTest]public IEnumerator InspectGeometryAndPhoneViews()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
        private static IEnumerator Inspect()
        {
            foreach(bool toaster in new[]{true,false})
            {
                yield return Fresh(toaster);var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();var nodes=new List<Node>();string label=toaster?"ToasterPlanning":"MixerPlanning";
                Capture(label+"Front");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(0,155,0);Capture(label+"Rear");input.Radio.rotation=Quaternion.Euler(85,0,0);Capture(label+"Under");input.Radio.rotation=rotation;
                foreach(var part in parts)part.gameObject.SetActive(false);foreach(var s in all)s.gameObject.SetActive(false);
                for(int f=0;f<parts.Length;f++)foreach(var s in parts[f].Fasteners)
                {
                    s.gameObject.SetActive(true);var node=new Node{name=s.name,group=f,baseline=s.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                    for(int p=0;p<parts.Length;p++){parts[p].gameObject.SetActive(true);if(!s.IsAccessible)covers.Add(p);parts[p].gameObject.SetActive(false);}
                    for(int h=0;h<all.Length;h++){if(all[h]==s)continue;all[h].gameObject.SetActive(true);if(!s.IsAccessible)screwCovers.Add(h);all[h].gameObject.SetActive(false);}
                    node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);s.gameObject.SetActive(false);
                }
                foreach(var part in parts)part.gameObject.SetActive(true);foreach(var s in all)s.gameObject.SetActive(true);
                System.IO.File.WriteAllText(Output+label+"Geometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
                Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty);
                Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"A toy part cannot block its own screw.");
            }
        }
        private static IEnumerator Fresh(bool toaster)
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);
            string id=toaster?"retro-diner-001":"retro-diner-002";WorkshopRunSave.Clear(id);WorkshopRunSave.Write(id,"legacy-rebuild",new int[0],0,"legacy");Assert.That(ThreeDBoardNavigation.OpenLevel(id),Is.True);yield return null;yield return null;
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







