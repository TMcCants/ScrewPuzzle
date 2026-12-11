using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopRackTests : WorkshopRunTestIsolation
    {
        private static IEnumerator Settle(Radio3DPuzzle puzzle)
        {
            float deadline = Time.realtimeSinceStartup + 12;
            while (puzzle.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(puzzle.IsBusy, Is.False);
        }

        [UnityTest]
        public IEnumerator Rack_DrainsChains_Resumes_AndNeverDoubleCounts()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            yield return new EnterPlayMode();
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.gameObject.AddComponent<AudioListener>();
            camera.transform.position = new Vector3(0,0,-9);
            var board = new GameObject("Rack test").AddComponent<Radio3DPuzzle>();
            var screws = new Radio3DScrew[12];
            for (int i=0;i<screws.Length;i++)
            {
                var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                obj.name="Test screw " + i;
                screws[i]=obj.AddComponent<Radio3DScrew>();
                screws[i].Initialize(i<6?ScrewColorId.Yellow:i<9?ScrewColorId.Red:ScrewColorId.Blue);
            }
            var sequence=new[]{ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Yellow};
            const string id="rack-regression";
            WorkshopRunSave.Clear(id);
            board.Configure(camera,screws,new Radio3DPlate[0],sequence);
            board.EnableResume(id);
            for(int i=0;i<4;i++) { Assert.That(board.TryAdd(screws[i]),Is.True); yield return Settle(board); }
            Assert.That(board.Rack.Count,Is.EqualTo(4));
            Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing));
            Assert.That(board.RemovedCount,Is.EqualTo(4));
            string save=PlayerPrefs.GetString(WorkshopRunSave.Key(id));
            Assert.That(board.UnlockTestTray(2),Is.True);
            Assert.That(board.Rack.Count,Is.Zero,"Opening a matching bonus tray also drains storage.");
            Assert.That(board.ClearedCount,Is.EqualTo(3));
            Assert.That(board.Trays[2].Count,Is.EqualTo(1));
            board.Restart();
            PlayerPrefs.SetString(WorkshopRunSave.Key(id),save);
            board.EnableResume(id);
            Assert.That(board.Rack.Count,Is.EqualTo(4));
            Assert.That(board.HeldCount,Is.EqualTo(4));
            for(int i=6;i<9;i++) { Assert.That(board.TryAdd(screws[i]),Is.True); yield return Settle(board); }
            Assert.That(board.Rack.Count,Is.Zero,"Clearing red must drain yellow through successive orders.");
            Assert.That(board.ClearedCount,Is.EqualTo(6));
            Assert.That(board.Trays[0].Count,Is.EqualTo(1));
            for(int i=4;i<6;i++) { Assert.That(board.TryAdd(screws[i]),Is.True); yield return Settle(board); }
            for(int i=9;i<12;i++) { Assert.That(board.TryAdd(screws[i]),Is.True); yield return Settle(board); }
            Assert.That(board.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(board.ClearedCount,Is.EqualTo(12));
            Assert.That(board.HeldCount,Is.Zero);
            Assert.That(WorkshopRunSave.HasRun(id),Is.False);
            board.Restart(); Assert.That(board.Rack.Count,Is.Zero);
            WorkshopRunSave.Clear(id);
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator AllFiveToys_HaveCollapsibleHelp_AndSolveWithTwoFreeTrays()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();
            foreach(var scene in new[]{"Radio","ToyCar","ToyRobot","ToyTrain","ToyPlane"})
            {
                if (scene == "ToyCar") ThreeDBoardNavigation.OpenToyCar();
                if (scene == "ToyRobot") ThreeDBoardNavigation.OpenToyRobot();
                if (scene == "ToyTrain") ThreeDBoardNavigation.OpenToyTrain();
                if (scene == "ToyPlane") ThreeDBoardNavigation.OpenToyPlane();
                yield return null; yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();
                var puzzle=input.GetComponent<Radio3DPuzzle>();
                var help=GameObject.Find("Collapsible Help");
                Assert.That(help,Is.Not.Null);
                Assert.That(GameObject.Find("Holding Rack"),Is.Not.Null);
                yield return new WaitForSecondsRealtime(6.1f);
                Assert.That(help.activeSelf,Is.False);
                GameObject.Find("Help").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                Assert.That(help.activeSelf,Is.True);
                GameObject.Find("Help").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                int limit=input.TotalCount;
                while(puzzle.State==Radio3DPuzzle.PuzzleState.Playing && limit-->0)
                {
                    var screw=input.FindHint(); Assert.That(screw,Is.Not.Null,scene);
                    Assert.That(puzzle.TryAdd(screw),Is.True,scene); yield return Settle(puzzle);
                }
                Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won),scene);
                Assert.That(puzzle.Rack.Count,Is.Zero);
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);
            }
            yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator TapJitter_AndTapDuringAnimation_AreAcceptedOnce()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Experiment_Radio3D.unity");
            yield return new EnterPlayMode(); yield return null; yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();
            var puzzle=input.GetComponent<Radio3DPuzzle>();
            var red=GameObject.Find("Front 0").GetComponent<Radio3DScrew>();
            var blue=GameObject.Find("Front 1").GetComponent<Radio3DScrew>();
            Physics.SyncTransforms();
            Vector2 redPoint=input.View.WorldToScreenPoint(red.transform.position);
            input.BeginPointer(redPoint); input.EndPointer(redPoint+Vector2.right*input.DragThreshold*.7f);
            Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            Vector2 bluePoint=input.View.WorldToScreenPoint(blue.transform.position);
            input.BeginPointer(bluePoint); input.EndPointer(bluePoint);
            yield return Settle(puzzle); yield return null; yield return Settle(puzzle);
            Assert.That(puzzle.RemovedCount,Is.EqualTo(2));
            yield return new ExitPlayMode();
        }
    }
}
