using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopPersistentInventoryTests : WorkshopRunTestIsolation
    {
        const string Car="toy-shop-002";
        static void Fresh(int drills=4)
        {
            LevelTestPreferences.Fresh();PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,WorkshopLevels.All.Count);
            var levels=WorkshopLevels.All.Concat(new[]{WorkshopExperiments.Challenge});
            foreach(var l in levels){WorkshopRunSave.Clear(l.Id);PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(l.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(l.Id));}
            PlayerPrefs.SetString(WorkshopProgressionPaths.Key,"{\"version\":2,\"unlocked\":[\"retro-diner-007\",\"retro-diner-008\",\"retro-diner-009\",\"retro-diner-010\",\"retro-diner-011\",\"retro-diner-012\",\"vintage-arcade-007\",\"vintage-arcade-008\",\"vintage-arcade-009\",\"vintage-arcade-010\",\"vintage-arcade-011\",\"vintage-arcade-012\"]}");
            PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":2000,\"brooms\":3,\"magnets\":3,\"drills\":"+drills+",\"bonusPolicy\":2}");
            WorkshopRewardedAds.Provider=null;PlayerPrefs.Save();
        }
        static void ColdWallet()
        {typeof(WorkshopEconomy).GetField("cached",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,null);}
        [Test]public void InventorySurvivesColdReloadAndAttemptEnd_AndHasNo999Cap()
        {
            Fresh();WorkshopEconomy.GrantTools(WorkshopBooster.Drill,1200,"bundle");WorkshopEconomy.GrantTools(WorkshopBooster.Drill,1200,"bundle");
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1204));
            WorkshopAttemptBonuses.Begin(Car,"a");WorkshopAttemptBonuses.Consume(Car,"a",WorkshopBooster.Drill,"one");WorkshopAttemptBonuses.End(Car,"a");
            ColdWallet();WorkshopAttemptBonuses.Begin(Car,"retry");
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1203));
            Assert.That(WorkshopAttemptBonuses.Consume(Car,"a",WorkshopBooster.Drill,"stale"),Is.False);
        }
        [Test]public void OldWalletAndActiveAttemptStockMigrateOnceWithoutCoinsOrProgressChanges()
        {
            Fresh();PlayerPrefs.DeleteKey(WorkshopEconomy.InventoryBackupKey);
            const string old="{\"coins\":77,\"brooms\":2,\"magnets\":3,\"drills\":4,\"bonusPolicy\":1,\"gifts\":[\"toy-shop-006\"]}";
            PlayerPrefs.SetString(WorkshopEconomy.Key,old);
            PlayerPrefs.SetString(WorkshopAttemptBonuses.Key(Car),"{\"attempt\":\"old\",\"brooms\":1,\"magnets\":2,\"drills\":3}");
            WorkshopRunSave.Write(Car,"saved",new[]{1},0,"old");WorkshopEconomy.Ensure();ColdWallet();WorkshopEconomy.Ensure();
            CollectionAssert.AreEqual(new[]{3,5,7},Enum.GetValues(typeof(WorkshopBooster)).Cast<WorkshopBooster>().Select(WorkshopEconomy.Stock));
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(77));Assert.That(WorkshopRunSave.Read(Car).actions,Is.EqualTo(new[]{1}));
            Assert.That(PlayerPrefs.GetString(WorkshopEconomy.InventoryBackupKey),Is.EqualTo(old));
        }
        static WorkshopBonusJournal.Purchase Intent(int payment,string tx="crash")=>new WorkshopBonusJournal.Purchase{attempt="a",transaction=tx,receipt="ad-reward",product=2,payment=payment,actionIndex=0,inventory=true};
        [TestCase(0)] [TestCase(2)]public void UnappliedToolDebitReturnsOnce_EvenWhenOpeningAnotherBoard(int payment)
        {
            Fresh();WorkshopAttemptBonuses.Begin(Car,"a");var value=Intent(payment);WorkshopBonusJournal.Prepare(Car,value);
            if(payment==2)WorkshopEconomy.GrantTools(WorkshopBooster.Drill,1,value.receipt);
            WorkshopAttemptBonuses.Consume(Car,"a",WorkshopBooster.Drill,value.transaction);ColdWallet();
            WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(payment==2?5:4));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(2000));
            Assert.That(WorkshopAttemptBonuses.Consume(Car,"a",WorkshopBooster.Drill,value.transaction),Is.False,"An interrupted transaction cannot be reused after return");
        }
        [TestCase(0)] [TestCase(2)]public void SavedActionIsSpentOnce_BeforeAndAfterRunIsCleared(int payment)
        {
            Fresh();WorkshopAttemptBonuses.Begin(Car,"a");var value=Intent(payment);WorkshopBonusJournal.Prepare(Car,value);
            if(payment==2)WorkshopEconomy.GrantTools(WorkshopBooster.Drill,1,value.receipt);
            WorkshopAttemptBonuses.Consume(Car,"a",WorkshopBooster.Drill,value.transaction);
            WorkshopRunSave.Write(Car,"saved",new[]{-101},0,"a");
            WorkshopEconomy.Ensure();Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(payment==2?4:3));
            WorkshopBonusJournal.Prepare(Car,value);WorkshopBonusJournal.ConfirmAction(Car,"a",0,-101);WorkshopRunSave.Clear(Car);
            WorkshopEconomy.Ensure();Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(payment==2?4:3));
        }
        [Test]public void CompletedAdBeforeGrantSurvivesAsOneUnusedTool_NoAutomaticEffect()
        {
            Fresh();WorkshopBonusJournal.Prepare(Car,Intent(2));WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();ColdWallet();
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(5));
        }
        [Test]public void GiftReceiptAndWalletMarkerAreAtomicAndDoNotRepeatAfterRetry()
        {
            Fresh();WorkshopEconomy.GrantAttemptGift("toy-shop-006","a",out _);ColdWallet();WorkshopAttemptBonuses.End("toy-shop-006","a");
            Assert.That(WorkshopEconomy.GrantAttemptGift("toy-shop-006","retry",out _),Is.False);
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
        }
        [Test]public void RefundedCoinTransactionCannotAuthorizeAnotherFreeEffect()
        {
            Fresh();var purchase=Intent(1);purchase.price=150;WorkshopBonusJournal.Prepare(Car,purchase);
            Assert.That(WorkshopEconomy.SpendCoins(150,purchase.transaction),Is.True);ColdWallet();WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(2000));Assert.That(WorkshopEconomy.SpendCoins(150,purchase.transaction),Is.False);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(2000));
        }
        [UnityTest]public IEnumerator Phone_ThreeDrillsEightHolesToolsCountsCrossBoardAndRetry()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return ToolFlow();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator Tablet_ThreeDrillsEightHolesToolsCountsCrossBoardAndRetry()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return ToolFlow();yield return new ExitPlayMode();}
        static IEnumerator Open(string id)
        {
            Assert.That(ThreeDBoardNavigation.OpenLevel(id),Is.True,id);yield return null;yield return null;
            float stop=Time.realtimeSinceStartup+10;
            while((Puzzle==null || Puzzle.ProgressId!=id) && Time.realtimeSinceStartup<stop)yield return null;
            Assert.That(Puzzle,Is.Not.Null,id);Assert.That(Puzzle.ProgressId,Is.EqualTo(id));Time.timeScale=12;
        }
        static Radio3DPuzzle Puzzle=>Object.FindFirstObjectByType<Radio3DPuzzle>();
        static IEnumerator ToolFlow()
        {
            Fresh();yield return Open(Car);var p=Puzzle;string attempt=p.AttemptId;
            for(int i=0;i<3;i++){Click("Drill Booster");yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(6+i));}
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(p.CanDrill,Is.False);
            Assert.That(p.TryDrill(_=>{Assert.Fail("Cap must reject before spending");return true;}),Is.False);
            var sockets=GameObject.Find("Holding Rack").transform;Assert.That(sockets.Cast<Transform>().Count(t=>t.name.StartsWith("Holding Socket ") && t.gameObject.activeSelf),Is.EqualTo(8));
            Click("Magnet Booster");yield return Settle();Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(2));
            foreach(var screw in Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible&&!p.HasMatchingTray(s.ColorId)).Take(2).ToArray())
            {Assert.That(p.TryAdd(screw),Is.True);yield return Settle();}
            Assert.That(p.Rack.Count,Is.EqualTo(2));Click("Broom Booster");yield return null;Assert.That(p.Rack.Count,Is.Zero);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(2));
            int removed=p.RemovedCount;ColdWallet();yield return Open("vintage-arcade-006");Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(5));
            Assert.That(GameObject.Find("Drill Stock").GetComponent<Text>().text,Is.EqualTo("1"));
            yield return Open(Car);p=Puzzle;Assert.That(p.CurrentRackCapacity,Is.EqualTo(8));Assert.That(p.RemovedCount,Is.EqualTo(removed));Assert.That(p.AttemptId,Is.EqualTo(attempt));
            p.Restart();yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1));
            foreach(var screw in Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible&&!p.HasMatchingTray(s.ColorId)).Take(5).ToArray())
            {Assert.That(p.TryAdd(screw),Is.True);yield return Settle();}
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(p.CanDrill,Is.False);
            Click("Cancel Booster");yield return null;Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(2000));
            WorkshopCarReplayTests.Capture("PersistentInventory-"+Screen.width+"x"+Screen.height);
        }
        [UnityTest]public IEnumerator WinKeepsUnusedToolsAndNextLevelStartsAtFive()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Fresh();yield return Open("toy-shop-001");var p=Puzzle;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            for(int i=0;i<30;i++){Assert.That(p.TryAdd(input.FindHint()),Is.True);yield return Settle();}
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));ColdWallet();Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(4));
            ThreeDBoardNavigation.OpenNext(p.ProgressId);yield return null;yield return null;Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(3));
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator EveryApprovedBoardReadsSharedStockAndKeepsItsOwnExpansion()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Fresh();
            WorkshopEconomy.GrantTools(WorkshopBooster.Drill,100,"all-board-test");
            foreach(var level in WorkshopLevels.All)
            {
                yield return Open(level.Id);var p=Puzzle;Assert.That(p.CurrentRackCapacity,Is.EqualTo(5),level.Name);
                int before=WorkshopEconomy.Stock(WorkshopBooster.Drill);Click("Drill Booster");yield return null;
                Assert.That(p.CurrentRackCapacity,Is.EqualTo(6));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(before-1));
                Assert.That(GameObject.Find("Drill Stock").GetComponent<Text>().text,Is.EqualTo((before-1).ToString()));
            }
            yield return Open(Car);Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(6));yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator LegacyFourthDrillReturnsOnce_AndEightHoleCheckpointSurvives()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Fresh();yield return Open(Car);var p=Puzzle;
            for(int i=0;i<3;i++)Assert.That(p.TryDrill(_=>true),Is.True);
            var run=WorkshopRunSave.Read(Car);WorkshopRunSave.Write(Car,run.signature,new[]{-101,-101,-101,-101},run.layoutSeed,run.attemptId);
            yield return Open("toy-shop-001");yield return Open(Car);Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(8));Assert.That(Puzzle.AttemptId,Is.EqualTo(run.attemptId));
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(5));yield return Open("toy-shop-001");yield return Open(Car);
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(5));Assert.That(WorkshopRunSave.Read(Car).actions.Length,Is.EqualTo(3));
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator LegacyOccupiedNinthHoleKeepsCheckpointAndGetsOneRescueSweep()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return LegacyNineFlow();yield return new ExitPlayMode();
        }
        // Create captured locals after EnterPlayMode's domain reload.
        static IEnumerator LegacyNineFlow()
        {
            Fresh();yield return Open(Car);var p=Puzzle;
            Assert.That(p,Is.Not.Null);p.PersistAttempt();var run=WorkshopRunSave.Read(Car);Assert.That(run,Is.Not.Null);
            var field=typeof(Radio3DPuzzle).GetField("screws",BindingFlags.NonPublic|BindingFlags.Instance);Assert.That(field,Is.Not.Null);
            var heads=(Radio3DScrew[])field.GetValue(p);Assert.That(heads,Is.Not.Null);
            var waiting=heads.Where(s=>s.IsAccessible&&!p.HasMatchingTray(s.ColorId)).Take(9).ToArray();Assert.That(waiting.Length,Is.EqualTo(9));
            var actions=new[]{-101,-101,-101,-101}.Concat(waiting.Select(s=>Array.IndexOf(heads,s))).ToArray();
            WorkshopRunSave.Write(Car,run.signature,actions,run.layoutSeed,run.attemptId);yield return Open("toy-shop-001");yield return Open(Car);p=Puzzle;
            Assert.That(p.CurrentRackCapacity,Is.EqualTo(8));Assert.That(p.Rack.Count,Is.EqualTo(8));Assert.That(p.RemovedCount,Is.EqualTo(8));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(5));
            yield return Open("toy-shop-001");yield return Open(Car);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(4));
            yield return null;Click("Use Free Bonus");yield return null;Assert.That(Puzzle.Rack,Is.Empty);Assert.That(Puzzle.ClearedCount,Is.EqualTo(8));
        }
        [UnityTest]public IEnumerator InterruptedDebitReturnsTool_ButCommittedDrillResumesSpent()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return InterruptedFlow();yield return new ExitPlayMode();
        }
        static IEnumerator InterruptedFlow()
        {
            Fresh();yield return Open(Car);var p=Puzzle;p.PersistAttempt();
            var pending=new WorkshopBonusJournal.Purchase{attempt=p.AttemptId,transaction="interrupted-stock",product=2,payment=0,actionIndex=p.ActionCount,inventory=true};
            WorkshopBonusJournal.Prepare(Car,pending);Assert.That(WorkshopAttemptBonuses.Consume(Car,p.AttemptId,WorkshopBooster.Drill,pending.transaction),Is.True);
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(3));ColdWallet();yield return Open("toy-shop-001");yield return Open(Car);p=Puzzle;
            Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(4));
            var committed=new WorkshopBonusJournal.Purchase{attempt=p.AttemptId,transaction="committed-stock",product=2,payment=0,actionIndex=p.ActionCount,inventory=true};
            Assert.That(p.TryDrill(_=>{WorkshopBonusJournal.Prepare(Car,committed);return WorkshopAttemptBonuses.Consume(Car,p.AttemptId,WorkshopBooster.Drill,committed.transaction);}),Is.True);
            // Model a crash after the run write but before journal confirmation/cleanup.
            WorkshopBonusJournal.Prepare(Car,committed);ColdWallet();yield return Open("toy-shop-001");yield return Open(Car);
            Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(6));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(3));
            yield return Open("toy-shop-001");yield return Open(Car);Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(3));
        }
        sealed class DeferredAd:IWorkshopRewardedAdProvider
        {public bool IsAvailable=>true;public Action<WorkshopAdResult> Callback;public void Show(string placement,string request,Action<WorkshopAdResult> callback){Callback=callback;}}
        [UnityTest]public IEnumerator EarnedToolAfterLeavingBoardRemainsOwned_WithoutAutoUsingItOnNextBoard()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Fresh();yield return Open(Car);var p=Puzzle;
            for(int i=0;i<3;i++)Assert.That(WorkshopAttemptBonuses.Consume(Car,p.AttemptId,WorkshopBooster.Magnet,"empty-for-ad-"+i),Is.True);
            var ad=new DeferredAd();WorkshopRewardedAds.Provider=ad;Click("Magnet Booster");yield return null;Click("Watch Bonus Ad");var callback=ad.Callback;
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;callback(WorkshopAdResult.Completed);callback(WorkshopAdResult.Completed);ColdWallet();
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(1));yield return Open("vintage-arcade-006");Assert.That(Puzzle.RemovedCount,Is.Zero);
            Click("Magnet Booster");yield return Settle();Assert.That(Puzzle.RemovedCount,Is.EqualTo(3));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.Zero);yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator HomeGuideAndTestRefillFitPhone_AndPreserveTheSavedAttempt()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Fresh(2);yield return Open(Car);
            Click("Drill Booster");yield return null;string run=PlayerPrefs.GetString(WorkshopRunSave.Key(Car));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;float stop=Time.realtimeSinceStartup+15;
            while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<stop)yield return null;
            Click("Open Settings");yield return null;Click("How To Play");yield return null;var guide=GameObject.Find("Guide Text").GetComponent<Text>();
            Assert.That(guide.text,Does.Contain("eight holes"));Assert.That(guide.text,Does.Contain("Unused tools stay"));Assert.That(guide.preferredHeight,Is.LessThanOrEqualTo(guide.rectTransform.rect.height));
            Click("Guide Settings");yield return null;Click("Refill Test Coins");yield return null;
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(10000));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(3));
            Assert.That(PlayerPrefs.GetString(WorkshopRunSave.Key(Car)),Is.EqualTo(run));yield return Open(Car);Assert.That(Puzzle.CurrentRackCapacity,Is.EqualTo(6));yield return new ExitPlayMode();
        }
        static IEnumerator Settle(){float stop=Time.realtimeSinceStartup+15;while(Puzzle.IsBusy && Time.realtimeSinceStartup<stop)yield return null;Assert.That(Puzzle.IsBusy,Is.False);yield return null;}
        static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var button=target.GetComponent<Button>();Assert.That(button.interactable,Is.True,name);
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;WorkshopRewardedAds.Provider=null;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}



