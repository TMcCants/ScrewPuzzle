using System;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBonusShopTests : WorkshopRunTestIsolation
    {
        [SetUp]public void Fresh(){PlayerPrefs.DeleteKey(WorkshopBonusShop.Key);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":47,\"brooms\":2,\"magnets\":3,\"drills\":4,\"bonusPolicy\":2}");}
        [TearDown]public void Clean(){PlayerPrefs.DeleteKey(WorkshopBonusShop.Key);}
        static void Stock(int broom,int magnet,int drill)
        {Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Broom),Is.EqualTo(broom));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Magnet),Is.EqualTo(magnet));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(drill));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(47));}
        [Test]public void OnePackageAddsFiveOfEachExactlyOnce_RepeatPurchaseAddsAnotherFive()
        {
            string first=WorkshopBonusShop.Begin();Assert.That(WorkshopBonusShop.Complete(first),Is.True);Stock(7,8,9);
            Assert.That(WorkshopBonusShop.Complete(first),Is.True);WorkshopBonusShop.Recover();Stock(7,8,9);
            string next=WorkshopBonusShop.Begin();Assert.That(next,Is.Not.EqualTo(first));
            Assert.That(WorkshopBonusShop.Complete(first),Is.False);Assert.That(WorkshopBonusShop.Complete(next),Is.True);Stock(12,13,14);
        }
        [TestCase(false)][TestCase(true)]public void CancelOrFailureNeverGrantsOrCharges_StaleConfirmationCannotOverride(bool failure)
        {
            string id=WorkshopBonusShop.Begin();Assert.That(failure?WorkshopBonusShop.Fail(id):WorkshopBonusShop.Cancel(id),Is.True);
            Assert.That(WorkshopBonusShop.Complete(id),Is.False);WorkshopBonusShop.Recover();Stock(2,3,4);
            string next=WorkshopBonusShop.Begin();Assert.That(next,Is.Not.EqualTo(id));Assert.That(WorkshopBonusShop.Cancel(id),Is.False);Stock(2,3,4);
        }
        [Test]public void PendingCheckoutSurvivesReloadWithoutGrantingOrDuplicatingOrder()
        {string id=WorkshopBonusShop.Begin();WorkshopBonusShop.Recover();Assert.That(WorkshopBonusShop.Begin(),Is.EqualTo(id));Stock(2,3,4);}
        [Test]public void ApprovedBeforeCrashDeliversAllToolsOnceOnStartup()
        {
            string id=WorkshopBonusShop.Begin();var p=WorkshopBonusShop.Current;p.state=WorkshopBonusShop.State.Approved;
            PlayerPrefs.SetString(WorkshopBonusShop.Key,JsonUtility.ToJson(p));PlayerPrefs.Save();
            WorkshopEconomy.Ensure();WorkshopEconomy.Ensure();Stock(7,8,9);Assert.That(WorkshopBonusShop.Current.state,Is.EqualTo(WorkshopBonusShop.State.Delivered));
        }
        [Test]public void CrashAfterWalletCommitBeforeAcknowledgementDoesNotGrantTwice()
        {
            string id=WorkshopBonusShop.Begin();var p=WorkshopBonusShop.Current;p.state=WorkshopBonusShop.State.Approved;
            PlayerPrefs.SetString(WorkshopBonusShop.Key,JsonUtility.ToJson(p));Assert.That(WorkshopEconomy.GrantBonusPackage(id),Is.True);
            WorkshopBonusShop.Recover();WorkshopBonusShop.Recover();Stock(7,8,9);
        }
        [Test]public void FullInventoryDefersWholePackage_NoPartialDelivery()
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":47,\"brooms\":2147483647,\"magnets\":3,\"drills\":4,\"bonusPolicy\":2}");
            string id=WorkshopBonusShop.Begin();Assert.That(WorkshopBonusShop.Complete(id),Is.False);
            Stock(int.MaxValue,3,4);Assert.That(WorkshopBonusShop.Current.state,Is.EqualTo(WorkshopBonusShop.State.Approved));Assert.That(WorkshopBonusShop.Begin(),Is.EqualTo(id));
        }
        [TestCase(null,false)][TestCase("{}",false)][TestCase("{\"testShopEnabled\":true}",true)]
        [TestCase("{\"testShopEnabled\":true,\"livePurchasesEnabled\":true}",false)]
        public void MissingOrLiveConfigurationNeverEnablesTestPayments(string json,bool expected)
        {Assert.That(WorkshopBonusShop.ConfigurationAllows(json),Is.EqualTo(expected));}
        [TestCase("other",true)][TestCase(WorkshopBonusShop.ProductId,false)]
        public void UnknownOrNonTestPurchaseCannotGrant(string product,bool test)
        {
            var p=new WorkshopBonusShop.Purchase{id=Guid.NewGuid().ToString("N"),product=product,testOnly=test,state=WorkshopBonusShop.State.Approved};
            PlayerPrefs.SetString(WorkshopBonusShop.Key,JsonUtility.ToJson(p));WorkshopBonusShop.Recover();Stock(2,3,4);
        }
    }
}
