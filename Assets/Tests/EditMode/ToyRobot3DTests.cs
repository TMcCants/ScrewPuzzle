using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class ToyRobot3DTests : WorkshopRunTestIsolation
    {
        [UnityTest]
        public IEnumerator LegacyRobot_AllFacesAndInnerLayer_ClearWithFreeTrays_AndRestart()
        {
            WorkshopRunSave.Write("toy-shop-003","legacy-rebuild",new int[0],0,"legacy");EditorSceneManager.OpenScene(ThreeDBoardNavigation.Selector);
            yield return new EnterPlayMode();
            yield return null;
            GameObject.Find("Play Toy Robot").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;
            yield return null;
            PlayerPrefs.DeleteKey(ThreeDBoardProgress.Key(ThreeDBoardProgress.ToyRobot));
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle = input.GetComponent<Radio3DPuzzle>();
            var motor = GameObject.Find("Inner Motor");
            var processor = GameObject.Find("Core Processor");
            var head = GameObject.Find("Head Details");
            var limbs = GameObject.Find("Left Limb Details");
            Assert.That(head.transform.parent.name, Is.EqualTo("Head Service Assembly"));
            Assert.That(limbs.transform.parent.name, Is.EqualTo("Left Assembly"));
            var backdrop = GameObject.Find("Robot Workshop Background");
            Assert.That(backdrop, Is.Not.Null);
            Assert.That(backdrop.GetComponent<Collider>(), Is.Null);
            Assert.That(backdrop.GetComponent<Renderer>().sharedMaterial.mainTexture, Is.Not.Null);
            Assert.That(backdrop.GetComponent<Renderer>().sharedMaterial.shader.isSupported, Is.True);
            Assert.That(motor.transform.parent.name, Is.EqualTo("Inner Assembly"));
            Assert.That(processor.transform.parent.name, Is.EqualTo("Core Assembly"));
            Assert.That(Object.FindFirstObjectByType<ToyRobot3DPrototypeBootstrap>(), Is.Not.Null);
            Assert.That(input.TotalCount, Is.EqualTo(90));
            Quaternion initial = input.Radio.localRotation;
            var inner = GameObject.Find("Inner 0").GetComponent<Radio3DScrew>();
            var core = GameObject.Find("Core 0").GetComponent<Radio3DScrew>();
            Assert.That(puzzle.TryAdd(core), Is.False);
            var nose = GameObject.Find("Right 0").GetComponent<Radio3DScrew>();
            Vector3 noseScale = nose.transform.localScale;
            var targets = Object.FindObjectsByType<Radio3DScrew>(FindObjectsSortMode.None);
            Assert.That(puzzle.TryAdd(inner), Is.False);
            Assert.That(ThreeDBoardProgress.IsCompleted(ThreeDBoardProgress.ToyRobot), Is.False);
            for (int angle = 0; angle < 360; angle += 45)
            {
                input.Radio.rotation = Quaternion.Euler(0, angle, 0);
                Physics.SyncTransforms();
                Assert.That(input.PickScrew(input.View.WorldToScreenPoint(inner.transform.position)), Is.Not.EqualTo(inner));
            }
            foreach (string name in ToyRobot3DPrototypeBootstrap.Solution)
            {
                var screw = GameObject.Find(name).GetComponent<Radio3DScrew>();
                Vector3 normal = input.Radio.InverseTransformDirection(screw.transform.up);
                input.Radio.rotation = Quaternion.FromToRotation(normal, Vector3.back);
                Physics.SyncTransforms();
                Vector2 point = input.View.WorldToScreenPoint(screw.transform.position);
                Assert.That(input.PickScrew(point), Is.EqualTo(screw), name + " must be reachable around the robot geometry.");
                input.BeginPointer(point);
                input.EndPointer(point);
                Assert.That(screw.IsRemoved, Is.True);
                float deadline = Time.realtimeSinceStartup + 5f;
                while (puzzle.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.That(puzzle.IsBusy, Is.False);
                Assert.That(ThreeDBoardProgress.IsCompleted(ThreeDBoardProgress.ToyRobot), Is.EqualTo(puzzle.RemovedCount==input.TotalCount));
                Assert.That(puzzle.Trays[2].IsOpen, Is.False);
                if (name == "Chest 11") { Assert.That(inner.IsAccessible, Is.True); Assert.That(core.IsAccessible, Is.False); }
                if (name == "Inner 11") { Assert.That(core.IsAccessible, Is.True); Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing)); }
                if (name == "Right 2") Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
            }
            Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(puzzle.ClearedCount, Is.EqualTo(90));
            Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(8));
            Assert.That(motor.activeInHierarchy, Is.False);
            Assert.That(processor.activeInHierarchy, Is.False);
            Assert.That(head.activeInHierarchy, Is.False);
            Assert.That(limbs.activeInHierarchy, Is.False);
            input.ResetExperiment();
            Assert.That(motor.activeInHierarchy, Is.True);
            Assert.That(processor.activeInHierarchy, Is.True);
            Assert.That(head.activeInHierarchy, Is.True);
            Assert.That(limbs.activeInHierarchy, Is.True);
            Assert.That(input.Radio.localRotation, Is.EqualTo(initial));
            Assert.That(puzzle.RemovedCount, Is.Zero);
            Assert.That(puzzle.ReleasedPlateCount, Is.Zero);
            Assert.That(inner.IsAccessible, Is.False);
            Assert.That(core.IsAccessible, Is.False);
            Assert.That(ThreeDBoardProgress.IsCompleted(ThreeDBoardProgress.ToyRobot), Is.True, "Restart must preserve completion.");
            Assert.That(nose.transform.localScale, Is.EqualTo(noseScale));
            foreach (var screw in targets)
            {
                Assert.That(screw.gameObject.activeSelf, Is.True);
                Assert.That(screw.IsRemoved, Is.False);
            }
            ThreeDBoardNavigation.OpenSelector();
            yield return null;
            yield return null;
            Assert.That(GameObject.Find("Toy Robot Completed"), Is.Not.Null);
            Assert.That(GameObject.Find("Robot Workshop Background"), Is.Null);
            Assert.That(GameObject.Find("Start Toy Robot").GetComponentInChildren<UnityEngine.UI.Text>().text, Does.StartWith("REPLAY"));
        }

        [UnityTest]
        public IEnumerator Restart_DuringInnerRelease_RelocksCoreAndRestoresQueue()
        {
            WorkshopRunSave.Write("toy-shop-003","legacy-rebuild",new int[0],0,"legacy");EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyRobot);
            yield return new EnterPlayMode(); yield return null;
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle = input.GetComponent<Radio3DPuzzle>();
            var innerPlate = GameObject.Find("Inner Assembly").GetComponent<Radio3DPlate>();
            var core = GameObject.Find("Core 0").GetComponent<Radio3DScrew>();
            ScrewColorId firstTrayColor = puzzle.Trays[0].Color;
            ScrewColorId secondTrayColor = puzzle.Trays[1].Color;
            foreach (string name in ToyRobot3DPrototypeBootstrap.InnerReleaseSetup)
            {
                Assert.That(puzzle.TryAdd(GameObject.Find(name).GetComponent<Radio3DScrew>()), Is.True);
                float deadline = Time.realtimeSinceStartup + 8;
                while (puzzle.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.That(puzzle.IsBusy, Is.False);
            }
            Assert.That(puzzle.TryAdd(GameObject.Find("Inner 11").GetComponent<Radio3DScrew>()), Is.True);
            float releaseDeadline = Time.realtimeSinceStartup + 8;
            while (!innerPlate.IsAnimating && Time.realtimeSinceStartup < releaseDeadline) yield return null;
            Assert.That(innerPlate.IsAnimating, Is.True);
            Assert.That(core.IsAccessible, Is.True, "The released inner plate no longer physically blocks the core.");
            input.ResetExperiment();
            yield return null;
            Assert.That(core.IsAccessible, Is.False);
            Assert.That(innerPlate.IsReleased, Is.False);
            Assert.That(innerPlate.gameObject.activeSelf, Is.True);
            Assert.That(puzzle.RemovedCount, Is.Zero);
            Assert.That(puzzle.TotalPlateCount, Is.EqualTo(8));
            Assert.That(puzzle.Trays[0].Color, Is.EqualTo(firstTrayColor));
            Assert.That(puzzle.Trays[1].Color, Is.EqualTo(secondTrayColor));
            foreach (var screw in Object.FindObjectsByType<Radio3DScrew>(FindObjectsSortMode.None))
                Assert.That(screw.IsRemoved, Is.False);
        }

        [UnityTearDown]
        public IEnumerator LeavePlayMode()
        {
            if (Application.isPlaying) yield return new ExitPlayMode();
        }
    }
}

