using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {
public sealed class WorkshopTerminalCompletionTests:WorkshopRunTestIsolation {
 const string Id="vintage-arcade-009";
 Radio3DPuzzle board; Radio3DScrew[] heads; WorkshopCompletion completion; int wins;
 void Build(bool shortOverflow=false){
  LevelTestPreferences.Fresh();PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":2}");
  var camera=new GameObject("Test camera").AddComponent<Camera>();camera.transform.position=Vector3.back*9;camera.gameObject.AddComponent<AudioListener>();
  var owner=new GameObject("Terminal board");board=owner.AddComponent<Radio3DPuzzle>();
  var colors=shortOverflow?Enumerable.Repeat(ScrewColorId.Red,3).Concat(Enumerable.Repeat(ScrewColorId.Blue,5)).ToArray():Enumerable.Repeat(ScrewColorId.Red,114).Concat(new[]{ScrewColorId.Purple,ScrewColorId.Red,ScrewColorId.Red,ScrewColorId.Yellow,ScrewColorId.Blue,ScrewColorId.Blue}).ToArray();
  heads=colors.Select((color,i)=>{var h=new GameObject("Recovery screw "+i).AddComponent<Radio3DScrew>();h.Initialize(color);return h;}).ToArray();
  var plates=Enumerable.Range(0,shortOverflow?1:12).Select(i=>{var p=new GameObject("Part "+i).AddComponent<Radio3DPlate>();p.Configure(shortOverflow?heads:heads.Skip(i*10).Take(10).ToArray(),Vector3.up);return p;}).ToArray();
  var orders=shortOverflow?new[]{ScrewColorId.Red,ScrewColorId.Red,ScrewColorId.Red}:Enumerable.Repeat(ScrewColorId.Red,38).Concat(new[]{ScrewColorId.Purple,ScrewColorId.Red}).ToArray();
  board.Configure(camera,heads,plates,orders);board.EnableResume(Id);
  board.Completed+=()=>{wins++;board.CoinReward=WorkshopEconomy.RewardWin(Id,board.AttemptId);WorkshopLevelProgress.Complete(Id);};
  var canvas=new GameObject("Test canvas",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
  completion=owner.AddComponent<WorkshopCompletion>();completion.Configure(canvas.GetComponent<RectTransform>(),board,Id,"MOTORCYCLE CLEARED!",()=>{});
  Time.timeScale=50;
 }
 static IEnumerator Settle(Radio3DPuzzle p){float end=Time.realtimeSinceStartup+15;while(p.IsBusy&&Time.realtimeSinceStartup<end)yield return null;Assert.That(p.IsBusy,Is.False);}
 [UnityTest]public IEnumerator EmptyToyWithScreenshotTailFinishesAndNextWorks(){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);yield return new EnterPlayMode();yield return Tail();yield return new ExitPlayMode();}
 IEnumerator Tail(){Build();for(int i=0;i<heads.Length;i++){Assert.That(board.TryAdd(heads[i]),Is.True);yield return Settle(board);if(i==118)Assert.That(board.ClearedCount,Is.EqualTo(114));}
  Assert.That(board.RemovedCount,Is.EqualTo(120));Assert.That(board.ReleasedPlateCount,Is.EqualTo(12));Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(board.ClearedCount,Is.EqualTo(120));Assert.That(board.Rack,Is.Empty);Assert.That(board.Trays.All(t=>!t.HasColor&&t.Count==0),Is.True);Assert.That(completion.IsVisible,Is.True);Assert.That(wins,Is.EqualTo(1));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(15));
  GameObject.Find("Next Toy").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;Assert.That(Object.FindFirstObjectByType<Foosball3DPrototypeBootstrap>(),Is.Not.Null);
 }
 [UnityTest]public IEnumerator FullyRemovedSavedAttemptRecoversWithoutReplayOrDoubleReward(){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);yield return new EnterPlayMode();yield return ResumeTail();yield return new ExitPlayMode();}
 IEnumerator ResumeTail(){Build();board.PersistAttempt();var checkpoint=WorkshopRunSave.Read(Id);WorkshopRunSave.Write("toy-shop-001","older-radio",new[]{1},0,"untouched");string older=PlayerPrefs.GetString(WorkshopRunSave.Key("toy-shop-001"));WorkshopRunSave.Write(Id,checkpoint.signature,Enumerable.Range(0,120).ToArray(),0,checkpoint.attemptId);board.EnableResume(Id);yield return null;
  Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(completion.IsVisible,Is.True);Assert.That(board.ClearedCount,Is.EqualTo(120));Assert.That(board.Rack,Is.Empty);Assert.That(WorkshopRunSave.Read(Id),Is.Null);Assert.That(PlayerPrefs.GetString(WorkshopRunSave.Key("toy-shop-001")),Is.EqualTo(older));board.EnableResume(Id);yield return null;Assert.That(wins,Is.EqualTo(1));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(15));
 }
 [UnityTest]public IEnumerator FullOverflowOnLastScrewStillRequiresRescue(){EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);yield return new EnterPlayMode();yield return Overflow();yield return new ExitPlayMode();}
 IEnumerator Overflow(){Build(true);board.BoostersEnabled=true;board.CanOfferRescue=()=>true;foreach(var h in heads){Assert.That(board.TryAdd(h),Is.True);yield return Settle(board);}Assert.That(board.ReleasedPlateCount,Is.EqualTo(1));Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(completion.IsVisible,Is.False);Assert.That(wins,Is.Zero);board.DeclineRescue();Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(wins,Is.Zero);}
 [UnityTearDown]public IEnumerator Cleanup(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();}
}}
