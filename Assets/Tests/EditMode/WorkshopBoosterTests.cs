using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBoosterTests
    {
        private static void Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopEconomy.Key);
            foreach(var level in WorkshopLevels.All){PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));WorkshopRunSave.Clear(level.Id);}
            PlayerPrefs.DeleteKey(WorkshopEconomy.LegacyBackupKey);WorkshopRewardedAds.Provider=null;
            foreach(var item in WorkshopLevels.All){PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(item.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(item.Id));}PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(WorkshopExperiments.Challenge.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(WorkshopExperiments.Challenge.Id));
            WorkshopRunSave.Clear(WorkshopExperiments.Challenge.Id);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(WorkshopExperiments.Challenge.Id));
        }
        [Test]public void CoinsCreditExistingWinsOnce_AndFirstClearAndReplayRewardsAreIdempotent()
        {
            Fresh();WorkshopLevelProgress.Complete("toy-shop-001");WorkshopLevelProgress.Complete("toy-shop-002");
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(30));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(30));
            Assert.That(WorkshopEconomy.RewardWin("toy-shop-003","first"),Is.EqualTo(15));
            Assert.That(WorkshopEconomy.RewardWin("toy-shop-003","first"),Is.Zero);
            Assert.That(WorkshopEconomy.RewardWin("toy-shop-003","replay"),Is.EqualTo(3));
            Assert.That(WorkshopEconomy.RewardWin(WorkshopExperiments.Challenge.Id,"lab"),Is.Zero);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(48));
        }
        [Test]public void DifficultBoardGiftsAreScopedOncePerLevel_AndDoNotRepeatOnRetries()
        {
            Fresh();Assert.That(WorkshopEconomy.GrantAttemptGift("toy-shop-001","a",out _),Is.False);
            Assert.That(WorkshopEconomy.GrantAttemptGift("toy-shop-006","a",out _),Is.True);Assert.That(WorkshopEconomy.GrantAttemptGift("toy-shop-006","a",out _),Is.False);
            Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-006","a",WorkshopBooster.Broom),Is.EqualTo(1));
            Assert.That(WorkshopEconomy.GrantAttemptGift("vintage-arcade-001","b",out _),Is.True);Assert.That(WorkshopAttemptBonuses.Stock("vintage-arcade-001","b",WorkshopBooster.Broom),Is.EqualTo(2));
            WorkshopAttemptBonuses.End("toy-shop-006","a");Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-006","a",WorkshopBooster.Broom),Is.EqualTo(2));
            Assert.That(WorkshopEconomy.GrantAttemptGift("toy-shop-006","retry",out _),Is.False);Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-006","retry",WorkshopBooster.Broom),Is.EqualTo(2));
        }
        [Test]public void PurchasesNeverOverdraw_AndRepeatedTransactionsCannotChargeTwice()
        {
            Fresh();Assert.That(WorkshopEconomy.SpendCoins(200,"empty"),Is.False);SeedCoins(300);
            Assert.That(WorkshopEconomy.SpendCoins(200,"buy"),Is.True);Assert.That(WorkshopEconomy.SpendCoins(200,"buy"),Is.True);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
            Assert.That(WorkshopEconomy.SpendCoins(250,"expensive"),Is.False);
            WorkshopEconomy.GrantAttemptGift(WorkshopExperiments.Challenge.Id,"gift",out _);
            for(int n=0;n<2;n++)Assert.That(WorkshopAttemptBonuses.Consume(WorkshopExperiments.Challenge.Id,"gift",WorkshopBooster.Magnet,"use"),Is.True);
            Assert.That(WorkshopAttemptBonuses.Stock(WorkshopExperiments.Challenge.Id,"gift",WorkshopBooster.Magnet),Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(100));
        }
        [UnityTest]public IEnumerator SweepRescue_RealTapResumeWithoutStock_AndAllFortyFiveScrewsStillFinish()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return SweepFlow(false,true);yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator PurchasedSweep_OnlyChargesAfterConfirmation_AndPreservesLife()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return SweepFlow(true,false);yield return new ExitPlayMode();}
        private static IEnumerator SweepFlow(bool buy,bool complete)
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            if(buy)
            {
                Assert.That(ConsumeSetup(WorkshopBooster.Broom,"setup"),Is.True);
                SeedCoins(200);
            }
            yield return Overflow(puzzle);Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(WorkshopRunSave.HasRun(WorkshopExperiments.Challenge.Id),Is.True);yield return null;
            if(buy)Assert.That(GameObject.Find("Use Booster Label").GetComponent<Text>().text,Does.Contain("200 COINS"));
            Click(buy?"Use Booster":"Use Free Bonus");yield return null;Assert.That(puzzle.Rack.Count,Is.Zero);Assert.That(puzzle.ClearedCount,Is.EqualTo(5));
            Assert.That(Stock(WorkshopBooster.Broom),Is.Zero);Assert.That(WorkshopEconomy.Coins,Is.Zero);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(puzzle.TrySweep(t=>{Assert.Fail("Empty sweep must not charge");return true;}),Is.False);
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
            Assert.That(ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id),Is.True);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
            Assert.That(puzzle.RemovedCount,Is.EqualTo(5));Assert.That(puzzle.ClearedCount,Is.EqualTo(5));Assert.That(puzzle.Rack,Is.Empty);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            if(complete)
            {
                for(int i=0;i<30 && puzzle.State!=Radio3DPuzzle.PuzzleState.Won;i++)
                {Assert.That(puzzle.TryMagnet(t=>true),Is.True);yield return Settle(puzzle);}
                Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.ClearedCount,Is.EqualTo(45));Assert.That(puzzle.RemovedCount,Is.EqualTo(45));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(15));
            }
        }
        [UnityTest]public IEnumerator DecliningRescueOrHavingNoSweepAndNoCoinsCostsExactlyOneLife()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return DeclineFlow();yield return new ExitPlayMode();}
        private static IEnumerator DeclineFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();yield return Overflow(puzzle);yield return null;
            Click("Cancel Booster");yield return null;Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            puzzle.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(WorkshopRunSave.HasRun(WorkshopExperiments.Challenge.Id),Is.False);
            Assert.That(puzzle.Retry(),Is.True);Assert.That(Stock(WorkshopBooster.Broom),Is.EqualTo(1));
            Assert.That(ConsumeSetup(WorkshopBooster.Broom,"used-before-second-loss"),Is.True);
            yield return Overflow(puzzle);Click("Cancel Booster");yield return null;
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(3));
        }
        [UnityTest]public IEnumerator MagnetRandomlySelectsTray_PullsBlockedScrews_AndPurchaseResumeNeverRerollsOrRecharges()
        {EditorSceneManager.OpenScene(WorkshopExperiments.Scene);yield return new EnterPlayMode();yield return MagnetFlow();yield return new ExitPlayMode();}
        private static IEnumerator MagnetFlow()
        {
            yield return LoadFresh();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();var input=puzzle.GetComponent<Radio3DInteraction>();
            var blocked=GameObject.Find("Front Relay 2").GetComponent<Radio3DScrew>();Assert.That(blocked.IsAccessible,Is.False);
            Assert.That(puzzle.TryAdd(blocked),Is.False,"Ordinary taps must still respect physical blocking");
            var oldRandom=Random.state;int seed=0;
            for(;seed<100;seed++){Random.InitState(seed);if(Random.Range(0,2)==1)break;}Random.InitState(seed);
            Click("Magnet Booster");yield return Settle(puzzle);Random.state=oldRandom;
            Assert.That(blocked.IsRemoved,Is.True);Assert.That(puzzle.RemovedCount,Is.EqualTo(3));Assert.That(Stock(WorkshopBooster.Magnet),Is.Zero);
            SeedCoins(250);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(250));
            Click("Magnet Booster");yield return null;Assert.That(WorkshopEconomy.Coins,Is.EqualTo(250));Click("Cancel Booster");yield return null;Assert.That(WorkshopEconomy.Coins,Is.EqualTo(250));
            Click("Magnet Booster");yield return null;Click("Use Booster");yield return Settle(puzzle);Assert.That(WorkshopEconomy.Coins,Is.Zero);
            var removed=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsRemoved).Select(s=>s.name).ToArray();
            int count=puzzle.RemovedCount;var run=WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id);var actions=(int[])run.actions.Clone();
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.RemovedCount,Is.EqualTo(count));Assert.That(WorkshopEconomy.Coins,Is.Zero);Assert.That(Stock(WorkshopBooster.Magnet),Is.Zero);
            CollectionAssert.AreEqual(actions,WorkshopRunSave.Read(WorkshopExperiments.Challenge.Id).actions);
            Assert.That(GameObject.Find("Front Relay 2"),Is.Null,"The saved random magnet target must stay removed");
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
        }
        private static int Stock(WorkshopBooster kind){var p=Object.FindFirstObjectByType<Radio3DPuzzle>();return WorkshopAttemptBonuses.Stock(p.ProgressId,p.AttemptId,kind);}
        private static bool ConsumeSetup(WorkshopBooster kind,string token){var p=Object.FindFirstObjectByType<Radio3DPuzzle>();return WorkshopAttemptBonuses.Consume(p.ProgressId,p.AttemptId,kind,token);}
        private static void SeedCoins(int amount)
        {
            WorkshopEconomy.Ensure();string json=PlayerPrefs.GetString(WorkshopEconomy.Key);
            json=System.Text.RegularExpressions.Regex.Replace(json,"\"coins\":\\s*\\d+","\"coins\":"+amount);
            PlayerPrefs.SetString(WorkshopEconomy.Key,json);PlayerPrefs.Save();
        }
        private static IEnumerator LoadFresh()
        {
            WorkshopPolishTests.SetGameView(540,960);Fresh();ThreeDBoardNavigation.OpenLevel(WorkshopExperiments.Challenge.Id);yield return null;yield return null;Time.timeScale=8;
        }
        private static IEnumerator Overflow(Radio3DPuzzle puzzle)
        {
            foreach(string name in new[]{"Front Speaker Panel 1","Front Speaker Panel 2","Left Access Panel 0","Left Access Panel 1","Right Access Panel 1"})
            {Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()),Is.True,name);yield return Settle(puzzle);}
        }
        private static IEnumerator Settle(Radio3DPuzzle puzzle)
        {float deadline=Time.realtimeSinceStartup+15;while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;Assert.That(puzzle.IsBusy,Is.False);yield return null;}
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var events=EventSystem.current;
            var pointer=new PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};
            var hits=new List<RaycastResult>();events.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);
            ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
