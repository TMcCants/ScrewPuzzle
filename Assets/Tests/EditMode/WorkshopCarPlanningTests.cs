using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopCarPlanningTests : WorkshopRunTestIsolation
    {
        [UnityTest] public IEnumerator SurfaceSpacing_NaturalPanels_AndPrematureWheelRemovalNeedsRescue()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return CheckCar();yield return new ExitPlayMode();
        }
        private static IEnumerator CheckCar()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopEconomy.Key);
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-002"));WorkshopRunSave.Clear("toy-shop-002");WorkshopRunSave.Write("toy-shop-002","legacy-rebuild",new int[0],0,"legacy");
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-002"),Is.True);yield return null;yield return null;Time.timeScale=8;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            float deadline=Time.realtimeSinceStartup+10;while(input==null && Time.realtimeSinceStartup<deadline){yield return null;input=Object.FindFirstObjectByType<Radio3DInteraction>();}
            Assert.That(input,Is.Not.Null,UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(input.TotalCount,Is.EqualTo(84));Assert.That(puzzle.TotalPlateCount,Is.EqualTo(13));
            var screws=input.Radio.GetComponentsInChildren<Radio3DScrew>();
            Assert.That(screws.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            Assert.That(screws.Count(s=>s.ColorId==ScrewColorId.Red),Is.EqualTo(15));
            Assert.That(screws.Where(s=>s.name.StartsWith("Near ")).Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5),"All five colors are visible across the near body and wheels");
            foreach(var color in screws.GroupBy(s=>s.ColorId))Assert.That(color.Count()%3,Is.Zero,"Every color must finish whole trays");
            foreach(var plate in input.Radio.GetComponentsInChildren<Radio3DPlate>())
            foreach(var a in plate.Fasteners)foreach(var b in plate.Fasteners)
                if(a!=b && Vector3.Dot(a.transform.up,b.transform.up)>.99f)
                    Assert.That(Vector3.Distance(a.transform.position,b.transform.position),Is.GreaterThan(.25f),a.name+" overlaps "+b.name);
            Assert.That(GameObject.Find("Hood Service 0").GetComponent<Radio3DScrew>().IsAccessible,Is.True);
            Assert.That(GameObject.Find("Rear Deck 0").GetComponent<Radio3DScrew>().IsAccessible,Is.True);
            Assert.That(GameObject.Find("Nose 1").GetComponent<Radio3DScrew>().IsAccessible,Is.False,"Actual hood covers engine service screws");
            Assert.That(GameObject.Find("Rear 1").GetComponent<Radio3DScrew>().IsAccessible,Is.False,"Actual trunk covers rear service screws");
            Assert.That(GameObject.Find("Inner 0").GetComponent<Radio3DScrew>().IsAccessible,Is.False);
            var wheels=screws.Where(s=>s.name.Contains("Wheel")).ToArray();
            Assert.That(wheels.Length,Is.EqualTo(12));Assert.That(wheels.All(s=>s.IsAccessible),Is.True);
            WorkshopAttemptBonuses.GrantOne("toy-shop-002",puzzle.AttemptId,WorkshopBooster.Broom,"test-gift"); // Deterministic owned broom for the rescue offer.
            var balance=WorkshopEconomy.Coins;var broom=WorkshopAttemptBonuses.Stock("toy-shop-002",puzzle.AttemptId,WorkshopBooster.Broom);
            // Exposed matching screws elsewhere provide a safe choice. Taking five waiting-color
            // wheel screws instead uses the whole rack, proving the count is not the only challenge.
            Assert.That(wheels.All(s=>!puzzle.HasMatchingTray(s.ColorId)),Is.True);
            foreach(var screw in wheels.Take(5))
            {
                Assert.That(puzzle.TryAdd(screw),Is.True,screw.LockReason);
                while(puzzle.IsBusy)yield return null;
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));
            Assert.That(puzzle.CanDrill,Is.False);Assert.That(puzzle.RemovedCount,Is.EqualTo(5));
            puzzle.DeclineRescue();Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Lost));
            Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(balance));Assert.That(WorkshopAttemptBonuses.Stock("toy-shop-002",puzzle.AttemptId,WorkshopBooster.Broom),Is.Zero);
            input.ResetExperiment();Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));
            Assert.That(wheels.All(s=>s.IsAccessible&&!s.IsRemoved),Is.True);
        }
        [Test] public void ReplayPalettePreservesFiveDistinctColorsAndLegacyMappings()
        {
            for(int variant=0;variant<6;variant++)
            {
                var mapped=Enumerable.Range(0,5).Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,variant)).ToArray();
                Assert.That(mapped.Distinct().Count(),Is.EqualTo(5));
                Assert.That(mapped[3],Is.EqualTo(ScrewColorId.Green));Assert.That(mapped[4],Is.EqualTo(ScrewColorId.Purple));
            }
        }
        [UnityTest] public IEnumerator LegacyFirstPlayRun_PreservesPaletteOnResume_AndCompletesWithoutTools()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return ReplayCar();yield return new ExitPlayMode();
        }
        private static IEnumerator ReplayCar()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,19);
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-002"));PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear("toy-shop-002");WorkshopRunSave.Write("toy-shop-002","legacy-rebuild",new int[0],0,"legacy");
            PlayerPrefs.SetInt("ScrewPuzzle.ReplayVariant.v1.toy-shop-002",0);
            ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;Time.timeScale=8;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            Assert.That(input.Radio.GetComponentsInChildren<Radio3DScrew>().Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            for(int n=0;n<ToyCar3DPrototypeBootstrap.Solution.Length;n++)
            {
                var screw=GameObject.Find(ToyCar3DPrototypeBootstrap.Solution[n]).GetComponent<Radio3DScrew>();
                Assert.That(puzzle.TryAdd(screw),Is.True,screw.name+": "+screw.LockReason);while(puzzle.IsBusy)yield return null;
                Assert.That(puzzle.Rack.Count,Is.LessThan(5));
                if(n==11)
                {
                    int seed=WorkshopRunSave.Read("toy-shop-002").layoutSeed;Assert.That(seed,Is.EqualTo(0));
                    var colors=input.Radio.GetComponentsInChildren<Radio3DScrew>().ToDictionary(s=>s.name,s=>s.ColorId);
                    ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(12));Assert.That(WorkshopRunSave.Read("toy-shop-002").layoutSeed,Is.EqualTo(seed));
                    foreach(var head in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(head.ColorId,Is.EqualTo(colors[head.name]));
                }
            }
            Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(13));
            Assert.That(puzzle.Trays[2].IsOpen||puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
        }
        [UnityTearDown] public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}


