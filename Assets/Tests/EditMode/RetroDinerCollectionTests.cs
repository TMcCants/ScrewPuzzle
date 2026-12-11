using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public class RetroDinerCollectionTests : WorkshopRunTestIsolation
    {
        [Test] public void CollectionCounts_KeepToyShopSeparate_AndPreserveItsTwelveIds()
        {
            LevelTestPreferences.Fresh();
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.ToyShop).Count(),Is.EqualTo(12));
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.RetroDiner).First().Id,Is.EqualTo("retro-diner-001"));
            foreach(var level in WorkshopCollections.Levels(WorkshopCollections.ToyShop))WorkshopLevelProgress.Complete(level.Id);
            Assert.That(ThreeDBoardProgress.CollectionStatus,Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("0 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-001");
            Assert.That(ThreeDBoardProgress.CollectionStatus,Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("1 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-002");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("2 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-003");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("3 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-004");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("4 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-005");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("5 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("retro-diner-006");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("6 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.IsDinerScene(ThreeDBoardNavigation.MilkshakeMixer),Is.True);
        }
        [Test] public void DinerScore_IsDistinct_Quiet_AndHasNoClippingOrLoopJump()
        {
            var clip=(AudioClip)typeof(WorkshopMusic).GetMethod("ComposeDiner",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            try
            {
                Assert.That(clip.name,Does.StartWith("Retro Diner"));Assert.That(clip.length,Is.EqualTo(32).Within(.001f));
                var samples=new float[clip.samples];clip.GetData(samples,0);
                Assert.That(samples.Max(v=>Mathf.Abs(v)),Is.LessThan(.95f));
                Assert.That(Mathf.Sqrt(samples.Sum(v=>v*v)/samples.Length),Is.GreaterThan(.01f));
                Assert.That(Mathf.Abs(samples[0]-samples[samples.Length-1]),Is.LessThan(.1f));
            }
            finally{Object.DestroyImmediate(clip);}
        }
        [UnityTest] public IEnumerator Collections_GateLevelThirteen_ReturnToCorrectCollection_AndFadeMusic()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
            yield return new EnterPlayMode();yield return null;
            float deadline=Time.realtimeSinceStartup+15;
            while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            LevelTestPreferences.Fresh();Click("Home Play");
            Assert.That(GameObject.Find("Retro Diner Category Art").GetComponent<RawImage>().texture,Is.Not.Null);
            Assert.That(GameObject.Find("Open Retro Diner").GetComponentInChildren<Text>().text,Does.Contain("COMPLETE LEVEL 12"));
            Click("Open Retro Diner");yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.DinerSelector));
            Assert.That(GameObject.Find("Play Radio"),Is.Null);
            Assert.That(GameObject.Find("Play Retro Toaster").GetComponent<Button>().interactable,Is.False);
            Click("Footer Backing");yield return null;yield return null;Click("Open Toy Shop");yield return null;yield return null;
            Assert.That(Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Count(b=>b.name.StartsWith("Play ")),Is.EqualTo(12));
            Assert.That(GameObject.Find("Play Retro Toaster"),Is.Null);
            foreach(var level in WorkshopCollections.Levels(WorkshopCollections.ToyShop))WorkshopLevelProgress.Complete(level.Id);
            ThreeDBoardNavigation.OpenDiner();yield return null;yield return null;
            Assert.That(GameObject.Find("Play Retro Toaster").GetComponent<Button>().interactable,Is.True);
            Click("Play Retro Toaster");yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.Toaster));
            bool originalMusic=WorkshopMusic.IsEnabled;if(!originalMusic)WorkshopMusic.Toggle();
            yield return new WaitForSecondsRealtime(1.6f);
            AssertMusic(true);
            var music=Object.FindFirstObjectByType<WorkshopMusic>();
            music.SendMessage("OnApplicationPause",true);
            Assert.That(music.GetComponents<AudioSource>().All(s=>s.volume==0),Is.True);
            music.SendMessage("OnApplicationPause",false);yield return new WaitForSecondsRealtime(1.6f);AssertMusic(true);
            WorkshopMusic.Toggle();yield return new WaitForSecondsRealtime(1.6f);
            Assert.That(music.GetComponents<AudioSource>().All(s=>s.volume==0),Is.True);
            WorkshopMusic.Toggle();yield return new WaitForSecondsRealtime(1.6f);
            ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.DinerSelector));
            ThreeDBoardNavigation.OpenToyShop();yield return null;yield return null;yield return new WaitForSecondsRealtime(1.6f);
            AssertMusic(false);if(!originalMusic)WorkshopMusic.Toggle();
            yield return new ExitPlayMode();
        }
        private static void AssertMusic(bool diner)
        {
            var sources=Object.FindFirstObjectByType<WorkshopMusic>().GetComponents<AudioSource>();Assert.That(sources.Length,Is.EqualTo(2));
            var dinerSource=sources.Single(s=>s.clip.name.StartsWith("Retro Diner"));var toySource=sources.Single(s=>s.clip.name.StartsWith("Toy Shop"));
            Assert.That(dinerSource.loop,Is.True);Assert.That(diner?dinerSource.volume:toySource.volume,Is.GreaterThan(.1f));
            Assert.That(diner?toySource.volume:dinerSource.volume,Is.EqualTo(0));
        }
        private static void Click(string name)=>GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        [UnityTearDown] public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}
