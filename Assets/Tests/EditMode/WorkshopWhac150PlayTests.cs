using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {public sealed class WorkshopWhac150PlayTests:WorkshopRunTestIsolation {
const string Id="vintage-arcade-007",Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        internal static void AuditSurfaces(Radio3DPlate[] parts)
        {
            foreach (var part in parts)
            {
                var copies = new List<GameObject>(); var meshes = new List<MeshCollider>();
                foreach (var renderer in part.GetComponentsInChildren<MeshRenderer>())
                {
                    if (!renderer.enabled || renderer.GetComponentInParent<Radio3DScrew>() != null) continue;
                    var filter = renderer.GetComponent<MeshFilter>(); if (filter == null) continue;
                    var copy = new GameObject("Temporary rendered-surface audit"); copy.transform.SetParent(renderer.transform, false);
                    var collider = copy.AddComponent<MeshCollider>(); collider.sharedMesh = filter.sharedMesh; copies.Add(copy); meshes.Add(collider);
                }
                Physics.SyncTransforms();
                foreach (var screw in part.Fasteners)
                {
                    var ray = new Ray(screw.transform.position + screw.transform.up * 2, -screw.transform.up);
                    float nearest = float.PositiveInfinity; Vector3 point = Vector3.zero;
                    foreach (var mesh in meshes) if (mesh.Raycast(ray, out var hit, 4) && hit.distance < nearest) { nearest = hit.distance; point = hit.point; }
                    Assert.That(nearest, Is.LessThan(float.PositiveInfinity), screw.name + " lacks rendered mount");
                    Assert.That(Vector3.Distance(point, screw.transform.position - screw.transform.up * (.045f * part.transform.parent.lossyScale.x)), Is.LessThan(.012f), screw.name + " must sit flush");
                    Assert.That(screw.transform.Find("Contrast Rim").GetComponent<Collider>(), Is.Null);
                    Assert.That(screw.transform.Find("Contrast Shadow").GetComponent<Collider>(), Is.Null);
                }
                foreach (var copy in copies) Object.DestroyImmediate(copy);
                for (int a = 0; a < part.Fasteners.Length; a++) for (int b = a + 1; b < part.Fasteners.Length; b++)
                    if (Vector3.Dot(part.Fasteners[a].transform.up, part.Fasteners[b].transform.up) > .99f)
                        Assert.That(Vector3.Distance(part.Fasteners[a].transform.position, part.Fasteners[b].transform.position), Is.GreaterThan(.22f), part.Fasteners[a].name + " overlaps " + part.Fasteners[b].name);
            }
        }

        [UnityTest, Timeout(360000)] public IEnumerator PhoneTapsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(540, 960); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(false); yield return new ExitPlayMode(); }
        [UnityTest, Timeout(360000)] public IEnumerator TabletHintsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(1280, 800); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(true); yield return new ExitPlayMode(); }
        private static IEnumerator Solve(bool hints)
        {
            WorkshopPolishTests.SetGameView(hints ? 1280 : 540, hints ? 800 : 960); yield return null; yield return null;
            Assert.That(Screen.width, Is.EqualTo(hints ? 1280 : 540), "Play-mode test resolution");
            PlayerPrefs.SetString(WorkshopEconomy.Key, "{\"coins\":0,\"bonusPolicy\":1}"); PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey, 1);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            foreach (int seed in new[] { -4300, -4305 })
            {
                WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,WorkshopWhac150Layout.Signature,new int[0],seed,"new-pilot"); if (seed == -4300) PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); else { PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id), 1); WorkshopRunSave.Write(Id, "seeded", new int[0], seed, "seeded"); }
                Assert.That(ThreeDBoardNavigation.OpenLevel(Id), Is.True); yield return null; yield return null; Time.timeScale = 12;
                var input = Object.FindFirstObjectByType<Radio3DInteraction>(); var puzzle = input.GetComponent<Radio3DPuzzle>();
                var recipe = new WorkshopWhac150Recipe(); var solution = seed%2==0?recipe.Solution:recipe.AlternateSolution; Assert.That(input.TotalCount, Is.EqualTo(150)); Assert.That(puzzle.TotalPlateCount, Is.EqualTo(12)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                AuditSurfaces(input.Radio.GetComponentsInChildren<Radio3DPlate>());
                var deck=input.Radio.Find("Play Deck Assembly");
                foreach(var head in deck.GetComponent<Radio3DPlate>().Fasteners)
                    Assert.That(input.Radio.InverseTransformPoint(head.transform.position).y,Is.GreaterThanOrEqualTo(.664f),head.name+" must be above the mesh");
                GameObject.Find("Turn Toy Tip")?.SetActive(false);
                WorkshopCarReplayTests.Capture("Whac150" + (hints ? "Tablet" : "Phone") + seed);
                string attempt = puzzle.AttemptId; int peak = 0;
                for (int n = 0; n < 150; n++)
                {
                    var screw = hints ? input.FindHint() : GameObject.Find(solution[n]).GetComponent<Radio3DScrew>();
                    Assert.That(screw, Is.Not.Null, "Missing hint at " + n); if (!hints) Assert.That(screw.name, Is.EqualTo(solution[n]));
                    Assert.That(screw.IsAccessible, Is.True, screw.name + ": " + screw.LockReason);
                    Assert.That(input.FrameScrewForHint(screw), Is.True, screw.name + " needs reachable view");
                    var point = input.View.WorldToScreenPoint(screw.transform.position);
                    Assert.That(point.x, Is.InRange(0f,(float)Screen.width)); Assert.That(point.y, Is.InRange(0f,(float)Screen.height));
                    var hits = new List<UnityEngine.EventSystems.RaycastResult>();
                    var events = UnityEngine.EventSystems.EventSystem.current; events.RaycastAll(new UnityEngine.EventSystems.PointerEventData(events){position=point}, hits);
                    Assert.That(hits, Is.Empty, screw.name + " is covered by UI");
                    Assert.That(input.PickTapScrew(point), Is.EqualTo(screw), screw.name);
                    input.BeginPointer(point); input.EndPointer(point); Assert.That(screw.IsRemoved, Is.True, screw.name);
                    yield return WorkshopArcadeCabinetTests.Settle(puzzle); peak = Mathf.Max(peak, puzzle.Rack.Count);
                    Assert.That(puzzle.Rack.Count, Is.LessThan(5));
                    if(n==110){input.Radio.rotation=Quaternion.Euler(-65,-12,20);yield return null;WorkshopCarReplayTests.Capture("Whac150-111Removed-ExposedDeck"+(hints?"Tablet":"Phone")+seed);}
                    if (n == 3 || n == 67 || n==110)
                    {
                        int rack = puzzle.Rack.Count; ThreeDBoardNavigation.OpenHome(); yield return null; yield return null;
                        ThreeDBoardNavigation.OpenLevel(Id); yield return null; yield return null;
                        input = Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle = input.GetComponent<Radio3DPuzzle>();
                        Assert.That(puzzle.RemovedCount, Is.EqualTo(n + 1)); Assert.That(puzzle.Rack.Count, Is.EqualTo(rack));
                        Assert.That(puzzle.AttemptId, Is.EqualTo(attempt)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                    }
                }
                Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));yield return null;Assert.That(Object.FindFirstObjectByType<WorkshopCompletion>().IsVisible,Is.True); Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(12)); Assert.That(peak, Is.LessThanOrEqualTo(4)); if (!hints) Assert.That(peak, Is.EqualTo(4));
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(WorkshopLives.Count, Is.EqualTo(5)); Assert.That(puzzle.CoinReward, Is.EqualTo(seed == -4300 ? 15 : 3));
                input.ResetExperiment(); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
            }
            Assert.That(WorkshopEconomy.Coins, Is.EqualTo(18));
            foreach(var level in WorkshopCollections.Levels(WorkshopCollections.VintageArcade))if(level.Id!=Id)WorkshopLevelProgress.Complete(level.Id);
            ThreeDBoardNavigation.OpenNext(Id);yield return null;yield return null;
            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.DanceArcade));
            Assert.That(WorkshopCollections.Status(WorkshopCollections.VintageArcade),Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(l=>WorkshopLevelProgress.IsCompleted(l.Id)),Is.EqualTo(12));
            CaptureUi("WhacAMoleCollectionComplete"+Screen.width);
        }

        [UnityTest] public IEnumerator ToolsAndExtraTrayResumeThenResetWithTheAttempt()
        { EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return CheckTools(); yield return new ExitPlayMode(); }
        private static IEnumerator CheckTools()
        {
            WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,WorkshopWhac150Layout.Signature,new int[0],-4300,"new-tools"); PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            WorkshopRunSave.Write("vintage-arcade-006", "other", new int[0], 5, "other-attempt");
            Assert.That(ThreeDBoardNavigation.OpenLevel(Id), Is.True); yield return null; yield return null; Time.timeScale = 12;
            var input = Object.FindFirstObjectByType<Radio3DInteraction>(); var puzzle = input.GetComponent<Radio3DPuzzle>();
            Assert.That(puzzle.TryDrill(token => true), Is.True); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(6));
            var waiting = input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s => s.IsAccessible && !puzzle.HasMatchingTray(s.ColorId)).Take(2).ToArray();
            foreach (var screw in waiting) { Assert.That(puzzle.TryAdd(screw), Is.True); yield return WorkshopArcadeCabinetTests.Settle(puzzle); }
            Assert.That(puzzle.Rack.Count, Is.EqualTo(2)); Assert.That(puzzle.TrySweep(token => true), Is.True); Assert.That(puzzle.Rack.Count, Is.Zero);
            Assert.That(puzzle.TryMagnet(token => true), Is.True); yield return WorkshopArcadeCabinetTests.Settle(puzzle);
            Assert.That(puzzle.TryUnlockBonusTray(2, token => true), Is.True);
            int removed = puzzle.RemovedCount, cleared = puzzle.ClearedCount; string attempt = puzzle.AttemptId;
            var trays = puzzle.Trays.Select(t => t.IsOpen + ":" + t.HasColor + ":" + t.Color + ":" + t.Count).ToArray();
            ThreeDBoardNavigation.OpenHome(); yield return null; yield return null; ThreeDBoardNavigation.OpenLevel(Id); yield return null; yield return null;
            input = Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle = input.GetComponent<Radio3DPuzzle>();
            Assert.That(puzzle.RemovedCount, Is.EqualTo(removed)); Assert.That(puzzle.ClearedCount, Is.EqualTo(cleared)); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(6));
            Assert.That(puzzle.AttemptId, Is.EqualTo(attempt)); CollectionAssert.AreEqual(trays, puzzle.Trays.Select(t => t.IsOpen + ":" + t.HasColor + ":" + t.Color + ":" + t.Count).ToArray());
            input.ResetExperiment(); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.Rack.Count, Is.Zero);
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(input.TotalCount, Is.EqualTo(150));
            Assert.That(WorkshopRunSave.Read("vintage-arcade-006").attemptId, Is.EqualTo("other-attempt"));
            ThreeDBoardNavigation.OpenArcade(); yield return null; yield return null;
            Assert.That(GameObject.Find("Whac-A-Mole Preview").GetComponent<UnityEngine.UI.RawImage>().texture, Is.Not.Null);
        }
static void CaptureUi(string name){var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Camera>();var mode=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);Canvas.ForceUpdateCanvases();}}
[UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
}}



