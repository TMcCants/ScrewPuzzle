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
    public sealed class WorkshopArcadeCabinetTests:WorkshopRunTestIsolation
    {
        private const string Id="vintage-arcade-002",Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        [Test]public void RecipeBalancesFiveColorsAndCompleteTrays()
        {
            var r=new WorkshopArcadeCabinetRecipe();Assert.That(r.Counts.Sum(),Is.EqualTo(234));Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(234));CollectionAssert.AreEquivalent(Enumerable.Range(0,5),r.Colors.SelectMany(c=>c).Distinct());
            foreach(int c in Enumerable.Range(0,5))Assert.That(r.Colors.SelectMany(a=>a).Count(v=>v==c),Is.EqualTo(r.Orders.Count(v=>v==c)*3));
            foreach(var colors in r.Colors)Assert.That(colors.Distinct().Count(),Is.EqualTo(5),"Each assembly should mix all five colors.");
            Assert.That(r.Orders.Take(10).Distinct().Count(),Is.EqualTo(5),"Early tray orders should vary across all five colors.");
        }
        [UnityTest]public IEnumerator GeometryAndPhoneViews(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        private static IEnumerator Inspect()
        {
            yield return Fresh();var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();var nodes=new List<Node>();
            Capture("ArcadeCabinetFront");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(0,155,0);Capture("ArcadeCabinetRear");input.Radio.rotation=Quaternion.Euler(85,0,0);Capture("ArcadeCabinetUnder");input.Radio.rotation=rotation;
            CaptureThumbnail(input);
            foreach(var part in parts)part.gameObject.SetActive(false);foreach(var s in all)s.gameObject.SetActive(false);
            for(int f=0;f<parts.Length;f++)foreach(var s in parts[f].Fasteners)
            {
                s.gameObject.SetActive(true);var node=new Node{name=s.name,group=f,baseline=s.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                for(int p=0;p<parts.Length;p++){parts[p].gameObject.SetActive(true);if(!s.IsAccessible)covers.Add(p);parts[p].gameObject.SetActive(false);}
                for(int h=0;h<all.Length;h++){if(all[h]==s)continue;all[h].gameObject.SetActive(true);if(!s.IsAccessible)screwCovers.Add(h);all[h].gameObject.SetActive(false);}
                node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);s.gameObject.SetActive(false);
            }
            foreach(var p in parts)p.gameObject.SetActive(true);foreach(var s in all)s.gameObject.SetActive(true);
            System.IO.File.WriteAllText(Output+"ArcadeCabinetGeometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
            Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty);
        }
        [UnityTest]public IEnumerator EveryScrewHasATappableView(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Views();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletEveryScrewHasATappableView(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Views();yield return new ExitPlayMode();}
        private static IEnumerator Views()
        {
            yield return Fresh();var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var heads=parts.SelectMany(p=>p.Fasteners).ToDictionary(s=>s.name);var failures=new List<string>();
            Capture(Screen.width>Screen.height?"ArcadeCabinetLandscapeFinal":"ArcadeCabinetPortraitFinal");
            foreach(var p in parts)for(int a=0;a<p.Fasteners.Length;a++)for(int b=a+1;b<p.Fasteners.Length;b++){var x=p.Fasteners[a];var y=p.Fasteners[b];if(Vector3.Dot(x.transform.up,y.transform.up)>.95f && Vector3.Distance(x.transform.localPosition,y.transform.localPosition)<=.238f)failures.Add(x.name+" overlaps "+y.name);}
            foreach(string name in new WorkshopArcadeCabinetRecipe().Solution)
            {
                var s=heads[name];input.Radio.rotation=Quaternion.FromToRotation(input.Radio.InverseTransformDirection(s.transform.up),-input.View.transform.forward);Physics.SyncTransforms();
                if(!s.IsAccessible || !input.FrameScrewForHint(s))failures.Add(name+": "+s.LockReason+" "+DescribeViews(input,s));
                var point=input.View.WorldToScreenPoint(s.transform.position);var events=UnityEngine.EventSystems.EventSystem.current;var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(new UnityEngine.EventSystems.PointerEventData(events){position=point},hits);if(hits.Count>0)failures.Add(name+" covered by UI: "+string.Join(", ",hits.Select(h=>h.gameObject.name)));if(point.x<0 || point.x>Screen.width || point.y<0 || point.y>Screen.height)failures.Add(name+" outside screen");
                s.gameObject.SetActive(false);foreach(var p in parts)if(p.gameObject.activeSelf && p.Fasteners.All(h=>!h.gameObject.activeSelf))p.gameObject.SetActive(false);
            }
            Assert.That(failures,Is.Empty);
        }
        private static string DescribeViews(Radio3DInteraction input,Radio3DScrew screw)
        {
            var rotation=input.Radio.rotation;var normal=input.Radio.InverseTransformDirection(screw.transform.up);var hits=new Dictionary<string,int>();
            foreach(float pitch in new[]{0f,-15f,15f,-30f,30f})foreach(float yaw in new[]{0f,-15f,15f,-30f,30f})
            {
                input.Radio.rotation=Quaternion.AngleAxis(pitch,input.View.transform.right)*Quaternion.AngleAxis(yaw,input.View.transform.up)*Quaternion.FromToRotation(normal,-input.View.transform.forward);Physics.SyncTransforms();
                var ray=input.View.ScreenPointToRay(input.View.WorldToScreenPoint(screw.transform.position));string label="no hit";
                if(Physics.Raycast(ray,out var hit,100,~0,QueryTriggerInteraction.Ignore))label=hit.collider.GetComponentInParent<Radio3DScrew>()?.name ?? hit.collider.name;
                if(!hits.ContainsKey(label))hits[label]=0;hits[label]++;
            }
            input.Radio.rotation=rotation;Physics.SyncTransforms();return string.Join(", ",hits.Select(h=>h.Key+"="+h.Value));
        }
        [UnityTest,Timeout(420000)]public IEnumerator PhoneSolution(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
        [UnityTest,Timeout(420000)]public IEnumerator TabletHints(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
        internal static IEnumerator Solve(bool hints)
        {
            yield return Fresh();Time.timeScale=12;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopArcadeCabinetRecipe();var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();var palette=heads.ToDictionary(s=>s.name,s=>s.ColorId);int peak=0;bool savedRack=false,savedDeep=false;
            Assert.That(heads.Length,Is.EqualTo(234));Assert.That(p.TotalPlateCount,Is.EqualTo(12));Assert.That(heads.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));foreach(var tray in p.Trays.Take(2))Assert.That(heads.Count(s=>s.IsAccessible && s.ColorId==tray.Color),Is.GreaterThanOrEqualTo(3));
            foreach(var h in heads){Assert.That(h.transform.Find("Contrast Rim"),Is.Not.Null);Assert.That(h.transform.Find("Contrast Rim").GetComponent<Collider>(),Is.Null);}Capture(hints?"ArcadeCabinetTablet":"ArcadeCabinetPhone");
            for(int n=0;n<r.Solution.Length;n++)
            {
                var s=hints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();Assert.That(s,Is.Not.Null,"Hint "+n);Assert.That(s.IsAccessible,Is.True,s.name+": "+s.LockReason);Assert.That(input.FrameScrewForHint(s),Is.True,s.name);
                var point=input.View.WorldToScreenPoint(s.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(s));input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,s.name);yield return Settle(p);peak=Mathf.Max(peak,p.Rack.Count);Assert.That(p.Rack.Count,Is.LessThan(5));
                if(!savedRack && p.Rack.Count==4 || !savedDeep && n==r.Solution.Length/2)
                {
                    if(p.Rack.Count==4)savedRack=true;if(n==r.Solution.Length/2)savedDeep=true;int count=p.Rack.Count;string attempt=p.AttemptId;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();Assert.That(p.RemovedCount,Is.EqualTo(n+1));Assert.That(p.Rack.Count,Is.EqualTo(count));Assert.That(p.AttemptId,Is.EqualTo(attempt));foreach(var h in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(h.ColorId,Is.EqualTo(palette[h.name]));
                }
            }
            Assert.That(savedRack && savedDeep,Is.True);Assert.That(peak,Is.EqualTo(4));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(p.Trays[2].IsOpen || p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(p.ReleasedPlateCount,Is.EqualTo(12));Assert.That(input.Radio.GetComponentsInChildren<Renderer>(),Is.Empty);
            input.ResetExperiment();Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(input.Radio.GetComponentsInChildren<Radio3DScrew>().Length,Is.EqualTo(234));
        }
        internal static IEnumerator LoseAndRetry()
        {
            yield return Fresh();Time.timeScale=12;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();WorkshopRunSave.Write("vintage-arcade-001","unrelated",new[]{0},0,"other-attempt");var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible && !p.HasMatchingTray(s.ColorId)).Take(5).ToArray();Assert.That(waiting.Length,Is.EqualTo(5));
            foreach(var s in waiting){Assert.That(p.TryAdd(s),Is.True);yield return Settle(p);}Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));p.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopRunSave.Read("vintage-arcade-001").attemptId,Is.EqualTo("other-attempt"));
        }
        [Test]public void PinballWinnersUnlockLevel20WithoutRepeatingApprovedBoards()
        {
            LevelTestPreferences.Fresh();for(int i=0;i<19;i++)WorkshopLevelProgress.Complete(WorkshopLevels.All[i].Id);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            Assert.That(WorkshopLevelProgress.IsUnlocked(Id),Is.True);Assert.That(WorkshopLevelProgress.IsCompleted(Id),Is.False);Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(19));Assert.That(WorkshopLevelProgress.NextPlayable.Number,Is.EqualTo(20));Assert.That(WorkshopLevels.Next("vintage-arcade-001").Id,Is.EqualTo(Id));Assert.That(WorkshopLevels.Next(Id),Is.Null);Assert.That(ThreeDBoardNavigation.BuildScenes(ThreeDBoardNavigation.Home),Does.Contain(ThreeDBoardNavigation.ArcadeCabinet));
        }
        [UnityTest]public IEnumerator OverflowLossAndRetryPreservePinballRun(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return LoseAndRetry();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator SelectorPlayReceivesClickAndLoadsCabinet()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ArcadeSelector);yield return new EnterPlayMode();yield return null;yield return null;PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,20);ThreeDBoardNavigation.OpenArcade();yield return null;yield return null;
            Assert.That(Application.CanStreamedLevelBeLoaded(ThreeDBoardNavigation.ArcadeCabinet),Is.True);var button=GameObject.Find("Start Arcade Cabinet").GetComponent<UnityEngine.UI.Button>();Assert.That(button.interactable,Is.True);Assert.That(GameObject.Find("Arcade Cabinet Preview").GetComponent<UnityEngine.UI.RawImage>().texture,Is.Not.Null);
            Object.FindFirstObjectByType<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition=1;yield return null;Canvas.ForceUpdateCanvases();var events=UnityEngine.EventSystems.EventSystem.current;var pointer=new UnityEngine.EventSystems.PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};var hits=new List<UnityEngine.EventSystems.RaycastResult>();events.RaycastAll(pointer,hits);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject));UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);yield return null;yield return null;
            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.ArcadeCabinet));Assert.That(Object.FindFirstObjectByType<Radio3DInteraction>().TotalCount,Is.EqualTo(126));
        }
        private static void CaptureThumbnail(Radio3DInteraction input)
        {
            var transforms=input.Radio.GetComponentsInChildren<Transform>();var layers=transforms.Select(t=>t.gameObject.layer).ToArray();var obj=new GameObject("Cabinet Thumbnail Camera");var view=obj.AddComponent<Camera>();var target=new RenderTexture(1024,512,24,RenderTextureFormat.ARGB32){antiAliasing=4};var texture=new Texture2D(1024,512,TextureFormat.RGBA32,false);var previous=RenderTexture.active;
            try{foreach(var t in transforms)t.gameObject.layer=31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=Color.clear;view.cullingMask=1<<31;view.orthographic=true;view.orthographicSize=2.75f;view.transform.position=input.Radio.position+new Vector3(0,.1f,-9);view.transform.LookAt(input.Radio.position);view.targetTexture=target;view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,1024,512),0,0);texture.Apply();System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Assets/Resources/Art/Workshop/Shelf-ArcadeCabinet.png",texture.EncodeToPNG());}
            finally{for(int i=0;i<transforms.Length;i++)transforms[i].gameObject.layer=layers[i];view.targetTexture=null;RenderTexture.active=previous;target.Release();Object.Destroy(texture);Object.Destroy(target);Object.Destroy(obj);}
        }
        private static IEnumerator Fresh(){PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,20);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,"legacy-rebuild",new int[0],0,"legacy");Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;}
        internal static IEnumerator Settle(Radio3DPuzzle p){float end=Time.realtimeSinceStartup+10;while(p.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(p.IsBusy,Is.False);yield return null;}
        private static void Capture(string name)
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Radio3DInteraction>().View;var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}


