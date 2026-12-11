using System;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAttemptBonusTests
    {
        private const string Board="toy-shop-002";
        [SetUp] public void Fresh()
        {foreach(var l in WorkshopLevels.All){PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(l.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(l.Id));}PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(WorkshopExperiments.Challenge.Id));PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"bonusPolicy\":2}");WorkshopRewardedAds.Provider=null;}
        [Test] public void OneGrantAndOneUseAreIdempotent_AndResumeKeepsUnusedBonuses()
        {
            Assert.That(WorkshopAttemptBonuses.Begin(Board,"a"),Is.True);
            for(int n=0;n<2;n++)Assert.That(WorkshopAttemptBonuses.GrantOne(Board,"a",WorkshopBooster.Broom,"reward"),Is.True);
            Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Broom),Is.EqualTo(1));
            Assert.That(WorkshopAttemptBonuses.Begin(Board,"a"),Is.True);Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Broom),Is.EqualTo(1));
            for(int n=0;n<2;n++)Assert.That(WorkshopAttemptBonuses.Consume(Board,"a",WorkshopBooster.Broom,"use"),Is.True);
            Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Broom),Is.Zero);Assert.That(WorkshopAttemptBonuses.Consume(Board,"a",WorkshopBooster.Broom,"another"),Is.False);
        }
        [Test] public void EndingOrRetryingKeepsStock_AndRejectsStaleAttemptUses()
        {
            WorkshopAttemptBonuses.Begin(Board,"a");foreach(WorkshopBooster kind in Enum.GetValues(typeof(WorkshopBooster)))WorkshopAttemptBonuses.GrantOne(Board,"a",kind,"gift");
            WorkshopAttemptBonuses.End(Board,"a");
            foreach(WorkshopBooster kind in Enum.GetValues(typeof(WorkshopBooster)))Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",kind),Is.EqualTo(1));
            Assert.That(WorkshopAttemptBonuses.GrantOne(Board,"a",WorkshopBooster.Drill,"late-ad"),Is.False);Assert.That(WorkshopAttemptBonuses.Begin(Board,"a"),Is.False);
            WorkshopAttemptBonuses.Begin(Board,"b");Assert.That(WorkshopAttemptBonuses.GrantOne(Board,"a",WorkshopBooster.Broom,"stale"),Is.False);
            Assert.That(WorkshopAttemptBonuses.Stock(Board,"b",WorkshopBooster.Broom),Is.EqualTo(1));
        }
        [Test] public void SwitchingBoardsDoesNotTransferOrDiscardAnUnfinishedAttempt()
        {
            WorkshopAttemptBonuses.Begin(Board,"a");WorkshopAttemptBonuses.GrantOne(Board,"a",WorkshopBooster.Magnet,"gift");WorkshopAttemptBonuses.Begin("toy-shop-003","b");
            Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-003","b",WorkshopBooster.Magnet),Is.EqualTo(1));Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Magnet),Is.EqualTo(1));
            WorkshopAttemptBonuses.Begin(Board,"retry");Assert.That(WorkshopAttemptBonuses.Stock(Board,"retry",WorkshopBooster.Magnet),Is.EqualTo(1));
        }
        [TestCase(WorkshopAdResult.Completed)] [TestCase(WorkshopAdResult.Cancelled)] [TestCase(WorkshopAdResult.Failed)]
        public void AdCallbacksAreTerminalAndDeliveredExactlyOnce(WorkshopAdResult result)
        {
            WorkshopRewardedAds.Provider=new DuplicateProvider(result);int calls=0;
            WorkshopRewardedAds.Show("broom","request",value=>{calls++;Assert.That(value,Is.EqualTo(result));});Assert.That(calls,Is.EqualTo(1));
        }
        [Test] public void MissingProviderDoesNotPretendAnAdWasCompleted()
        {WorkshopRewardedAds.Show("tray","request",value=>Assert.That(value,Is.EqualTo(WorkshopAdResult.Unavailable)));}
        private sealed class DuplicateProvider:IWorkshopRewardedAdProvider
        {
            private readonly WorkshopAdResult result;public DuplicateProvider(WorkshopAdResult value){result=value;}
            public bool IsAvailable=>true;
            public void Show(string placement,string request,Action<WorkshopAdResult> callback){callback(result);callback(WorkshopAdResult.Completed);}
        }
        [TearDown]public void Clean(){WorkshopRewardedAds.Provider=null;}
    }
}
