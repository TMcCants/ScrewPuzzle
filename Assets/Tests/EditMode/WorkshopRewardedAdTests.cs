using System;
using NUnit.Framework;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopRewardedAdTests
    {
        [Test]public void EarnedRewardIsImmediateAndExactlyOnceEvenBeforeDismissal()
        {
            int count=0;var value=WorkshopAdResult.Unavailable;
            var session=new WorkshopRewardedAdSession(r=>{count++;value=r;});
            session.Reward();Assert.That(count,Is.EqualTo(1));Assert.That(value,Is.EqualTo(WorkshopAdResult.Completed));
            session.Reward();session.Close();session.Close(true);Assert.That(count,Is.EqualTo(1));
        }
        [TestCase(false,WorkshopAdResult.Cancelled)]
        [TestCase(true,WorkshopAdResult.Failed)]
        public void UnfinishedAdNeverAwardsAndIgnoresStaleReward(bool failed,WorkshopAdResult expected)
        {
            int count=0;var value=WorkshopAdResult.Completed;
            var session=new WorkshopRewardedAdSession(r=>{count++;value=r;});
            session.Close(failed);session.Reward();session.Close();
            Assert.That(count,Is.EqualTo(1));Assert.That(value,Is.EqualTo(expected));
        }
        [TestCase(true,false,true)][TestCase(false,false,false)]
        [TestCase(true,true,false)][TestCase(false,true,false)]
        public void ConfigurationCannotEnableLiveAds(bool test,bool live,bool expected)
        {Assert.That(WorkshopGoogleRewardedAds.TestAdsAllowed(test,live),Is.EqualTo(expected));}
        [Test]public void WrapperHandlesUnavailableAndThrownProviderWithoutDuplicateRewards()
        {
            var original=WorkshopRewardedAds.Provider;
            try
            {
                WorkshopRewardedAds.Provider=null;var value=WorkshopAdResult.Completed;
                WorkshopRewardedAds.Show("drill","one",r=>value=r);Assert.That(value,Is.EqualTo(WorkshopAdResult.Unavailable));
                WorkshopRewardedAds.Provider=new ThrowProvider();
                int count=0;WorkshopRewardedAds.Show("magnet","two",r=>{count++;value=r;});
                Assert.That(count,Is.EqualTo(1));Assert.That(value,Is.EqualTo(WorkshopAdResult.Failed));
            }finally{WorkshopRewardedAds.Provider=original;}
        }
        private sealed class ThrowProvider:IWorkshopRewardedAdProvider
        {public bool IsAvailable=>true;public void Show(string placement,string id,Action<WorkshopAdResult> result){throw new InvalidOperationException();}}
    }
}
