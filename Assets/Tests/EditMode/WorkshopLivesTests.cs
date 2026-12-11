using System;
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopLivesTests
    {
        private long now;
        private Func<long> originalClock;
        private string originalData;
        [SetUp] public void SetUp()
        {
            originalData = PlayerPrefs.HasKey(WorkshopLives.Key) ? PlayerPrefs.GetString(WorkshopLives.Key) : null;
            PlayerPrefs.DeleteKey(WorkshopLives.Key);
            now = 1700000000;
            originalClock = WorkshopLives.UtcNow;
            WorkshopLives.UtcNow = () => now;
        }
        [TearDown] public void TearDown()
        {
            WorkshopLives.UtcNow = originalClock;
            if (originalData == null) PlayerPrefs.DeleteKey(WorkshopLives.Key);
            else PlayerPrefs.SetString(WorkshopLives.Key,originalData);
            PlayerPrefs.Save();
        }
        [Test] public void StartsAtFive_AndOneLossCannotBeChargedTwice()
        {
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            WorkshopLives.RecordLoss("attempt-one",null);
            WorkshopLives.RecordLoss("attempt-one",null);
            Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.EqualTo(900));
        }
        [Test] public void Recovery_UsesFifteenMinuteIntervals_AndPreservesPartialProgress()
        {
            WorkshopLives.RecordLoss("first",null);
            now += 400;
            WorkshopLives.RecordLoss("second",null);
            Assert.That(WorkshopLives.Count,Is.EqualTo(3));
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.EqualTo(500));
            now += 499;
            Assert.That(WorkshopLives.Count,Is.EqualTo(3));
            now++;
            Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.EqualTo(900));
            now += 900;
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.Zero);
            now += 86400;
            WorkshopLives.RecordLoss("third",null);
            Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.EqualTo(900),"Time at full lives is not banked.");
        }
        [Test] public void PersistedEmptyLives_RefillOffline_AndNeverExceedFive()
        {
            for(int i=0;i<7;i++) WorkshopLives.RecordLoss("loss-"+i,null);
            Assert.That(WorkshopLives.Count,Is.Zero);
            string persisted=PlayerPrefs.GetString(WorkshopLives.Key);
            now += 1800;
            PlayerPrefs.SetString(WorkshopLives.Key,persisted);
            Assert.That(WorkshopLives.Count,Is.EqualTo(2));
            now += 365L*86400;
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            PlayerPrefs.SetString(WorkshopLives.Key,"{\"count\":99,\"nextLifeUtc\":123}");
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            PlayerPrefs.SetString(WorkshopLives.Key,"{\"count\":-4,\"nextLifeUtc\":0}");
            Assert.That(WorkshopLives.Count,Is.Zero);
            Assert.That(WorkshopLives.SecondsUntilNextLife,Is.EqualTo(900));
        }
    }

    public sealed class WorkshopLifeFlowTests : WorkshopRunTestIsolation
    {
        private const string BoardId="life-flow-regression";
        private Radio3DPuzzle board;
        private Radio3DScrew[] screws;
        private int losses;
        private void CountLoss() { losses++; }
        private void CreateBoard()
        {
            Assert.That(Application.isPlaying,Is.True);
            WorkshopRunSave.Clear(BoardId);
            var camera=new GameObject("Camera").AddComponent<Camera>();
            camera.transform.position=new Vector3(0,0,-9);
            camera.gameObject.AddComponent<AudioListener>();
            board=new GameObject("Lives test").AddComponent<Radio3DPuzzle>();
            screws=new Radio3DScrew[8];
            for(int i=0;i<screws.Length;i++)
            {
                var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                obj.name="Life test screw "+i;
                screws[i]=obj.AddComponent<Radio3DScrew>();
                screws[i].Initialize(i<5?ScrewColorId.Yellow:ScrewColorId.Red);
            }
            board.Configure(camera,screws,new Radio3DPlate[0]);
            board.EnableResume(BoardId);
            var input=board.gameObject.AddComponent<Radio3DInteraction>();
            input.Configure(camera,new GameObject("Model").transform,screws);
            var canvas=new GameObject("Canvas",typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var layout=new GameObject("Layout",typeof(RectTransform)).GetComponent<RectTransform>();
            layout.SetParent(canvas.transform,false); layout.sizeDelta=new Vector2(1080,1920);
            board.gameObject.AddComponent<WorkshopLivesPresentation>().Configure(layout,board);
        }
        private IEnumerator Take(int index)
        {
            Assert.That(board.TryAdd(screws[index]),Is.True);
            float deadline=Time.realtimeSinceStartup+5;
            while(board.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(board.IsBusy,Is.False);
        }
        [UnityTest] public IEnumerator FifthStoredScrew_EndsGameOnce_AndZeroLivesBlocksRetryUntilRefill()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            yield return new EnterPlayMode();
            CreateBoard();
            losses=0; board.Failed += CountLoss;
            for(int attempt=0;attempt<5;attempt++)
            {
                if(attempt>0) board.Restart();
                for(int i=0;i<4;i++) yield return Take(i);
                Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
                yield return Take(4);
                Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
                Assert.That(board.Rack.Count,Is.EqualTo(5));
                Assert.That(WorkshopLives.Count,Is.EqualTo(4-attempt));
                Assert.That(board.TryAdd(screws[5]),Is.False,"Matching colors cannot rescue a completed loss.");
                Assert.That(board.UnlockTestTray(2),Is.False);
                Assert.That(board.CanAccept(ScrewColorId.Red),Is.False);
                Assert.That(WorkshopRunSave.HasRun(BoardId),Is.False);
                yield return null;
                Assert.That(GameObject.Find("Game Over Overlay"),Is.Not.Null);
                Assert.That(losses,Is.EqualTo(attempt+1));
            }
            board.Restart();
            Assert.That(board.CanInteract,Is.False);
            yield return null;
            Assert.That(GameObject.Find("Retry Puzzle").GetComponent<Button>().interactable,Is.False);
            var originalClock=WorkshopLives.UtcNow;
            try
            {
                long future=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+901;
                WorkshopLives.UtcNow=()=>future;
                yield return null;
                Assert.That(WorkshopLives.Count,Is.EqualTo(1));
                var retry=GameObject.Find("Retry Puzzle").GetComponent<Button>();
                Assert.That(retry.interactable,Is.True);
                retry.onClick.Invoke();
                Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
                Assert.That(board.Rack.Count,Is.Zero);
                Assert.That(WorkshopLives.Count,Is.EqualTo(1),"Starting a retry does not charge a second life.");
            }
            finally { WorkshopLives.UtcNow=originalClock; }
            yield return new ExitPlayMode();
        }
        [UnityTest] public IEnumerator ClosingDuringFifthFlight_ResolvesLossOnResume_AndCannotChargeAgain()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            yield return new EnterPlayMode();
            CreateBoard();
            for(int i=0;i<4;i++)yield return Take(i);
            Assert.That(board.TryAdd(screws[4]),Is.True);
            string pending=PlayerPrefs.GetString(WorkshopRunSave.Key(BoardId));
            board.Restart(); // Simulate rebuilding the scene before arrival resolves.
            PlayerPrefs.SetString(WorkshopRunSave.Key(BoardId),pending);
            board.EnableResume(BoardId);
            Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
            Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(WorkshopRunSave.HasRun(BoardId),Is.False);
            board.Restart();
            PlayerPrefs.SetString(WorkshopRunSave.Key(BoardId),pending);
            board.EnableResume(BoardId);
            Assert.That(WorkshopLives.Count,Is.EqualTo(4),"Replaying the same saved loss cannot charge twice.");
            yield return new ExitPlayMode();
        }
        [UnityTest] public IEnumerator OpeningWithoutLives_WaitsForRefill_ThenContinuesTheUnfinishedBoard()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode(); yield return null; yield return null;
            var radio=UnityEngine.Object.FindFirstObjectByType<Radio3DPuzzle>();
            var front=GameObject.Find("Front 0").GetComponent<Radio3DScrew>();
            Assert.That(radio.TryAdd(front),Is.True);
            float deadline=Time.realtimeSinceStartup+5;
            while(radio.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
            string bonusAttempt=radio.AttemptId;
            WorkshopAttemptBonuses.Begin(radio.ProgressId,bonusAttempt);
            WorkshopAttemptBonuses.GrantOne(radio.ProgressId,bonusAttempt,WorkshopBooster.Drill,"refill-test");
            for(int i=0;i<5;i++) WorkshopLives.RecordLoss("other-board-"+i,null);
            Assert.That(WorkshopLives.Count,Is.Zero);
            ThreeDBoardNavigation.OpenRadio(); yield return null; yield return null;
            radio=UnityEngine.Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(radio.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
            Assert.That(radio.TryAdd(GameObject.Find("Front 1").GetComponent<Radio3DScrew>()),Is.False);
            Assert.That(WorkshopRunSave.HasRun(ThreeDBoardProgress.Radio),Is.True);
            Assert.That(GameObject.Find("Retry Puzzle").GetComponent<Button>().interactable,Is.False);
            var originalClock=WorkshopLives.UtcNow;
            try
            {
                long future=DateTimeOffset.UtcNow.ToUnixTimeSeconds()+901;
                WorkshopLives.UtcNow=()=>future;
                yield return null;
                GameObject.Find("Retry Puzzle").GetComponent<Button>().onClick.Invoke();
                Assert.That(radio.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
                Assert.That(radio.RemovedCount,Is.EqualTo(1),"An unrelated loss must not erase this board's unfinished progress.");
                Assert.That(radio.Trays[0].Count,Is.EqualTo(1));
                Assert.That(radio.AttemptId,Is.EqualTo(bonusAttempt));
                Assert.That(WorkshopAttemptBonuses.Stock(radio.ProgressId,bonusAttempt,WorkshopBooster.Drill),Is.EqualTo(1),"Waiting for a life must preserve the unfinished attempt free choice.");
                Assert.That(WorkshopLives.Count,Is.EqualTo(1));
            }
            finally { WorkshopLives.UtcNow=originalClock; }
            yield return new ExitPlayMode();
        }
        [UnityTearDown] public IEnumerator Leave()
        {
            WorkshopRunSave.Clear(BoardId);
            if(Application.isPlaying)yield return new ExitPlayMode();
        }
    }
}


