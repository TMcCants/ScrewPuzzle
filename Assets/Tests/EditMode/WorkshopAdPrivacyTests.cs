using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAdPrivacyTests
    {
        private GameObject owner;
        [TearDown] public void Cleanup()
        {
            if(owner!=null)Object.DestroyImmediate(owner);
            PlayerPrefs.DeleteKey(WorkshopAdPrivacy.AgeChoiceKey);
        }
        [TestCase(0,false)] [TestCase(1,false)] [TestCase(2,true)] [TestCase(3,false)]
        public void OnlyExplicitAdultAnswerQualifies(int choice,bool adult)
        {
            PlayerPrefs.SetInt(WorkshopAdPrivacy.AgeChoiceKey,choice);
            Assert.That(WorkshopAdPrivacy.AdultConfirmed,Is.EqualTo(adult));
            Assert.That(WorkshopAdPrivacy.CanRequestAds,Is.False,"An age answer alone must never enable live ads before UMP.");
            Assert.That(WorkshopLocalSaveBackup.KnownKeys().ContainsKey(WorkshopAdPrivacy.AgeChoiceKey),Is.False,"Keep the age choice out of cloud saves.");
        }
        [TestCase("Younger Choice")] [TestCase("Skip Age Choice")]
        public void YoungerAndSkipChoicesKeepAdsOff(string button)
        {
            owner=new GameObject("Age question test");
            var privacy=owner.AddComponent<WorkshopAdPrivacy>();
            typeof(WorkshopAdPrivacy).GetMethod("ShowAgeQuestion",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(privacy,null);
            var choice=System.Array.Find(owner.GetComponentsInChildren<Button>(),b=>b.name==button);
            Assert.That(choice,Is.Not.Null);
            choice.onClick.Invoke();
            Assert.That(WorkshopAdPrivacy.AdultConfirmed,Is.False);
            Assert.That(WorkshopAdPrivacy.CanRequestAds,Is.False);
        }
        [Test] public void InvalidOrConflictingConfigurationCannotEnableAds()
        {
            var settings=WorkshopAdSettings.Read();
            Assert.That(settings.ValidLiveUnits,Is.True);
            Assert.That(settings.UsesLiveInventory,Is.False,"Editor checks must never use production inventory.");
            settings.testAdsEnabled=true;Assert.That(settings.Enabled,Is.False);
            settings.testAdsEnabled=false;settings.iosRewardedUnit="ca-app-pub-3940256099942544/1712485313";
            Assert.That(settings.Enabled,Is.False,"Fail closed on missing, sample or foreign production IDs.");
        }
    }
}
