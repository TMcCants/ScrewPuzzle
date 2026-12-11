using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopBoosterQuantityTests:WorkshopRunTestIsolation
    {
        [UnityTest]public IEnumerator CountsReflectFreeUses_ImmediatePurchases_ResumeAndDrillLimit()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return Check();yield return new ExitPlayMode();
        }
        private static IEnumerator Check()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);PlayerPrefs.DeleteKey(WorkshopLives.Key);string id=WorkshopExperiments.Challenge.Id;WorkshopRunSave.Clear(id);PlayerPrefs.DeleteKey(WorkshopAttemptBonuses.Key(id));PlayerPrefs.DeleteKey(WorkshopBonusJournal.Key(id));PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":1000,\"bonusPolicy\":1}");PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            Assert.That(ThreeDBoardNavigation.OpenLevel(id),Is.True);yield return null;yield return null;Time.timeScale=12;
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle,Is.Not.Null);
            foreach(string tool in new[]{"Broom","Magnet","Drill"})Assert.That(Label(tool),Is.EqualTo("1"));
            Click("Drill Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));Assert.That(Label("Drill"),Is.EqualTo("0"));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(1000));
            Click("Magnet Booster");while(puzzle.IsBusy)yield return null;yield return null;Assert.That(Label("Magnet"),Is.EqualTo("0"));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(1000));
            var waiting=Object.FindObjectsByType<Radio3DScrew>(FindObjectsSortMode.None).First(s=>s.IsAccessible && !s.IsRemoved && !puzzle.HasMatchingTray(s.ColorId));Assert.That(puzzle.TryAdd(waiting),Is.True);while(puzzle.IsBusy)yield return null;
            Click("Broom Booster");while(puzzle.IsBusy)yield return null;yield return null;Assert.That(puzzle.Rack.Count,Is.Zero);Assert.That(Label("Broom"),Is.EqualTo("0"));
            for(int capacity=7;capacity<=9;capacity++)
            {
                Click("Drill Booster");yield return null;Assert.That(Label("Drill"),Is.EqualTo("0"));Assert.That(GameObject.Find("Use Booster Label").GetComponent<Text>().text,Does.StartWith("150 COINS"));
                Click("Use Booster");yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(capacity));Assert.That(Label("Drill"),Is.EqualTo("0"));
            }
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(550));Assert.That(GameObject.Find("Drill Booster").GetComponent<Button>().interactable,Is.False);Assert.That(Label("Drill"),Is.EqualTo("0"),"The limit must not replace inventory with a price or MAX.");
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(9));foreach(string tool in new[]{"Broom","Magnet","Drill"})Assert.That(Label(tool),Is.EqualTo("0"));
            puzzle.Restart();yield return null;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));foreach(string tool in new[]{"Broom","Magnet","Drill"})Assert.That(Label(tool),Is.EqualTo("0"));
        }
        private static string Label(string tool){var target=GameObject.Find(tool+" Stock");Assert.That(target,Is.Not.Null,tool+" quantity label in "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);var text=target.GetComponent<Text>();Assert.That(text,Is.Not.Null,tool+" label needs Text");return text.text;}
        private static void Click(string name){var button=GameObject.Find(name).GetComponent<Button>();Assert.That(button.interactable,Is.True,name);button.onClick.Invoke();}
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
