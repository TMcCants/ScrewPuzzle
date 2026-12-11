using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ScrewPuzzle.Tests
{
    internal static class LevelTestPreferences
    {
        public static IEnumerable<string> IntKeys()
        {
            yield return WorkshopLevelProgress.MigrationKey;yield return WorkshopLevelProgress.UnlockKey;
            yield return WorkshopLevelProgress.UniqueToysKey;
            for(int number=7;number<=12;number++)yield return WorkshopLevelProgress.CompletionKey("toy-shop-"+number.ToString("000"));
            foreach(var level in WorkshopLevels.All)
            {
                yield return WorkshopLevelProgress.CompletionKey(level.Id);
                yield return "ScrewPuzzle.Workshop3D.Completed.v1."+level.BoardId;
                yield return "ScrewPuzzle.ReplayVariant.v1."+level.Id;
                yield return "ScrewPuzzle.ReplayVariant.v1."+level.BoardId;
            }
        }
        public static IEnumerable<string> StringKeys()
        {
            yield return WorkshopProgressionPaths.Key;
            yield return WorkshopCarReplay.SelectionKey;
            yield return WorkshopLevels.SelectedKey;yield return WorkshopLevelProgress.LastLevelKey;
            yield return "ScrewPuzzle.Player.LastRun.v1";
            for(int number=7;number<=12;number++)yield return WorkshopLevelProgress.RunKey("toy-shop-"+number.ToString("000"));
            foreach(var level in WorkshopLevels.All)
            {
                yield return WorkshopLevelProgress.RunKey(level.Id);
                yield return "ScrewPuzzle.Workshop3D.Run.v1."+level.BoardId;
            }
        }
        public static void Fresh()
        {
            foreach(string key in IntKeys())PlayerPrefs.DeleteKey(key);
            foreach(string key in StringKeys())PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }

    public class WorkshopLevelTests
    {
        private Dictionary<string,int?> integers;
        private Dictionary<string,string> strings;
        [SetUp]public void SaveAndReset()
        {
            integers=LevelTestPreferences.IntKeys().Distinct().ToDictionary(key=>key,key=>PlayerPrefs.HasKey(key)?(int?)PlayerPrefs.GetInt(key):null);
            strings=LevelTestPreferences.StringKeys().Concat(new[]{WorkshopLives.Key}).Distinct()
                .ToDictionary(key=>key,key=>PlayerPrefs.HasKey(key)?PlayerPrefs.GetString(key):null);
            LevelTestPreferences.Fresh();PlayerPrefs.DeleteKey(WorkshopLives.Key);
        }
        [TearDown]public void Restore()
        {
            foreach(var entry in integers){if(entry.Value.HasValue)PlayerPrefs.SetInt(entry.Key,entry.Value.Value);else PlayerPrefs.DeleteKey(entry.Key);}
            foreach(var entry in strings){if(entry.Value==null)PlayerPrefs.DeleteKey(entry.Key);else PlayerPrefs.SetString(entry.Key,entry.Value);}
            PlayerPrefs.Save();
        }
        [Test]public void FreshPlayer_StartsAtRadio_AndCompletionUnlocksExactlyTheNextLevel()
        {
            Assert.That(WorkshopLevels.All.Count,Is.EqualTo(60));
            CollectionAssert.AreEqual(WorkshopPlayerProfile.Boards,WorkshopLevels.All.Take(6).Select(level=>level.BoardId));
            Assert.That(WorkshopLevels.All[0].Scene,Is.EqualTo(ThreeDBoardNavigation.Radio));
            for(int i=0;i<WorkshopLevels.All.Count;i++)Assert.That(WorkshopLevelProgress.IsUnlocked(WorkshopLevels.All[i].Id),Is.EqualTo(i==0));
            WorkshopLevelProgress.Complete("toy-shop-001");WorkshopLevelProgress.Complete("toy-shop-001");
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(1));
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-002"),Is.True);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-003"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Id,Is.EqualTo("toy-shop-002"));
            Assert.That(WorkshopLevels.Next("toy-shop-006").Id,Is.EqualTo("toy-shop-013"));
            Assert.That(WorkshopLevels.Next("toy-shop-013").Id,Is.EqualTo("toy-shop-014"));
            Assert.That(WorkshopLevels.Next("toy-shop-014").Id,Is.EqualTo("toy-shop-015"));
            Assert.That(WorkshopLevels.Next("toy-shop-015").Id,Is.EqualTo("toy-shop-016"));
            Assert.That(WorkshopLevels.Next("toy-shop-016").Id,Is.EqualTo("toy-shop-017"));
            Assert.That(WorkshopLevels.Next("toy-shop-017").Id,Is.EqualTo("toy-shop-018"));
            Assert.That(WorkshopLevels.Next("toy-shop-018").Id,Is.EqualTo("retro-diner-001"));
            Assert.That(WorkshopLevels.Next("retro-diner-001").Id,Is.EqualTo("retro-diner-002"));
            Assert.That(WorkshopLevels.Next("retro-diner-002").Id,Is.EqualTo("retro-diner-003"));
            Assert.That(WorkshopLevels.Next("retro-diner-003").Id,Is.EqualTo("retro-diner-004"));
            Assert.That(WorkshopLevels.Next("retro-diner-004").Id,Is.EqualTo("retro-diner-005"));
            Assert.That(WorkshopLevels.Next("retro-diner-005").Id,Is.EqualTo("retro-diner-006"));
            Assert.That(WorkshopLevels.Next("retro-diner-006").Id,Is.EqualTo("retro-diner-007"));
            Assert.That(WorkshopLevels.Next("vintage-arcade-001").Id,Is.EqualTo("vintage-arcade-002"));Assert.That(WorkshopLevels.Next("vintage-arcade-002").Id,Is.EqualTo("vintage-arcade-003"));
        }
        [Test]public void SavedRuns_AreScopedByStableLevelId_AndClearingOneDoesNotTouchAnother()
        {
            WorkshopRunSave.Write("toy-shop-001","same-model",new[]{0,1},17,"one");
            WorkshopRunSave.Write("toy-shop-007","same-model",new[]{2},29,"seven");
            Assert.That(WorkshopRunSave.Key(ThreeDBoardProgress.Radio),Is.EqualTo(WorkshopRunSave.Key("toy-shop-001")));
            Assert.That(WorkshopRunSave.Key("toy-shop-001"),Is.Not.EqualTo(WorkshopRunSave.Key("toy-shop-007")));
            Assert.That(WorkshopRunSave.Read("toy-shop-001").layoutSeed,Is.EqualTo(17));
            Assert.That(WorkshopRunSave.Read("toy-shop-007").levelId,Is.EqualTo("toy-shop-007"));
            WorkshopRunSave.Clear("toy-shop-001");
            Assert.That(WorkshopRunSave.HasRun("toy-shop-007"),Is.True);
            WorkshopRunSave.Write("toy-shop-001","same-model",new[]{0});
            PlayerPrefs.SetString(WorkshopRunSave.Key("toy-shop-007"),PlayerPrefs.GetString(WorkshopRunSave.Key("toy-shop-001")));
            Assert.That(WorkshopRunSave.Read("toy-shop-007"),Is.Null,"A payload for another level must not be resumed.");
            Assert.That(WorkshopRunSave.HasRun("toy-shop-001"),Is.True);
        }
        [Test]public void ExistingWinsAndRuns_MigrateWithoutLosingSeedsAttemptsOrLives()
        {
            PlayerPrefs.SetInt("ScrewPuzzle.Workshop3D.Completed.v1.radio",1);
            PlayerPrefs.SetInt("ScrewPuzzle.Workshop3D.Completed.v1.toy-train",1);
            PlayerPrefs.SetString("ScrewPuzzle.Workshop3D.Run.v1.toy-car",JsonUtility.ToJson(new WorkshopRunSave.Run
                {signature="approved-car",actions=new[]{0,1},layoutSeed=123,attemptId="existing-attempt"}));
            PlayerPrefs.SetString("ScrewPuzzle.Player.LastRun.v1",ThreeDBoardProgress.ToyCar);
            PlayerPrefs.SetInt("ScrewPuzzle.ReplayVariant.v1.radio",2);
            WorkshopLives.RecordLoss("migration-life",null);
            string lives=PlayerPrefs.GetString(WorkshopLives.Key);
            WorkshopLevelProgress.EnsureMigrated();
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.True);
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-004"),Is.True);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-005"),Is.True);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-006"),Is.False);
            var run=WorkshopRunSave.Read("toy-shop-002");
            CollectionAssert.AreEqual(new[]{0,1},run.actions);
            Assert.That(run.layoutSeed,Is.EqualTo(123));Assert.That(run.attemptId,Is.EqualTo("existing-attempt"));
            Assert.That(run.levelId,Is.EqualTo("toy-shop-002"));
            Assert.That(WorkshopLevelProgress.ContinueLevel.Id,Is.EqualTo("toy-shop-002"));
            Assert.That(PlayerPrefs.GetInt("ScrewPuzzle.ReplayVariant.v1.toy-shop-001"),Is.EqualTo(2));
            Assert.That(PlayerPrefs.GetString(WorkshopLives.Key),Is.EqualTo(lives));
        }
        [Test]public void Migration_IsOneTime_DoesNotOverwriteNewProgress_OrResurrectAClearedRun()
        {
            PlayerPrefs.SetString("ScrewPuzzle.Workshop3D.Run.v1.toy-car",JsonUtility.ToJson(new WorkshopRunSave.Run{signature="old",actions=new[]{0}}));
            PlayerPrefs.SetString(WorkshopLevelProgress.RunKey("toy-shop-002"),JsonUtility.ToJson(new WorkshopRunSave.Run{signature="new",actions=new[]{0,1},levelId="toy-shop-002"}));
            WorkshopLevelProgress.EnsureMigrated();
            Assert.That(WorkshopRunSave.Read("toy-shop-002").signature,Is.EqualTo("new"));
            WorkshopRunSave.Clear("toy-shop-002");WorkshopLevelProgress.EnsureMigrated();
            Assert.That(WorkshopRunSave.HasRun("toy-shop-002"),Is.False);
            Assert.That(PlayerPrefs.HasKey("ScrewPuzzle.Workshop3D.Run.v1.toy-car"),Is.True,"Original data is retained as a migration fallback, never re-imported.");
        }
        [Test]public void MalformedLegacyRuns_DoNotCrashMigrationOrUnlockLaterLevels()
        {
            PlayerPrefs.SetString("ScrewPuzzle.Workshop3D.Run.v1.gumball","not json");
            Assert.DoesNotThrow(WorkshopLevelProgress.EnsureMigrated);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-006"),Is.False);
            Assert.That(WorkshopLevelProgress.ContinueLevel,Is.Null);
        }
    }

    public class WorkshopLevelFlowTests
    {
        private static void FreshProgression(){LevelTestPreferences.Fresh();PlayerPrefs.DeleteKey(WorkshopLives.Key);}
        private static IEnumerator Settle(Radio3DPuzzle puzzle)
        {
            float deadline=Time.realtimeSinceStartup+8;
            while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(puzzle.IsBusy,Is.False);
        }
        [UnityTest]public IEnumerator NewPlayer_UnlocksLevelTwoByWinningRadio_AndCanReplayLevelOne()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode();yield return null;yield return null;
            FreshProgression();ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
            Assert.That(GameObject.Find("Play Radio").GetComponent<Button>().interactable,Is.True);
            Assert.That(GameObject.Find("Play Toy Car").GetComponent<Button>().interactable,Is.False);
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-002"),Is.False);
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.Selector));
            GameObject.Find("Play Radio").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(puzzle.TryAdd(GameObject.Find("Front 0").GetComponent<Radio3DScrew>()),Is.True);yield return Settle(puzzle);
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
            Assert.That(GameObject.Find("Home Continue").GetComponentInChildren<Text>().text,Does.Contain("RESUME  •  LEVEL 1"));
            WorkshopPlayerProfile.Continue();yield return null;yield return null;
            input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            for(int move=1;move<input.TotalCount;move++)
            {var screw=input.FindHint();Assert.That(screw,Is.Not.Null);Assert.That(puzzle.TryAdd(screw),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-002"),Is.True);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-003"),Is.False);
            Assert.That(WorkshopRunSave.HasRun("toy-shop-001"),Is.False);
            GameObject.Find("Next Toy").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.ToyCar));
            ThreeDBoardNavigation.OpenSelector();yield return null;yield return null;
            Assert.That(GameObject.Find("Play Toy Car").GetComponent<Button>().interactable,Is.True);
            Assert.That(GameObject.Find("Play Toy Robot").GetComponent<Button>().interactable,Is.False);
            GameObject.Find("Play Radio").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.True);
            Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator PerLevelRuns_SurvivePlaySessionRestart_AndResetOnlyTheCurrentLevel()
        {
            FreshProgression();
            WorkshopLevelProgress.Complete("toy-shop-001");
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyCar);
            yield return new EnterPlayMode();yield return null;
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(puzzle.TryAdd(GameObject.Find("Near 0").GetComponent<Radio3DScrew>()),Is.True);yield return Settle(puzzle);
            UnityEditor.SessionState.SetString("LevelProgressionTest.Attempt",WorkshopRunSave.Read("toy-shop-002").attemptId);
            yield return new ExitPlayMode();
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyCar);
            yield return new EnterPlayMode();yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            Assert.That(WorkshopRunSave.Read("toy-shop-002").attemptId,Is.EqualTo(UnityEditor.SessionState.GetString("LevelProgressionTest.Attempt","")));
            ThreeDBoardNavigation.OpenRadio();yield return null;yield return null;
            var radio=Object.FindFirstObjectByType<Radio3DPuzzle>();
            Assert.That(radio.TryAdd(GameObject.Find("Front 0").GetComponent<Radio3DScrew>()),Is.True);yield return Settle(radio);
            Assert.That(WorkshopLevelProgress.ContinueLevel.Id,Is.EqualTo("toy-shop-001"));
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-002"),Is.True);yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            Assert.That(input.GetComponent<Radio3DPuzzle>().RemovedCount,Is.EqualTo(1));
            input.ResetExperiment();
            Assert.That(WorkshopRunSave.HasRun("toy-shop-002"),Is.False);
            Assert.That(WorkshopRunSave.HasRun("toy-shop-001"),Is.True);
            Assert.That(WorkshopLevelProgress.IsCompleted("toy-shop-001"),Is.True);
            yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator ExistingCompletedSix_UnlockLevelSevenWithoutReplaying()
        {
            FreshProgression();
            foreach(var level in WorkshopLevels.All)PlayerPrefs.SetInt("ScrewPuzzle.Workshop3D.Completed.v1."+level.BoardId,1);
            WorkshopLevelProgress.EnsureMigrated();
            Assert.That(WorkshopLevelProgress.CompletedCount,Is.EqualTo(6));
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Gumball);
            yield return new EnterPlayMode();yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            for(int i=0;i<input.TotalCount;i++){var screw=input.FindHint();Assert.That(screw,Is.Not.Null);Assert.That(puzzle.TryAdd(screw),Is.True);yield return Settle(puzzle);}
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(GameObject.Find("Next Toy").GetComponentInChildren<Text>().text,Is.EqualTo("NEXT LEVEL  →"));
            GameObject.Find("Next Toy").GetComponent<Button>().onClick.Invoke();yield return null;yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.JackInTheBox));
            Assert.That(WorkshopLevels.ResolveForBoard(ThreeDBoardProgress.JackInTheBox).Number,Is.EqualTo(7));
            for(int i=0;i<7;i++)Assert.That(WorkshopLevelProgress.IsUnlocked(WorkshopLevels.All[i].Id),Is.True);
            Assert.That(WorkshopLevelProgress.IsUnlocked("toy-shop-008"),Is.False);
            Assert.That(WorkshopLevelProgress.NextPlayable.Id,Is.EqualTo("toy-shop-013"));
            yield return new ExitPlayMode();
        }
        [UnityTearDown]public IEnumerator Leave()
        {
            if(Application.isPlaying)yield return new ExitPlayMode();
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,WorkshopLevels.All.Count);
        }
    }
}





