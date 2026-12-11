using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopPolishTests : WorkshopRunTestIsolation
    {
        private const string Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/WorkshopCatalogAudit";
        [Serializable]private sealed class Row
        {
            public int level,screws,peakRack,resumeAt,minHeadPixels,assistedTapDiameterPixels;
            public string name,id,collection;
            public bool completed,twoFreeTrays,resumeSameAttempt,allTapsReachable;
        }
        [Serializable]private sealed class Results{public int width,height;public List<Row> levels=new List<Row>();}

        internal static void SetGameView(int width,int height)
        {
            var assembly=typeof(Editor).Assembly;
            var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
            var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            var method=sizesType.GetMethod("GetGroup");var groupType=method.GetParameters()[0].ParameterType;
            var group=method.Invoke(singleton,new[]{Enum.Parse(groupType,"Standalone")});
            var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");
            var size=Activator.CreateInstance(sizeType,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,
                new[]{Enum.Parse(kind,"FixedResolution"),(object)width,height,"Polish "+width+"x"+height},null);
            group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
            int index=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null)-1;
            var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            var selected=view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance);
            SessionState.SetInt("Polish18.PreviousSize",(int)selected.GetValue(view));
            SessionState.SetBool("Polish18.SizeChanged",true);
            selected.SetValue(view,index);view.Repaint();
            SessionState.SetInt("Polish18.Width",width);SessionState.SetInt("Polish18.Height",height);
        }
        [UnityTest,Timeout(900000)]public IEnumerator Phone_AllPublishedLevels_TapResumeUnlockAndComplete()
        {
            SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return Audit();yield return new ExitPlayMode();
        }
        [UnityTest,Timeout(900000)]public IEnumerator Tablet_AllPublishedLevels_TapResumeUnlockAndComplete()
        {
            SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return Audit();yield return new ExitPlayMode();
        }
        [UnityTest,Timeout(900000)]public IEnumerator Phone_VintageArcade_TapResumeUnlockAndComplete()
        {
            SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
            yield return new EnterPlayMode();yield return Audit(19);yield return new ExitPlayMode();
        }
        [UnityTest,Timeout(900000)]public IEnumerator Tablet_VintageArcade_TapResumeUnlockAndComplete()
        {
            SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
            yield return new EnterPlayMode();yield return Audit(19);yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator Phone_AllPublishedPlayCards_ReceivePointerClicks()
        {
            SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode();yield return Catalog();yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator Tablet_AllPublishedPlayCards_ReceivePointerClicks()
        {
            SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode();yield return Catalog();yield return new ExitPlayMode();
        }
        private static IEnumerator Catalog()
        {
            yield return null;yield return null;Directory.CreateDirectory(Output);
            Assert.That(Screen.width,Is.EqualTo(SessionState.GetInt("Polish18.Width",0)));
            Assert.That(Screen.height,Is.EqualTo(SessionState.GetInt("Polish18.Height",0)));
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,WorkshopLevels.All.Count);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            foreach(var level in WorkshopLevels.All)
            {
                if(level.CollectionId==WorkshopCollections.SeasideWorkshop)ThreeDBoardNavigation.OpenSeaside();else if(level.CollectionId==WorkshopCollections.MusicRoom)ThreeDBoardNavigation.OpenMusicRoom();else if(level.CollectionId==WorkshopCollections.VintageArcade)ThreeDBoardNavigation.OpenArcade();else if(level.CollectionId==WorkshopCollections.RetroDiner)ThreeDBoardNavigation.OpenDiner();else ThreeDBoardNavigation.OpenToyShop();
                yield return null;yield return null;
                var shop=Object.FindFirstObjectByType<ThreeDBoardSelectBootstrap>();var scroll=Object.FindFirstObjectByType<ScrollRect>();
                var levels=WorkshopCollections.Levels(level.CollectionId).ToArray();int index=Array.IndexOf(levels,level);
                int columns=shop.IsWideLayout?3:2,rows=Mathf.CeilToInt((float)levels.Length/columns);
                scroll.verticalNormalizedPosition=rows<=1?1:1f-(float)(index/columns)/(rows-1);
                yield return null;Canvas.ForceUpdateCanvases();
                var button=GameObject.Find("Start "+level.CardName).GetComponent<Button>();Assert.That(button.interactable,Is.True,level.Name);
                if(level.Number>6)
                {
                    var texts=GameObject.Find("Play "+level.CardName).GetComponentsInChildren<Text>();
                    Assert.That(texts.Any(t=>t.text.Contains("RACK + LAYERS")),Is.True,level.Name);
                    Assert.That(texts.Any(t=>t.text.Contains("BRACES")),Is.False,level.Name);
                }
                if(index==0 || index==levels.Length-1)Capture("Catalog-"+level.CollectionId+"-"+index+"-"+Screen.width+"x"+Screen.height);
                var events=EventSystem.current;var pointer=new PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
                var hits=new List<RaycastResult>();events.RaycastAll(pointer,hits);
                Assert.That(hits,Is.Not.Empty,level.Name);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject),level.Name);
                ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);yield return null;yield return null;
                Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(level.Scene),level.Name);
            }
        }
        private static IEnumerator Audit(int firstLevel=1)
        {
            yield return null;yield return null;
            Assert.That(Screen.width,Is.EqualTo(SessionState.GetInt("Polish18.Width",0)));
            Assert.That(Screen.height,Is.EqualTo(SessionState.GetInt("Polish18.Height",0)));
            LevelTestPreferences.Fresh();PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            PlayerPrefs.SetInt("SoundEnabled",0);Time.timeScale=12;
            foreach(var previous in WorkshopLevels.All.Where(l=>l.Number<firstLevel))WorkshopLevelProgress.Complete(previous.Id);
            var results=new Results{width=Screen.width,height=Screen.height};Directory.CreateDirectory(Output);
            var levels=WorkshopLevels.All.Where(l=>l.Number>=firstLevel).ToArray();
            foreach(var level in levels)
            {
                Assert.That(WorkshopLevelProgress.IsUnlocked(level.Id),Is.True,level.Name);
                var next=WorkshopLevels.Next(level.Id);
                if(next!=null)Assert.That(WorkshopLevelProgress.IsUnlocked(next.Id),Is.False,"Only the next earned level should unlock.");
                Assert.That(Application.CanStreamedLevelBeLoaded(level.Scene),Is.True,level.Scene);
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
                string zeroAttempt=puzzle.AttemptId;
                ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                Assert.That(puzzle.RemovedCount,Is.Zero,level.Name+" zero-move resume");
                Assert.That(puzzle.AttemptId,Is.EqualTo(zeroAttempt),level.Name+" zero-move attempt");
                var row=new Row{level=level.Number,id=level.Id,name=level.Name,collection=level.CollectionId,screws=input.TotalCount,minHeadPixels=int.MaxValue};
                Capture(level.Number+"-"+Screen.width+"x"+Screen.height);
                int total=input.TotalCount;bool resumed=false;
                for(int move=0;move<total;move++)
                {
                    var screw=input.FindHint();Assert.That(screw,Is.Not.Null,level.Name+" move "+move+": "+puzzle.Message);
                    Assert.That(screw.IsAccessible,Is.True,screw.name+": "+screw.LockReason);
                    Vector2 point=input.View.WorldToScreenPoint(screw.transform.position);
                    Assert.That(point.x,Is.InRange(0f,(float)Screen.width),level.Name+" "+screw.name);
                    Assert.That(point.y,Is.InRange(0f,(float)Screen.height),level.Name+" "+screw.name);
                    var hits=new List<RaycastResult>();var events=EventSystem.current;
                    events.RaycastAll(new PointerEventData(events){position=point},hits);
                    Assert.That(hits,Is.Empty,level.Name+" "+screw.name+": "+string.Join(",",hits.Select(h=>h.gameObject.name)));
                    var head=screw.transform.Find("Head Visual").GetComponent<Renderer>().bounds;
                    float diameter=Mathf.Max(head.size.x,Mathf.Max(head.size.y,head.size.z));
                    float pixels=Vector2.Distance(input.View.WorldToScreenPoint(head.center),input.View.WorldToScreenPoint(head.center+input.View.transform.right*diameter));
                    row.minHeadPixels=Mathf.Min(row.minHeadPixels,Mathf.RoundToInt(pixels));
                    row.assistedTapDiameterPixels=Mathf.RoundToInt(input.TapRadius*2);
                    input.BeginPointer(point);input.EndPointer(point+Vector2.right*2);
                    Assert.That(screw.IsRemoved,Is.True,level.Name+" tap "+screw.name);
                    float deadline=Time.realtimeSinceStartup+10;
                    while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
                    Assert.That(puzzle.IsBusy,Is.False);Assert.That(puzzle.State,Is.Not.EqualTo(Radio3DPuzzle.PuzzleState.Lost),level.Name+" "+screw.name);
                    row.peakRack=Mathf.Max(row.peakRack,puzzle.Rack.Count);
                    if(!resumed && move<total-1 && (puzzle.Rack.Count>0 || move==total/2))
                    {
                        string attempt=WorkshopRunSave.Read(level.Id).attemptId;
                        string state=State(puzzle);ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
                        Assert.That(GameObject.Find("Start "+level.CardName).GetComponentInChildren<Text>().text,Does.StartWith("RESUME"));
                        Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                        input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                        Assert.That(State(puzzle),Is.EqualTo(state),level.Name+" restored trays/rack/parts");
                        Assert.That(WorkshopRunSave.Read(level.Id).attemptId,Is.EqualTo(attempt));
                        row.resumeAt=move+1;row.resumeSameAttempt=true;resumed=true;
                    }
                }
                Assert.That(resumed,Is.True);Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won),level.Name);
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False,level.Name);
                Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(WorkshopLevelProgress.IsCompleted(level.Id),Is.True);
                Assert.That(WorkshopRunSave.HasRun(level.Id),Is.False);row.completed=row.twoFreeTrays=row.allTapsReachable=true;
                results.levels.Add(row);File.WriteAllText(Output+"/"+(firstLevel==19?"VintageArcade-":"")+results.width+"x"+results.height+".json",JsonUtility.ToJson(results,true));
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var nextButton=GameObject.Find("Next Toy").GetComponent<Button>();
                Assert.That(nextButton.GetComponentInChildren<Text>().text,Is.EqualTo(next==null?"BACK TO "+WorkshopCollections.Name(level.CollectionId).ToUpperInvariant():"NEXT LEVEL  →"));
                var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,nextButton.transform.position)};
                var buttonHits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,buttonHits);
                Assert.That(buttonHits,Is.Not.Empty,level.Name+" completion button");Assert.That(buttonHits[0].gameObject,Is.EqualTo(nextButton.gameObject));
                ExecuteEvents.Execute(nextButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);yield return null;yield return null;
                Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(next?.Scene ?? WorkshopCollections.Selector(level.CollectionId)));
            }
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(WorkshopLevels.All.Count));Assert.That(results.levels.Count,Is.EqualTo(levels.Length));
            if(firstLevel==19)Assert.That(WorkshopCollections.Status(WorkshopCollections.VintageArcade),Is.EqualTo("6 OF 6 LEVELS COMPLETE"));
        }
        private static string State(Radio3DPuzzle puzzle)=>puzzle.RemovedCount+"/"+puzzle.ReleasedPlateCount+"/"+string.Join(",",puzzle.Rack)+"/"+
            string.Join(";",puzzle.Trays.Select(t=>t.IsOpen+","+t.HasColor+","+t.Color+","+t.Count));
        private static void Capture(string name)
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var input=Object.FindFirstObjectByType<Radio3DInteraction>();var view=input!=null?input.View:Object.FindFirstObjectByType<Camera>();
            var original=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;
                view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;
                texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();File.WriteAllBytes(Output+"/"+name+".png",texture.EncodeToPNG());
            }
            finally
            {
                view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=original;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;
                Object.Destroy(texture);target.Release();Object.Destroy(target);Canvas.ForceUpdateCanvases();
            }
        }
        [UnityTearDown]public IEnumerator Leave()
        {
            Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();
            RestoreGameView();
        }
        internal static void RestoreGameView()
        {
            if(!SessionState.GetBool("Polish18.SizeChanged",false))return;
            var view=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
            view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,SessionState.GetInt("Polish18.PreviousSize",0));
            SessionState.SetBool("Polish18.SizeChanged",false);
        }
    }
}
