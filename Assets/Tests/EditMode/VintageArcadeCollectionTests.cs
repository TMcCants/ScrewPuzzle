using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class VintageArcadeCollectionTests : WorkshopRunTestIsolation
    {
        [Test]public void ArcadeStartsAtNineteen_AndExistingFountainWinnersUnlockIt()
        {
            LevelTestPreferences.Fresh();
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.ToyShop).Count(),Is.EqualTo(12));
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.RetroDiner).Count(),Is.EqualTo(12));
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).First().Number,Is.EqualTo(19));
            Assert.That(WorkshopCollections.IsUnlocked(WorkshopCollections.VintageArcade),Is.False);
            foreach(var level in WorkshopLevels.All.Take(18))WorkshopLevelProgress.Complete(level.Id);
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,18);
            Assert.That(WorkshopLevelProgress.IsUnlocked("vintage-arcade-001"),Is.True);
            Assert.That(WorkshopCollections.Status(WorkshopCollections.ToyShop),Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.RetroDiner),Is.EqualTo("6 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(),Is.EqualTo(12));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.VintageArcade),Is.EqualTo("0 OF 12 LEVELS COMPLETE"));
            WorkshopLevelProgress.Complete("vintage-arcade-001");
            Assert.That(WorkshopCollections.Status(WorkshopCollections.VintageArcade),Is.EqualTo("1 OF 12 LEVELS COMPLETE"));
            Assert.That(ThreeDBoardNavigation.NextScene(ThreeDBoardProgress.Pinball),Is.EqualTo(ThreeDBoardNavigation.ArcadeCabinet));
        }
        [Test]public void ArcadeScore_IsQuietLoopsCleanlyAndDoesNotConsumeGameplayRandomness()
        {
            var original=Random.state;
            var clip=(AudioClip)typeof(WorkshopMusic).GetMethod("ComposeArcade",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            try
            {
                Assert.That(Random.state,Is.EqualTo(original));Assert.That(clip.name,Does.StartWith("Vintage Arcade"));
                Assert.That(clip.length,Is.EqualTo(32).Within(.001f));var samples=new float[clip.samples];clip.GetData(samples,0);
                Assert.That(samples.Max(v=>Mathf.Abs(v)),Is.LessThan(.95f));
                Assert.That(Mathf.Sqrt(samples.Sum(v=>v*v)/samples.Length),Is.GreaterThan(.01f));
                Assert.That(Mathf.Abs(samples[0]-samples[samples.Length-1]),Is.LessThan(.1f));
            }
            finally{Object.DestroyImmediate(clip);}
        }
        [UnityTest]public IEnumerator ThirdCollection_IsVisibleGatedAndNavigableFromHome()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);
            yield return new EnterPlayMode();yield return null;
            float deadline=Time.realtimeSinceStartup+15;
            while(Object.FindFirstObjectByType<WorkshopHomeBootstrap>().IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            LevelTestPreferences.Fresh();Click("Home Play");yield return null;yield return null;
            Assert.That(GameObject.Find("Vintage Arcade Category Art").GetComponent<RawImage>().texture,Is.Not.Null);
            Assert.That(GameObject.Find("Open Vintage Arcade").GetComponentInChildren<Text>().text,Does.Contain("COMPLETE LEVEL 18"));
            Click("Open Vintage Arcade");yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.ArcadeSelector));
            Assert.That(GameObject.Find("Play Pinball Machine").GetComponent<Button>().interactable,Is.False);
            Assert.That(GameObject.Find("Play Radio"),Is.Null);Assert.That(GameObject.Find("Play Retro Toaster"),Is.Null);
            foreach(var level in WorkshopLevels.All.Take(18))WorkshopLevelProgress.Complete(level.Id);
            Click("Footer Backing");yield return null;yield return null;
            Assert.That(GameObject.Find("Open Vintage Arcade").GetComponentInChildren<Text>().text,Does.Contain("0 OF 12"));
            Click("Open Vintage Arcade");yield return null;yield return null;Click("Start Pinball Machine");yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.Pinball));
            ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.ArcadeSelector));
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator MusicFadesBetweenCollectionsAndRespectsPauseAndToggle()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ArcadeSelector);yield return new EnterPlayMode();yield return null;
            bool original=WorkshopMusic.IsEnabled;if(!original)WorkshopMusic.Toggle();
            var music=Object.FindFirstObjectByType<WorkshopMusic>();music.SendMessage("OnApplicationFocus",true);
            yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Vintage Arcade");
            ThreeDBoardNavigation.OpenDiner();yield return null;yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Retro Diner");
            ThreeDBoardNavigation.OpenToyShop();yield return null;yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Toy Shop");
            ThreeDBoardNavigation.OpenArcade();yield return null;yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Vintage Arcade");
            music.SendMessage("OnApplicationPause",true);
            Assert.That(music.GetComponents<AudioSource>().All(s=>s.volume==0),Is.True);
            music.SendMessage("OnApplicationPause",false);yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Vintage Arcade");
            music.SendMessage("OnApplicationFocus",false);Assert.That(music.GetComponents<AudioSource>().All(s=>s.volume==0),Is.True);music.SendMessage("OnApplicationFocus",true);yield return new WaitForSecondsRealtime(1.6f);AssertMusic("Vintage Arcade");
            WorkshopMusic.Toggle();yield return new WaitForSecondsRealtime(1.6f);
            Assert.That(music.GetComponents<AudioSource>().All(s=>s.volume==0),Is.True);
            WorkshopMusic.Toggle();if(!original)WorkshopMusic.Toggle();yield return new ExitPlayMode();
        }
        private static void AssertMusic(string collection)
        {
            var sources=Object.FindFirstObjectByType<WorkshopMusic>().GetComponents<AudioSource>();
            Assert.That(sources.Single(s=>s.clip.name.StartsWith(collection)).volume,Is.GreaterThan(.1f));
            Assert.That(sources.Where(s=>!s.clip.name.StartsWith(collection)).All(s=>s.volume==0),Is.True);
        }
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();var events=EventSystem.current;
            var pointer=new PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<RaycastResult>();events.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty,name+" at "+pointer.position+" in "+Screen.width+"x"+Screen.height+", graphic depth="+button.GetComponent<Image>().depth);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject),name);
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}


