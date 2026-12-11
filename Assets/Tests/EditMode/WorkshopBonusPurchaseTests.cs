using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBonusPurchaseTests
    {
        [UnityTest]public IEnumerator ExtraTraysCost150Then250_ActivateIndividually_ResumeAndReset()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Trays();yield return new ExitPlayMode();}
        private static IEnumerator Trays()
        {
            yield return Fresh("toy-shop-002",500);var p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Click("Unlock Tray 3");yield return null;Assert.That(GameObject.Find("Use Booster Label").GetComponent<Text>().text,Does.StartWith("150 COINS"));Assert.That(GameObject.Find("Watch Bonus Ad").GetComponent<Button>().interactable,Is.False);
            Click("Cancel Booster");Assert.That(WorkshopEconomy.Coins,Is.EqualTo(500));
            Click("Unlock Tray 3");yield return null;Click("Use Booster");yield return null;Assert.That(p.Trays[3].IsOpen,Is.True);Assert.That(p.Trays[2].IsOpen,Is.False);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(350));
            Click("Unlock Tray 2");yield return null;Assert.That(GameObject.Find("Use Booster Label").GetComponent<Text>().text,Does.StartWith("250 COINS"));var confirm=GameObject.Find("Use Booster").GetComponent<Button>();confirm.onClick.Invoke();confirm.onClick.Invoke();yield return null;
            Assert.That(p.BonusTraysOpen,Is.EqualTo(2));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(p.BonusTraysOpen,Is.EqualTo(2));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));p.Restart();Assert.That(p.BonusTraysOpen,Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
        }
        [UnityTest]public IEnumerator CompletedAdGrantsOneUse_AndLateRetryToolRewardRemainsOwned()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Ads();yield return new ExitPlayMode();}
        private static IEnumerator Ads()
        {
            yield return Fresh("toy-shop-002",0);var p=Object.FindFirstObjectByType<Radio3DPuzzle>();var provider=new DeferredProvider();WorkshopRewardedAds.Provider=provider;
            Click("Magnet Booster");yield return null;Click("Watch Bonus Ad");Assert.That(p.RemovedCount,Is.Zero);var completed=provider.Callback;completed(WorkshopAdResult.Completed);completed(WorkshopAdResult.Completed);yield return Settle(p);
            Assert.That(p.RemovedCount,Is.EqualTo(3));Assert.That(WorkshopEconomy.Coins,Is.Zero);Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,WorkshopBooster.Magnet),Is.Zero);
            Click("Unlock Tray 2");yield return null;Click("Watch Bonus Ad");var trayReward=provider.Callback;trayReward(WorkshopAdResult.Completed);trayReward(WorkshopAdResult.Completed);yield return null;
            Assert.That(p.Trays[2].IsOpen,Is.True);Assert.That(p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopEconomy.Coins,Is.Zero);
            Click("Drill Booster");yield return null;Click("Watch Bonus Ad");provider.Callback(WorkshopAdResult.Cancelled);yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Click("Watch Bonus Ad");var stale=provider.Callback;p.Restart();stale(WorkshopAdResult.Completed);stale(WorkshopAdResult.Completed);yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,WorkshopBooster.Drill),Is.EqualTo(1));
            WorkshopRewardedAds.Provider=null;
        }
        [UnityTest]public IEnumerator RescueAdCancellationKeepsLife_CompletionSweepsOnce_DeclineExpiresFreeChoices()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Rescue();yield return new ExitPlayMode();}
        private static IEnumerator Rescue()
        {
            yield return Fresh(WorkshopExperiments.Challenge.Id,0);var p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            WorkshopAttemptBonuses.Consume(p.ProgressId,p.AttemptId,WorkshopBooster.Broom,"setup");var provider=new DeferredProvider();WorkshopRewardedAds.Provider=provider;
            yield return Overflow(p);yield return null;Click("Watch Bonus Ad");provider.Callback(WorkshopAdResult.Failed);yield return null;Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Click("Watch Bonus Ad");var reward=provider.Callback;reward(WorkshopAdResult.Completed);reward(WorkshopAdResult.Completed);yield return null;
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));Assert.That(p.Rack.Count,Is.Zero);Assert.That(p.ClearedCount,Is.EqualTo(5));Assert.That(WorkshopEconomy.Coins,Is.Zero);
            string old=p.AttemptId;p.Restart();Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,old,WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,WorkshopBooster.Drill),Is.EqualTo(1));
            yield return Overflow(p);yield return null;Click("Cancel Booster");Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
        }
        [UnityTest]public IEnumerator UnusedToolsResumeAtZeroMoves_AndRemainOwnedAfterWinAndBoardChange()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Gifts();yield return new ExitPlayMode();}
        private static IEnumerator Gifts()
        {
            yield return Fresh(WorkshopExperiments.Challenge.Id,0);var p=Object.FindFirstObjectByType<Radio3DPuzzle>();string attempt=p.AttemptId;
            Assert.That(WorkshopRunSave.HasRun(p.ProgressId),Is.True);Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,attempt,WorkshopBooster.Drill),Is.EqualTo(1));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            var car=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(WorkshopAttemptBonuses.Stock(car.ProgressId,car.AttemptId,WorkshopBooster.Drill),Is.EqualTo(1));
            ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.AttemptId,Is.EqualTo(attempt));
            Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,attempt,WorkshopBooster.Drill),Is.EqualTo(1));
            for(int n=0;n<25 && p.State!=Radio3DPuzzle.PuzzleState.Won;n++){Assert.That(p.TryMagnet(t=>true),Is.True);yield return Settle(p);}
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));foreach(WorkshopBooster kind in Enum.GetValues(typeof(WorkshopBooster)))Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,attempt,kind),Is.EqualTo(1));
        }
        [UnityTest]public IEnumerator CrashBeforeEffectRefundsCoins_CompletedAdRestoresEffect_NotAnExtraReward()
        {EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Crash();yield return new ExitPlayMode();}
        private static IEnumerator Crash()
        {
            yield return Fresh("toy-shop-002",300);var p=Object.FindFirstObjectByType<Radio3DPuzzle>();p.PersistAttempt();
            WorkshopBonusJournal.Prepare(p.ProgressId,new WorkshopBonusJournal.Purchase{attempt=p.AttemptId,transaction="crash-before-effect",product=2,payment=1,price=150,actionIndex=0});WorkshopEconomy.SpendCoins(150,"crash-before-effect");Assert.That(WorkshopEconomy.Coins,Is.EqualTo(150));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            WorkshopBonusJournal.Prepare(p.ProgressId,new WorkshopBonusJournal.Purchase{attempt=p.AttemptId,transaction="earned-before-crash",receipt="completed-ad",product=2,payment=2,actionIndex=0});
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));Assert.That(WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,WorkshopBooster.Drill),Is.EqualTo(1));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));
            Click("Drill Booster");yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(6));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(300));
            Click("Drill Booster");yield return null;Click("Use Booster");yield return null;Assert.That(p.CurrentRackCapacity,Is.EqualTo(7));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(150));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.CurrentRackCapacity,Is.EqualTo(7));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(150));
        }
        private sealed class DeferredProvider:IWorkshopRewardedAdProvider
        {public bool IsAvailable=>true;public Action<WorkshopAdResult> Callback;public void Show(string placement,string id,Action<WorkshopAdResult> result){Callback=result;}}
        private static IEnumerator Fresh(string id,int coins)
        {
            WorkshopPolishTests.SetGameView(540,960);PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopRewardedAds.Provider=null;
            var levels=new List<WorkshopLevel>(WorkshopLevels.All);levels.Add(WorkshopExperiments.Challenge);
            foreach(var level in levels){WorkshopRunSave.Clear(level.Id);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(level.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(level.Id));}
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":"+coins+",\"bonusPolicy\":1}");ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=8;
        }
        private static IEnumerator Overflow(Radio3DPuzzle p)
        {foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1"}){Assert.That(p.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True);yield return Settle(p);}}
        private static IEnumerator Settle(Radio3DPuzzle p){float end=Time.realtimeSinceStartup+15;while(p.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(p.IsBusy,Is.False);yield return null;}
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){WorkshopRewardedAds.Provider=null;Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
