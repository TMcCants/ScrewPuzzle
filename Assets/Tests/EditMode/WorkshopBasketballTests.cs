using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public class WorkshopBasketballTests : WorkshopRunTestIsolation
    {
        private const string Id = WorkshopBasketballRecipe.LevelId;
        private const string Output = "C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        [Serializable] public class Geometry { public string[] names; public Node[] nodes; }
        [Serializable] public class Node { public string name; public int group; public int[] covers, screwCovers; public string baseline; }

        [UnityTest] public IEnumerator GeometryAndMounts()
        {
            WorkshopPolishTests.SetGameView(540, 960);
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode(); yield return InspectGeometry(); yield return new ExitPlayMode();
        }
        private static IEnumerator InspectGeometry()
        {
            WorkshopRunSave.Clear(Id); PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1);
            Assert.That(ThreeDBoardNavigation.OpenLevel(Id), Is.True); yield return null; yield return null;
            var input = Object.FindFirstObjectByType<Radio3DInteraction>();
            var parts = input.Radio.GetComponentsInChildren<Radio3DPlate>(); var all = parts.SelectMany(p => p.Fasteners).ToArray();
            GameObject.Find("Turn Toy Tip")?.SetActive(false);
            WorkshopCarReplayTests.Capture("BasketballFront"); var rotation = input.Radio.rotation;
            input.Radio.rotation = Quaternion.Euler(-20, 150, 0); WorkshopCarReplayTests.Capture("BasketballRear");
            input.Radio.rotation = Quaternion.Euler(80, -20, 0); WorkshopCarReplayTests.Capture("BasketballUnder"); input.Radio.rotation = rotation;
            var nodes = new List<Node>();
            foreach (var part in parts) part.gameObject.SetActive(false); foreach (var screw in all) screw.gameObject.SetActive(false);
            for (int f = 0; f < parts.Length; f++) foreach (var screw in parts[f].Fasteners)
            {
                screw.gameObject.SetActive(true); var node = new Node { name = screw.name, group = f, baseline = screw.LockReason };
                var covers = new List<int>(); var screwCovers = new List<int>();
                for (int p = 0; p < parts.Length; p++) { parts[p].gameObject.SetActive(true); if (!screw.IsAccessible) covers.Add(p); parts[p].gameObject.SetActive(false); }
                for (int h = 0; h < all.Length; h++) { if (all[h] == screw) continue; all[h].gameObject.SetActive(true); if (!screw.IsAccessible) screwCovers.Add(h); all[h].gameObject.SetActive(false); }
                node.covers = covers.ToArray(); node.screwCovers = screwCovers.ToArray(); nodes.Add(node); screw.gameObject.SetActive(false);
            }
            foreach (var part in parts) part.gameObject.SetActive(true); foreach (var screw in all) screw.gameObject.SetActive(true);
            System.IO.File.WriteAllText(Output + "BasketballGeometry.json", JsonUtility.ToJson(new Geometry { names = parts.Select(p => p.name).ToArray(), nodes = nodes.ToArray() }, true));
            Assert.That(all.Length, Is.EqualTo(150)); Assert.That(parts.Length, Is.EqualTo(13));
            Assert.That(nodes.Where(n => !string.IsNullOrEmpty(n.baseline)).Select(n => n.name + ": " + n.baseline), Is.Empty);
            Assert.That(nodes.Where(n => n.covers.Contains(n.group)).Select(n => n.name), Is.Empty, "Own geometry must never block its head");
            var freeColors = all.Where(head => head.IsAccessible).Select(head => head.ColorId).ToArray();
            foreach (var c in new[]{ScrewColorId.Blue,ScrewColorId.Yellow}) Assert.That(freeColors.Count(v => v == c), Is.EqualTo(8), "Ninth opening match must require a real layer");
            Assert.That(parts[0].Fasteners.Count(head => head.ColorId != ScrewColorId.Blue && head.ColorId != ScrewColorId.Yellow), Is.EqualTo(4));
            var cleared = new HashSet<int>(); var recipe = new WorkshopBasketballRecipe();
            foreach (int index in recipe.SolutionIndices)
            {
                Assert.That(nodes[index].covers.All(f => nodes.Select((node,i) => new {node,i}).Where(v => v.node.group == f).All(v => cleared.Contains(v.i))), Is.True, nodes[index].name + " is blocked in reference route");
                Assert.That(nodes[index].screwCovers.All(cleared.Contains), Is.True); cleared.Add(index);
            }
            foreach(var part in parts.Where((part,index)=>index!=0 && index!=5 && part.Fasteners.All(head=>head.IsAccessible)))
                Assert.That(part.Fasteners.Count(head=>head.ColorId!=ScrewColorId.Blue && head.ColorId!=ScrewColorId.Yellow), Is.GreaterThan(4), "Opening layer must not be bypassed by another free part");
            Assert.That(parts[5].Fasteners.Length, Is.EqualTo(3));
            Assert.That(parts[5].Fasteners.All(head=>head.ColorId!=ScrewColorId.Blue && head.ColorId!=ScrewColorId.Yellow), Is.True);
            Assert.That(nodes.Where(node=>node.covers.Contains(5)).All(node=>node.covers.Contains(4)), Is.True, "Removing the hoop alone must not bypass the backboard layer");
            foreach(var head in parts[5].Fasteners) Assert.That(input.Radio.InverseTransformPoint(head.transform.position).z, Is.InRange(2.60f,2.76f), "Bolts must mount to the bracket, not to net cords");
            foreach(var head in parts[3].Fasteners) Assert.That(Mathf.Abs(input.Radio.InverseTransformPoint(head.transform.position).x), Is.GreaterThan(1.2f), "Keep court paint and basketballs clear");
            var centerRay = new Ray(input.Radio.TransformPoint(new Vector3(0,1.4f,2.08f)), input.Radio.TransformDirection(Vector3.down));
            Assert.That(parts[5].GetComponentsInChildren<Collider>().Where(c=>c.enabled).Any(c=>c.Raycast(centerRay,out var hit,1.2f*input.Radio.lossyScale.x)), Is.False, "Hoop and net must have an open center");
            AuditSurfaces(parts);
            CaptureShelf(input);
        }

        [Test] public void RegistryUnlocksAfterClawMachineWithoutReplayingEarlierBoards()
        {
            LevelTestPreferences.Fresh();
            Assert.That(WorkshopLevels.Find(Id).Number, Is.EqualTo(24));
            Assert.That(WorkshopLevels.Find(Id).CollectionId, Is.EqualTo(WorkshopCollections.VintageArcade));
            Assert.That(WorkshopLevels.Next("vintage-arcade-005").Id, Is.EqualTo(Id));
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey, 1); PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey, 1);
            foreach (var level in WorkshopLevels.All) PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey, 23);
            Assert.That(WorkshopLevelProgress.IsUnlocked(Id), Is.False);
            PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("vintage-arcade-005"), 1);
            Assert.That(WorkshopLevelProgress.IsUnlocked(Id), Is.True);
            Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(), Is.EqualTo(12));
            Assert.That(ThreeDBoardNavigation.BuildScenes(ThreeDBoardNavigation.Home), Does.Contain(ThreeDBoardNavigation.Basketball));
        }

        [Test] public void FiveColorRecipesHaveAFreeFourHoleRouteAndNoDependencyCycles()
        {
            var recipe = new WorkshopBasketballRecipe();
            Assert.That(recipe.Solution.Distinct().Count(), Is.EqualTo(150));
            foreach (var group in recipe.Colors) Assert.That(group.Distinct().Count(), Is.GreaterThanOrEqualTo(group.Length >= 12 ? 4 : 3));
            for (int variant = 0; variant < 6; variant++)
            {
                var colors = recipe.Colors.SelectMany(a => a).Select(c => WorkshopReplayLayout.Map((ScrewColorId)c, variant)).ToArray();
                var orders = recipe.Orders.Select(c => WorkshopReplayLayout.Map((ScrewColorId)c, variant)).ToArray();
                for (int c = 0; c < 5; c++) Assert.That(colors.Count(v => (int)v == c), Is.EqualTo(orders.Count(v => (int)v == c) * 3));
                int next = 2, peak = 0; var active = new[] { orders[0], orders[1] }; var count = new int[2]; var rack = new List<ScrewColorId>();
                Action<int> fill = i => { if (++count[i] == 3) { count[i] = 0; active[i] = next < orders.Length ? orders[next++] : (ScrewColorId)(-1); } };
                foreach (int index in recipe.SolutionIndices)
                {
                    int tray = Array.IndexOf(active, colors[index]); if (tray < 0) rack.Add(colors[index]); else fill(tray);
                    bool moved; do { moved = false; for (int n = 0; n < rack.Count; n++) { tray = Array.IndexOf(active, rack[n]); if (tray < 0) continue; rack.RemoveAt(n); fill(tray); moved = true; break; } } while (moved);
                    peak = Mathf.Max(peak, rack.Count); Assert.That(rack.Count, Is.LessThan(5));
                }
                Assert.That(rack, Is.Empty); Assert.That(peak, Is.EqualTo(4)); Assert.That(next, Is.EqualTo(50));
            }
        }

        [UnityTest, Timeout(360000)] public IEnumerator PhoneTapsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(540, 960); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(false); yield return new ExitPlayMode(); }
        [UnityTest, Timeout(360000)] public IEnumerator TabletHintsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(1280, 800); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(true); yield return new ExitPlayMode(); }
        private static IEnumerator Solve(bool hints)
        {
            PlayerPrefs.SetString(WorkshopEconomy.Key, "{\"coins\":0,\"bonusPolicy\":1}"); PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey, 1);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            foreach (int seed in new[] { 0, 5 })
            {
                WorkshopRunSave.Clear(Id); if (seed == 0) PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); else { PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id), 1); WorkshopRunSave.Write(Id, "seeded", new int[0], seed, "seeded"); }
                Assert.That(ThreeDBoardNavigation.OpenLevel(Id), Is.True); yield return null; yield return null; Time.timeScale = 12;
                var input = Object.FindFirstObjectByType<Radio3DInteraction>(); var puzzle = input.GetComponent<Radio3DPuzzle>();
                var recipe = new WorkshopBasketballRecipe(); var spatial = WorkshopSpatialColors.ForAttempt(Id,puzzle.LayoutSeed); var solution = spatial!=null?spatial.solution:recipe.Solution; Assert.That(input.TotalCount, Is.EqualTo(150)); Assert.That(puzzle.TotalPlateCount, Is.EqualTo(13)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                AuditSurfaces(input.Radio.GetComponentsInChildren<Radio3DPlate>());
                GameObject.Find("Turn Toy Tip")?.SetActive(false);
                WorkshopCarReplayTests.Capture("Basketball" + (hints ? "Tablet" : "Phone") + seed);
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
                    if (n == 3 || n == 70)
                    {
                        int rack = puzzle.Rack.Count; ThreeDBoardNavigation.OpenHome(); yield return null; yield return null;
                        ThreeDBoardNavigation.OpenLevel(Id); yield return null; yield return null;
                        input = Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle = input.GetComponent<Radio3DPuzzle>();
                        Assert.That(puzzle.RemovedCount, Is.EqualTo(n + 1)); Assert.That(puzzle.Rack.Count, Is.EqualTo(rack));
                        Assert.That(puzzle.AttemptId, Is.EqualTo(attempt)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                    }
                }
                Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won)); Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(13)); Assert.That(peak, Is.LessThanOrEqualTo(4)); if (!hints) Assert.That(peak, Is.EqualTo(4));
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(WorkshopLives.Count, Is.EqualTo(5)); Assert.That(puzzle.CoinReward, Is.EqualTo(seed == 0 ? 15 : 3));
                input.ResetExperiment(); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
            }
            Assert.That(WorkshopEconomy.Coins, Is.EqualTo(18));
        }

        [UnityTest] public IEnumerator RetryAndCrossLevelSaveAndActualPlayButton()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return RetryAndPlay(); yield return new ExitPlayMode();
        }
        private static IEnumerator RetryAndPlay()
        {
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1); PlayerPrefs.DeleteKey(WorkshopLives.Key); WorkshopRunSave.Clear(Id);
            WorkshopRunSave.Write("vintage-arcade-005", "other", new int[0], 5, "other-attempt");
            ThreeDBoardNavigation.OpenArcade(); yield return null; yield return null;
            PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey, WorkshopLevels.All.Count);
            var play = GameObject.Find("Start Tabletop Basketball"); Assert.That(play, Is.Not.Null, "Tabletop Basketball PLAY card missing");
            var button = play.GetComponent<UnityEngine.UI.Button>(); Assert.That(button.interactable, Is.True, "Tabletop Basketball must be unlocked");
            button.onClick.Invoke(); yield return null; yield return null; Time.timeScale = 12;
            var input = Object.FindFirstObjectByType<Radio3DInteraction>(); Assert.That(input, Is.Not.Null, "PLAY must load Tabletop Basketball scene"); Assert.That(input.GetComponent<Basketball3DPrototypeBootstrap>(), Is.Not.Null);
            var puzzle = input.GetComponent<Radio3DPuzzle>(); Assert.That(puzzle, Is.Not.Null, "Puzzle component missing on " + input.name); string attempt = puzzle.AttemptId;
            Assert.That(WorkshopRunSave.Read(Id), Is.Not.Null, "Zero-move saves must retain the selected palette");
            var waiting = input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s => s.IsAccessible && !puzzle.HasMatchingTray(s.ColorId)).Take(5).ToArray();
            Assert.That(waiting.Length, Is.EqualTo(5)); foreach (var screw in waiting) { Assert.That(puzzle.TryAdd(screw), Is.True); yield return WorkshopArcadeCabinetTests.Settle(puzzle); }
            Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue)); puzzle.DeclineRescue(); Assert.That(WorkshopLives.Count, Is.EqualTo(4));
            Assert.That(puzzle.Retry(), Is.True); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.AttemptId, Is.Not.EqualTo(attempt));
            Assert.That(WorkshopRunSave.Read("vintage-arcade-005").attemptId, Is.EqualTo("other-attempt"));
        }

        [UnityTest] public IEnumerator ToolsAndExtraTrayResumeThenResetWithTheAttempt()
        { EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return CheckTools(); yield return new ExitPlayMode(); }
        private static IEnumerator CheckTools()
        {
            WorkshopRunSave.Clear(Id); PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            WorkshopRunSave.Write("vintage-arcade-005", "other", new int[0], 5, "other-attempt");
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
            Assert.That(WorkshopRunSave.Read("vintage-arcade-005").attemptId, Is.EqualTo("other-attempt"));
            ThreeDBoardNavigation.OpenArcade(); yield return null; yield return null;
            Assert.That(GameObject.Find("Tabletop Basketball Preview").GetComponent<UnityEngine.UI.RawImage>().texture, Is.Not.Null);
        }

        private static void CaptureShelf(Radio3DInteraction input)
        {
            var transforms = input.Radio.GetComponentsInChildren<Transform>(); var layers = transforms.Select(t => t.gameObject.layer).ToArray();
            var rotation = input.Radio.rotation; input.Radio.rotation = Quaternion.Euler(-24, -48, 0);
            var obj = new GameObject("Tabletop Basketball Shelf Camera"); var view = obj.AddComponent<Camera>();
            var target = new RenderTexture(1024, 512, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; var texture = new Texture2D(1024, 512, TextureFormat.RGBA32, false); var previous = RenderTexture.active;
            try
            {
                foreach (var t in transforms) t.gameObject.layer = 31;
                view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = Color.clear; view.cullingMask = 1 << 31; view.orthographic = true; var bounds = new Bounds(input.Radio.position, Vector3.zero); foreach(var renderer in input.Radio.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                view.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / 2f) * 1.08f;
                view.transform.position = bounds.center + Vector3.back * 10; view.transform.LookAt(bounds.center);
                view.targetTexture = target; view.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 1024, 512), 0, 0); texture.Apply();
                System.IO.File.WriteAllBytes(Output + "BasketballShelf.png", texture.EncodeToPNG());
            }
            finally { for (int i = 0; i < transforms.Length; i++) transforms[i].gameObject.layer = layers[i]; input.Radio.rotation = rotation; view.targetTexture = null; RenderTexture.active = previous; target.Release(); Object.Destroy(texture); Object.Destroy(target); Object.Destroy(obj); }
        }

        private static void AuditSurfaces(Radio3DPlate[] parts)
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
        [UnityTearDown] public IEnumerator Leave() { Time.timeScale = 1; if (Application.isPlaying) yield return new ExitPlayMode(); WorkshopPolishTests.RestoreGameView(); }
    }
}
