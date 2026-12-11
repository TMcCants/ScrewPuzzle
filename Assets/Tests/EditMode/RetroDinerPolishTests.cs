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
    public sealed class RetroDinerPolishTests : WorkshopRunTestIsolation
    {
        private const string Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/RetroDinerPolish";
        [Serializable]private sealed class Row
        {
            public int level,screws,parts,peakRack,resumeAt,minHeadPixels,assistedTapDiameterPixels,reward,layoutSeed,initialBlocked;public int[] colorCounts;
            public string name,id,collection;
            public bool completed,twoFreeTrays,resumeSameAttempt,allTapsReachable;
        }
        [Serializable]private sealed class Results{public int width,height;public List<Row> levels=new List<Row>();}


        [UnityTest,Timeout(1800000)] public IEnumerator Phone_Campaign_TapResumeAndCompleteCollection(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(540,960);yield return null;yield return null;yield return Audit(false);yield return new ExitPlayMode();}
        [UnityTest,Timeout(1800000)] public IEnumerator Tablet_Replay_TapResumeAndCompleteCollection(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(1280,800);yield return null;yield return null;yield return Audit(true);yield return new ExitPlayMode();}
        [UnityTest] public IEnumerator Phone_AllTwelveCardsReceivePointerClicks(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(540,960);yield return null;yield return null;yield return Catalog();yield return new ExitPlayMode();}
        [UnityTest] public IEnumerator Tablet_AllTwelveCardsReceivePointerClicks(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(1280,800);yield return null;yield return null;yield return Catalog();yield return new ExitPlayMode();}
        private static IEnumerator Catalog()
        {
            yield return null;yield return null;Directory.CreateDirectory(Output);
            Assert.That(Screen.width,Is.EqualTo(SessionState.GetInt("Polish18.Width",0)));
            Assert.That(Screen.height,Is.EqualTo(SessionState.GetInt("Polish18.Height",0)));
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,WorkshopLevels.All.Count);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            foreach(var level in WorkshopCollections.Levels(WorkshopCollections.RetroDiner))
            {
                ThreeDBoardNavigation.OpenDiner();
                yield return null;yield return null;
                var shop=Object.FindFirstObjectByType<ThreeDBoardSelectBootstrap>();var scroll=Object.FindFirstObjectByType<ScrollRect>();
                var levels=WorkshopCollections.Levels(level.CollectionId).ToArray();int index=Array.IndexOf(levels,level);
                int columns=shop.IsWideLayout?3:2,rows=Mathf.CeilToInt((float)levels.Length/columns);
                scroll.verticalNormalizedPosition=1;yield return null;
                if(scroll.vertical)yield return RevealCard(scroll,GameObject.Find("Start "+level.CardName).GetComponent<RectTransform>());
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
        private static IEnumerator RevealCard(ScrollRect scroll,RectTransform target){
 Canvas.ForceUpdateCanvases();for(int swipe=0;swipe<8;swipe++){var corners=new Vector3[4];target.GetWorldCorners(corners);if(corners.All(p=>RectTransformUtility.RectangleContainsScreenPoint(scroll.viewport,RectTransformUtility.WorldToScreenPoint(null,p))))yield break;
 var area=new Vector3[4];scroll.viewport.GetWorldCorners(area);float height=area[1].y-area[0].y;Vector2 start=RectTransformUtility.WorldToScreenPoint(null,scroll.viewport.TransformPoint(scroll.viewport.rect.center))+Vector2.down*height*.25f;var pointer=new PointerEventData(EventSystem.current){position=start,button=PointerEventData.InputButton.Left};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty);Assert.That(ExecuteEvents.GetEventHandler<IBeginDragHandler>(hits[0].gameObject),Is.EqualTo(scroll.gameObject));ExecuteEvents.Execute(scroll.gameObject,pointer,ExecuteEvents.beginDragHandler);pointer.position=start+Vector2.up*height*.60f;pointer.delta=Vector2.up*height*.60f;ExecuteEvents.Execute(scroll.gameObject,pointer,ExecuteEvents.dragHandler);ExecuteEvents.Execute(scroll.gameObject,pointer,ExecuteEvents.endDragHandler);scroll.StopMovement();yield return null;Canvas.ForceUpdateCanvases();}Assert.Fail("Catalog card must be fully visible after real swipes: "+target.name);}
        private static IEnumerator Audit(bool replay)
        {
            yield return null;yield return null;
            Assert.That(Screen.width,Is.EqualTo(SessionState.GetInt("Polish18.Width",0)));
            Assert.That(Screen.height,Is.EqualTo(SessionState.GetInt("Polish18.Height",0)));
            LevelTestPreferences.Fresh();PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":2}");PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            PlayerPrefs.SetInt("SoundEnabled",0);Time.timeScale=20;int firstLevel=13; if(replay){PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,36);}
            foreach(var previous in WorkshopLevels.All.Where(l=>l.Number<firstLevel))WorkshopLevelProgress.Complete(previous.Id);
            Assert.That(PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey),Is.EqualTo(replay?36:13),"Fixture frontier must be migrated before the playthrough");var results=new Results{width=Screen.width,height=Screen.height};Directory.CreateDirectory(Output);
            var levels=WorkshopLevels.All.Where(l=>l.CollectionId==WorkshopCollections.RetroDiner).ToArray();
            foreach(var level in levels)
            {
                Assert.That(WorkshopLevelProgress.IsUnlocked(level.Id),Is.True,level.Name);
                var next=WorkshopLevels.Next(level.Id);
                if(!replay && next!=null)Assert.That(WorkshopLevelProgress.IsUnlocked(next.Id),Is.False,"Only the next earned level should unlock.");
                Assert.That(Application.CanStreamedLevelBeLoaded(level.Scene),Is.True,level.Scene);if(replay){WorkshopEconomy.RewardWin(level.Id,"polish-history",0);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(level.Id),1);int seed=level.Number<=18?-(level.Number*100+(level.Number==18?10:0)+5):5;string signature=WorkshopSpatialColors.Find(level.Id,seed)!=null?WorkshopSpatialColors.Signature+"polish-replay":"polish-replay";WorkshopRunSave.Write(level.Id,signature,new int[0],seed,"polish-replay");}
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
                string zeroAttempt=puzzle.AttemptId;
                ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                Assert.That(puzzle.RemovedCount,Is.Zero,level.Name+" zero-move resume");
                Assert.That(puzzle.AttemptId,Is.EqualTo(zeroAttempt),level.Name+" zero-move attempt");
                var row=new Row{level=level.Number,id=level.Id,name=level.Name,collection=level.CollectionId,screws=input.TotalCount,parts=puzzle.TotalPlateCount,layoutSeed=puzzle.LayoutSeed,initialBlocked=input.Radio.GetComponentsInChildren<Radio3DScrew>().Count(s=>!s.IsAccessible),colorCounts=Enumerable.Range(0,5).Select(c=>input.Radio.GetComponentsInChildren<Radio3DScrew>().Count(s=>(int)s.ColorId==c)).ToArray(),minHeadPixels=int.MaxValue};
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
                Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(WorkshopLevelProgress.IsCompleted(level.Id),Is.True);Assert.That(puzzle.CoinReward,Is.EqualTo(replay?3:15));row.reward=puzzle.CoinReward;Assert.That(row.peakRack,Is.LessThanOrEqualTo(4));
                Assert.That(WorkshopRunSave.HasRun(level.Id),Is.False);row.completed=row.twoFreeTrays=row.allTapsReachable=true;
                results.levels.Add(row);File.WriteAllText(Output+"/"+(replay?"Replay-":"Campaign-")+results.width+"x"+results.height+".json",JsonUtility.ToJson(results,true));
                yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();
                var nextButton=GameObject.Find("Next Toy").GetComponent<Button>();
                Assert.That(nextButton.GetComponentInChildren<Text>().text,Is.EqualTo(next==null?"BACK TO "+WorkshopCollections.Name(level.CollectionId).ToUpperInvariant():"NEXT LEVEL  →"));
                var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,nextButton.transform.position)};
                var buttonHits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,buttonHits);
                Assert.That(buttonHits,Is.Not.Empty,level.Name+" completion button");Assert.That(buttonHits[0].gameObject,Is.EqualTo(nextButton.gameObject));
                ExecuteEvents.Execute(nextButton.gameObject,pointer,ExecuteEvents.pointerClickHandler);yield return null;yield return null;
                Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(next?.Scene ?? WorkshopCollections.Selector(level.CollectionId)));
            }
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.RetroDiner).Count(l=>WorkshopLevelProgress.IsCompleted(l.Id)),Is.EqualTo(12));Assert.That(results.levels.Count,Is.EqualTo(levels.Length));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.DinerSelector));Assert.That(PlayerPrefs.GetInt(WorkshopLevelProgress.UnlockKey),Is.EqualTo(replay?36:19));Capture("Completed-"+Screen.width+"x"+Screen.height);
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
[UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
