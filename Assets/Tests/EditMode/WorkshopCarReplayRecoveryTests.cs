using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
    public class WorkshopCarReplayRecoveryTests:WorkshopRunTestIsolation
    {
        const string Id=WorkshopCarReplay.LevelId;
        [UnityTest]public IEnumerator FinalPhoneHeader(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Header("Phone");yield return new ExitPlayMode();}
        [UnityTest]public IEnumerator FinalTabletHeader(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Header("Tablet");yield return new ExitPlayMode();}
        private static IEnumerator Header(string name)
        {
            yield return null;
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);WorkshopRunSave.Clear(Id);WorkshopCarReplay.Remember(103,"unpaid");
            ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
            Assert.That(GameObject.Find("Car Replay Status").GetComponent<Image>().raycastTarget,Is.False);
            Assert.That(GameObject.Find("Car Replay Progress").GetComponent<Text>().text,Does.Contain("REPLAY 3"));
            WorkshopCarReplayTests.Capture("CarReplayFinalHeader"+name);
        }
        [UnityTest,Timeout(240000)]public IEnumerator OldVariantFourStillResumesAndSolves()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);PlayerPrefs.DeleteKey(WorkshopLives.Key);
            WorkshopRunSave.Write(Id,"old-seed-build",new int[0],4,"old-seed");
            ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;Time.timeScale=12;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();
            Assert.That(p.LayoutSeed,Is.EqualTo(4));Assert.That(GameObject.Find("Near 2").GetComponent<Radio3DScrew>().ColorId,Is.EqualTo(ScrewColorId.Yellow));
            for(int i=0;i<84;i++)
            {
                Assert.That(p.TryAdd(GameObject.Find(ToyCar3DPrototypeBootstrap.Solution[i]).GetComponent<Radio3DScrew>()),Is.True);
                yield return WorkshopArcadeCabinetTests.Settle(p);
                if(i==11)
                {
                    Assert.That(WorkshopRunSave.Read(Id).layoutSeed,Is.EqualTo(4));
                    ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                    Assert.That(p.RemovedCount,Is.EqualTo(12));Assert.That(p.LayoutSeed,Is.EqualTo(4));
                }
            }
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator LosingAndReopeningKeepsVariationAndResetsBonuses()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            yield return LoseAndReopen();yield return new ExitPlayMode();
        }
        // Allocate captured locals after EnterPlayMode's domain reload, not in its iterator.
        private static IEnumerator LoseAndReopen()
        {
            yield return null;
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);PlayerPrefs.DeleteKey(WorkshopLives.Key);
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);
            WorkshopRunSave.Clear(Id);WorkshopCarReplay.Remember(102,"unpaid");
            Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;Time.timeScale=12;
            float deadline=Time.realtimeSinceStartup+10;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            while(input==null && Time.realtimeSinceStartup<deadline){yield return null;input=Object.FindFirstObjectByType<Radio3DInteraction>();}
            Assert.That(input,Is.Not.Null,UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
            var p=input.GetComponent<Radio3DPuzzle>();
            Assert.That(p,Is.Not.Null,"Loaded interaction has a puzzle");Assert.That(input.Radio,Is.Not.Null,"Loaded interaction has a model");
            Assert.That(p.LayoutSeed,Is.EqualTo(202));
            var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible&&!p.HasMatchingTray(s.ColorId)).Take(5).ToArray();
            Assert.That(waiting.Length,Is.EqualTo(5));
            foreach(var s in waiting){Assert.That(p.TryAdd(s),Is.True);yield return WorkshopArcadeCabinetTests.Settle(p);}
            if(p.State==Radio3DPuzzle.PuzzleState.Rescue)p.DeclineRescue();
            Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));Assert.That(WorkshopLives.Count,Is.EqualTo(4));
            Assert.That(p.Retry(),Is.True);Assert.That(p.LayoutSeed,Is.EqualTo(202));Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
            deadline=Time.realtimeSinceStartup+10;p=Object.FindFirstObjectByType<Radio3DPuzzle>();
            while(p==null && Time.realtimeSinceStartup<deadline){yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();}
            Assert.That(p,Is.Not.Null,"Reopened scene: "+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
            Assert.That(p.LayoutSeed,Is.EqualTo(202));Assert.That(p.RemovedCount,Is.Zero);
        }
        [UnityTest]public IEnumerator SelectorShowsVariationMilestonesAndStartsCar()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");
            PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);WorkshopRunSave.Clear(Id);
            WorkshopEconomy.RewardWin(Id,"complete-one",101);WorkshopCarReplay.Remember(101,"complete-one");
            ThreeDBoardNavigation.OpenToyShop();yield return null;yield return null;
            var texts=Object.FindObjectsByType<Text>(FindObjectsSortMode.None);
            Assert.That(texts.Any(t=>t.text.Contains("1 DONE")&&t.text.Contains("2 +8")),Is.True);
            var replay=texts.First(t=>t.text=="REPLAY +8");replay.GetComponentInParent<Button>().onClick.Invoke();yield return null;yield return null;
            var p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.LayoutSeed,Is.EqualTo(202));
            Assert.That(GameObject.Find("Car Replay Progress").GetComponent<Text>().text,Does.Contain("REPLAY 2"));
            yield return new ExitPlayMode();
        }

        [UnityTest]public IEnumerator AllVariationsKeepCampaignScrewMountsAndParts()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));WorkshopRunSave.Clear(Id);
            ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
            var baseline=Mounts();
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);
            foreach(int seed in Enumerable.Range(101,3))
            {
                WorkshopRunSave.Clear(Id);WorkshopCarReplay.Remember(seed,"unpaid");
                ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                CollectionAssert.AreEqual(baseline,Mounts(),"Physical model changed for "+seed);
            }
            yield return new ExitPlayMode();
        }
        private static string[] Mounts()
        {
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>().OrderBy(s=>s.name).Select(s=>s.name+":"+s.transform.localPosition.ToString("F5")+":"+s.transform.localRotation.ToString("F5")+":"+s.transform.localScale.ToString("F5"));
            var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>().OrderBy(p=>p.name).Select(p=>p.name+":"+string.Join(",",p.Fasteners.Select(s=>s.name)));
            return heads.Concat(parts).ToArray();
        }

        [Test]public void RewardSurvivesCacheReloadAndDoesNotDependOnPurchases()
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":1000,\"bonusPolicy\":1}");
            Assert.That(WorkshopEconomy.SpendCoins(200,"broom-before-win"),Is.True);
            Assert.That(WorkshopEconomy.RewardWin(Id,"paid-tool",101),Is.EqualTo(8));
            typeof(WorkshopEconomy).GetField("cached",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).SetValue(null,null);
            Assert.That(WorkshopEconomy.HasCompletedCarReplay(101),Is.True);
            Assert.That(WorkshopEconomy.Coins,Is.EqualTo(808));
            Assert.That(WorkshopEconomy.RewardWin(Id,"paid-tool",101),Is.Zero);
            Assert.That(WorkshopEconomy.RewardWin(Id,"no-tool",101),Is.EqualTo(3));
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}



