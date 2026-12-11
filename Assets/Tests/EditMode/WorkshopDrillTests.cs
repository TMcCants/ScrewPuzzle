using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopDrillTests
    {
        private static void Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopEconomy.Key);
            foreach(var level in WorkshopLevels.All){PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));WorkshopRunSave.Clear(level.Id);}
            PlayerPrefs.DeleteKey(WorkshopEconomy.LegacyBackupKey);WorkshopRewardedAds.Provider=null;
            foreach(var item in WorkshopLevels.All){PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(item.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(item.Id));}PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(WorkshopExperiments.Challenge.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(WorkshopExperiments.Challenge.Id));
            WorkshopRunSave.Clear(WorkshopExperiments.Challenge.Id);
        }
        [Test]public void LegacyFreeGiftStockDoesNotBecomeCoins_AndNewDrillGiftPersists()
        {
            Fresh();PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":60,\"brooms\":0,\"magnets\":2,\"gifts\":[\"prototype-five-colors-001\"]}");WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.GrantAttemptGift(WorkshopExperiments.Challenge.Id,"a",out string message),Is.True);Assert.That(message,Does.Contain("1 drill"));
            Assert.That(WorkshopAttemptBonuses.Stock(WorkshopExperiments.Challenge.Id,"a",WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(WorkshopAttemptBonuses.Stock(WorkshopExperiments.Challenge.Id,"a",WorkshopBooster.Magnet),Is.EqualTo(2));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(60));
            Assert.That(PlayerPrefs.HasKey(WorkshopEconomy.LegacyBackupKey),Is.True);Assert.That(WorkshopEconomy.GrantAttemptGift(WorkshopExperiments.Challenge.Id,"a",out _),Is.False);
            Assert.That((int)WorkshopBooster.Broom,Is.Zero);Assert.That((int)WorkshopBooster.Magnet,Is.EqualTo(1));Assert.That((int)WorkshopBooster.Drill,Is.EqualTo(2));Assert.That(WorkshopEconomy.Price(WorkshopBooster.Drill),Is.EqualTo(150));
        }
        [UnityTest]public IEnumerator PhoneDrill_PurchasesCapResumeEightSlotLossAndRetry()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return CapFlow();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletDrill_PurchasesCapResumeEightSlotLossAndRetry()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return CapFlow();yield return new ExitPlayMode();}
        private static IEnumerator CapFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));
            Click("Drill Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);
            SeedCoins(600);Click("Drill Booster");yield return null;Assert.That(GameObject.Find("Use Booster Label").GetComponent<Text>().text,Does.Contain("150 COINS"));
            Click("Cancel Booster");yield return null;Assert.That(WorkshopEconomy.Coins,Is.EqualTo(600));Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));
            for(int n=7;n<=8;n++){Click("Drill Booster");yield return null;Click("Use Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(n));}
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);
            Assert.That(GameObject.Find("Drill Booster").GetComponent<Button>().interactable,Is.False);bool charged=false;
            Assert.That(puzzle.TryDrill(t=>{charged=true;return true;}),Is.False);Assert.That(charged,Is.False);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));
            AssertVisibleHoles(8);
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(8));AssertVisibleHoles(8);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);
            foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1","Right Access Panel 2","Rear Service Panel 0","Rear Service Panel 1"})
            {Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True,name);yield return Settle(puzzle);}
            Assert.That(puzzle.Rack.Count,Is.EqualTo(8));Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));
            Assert.That(puzzle.TryDrill(t=>{Assert.Fail("Full rack must reject drills before charging");return true;}),Is.False);
            Click("Cancel Booster");yield return null;Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(puzzle.Retry(),Is.True);yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));AssertVisibleHoles(5);
            Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));
        }
        [UnityTest]public IEnumerator DrillCannotRescueFullFiveSlotRack_EvenWithOwnedCharge()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return FullFlow();yield return new ExitPlayMode();}
        private static IEnumerator FullFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1"})
            {Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(Stock(WorkshopBooster.Drill),Is.EqualTo(1));
            Assert.That(puzzle.TryDrill(t=>{Assert.Fail("Drill is not a rescue");return true;}),Is.False);
            Assert.That(GameObject.Find("Use Free Bonus").GetComponent<Button>().interactable,Is.True);
            Click("Use Free Bonus");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(Stock(WorkshopBooster.Drill),Is.EqualTo(1));
            Click("Drill Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);
        }
        [UnityTest]public IEnumerator ExpandedAttemptWinReplayAndOtherBoardsStartAtFive()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return WinFlow();yield return new ExitPlayMode();}
        private static IEnumerator WinFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Click("Drill Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));
            for(int i=0;i<25 && puzzle.State!=Radio3DPuzzle.PuzzleState.Won;i++){Assert.That(puzzle.TryMagnet(t=>true),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));ThreeDBoardNavigation.Replay(WorkshopExperiments.Challenge.Id);yield return null;yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().CurrentRackCapacity,Is.EqualTo(5));Assert.That(Stock(WorkshopBooster.Drill),Is.Zero);
            ThreeDBoardNavigation.OpenRadio();yield return null;yield return null;Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>().CurrentRackCapacity,Is.EqualTo(5));
        }
        [UnityTest]public IEnumerator EightHoleSweepKeepsExpansion_AndBoardStillCompletes()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return EightSweepFlow();yield return new ExitPlayMode();}
        private static IEnumerator EightSweepFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            for(int i=0;i<3;i++)Assert.That(puzzle.TryDrill(t=>true),Is.True);yield return null;
            foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1","Right Access Panel 2","Rear Service Panel 0","Rear Service Panel 1"})
            {Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Click("Use Free Bonus");yield return null;
            Assert.That(puzzle.ClearedCount,Is.EqualTo(8));Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(8));Assert.That(puzzle.Rack,Is.Empty);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            for(int i=0;i<25 && puzzle.State!=Radio3DPuzzle.PuzzleState.Won;i++){Assert.That(puzzle.TryMagnet(t=>true),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.RemovedCount,Is.EqualTo(45));Assert.That(puzzle.ClearedCount,Is.EqualTo(45));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(15));
        }
        private static int Stock(WorkshopBooster kind){var p=Object.FindFirstObjectByType<Radio3DPuzzle>();return WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,kind);}
        private static void AssertVisibleHoles(int count)
        {
            var rack=GameObject.Find("Holding Rack").transform;int visible=0;float previous=-1;
            for(int i=0;i<Radio3DPuzzle.MaxRackCapacity;i++)
            {
                var socket=rack.Find("Holding Socket "+i);Assert.That(socket.gameObject.activeSelf,Is.EqualTo(i<count));if(i>=count)continue;visible++;
                var point=RectTransformUtility.WorldToScreenPoint(null,socket.position);Assert.That(point.x,Is.InRange(0f,(float)Screen.width));
                if(previous>=0)Assert.That(point.x-previous,Is.GreaterThan(20));previous=point.x;
            }
            Assert.That(visible,Is.EqualTo(count));
        }
        private static IEnumerator LoadFresh(){Fresh();ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;Time.timeScale=8;}
        private static IEnumerator Settle(Radio3DPuzzle puzzle){float end=Time.realtimeSinceStartup+15;while(puzzle.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(puzzle.IsBusy,Is.False);yield return null;}
        private static void SeedCoins(int value)
        {WorkshopEconomy.Ensure();string json=PlayerPrefs.GetString(WorkshopEconomy.Key);PlayerPrefs.SetString(WorkshopEconomy.Key,System.Text.RegularExpressions.Regex.Replace(json,"\"coins\":\\s*\\d+","\"coins\":"+value));PlayerPrefs.Save();}
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var events=EventSystem.current;
            var pointer=new PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<RaycastResult>();events.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
