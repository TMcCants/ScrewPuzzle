using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class ToyPlane3DTests : WorkshopRunTestIsolation
    {
        [UnityTest]
        public IEnumerator Plane_CompletelyDismantles_WithPhoneSizedTargets_AndRestarts()
        {
            WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyPlane);
            yield return new EnterPlayMode(); yield return null;Time.timeScale=12;
            var bootstrap = Object.FindFirstObjectByType<ToyPlane3DPrototypeBootstrap>();
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle = input.GetComponent<Radio3DPuzzle>();
            var screws = input.Radio.GetComponentsInChildren<Radio3DScrew>();
            var renderers = input.Radio.GetComponentsInChildren<Renderer>();
            Assert.That(screws.Length, Is.EqualTo(126));
            Assert.That(puzzle.TotalPlateCount, Is.EqualTo(9));
            foreach (var screw in screws.Where(s => s.name.StartsWith("Nose ")))
                Assert.That(screw.IsAccessible, Is.True, screw.name + " is free when the actual propeller does not obstruct it.");
            foreach (var renderer in renderers)
                Assert.That(renderer.GetComponentInParent<Radio3DPlate>() != null || renderer.GetComponentInParent<Radio3DScrew>() != null,
                    Is.True, renderer.name + " must belong to a removable assembly");
            int move = 0;
            foreach (string name in ToyPlane3DPrototypeBootstrap.Solution)
            {
                var screw = GameObject.Find(name).GetComponent<Radio3DScrew>();int index=System.Array.IndexOf(screws,screw);
                Vector3 normal = screw.transform.localRotation * Vector3.up;
                input.Radio.rotation = Quaternion.FromToRotation(normal, Vector3.back);
                Physics.SyncTransforms();
                Assert.That(input.FrameScrewForHint(screw),Is.True,screw.name);
                Vector2 point = input.View.WorldToScreenPoint(screw.transform.position);
                if (move++ == 0)
                {
                    Assert.That(screw.transform.Find("Head Visual").localScale.x, Is.EqualTo(.2016f).Within(.001f));
                    point = input.View.WorldToScreenPoint(screw.transform.TransformPoint(new Vector3(.18f, 0, 0)));
                }
                Assert.That(input.PickScrew(point), Is.EqualTo(screw), screw.name + ": " + screw.LockReason);
                input.BeginPointer(point); input.EndPointer(point);
                Assert.That(screw.IsRemoved, Is.True, screw.name);
                yield return Wait(puzzle);
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False);
            }
            Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(9));
            Assert.That(renderers.Any(r => r.enabled && r.gameObject.activeInHierarchy), Is.False, "No fixed toy geometry may remain.");
            int seed = bootstrap.Layout.Seed;
            input.ResetExperiment();
            Assert.That(bootstrap.Layout.Seed, Is.EqualTo(seed));
            Assert.That(puzzle.RemovedCount, Is.Zero);
            Assert.That(screws.All(s => !s.IsRemoved && s.gameObject.activeInHierarchy), Is.True);
            Assert.That(input.Radio.GetComponentsInChildren<Radio3DPlate>().Length, Is.EqualTo(9));
        }

        [UnityTest]
        public IEnumerator Restart_DuringRelease_RestoresAllAssemblies()
        {
            WorkshopRunSave.Write("toy-shop-005","legacy-rebuild",new int[0],1144,"legacy");EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyPlane);
            yield return new EnterPlayMode(); yield return null;Time.timeScale=12;
            var bootstrap = Object.FindFirstObjectByType<ToyPlane3DPrototypeBootstrap>();
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle = input.GetComponent<Radio3DPuzzle>();
            var screws = input.Radio.GetComponentsInChildren<Radio3DScrew>();
            for (int i = 0; i < System.Array.FindLastIndex(ToyPlane3DPrototypeBootstrap.Solution,name=>name.StartsWith("Near Wing ")); i++) { Assert.That(puzzle.TryAdd(GameObject.Find(ToyPlane3DPrototypeBootstrap.Solution[i]).GetComponent<Radio3DScrew>()), Is.True); yield return Wait(puzzle); }
            Assert.That(puzzle.TryAdd(GameObject.Find(ToyPlane3DPrototypeBootstrap.Solution[System.Array.FindLastIndex(ToyPlane3DPrototypeBootstrap.Solution,name=>name.StartsWith("Near Wing "))]).GetComponent<Radio3DScrew>()), Is.True);
            var wing = GameObject.Find("Near Wing Assembly").GetComponent<Radio3DPlate>();
            float deadline = Time.realtimeSinceStartup + 8;
            while (!wing.IsAnimating && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(wing.IsAnimating, Is.True);
            input.ResetExperiment(); yield return null;
            Assert.That(wing.IsReleased, Is.False);
            Assert.That(GameObject.Find("Spring 0").GetComponent<Radio3DScrew>().IsAccessible, Is.False);
            Assert.That(puzzle.RemovedCount, Is.Zero);
            Assert.That(puzzle.Trays[0].Color, Is.EqualTo(bootstrap.Layout.Trays[0]));
            Assert.That(puzzle.Trays[1].Color, Is.EqualTo(bootstrap.Layout.Trays[1]));
        }

        public static IEnumerator Wait(Radio3DPuzzle puzzle)
        {
            float deadline = Time.realtimeSinceStartup + 8;
            while (puzzle.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(puzzle.IsBusy, Is.False);
        }
        [UnityTearDown] public IEnumerator LeavePlayMode() { Time.timeScale=1;if (Application.isPlaying) yield return new ExitPlayMode(); }
    }
}
