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
    public sealed class WorkshopProfileIconTests
    {
        private static void Fresh()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);
            foreach(var level in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(WorkshopExperiments.Challenge.Id));
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,1);
            PlayerPrefs.DeleteKey(WorkshopProfileIcons.SelectionKey);PlayerPrefs.DeleteKey(WorkshopPlayerProfile.NameKey);
        }
        [Test]public void FreshProfileHasExactlyTwoStarterIcons_AndLockedSelectionsAreRejected()
        {
            Fresh();Assert.That(WorkshopProfileIcons.All.Count(WorkshopProfileIcons.IsUnlocked),Is.EqualTo(2));
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-radio"));
            Assert.That(WorkshopProfileIcons.Select("starter-car"),Is.True);
            Assert.That(WorkshopProfileIcons.Select("toy-master"),Is.False);
            Assert.That(WorkshopProfileIcons.Select("missing"),Is.False);
            Assert.That(PlayerPrefs.GetString(WorkshopProfileIcons.SelectionKey),Is.EqualTo("starter-car"));
            foreach(var icon in WorkshopProfileIcons.All)Assert.That(Resources.Load<Texture2D>(icon.Artwork),Is.Not.Null,icon.Id);
        }
        [Test]public void ExistingUniqueCollectionCompletionsUnlockMilestones_AndReplaysDoNotCountTwice()
        {
            Fresh();WorkshopLevelProgress.Complete("toy-shop-001");
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("toy-explorer")),Is.True);
            for(int i=0;i<10;i++)WorkshopLevelProgress.Complete("toy-shop-001");
            Assert.That(WorkshopProfileIcons.Completed(WorkshopCollections.ToyShop),Is.EqualTo(1));
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("toy-collector")),Is.False);
            foreach(var level in WorkshopLevels.All.Where(l=>l.Number<=6))WorkshopLevelProgress.Complete(level.Id);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("toy-collector")),Is.True);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("toy-master")),Is.False);
            foreach(var level in WorkshopLevels.All)WorkshopLevelProgress.Complete(level.Id);
            Assert.That(WorkshopProfileIcons.All.All(WorkshopProfileIcons.IsUnlocked),Is.True);
            Assert.That(WorkshopProfileIcons.Select("diner-master"),Is.True);
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("diner-master"));
        }
        [Test]public void ProgressIsCollectionSpecific_AndLabOrUnlockedLevelsDoNotAwardIcons()
        {
            Fresh();PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);WorkshopLevelProgress.Complete(WorkshopExperiments.Challenge.Id);
            Assert.That(WorkshopProfileIcons.All.Count(WorkshopProfileIcons.IsUnlocked),Is.EqualTo(2));
            foreach(var level in WorkshopLevels.All.Where(l=>l.CollectionId==WorkshopCollections.RetroDiner).Take(3))WorkshopLevelProgress.Complete(level.Id);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("diner-regular")),Is.True);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("diner-master")),Is.False);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("toy-explorer")),Is.False);
            Assert.That(WorkshopProfileIcons.IsUnlocked(WorkshopProfileIcons.Find("arcade-explorer")),Is.False);
        }
        [Test]public void UnknownOrLockedSavedIconFallsBackSafely_WithoutChangingOtherProfileData()
        {
            Fresh();WorkshopPlayerProfile.SaveName("Lundyn");
            foreach(string id in new[]{"retired-icon","toy-master"})
            {PlayerPrefs.SetString(WorkshopProfileIcons.SelectionKey,id);Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-radio"));}
            Assert.That(WorkshopPlayerProfile.Nickname,Is.EqualTo("Lundyn"));
        }
        [UnityTest]public IEnumerator PhonePicker_RealTapsLocksDraftAndReload(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Flow();yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator TabletPicker_RealTapsLocksDraftAndReload(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Home);yield return new EnterPlayMode();yield return Flow();yield return new ExitPlayMode();}
        private static IEnumerator Flow()
        {
            Fresh();ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
            var home=Object.FindFirstObjectByType<WorkshopHomeBootstrap>();
            float deadline=Time.realtimeSinceStartup+15;while(home.IsStartupVisible && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(home.IsStartupVisible,Is.False);home.ShowHome();yield return null;
            Click("Home Profile Icon");yield return null;
            Assert.That(GameObject.Find("Nickname Placeholder").GetComponent<Text>().text,Is.EqualTo("Your username"));
            Assert.That(GameObject.Find("Save Nickname").GetComponentInChildren<Text>().text,Is.EqualTo("SAVE"));
            GameObject.Find("Nickname Input").GetComponent<InputField>().text="Lundyn";
            Click("Choose Profile Icon");yield return null;
            Assert.That(GameObject.Find("Icons Page"),Is.Not.Null);
            Click("Icon Choice toy-master");yield return null;
            Assert.That(GameObject.Find("Page Subtitle").GetComponent<Text>().text,Does.Contain("12 Toy Shop levels"));
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-radio"));
            Click("Icon Choice starter-car");yield return null;
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));
            Click("Icons Back");yield return null;
            Assert.That(GameObject.Find("Nickname Input").GetComponent<InputField>().text,Is.EqualTo("Lundyn"));
            Assert.That(WorkshopPlayerProfile.Nickname,Is.Empty,"Picking an icon must not save a nickname draft");
            Click("Save Nickname");yield return null;Click("Settings Home");yield return null;
            Assert.That(WorkshopPlayerProfile.Nickname,Is.EqualTo("Lundyn"));
            Assert.That(GameObject.Find("Home Profile Icon").GetComponentInChildren<RawImage>().texture,Is.SameAs(Resources.Load<Texture2D>("Art/ProfileIcons/Car")));
            SceneManager.LoadScene(ThreeDBoardNavigation.Home);yield return null;yield return null;
            Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("starter-car"));
            WorkshopLevelProgress.Complete("toy-shop-001");Object.FindFirstObjectByType<WorkshopHomeBootstrap>().ShowIconPicker();yield return null;
            Click("Icon Choice toy-explorer");yield return null;Assert.That(WorkshopProfileIcons.Selected.Id,Is.EqualTo("toy-explorer"));
        }
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);
            var events=EventSystem.current;var pointer=new PointerEventData(events){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};
            var hits=new List<RaycastResult>();events.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);
            ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
