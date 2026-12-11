using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBonusRecoveryTests
    {
        private const string Board="toy-shop-002";
        [SetUp]public void Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);
            foreach(var level in WorkshopLevels.All){WorkshopRunSave.Clear(level.Id);PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(level.Id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(level.Id));}
            PlayerPrefs.DeleteKey(WorkshopEconomy.LegacyBackupKey);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":500,\"bonusPolicy\":1}");
        }
        private static WorkshopBonusJournal.Purchase Purchase(int payment=1)=>new WorkshopBonusJournal.Purchase{attempt="a",transaction="transaction",receipt="earned-ad",payment=payment,product=2,price=150,actionIndex=0,inventory=true};
        [Test]public void ChargedButUnappliedPurchaseRefundsExactlyOnce()
        {
            WorkshopBonusJournal.Prepare(Board,Purchase());Assert.That(WorkshopEconomy.SpendCoins(150,"transaction"),Is.True);Assert.That(WorkshopEconomy.Coins,Is.EqualTo(350));
            WorkshopBonusJournal.RecoverCoinPurchases();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(500));WorkshopBonusJournal.RecoverCoinPurchases();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(500));
        }
        [Test]public void NoRefundBeforeDebit_AndSavedEffectIsNotRefunded()
        {
            WorkshopBonusJournal.Prepare(Board,Purchase());WorkshopBonusJournal.RecoverCoinPurchases();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(500));
            WorkshopBonusJournal.Prepare(Board,Purchase());WorkshopEconomy.SpendCoins(150,"transaction");WorkshopRunSave.Write(Board,"layout",new[]{-101},0,"a");
            WorkshopBonusJournal.RecoverCoinPurchases();Assert.That(WorkshopEconomy.Coins,Is.EqualTo(350));
        }
        [Test]public void CompletedAdReturnsOneOwnedTool_UsableAfterRetry()
        {
            WorkshopAttemptBonuses.Begin(Board,"a");WorkshopBonusJournal.Prepare(Board,Purchase(2));
            Assert.That(WorkshopBonusJournal.Recover(Board,"a"),Is.Null);Assert.That(WorkshopBonusJournal.Recover(Board,"a"),Is.Null);
            Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(500));
            WorkshopAttemptBonuses.End(Board,"a");WorkshopAttemptBonuses.Begin(Board,"retry");Assert.That(WorkshopBonusJournal.Recover(Board,"retry"),Is.Null);Assert.That(WorkshopAttemptBonuses.Stock(Board,"retry",WorkshopBooster.Drill),Is.EqualTo(1));
        }
        [Test]public void UsedFreeChoiceWithoutSavedEffectIsRestoredOnce()
        {
            WorkshopAttemptBonuses.Begin(Board,"a");WorkshopAttemptBonuses.GrantOne(Board,"a",WorkshopBooster.Drill,"gift");WorkshopBonusJournal.Prepare(Board,Purchase(0));
            WorkshopAttemptBonuses.Consume(Board,"a",WorkshopBooster.Drill,"transaction");Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Drill),Is.Zero);
            WorkshopBonusJournal.Recover(Board,"a");WorkshopBonusJournal.Recover(Board,"a");Assert.That(WorkshopAttemptBonuses.Stock(Board,"a",WorkshopBooster.Drill),Is.EqualTo(1));
        }
        [Test]public void OldFreeGiftsKeepAllUnusedStock_NoCoinExchange()
        {
            const string old="{\"coins\":60,\"brooms\":2,\"magnets\":3,\"drills\":1,\"gifts\":[\"toy-shop-006\"],\"drillGifts\":[\"toy-shop-006\"]}";
            WorkshopRunSave.Write("toy-shop-006","layout",new int[0],0,"active");PlayerPrefs.SetString(WorkshopEconomy.Key,old);WorkshopEconomy.Ensure();
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(60));Assert.That(PlayerPrefs.GetString(WorkshopEconomy.LegacyBackupKey),Is.EqualTo(old));
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(2));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1));
            WorkshopEconomy.Ensure();Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-006","active",WorkshopBooster.Magnet),Is.EqualTo(3));
            WorkshopAttemptBonuses.End("toy-shop-006","active");Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-006","active",WorkshopBooster.Magnet),Is.EqualTo(3));
        }
    }
}
