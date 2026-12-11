using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopProfileFrameTests
    {
        private static void Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);
            foreach(var level in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(WorkshopExperiments.Challenge.Id));PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,1);
            PlayerPrefs.DeleteKey(WorkshopProfileFrames.SelectionKey);PlayerPrefs.DeleteKey(WorkshopProfileIcons.SelectionKey);PlayerPrefs.DeleteKey(WorkshopPlayerProfile.NameKey);
        }
        [Test]public void OnlyTealAndGoldAreFree_AndFramesHaveDistinctStableIdsAndColors()
        {
            Fresh();CollectionAssert.AreEqual(new[]{"starter-teal","starter-gold"},WorkshopProfileFrames.All.Where(WorkshopProfileFrames.IsUnlocked).Select(f=>f.Id));
            Assert.That(WorkshopProfileFrames.All.Select(f=>f.Id).Distinct().Count(),Is.EqualTo(9));
            Assert.That(WorkshopProfileFrames.All.Select(f=>f.Color).Distinct().Count(),Is.EqualTo(9));
            Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-teal"));
        }
        [Test]public void IconAndFrameSelectionsAreIndependent_AndLockedFramesCannotReplaceAnOwnedFrame()
        {
            Fresh();Assert.That(WorkshopProfileIcons.Select("starter-car"),Is.True);Assert.That(WorkshopProfileFrames.Select("starter-gold"),Is.True);
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));
            Assert.That(WorkshopProfileIcons.Select("starter-radio"),Is.True);Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-gold"));
            Assert.That(WorkshopProfileFrames.Select("toy-violet"),Is.False);Assert.That(WorkshopProfileFrames.Select("missing"),Is.False);
            Assert.That(PlayerPrefs.GetString(WorkshopProfileFrames.SelectionKey),Is.EqualTo("starter-gold"));
        }
        [Test]public void MilestonesUseUniqueCompletionsPerCollection_NotReplaysOrLabProgress()
        {
            Fresh();PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);WorkshopLevelProgress.Complete(WorkshopExperiments.Challenge.Id);
            Assert.That(WorkshopProfileFrames.All.Count(WorkshopProfileFrames.IsUnlocked),Is.EqualTo(2));
            for(int i=0;i<10;i++)WorkshopLevelProgress.Complete("toy-shop-001");
            Assert.That(WorkshopProfileFrames.IsUnlocked(WorkshopProfileFrames.Find("toy-coral")),Is.True);
            Assert.That(WorkshopProfileFrames.IsUnlocked(WorkshopProfileFrames.Find("toy-violet")),Is.False);
            foreach(var level in WorkshopLevels.All.Where(l=>l.CollectionId==WorkshopCollections.ToyShop))WorkshopLevelProgress.Complete(level.Id);
            Assert.That(WorkshopProfileFrames.IsUnlocked(WorkshopProfileFrames.Find("toy-silver")),Is.True);
            Assert.That(WorkshopProfileFrames.IsUnlocked(WorkshopProfileFrames.Find("diner-mint")),Is.False);
            foreach(var level in WorkshopLevels.All)WorkshopLevelProgress.Complete(level.Id);
            Assert.That(WorkshopProfileFrames.All.All(WorkshopProfileFrames.IsUnlocked),Is.True);
        }
        [Test]public void InvalidOrUnavailableSavedFrameFallsBackWithoutChangingUsernameOrIcon()
        {
            Fresh();WorkshopPlayerProfile.SaveName("Lundyn");WorkshopProfileIcons.Select("starter-car");
            foreach(string id in new[]{"old-frame","diner-ivory"})
            {PlayerPrefs.SetString(WorkshopProfileFrames.SelectionKey,id);Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-teal"));}
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));Assert.That(WorkshopPlayerProfile.Nickname,Is.EqualTo("Lundyn"));
        }
        [UnityTest]public IEnumerator PhoneFrames_RealTapsPreviewLocksMixingAndPersistence()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Flow();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletFrames_RealTapsPreviewLocksMixingAndPersistence()
        {WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Flow();yield return new ExitPlayMode();}
        private static IEnumerator Flow()
        {
            Fresh();ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
            var home=Object.FindFirstObjectByType<WorkshopHomeBootstrap>();float deadline=Time.realtimeSinceStartup+15;
            while(home.IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(home.IsStartupVisible,Is.False);home.ShowHome();yield return null;
            Click("Home Profile Icon");yield return null;GameObject.Find("Nickname Input").GetComponent<InputField>().text="Avery";
            Click("Choose Profile Frame");yield return null;Assert.That(GameObject.Find("Frames Page"),Is.Not.Null);
            foreach(var frame in WorkshopProfileFrames.All)
                Assert.That(GameObject.Find("Frame Preview "+frame.Id).GetComponentInChildren<RawImage>().texture,Is.SameAs(Resources.Load<Texture2D>(WorkshopProfileIcons.Selected.Artwork)));
            Click("Frame Choice starter-gold");yield return null;
            Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-gold"));Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-radio"));
            Click("Frame Choice toy-silver");yield return null;
            Assert.That(GameObject.Find("Page Subtitle").GetComponent<Text>().text,Does.Contain("12 Toy Shop levels"));Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-gold"));
            Click("Frames Back");yield return null;
            Assert.That(GameObject.Find("Nickname Input").GetComponent<InputField>().text,Is.EqualTo("Avery"));Assert.That(WorkshopPlayerProfile.Nickname,Is.Empty);
            Click("Choose Profile Icon");yield return null;Click("Icon Choice starter-car");yield return null;Click("Icons Back");yield return null;
            Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-gold"));
            Click("Save Nickname");yield return null;Click("Settings Home");yield return null;
            Assert.That(GameObject.Find("Home Profile Icon").GetComponent<Image>().color,Is.EqualTo(WorkshopProfileFrames.Find("starter-gold").Color));
            Assert.That(WorkshopPlayerProfile.Nickname,Is.EqualTo("Avery"));
            SceneManager.LoadScene(ThreeDBoardNavigation.Home);yield return null;yield return null;
            Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("starter-gold"));Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));
            WorkshopLevelProgress.Complete("toy-shop-001");Object.FindFirstObjectByType<WorkshopHomeBootstrap>().ShowFramePicker();yield return null;
            Click("Frame Choice toy-coral");yield return null;Assert.That(WorkshopProfileFrames.Selected.Id,Is.EqualTo("toy-coral"));Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));
        }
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
