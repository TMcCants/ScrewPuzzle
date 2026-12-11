using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {public class WorkshopGuitarTests:WorkshopRunTestIsolation {
const string Id="music-room-002",Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
[Serializable]public class Geometry{public string[] names;public Node[] nodes;}
[Serializable]public class Node{public string name;public int group,color;public int[] covers,screwCovers;public string baseline;public Vector3 p,n;public bool accessible;}
[UnityTest]public IEnumerator GeometryAndMounts(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
static IEnumerator Inspect(){PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,26);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));WorkshopRunSave.Clear(Id);Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();WorkshopCarReplayTests.Capture("GuitarFront");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(-8,160,20);WorkshopCarReplayTests.Capture("GuitarRear");input.Radio.rotation=Quaternion.Euler(0,90,0);WorkshopCarReplayTests.Capture("GuitarSide");input.Radio.rotation=rotation;var nodes=all.Select(h=>new Node{name=h.name,color=(int)h.ColorId,group=Array.FindIndex(parts,p=>p.Fasteners.Contains(h)),p=input.Radio.InverseTransformPoint(h.transform.position),n=input.Radio.InverseTransformDirection(h.transform.up),accessible=h.IsAccessible}).ToArray();foreach(var part in parts)part.gameObject.SetActive(false);foreach(var head in all)head.gameObject.SetActive(false);for(int i=0;i<all.Length;i++){var head=all[i];head.gameObject.SetActive(true);nodes[i].baseline=head.LockReason;var covers=new List<int>();var heads=new List<int>();for(int f=0;f<parts.Length;f++){parts[f].gameObject.SetActive(true);if(!head.IsAccessible)covers.Add(f);parts[f].gameObject.SetActive(false);}for(int j=0;j<all.Length;j++){if(j==i)continue;all[j].gameObject.SetActive(true);if(!head.IsAccessible)heads.Add(j);all[j].gameObject.SetActive(false);}nodes[i].covers=covers.ToArray();nodes[i].screwCovers=heads.ToArray();head.gameObject.SetActive(false);}foreach(var part in parts)part.gameObject.SetActive(true);foreach(var head in all)head.gameObject.SetActive(true);System.IO.File.WriteAllText(Output+"GuitarGeometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes},true));Assert.That(all.Length,Is.EqualTo(126));Assert.That(parts.Length,Is.EqualTo(12));Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"Own geometry blocks a fastener");AuditSurfaces(parts);var r=new WorkshopGuitarRecipe();var removed=new HashSet<int>();foreach(int index in r.SolutionIndices){Assert.That(nodes[index].covers.All(f=>nodes.Select((node,i)=>new{node,i}).Where(v=>v.node.group==f).All(v=>removed.Contains(v.i))),Is.True,nodes[index].name);Assert.That(nodes[index].screwCovers.All(removed.Contains),Is.True,nodes[index].name);removed.Add(index);}Assert.That(all.Count(h=>h.IsAccessible&&h.ColorId==ScrewColorId.Green),Is.EqualTo(8));Assert.That(all.Count(h=>h.IsAccessible&&h.ColorId==ScrewColorId.Red),Is.EqualTo(18));Assert.That(parts[1].Fasteners.Count(h=>h.ColorId!=ScrewColorId.Green&&h.ColorId!=ScrewColorId.Red),Is.EqualTo(4));foreach(var part in parts.Where((part,f)=>f!=1&&part.Fasteners.All(h=>h.IsAccessible)))Assert.That(part.Fasteners.Count(h=>h.ColorId!=ScrewColorId.Green&&h.ColorId!=ScrewColorId.Red),Is.GreaterThan(4),part.name+" bypasses bridge planning");
Assert.That(nodes.Where(n=>n.group==8&&n.covers.Contains(5)).Count(),Is.EqualTo(6));Assert.That(nodes.Where(n=>n.group==8&&n.covers.Contains(1)).Count(),Is.EqualTo(6));var pairs=Neighbors(nodes);int matches=pairs.Count(pair=>{var ids=pair.Split(',').Select(int.Parse).ToArray();return nodes[ids[0]].color==nodes[ids[1]].color;});Assert.That(pairs.Count,Is.EqualTo(225));Assert.That(matches,Is.LessThanOrEqualTo(8));CaptureShelf(input);}
        private static void CaptureShelf(Radio3DInteraction input)
        {
            var transforms = input.Radio.GetComponentsInChildren<Transform>(); var layers = transforms.Select(t => t.gameObject.layer).ToArray();
            var rotation = input.Radio.rotation; input.Radio.rotation = Quaternion.Euler(-8, -22, -20);
            var obj = new GameObject("Tabletop Guitar Shelf Camera"); var view = obj.AddComponent<Camera>();
            var target = new RenderTexture(1024, 512, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; var texture = new Texture2D(1024, 512, TextureFormat.RGBA32, false); var previous = RenderTexture.active;
            try
            {
                foreach (var t in transforms) t.gameObject.layer = 31;
                view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = Color.clear; view.cullingMask = 1 << 31; view.orthographic = true; var bounds = new Bounds(input.Radio.position, Vector3.zero); foreach(var renderer in input.Radio.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                view.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / 2f) * 1.08f;
                view.transform.position = bounds.center + Vector3.back * 10; view.transform.LookAt(bounds.center);
                view.targetTexture = target; view.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 1024, 512), 0, 0); texture.Apply();
                System.IO.File.WriteAllBytes(Output + "GuitarShelf.png", texture.EncodeToPNG());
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

static HashSet<string> Neighbors(Node[] nodes){var pairs=new HashSet<string>();Action<int,int> add=(a,b)=>pairs.Add(Math.Min(a,b)+","+Math.Max(a,b));for(int a=0;a<nodes.Length;a++){var peers=Enumerable.Range(0,nodes.Length).Where(b=>a!=b&&nodes[a].group==nodes[b].group&&Vector3.Dot(nodes[a].n,nodes[b].n)>.92f&&Vector3.Distance(nodes[a].p,nodes[b].p)<1.35f).OrderBy(b=>Vector3.Distance(nodes[a].p,nodes[b].p)).ToArray();for(int k=0;k<peers.Length;k++)if(k<2||Vector3.Distance(nodes[a].p,nodes[peers[k]].p)<.82f)add(a,peers[k]);for(int b=0;b<a;b++)if(nodes[a].accessible&&nodes[b].accessible&&nodes[a].group!=nodes[b].group&&Vector3.Dot(nodes[a].n,nodes[b].n)>.92f&&Vector3.Distance(nodes[a].p,nodes[b].p)<.48f)add(a,b);}return pairs;}
[Test]public void Level26FollowsRecordPlayerAndKeepsApprovedCollectionSizes(){Assert.That(WorkshopLevels.Find(Id).Number,Is.EqualTo(26));Assert.That(WorkshopLevels.Next("music-room-001").Id,Is.EqualTo(Id));Assert.That(WorkshopLevels.Find(Id).CollectionId,Is.EqualTo(WorkshopCollections.MusicRoom));PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);foreach(var l in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(l.Id));PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,25);Assert.That(WorkshopLevelProgress.IsUnlocked(Id),Is.False);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("music-room-001"),1);Assert.That(WorkshopLevelProgress.IsUnlocked(Id),Is.True);Assert.That(WorkshopCollections.Levels(WorkshopCollections.ToyShop).Count(),Is.EqualTo(12));Assert.That(WorkshopCollections.Levels(WorkshopCollections.RetroDiner).Count(),Is.EqualTo(6));Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(),Is.EqualTo(6));Assert.That(WorkshopCollections.Levels(WorkshopCollections.MusicRoom).Count(),Is.GreaterThanOrEqualTo(2));Assert.That(ThreeDBoardNavigation.BuildScenes(ThreeDBoardNavigation.Home).Length,Is.EqualTo(WorkshopLevels.All.Count+7));Assert.That(ThreeDBoardNavigation.NextScene(Id),Is.EqualTo(WorkshopLevels.Next(Id)?.Scene??ThreeDBoardNavigation.MusicSelector));}
[Test]public void SixBalancedPalettesKeepAFreeFourHoleRoute(){var r=new WorkshopGuitarRecipe();Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(126));foreach(var group in r.Colors)Assert.That(group.Distinct().Count(),Is.GreaterThanOrEqualTo(4));for(int variant=0;variant<6;variant++){var colors=r.Colors.SelectMany(a=>a).Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,variant)).ToArray();var orders=r.Orders.Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,variant)).ToArray();for(int c=0;c<5;c++){Assert.That(colors.Count(v=>(int)v==c),Is.EqualTo(orders.Count(v=>(int)v==c)*3));Assert.That(colors.Count(v=>(int)v==c),Is.InRange(24,27));}int next=2,peak=0;var active=new[]{orders[0],orders[1]};var counts=new int[2];var rack=new List<ScrewColorId>();Action<int> fill=i=>{if(++counts[i]==3){counts[i]=0;active[i]=next<orders.Length?orders[next++]:(ScrewColorId)(-1);}};foreach(int index in r.SolutionIndices){int t=Array.IndexOf(active,colors[index]);if(t<0)rack.Add(colors[index]);else fill(t);bool again;do{again=false;for(int n=0;n<rack.Count;n++){t=Array.IndexOf(active,rack[n]);if(t<0)continue;rack.RemoveAt(n);fill(t);again=true;break;}}while(again);peak=Math.Max(peak,rack.Count);Assert.That(rack.Count,Is.LessThan(5));}Assert.That(rack,Is.Empty);Assert.That(peak,Is.EqualTo(4));Assert.That(next,Is.EqualTo(42));}}
[UnityTest]public IEnumerator AllSavedPalettesUseTheirLiveColorsAndOrders(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Palettes();yield return new ExitPlayMode();}
static IEnumerator Palettes(){PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,26);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);var r=new WorkshopGuitarRecipe();for(int variant=0;variant<6;variant++){WorkshopRunSave.Write(Id,"palette-seed",new int[0],variant,"new-palette");ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>().ToDictionary(h=>h.name);var colors=r.Colors.SelectMany(c=>c).ToArray();for(int i=0;i<r.FlatNames.Length;i++)Assert.That(heads[r.FlatNames[i]].ColorId,Is.EqualTo(WorkshopReplayLayout.Map((ScrewColorId)colors[i],variant)));var orders=(ScrewColorId[])typeof(Radio3DPuzzle).GetField("traySequence",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(p);CollectionAssert.AreEqual(r.Orders.Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,variant)),orders);string attempt=p.AttemptId;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.LayoutSeed,Is.EqualTo(variant));Assert.That(p.AttemptId,Is.EqualTo(attempt));Assert.That(p.RemovedCount,Is.Zero);}}
[UnityTest]public IEnumerator CollectionPlayUnlocksAfterRecordPlayerAndRetryKeepsItsOwnSave(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Navigation();yield return new ExitPlayMode();}
static void Click(string name){Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<UnityEngine.EventSystems.RaycastResult>();UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty,name);Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(target),name);UnityEngine.EventSystems.ExecuteEvents.Execute(target,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);}
static IEnumerator Navigation(){PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);foreach(var l in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(l.Id));PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,25);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear(Id);WorkshopRunSave.Write("music-room-001","other",new int[0],5,"keep-record-player");ThreeDBoardNavigation.OpenMusicRoom();yield return null;yield return null;Assert.That(GameObject.Find("Electric Guitar Preview").GetComponent<UnityEngine.UI.RawImage>().texture,Is.Not.Null);var play=GameObject.Find("Start Electric Guitar").GetComponent<UnityEngine.UI.Button>();Assert.That(play.interactable,Is.False);Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.False);WorkshopLevelProgress.Complete("music-room-001");ThreeDBoardNavigation.OpenMusicRoom();yield return null;yield return null;Assert.That(GameObject.Find("Start Electric Guitar").GetComponent<UnityEngine.UI.Button>().interactable,Is.True);CaptureUi("GuitarCollection");Click("Start Electric Guitar");yield return null;yield return null;Time.timeScale=20;var p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.GetComponent<Guitar3DPrototypeBootstrap>(),Is.Not.Null);string attempt=p.AttemptId;var waiting=Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DScrew>().Where(h=>h.IsAccessible&&!p.HasMatchingTray(h.ColorId)).Take(5).ToArray();foreach(var h in waiting){Assert.That(p.TryAdd(h),Is.True);yield return WorkshopArcadeCabinetTests.Settle(p);}Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));p.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);Assert.That(p.AttemptId,Is.Not.EqualTo(attempt));Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopRunSave.Read("music-room-001").attemptId,Is.EqualTo("keep-record-player"));}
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
                var recipe = new WorkshopGuitarRecipe(); var solution = recipe.Solution; Assert.That(input.TotalCount, Is.EqualTo(126)); Assert.That(puzzle.TotalPlateCount, Is.EqualTo(12)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                AuditSurfaces(input.Radio.GetComponentsInChildren<Radio3DPlate>());
                GameObject.Find("Turn Toy Tip")?.SetActive(false);
                WorkshopCarReplayTests.Capture("Guitar" + (hints ? "Tablet" : "Phone") + seed);
                string attempt = puzzle.AttemptId; int peak = 0;
                for (int n = 0; n < 126; n++)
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
                    if (n == 3 || n == 63)
                    {
                        int rack = puzzle.Rack.Count; ThreeDBoardNavigation.OpenHome(); yield return null; yield return null;
                        ThreeDBoardNavigation.OpenLevel(Id); yield return null; yield return null;
                        input = Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle = input.GetComponent<Radio3DPuzzle>();
                        Assert.That(puzzle.RemovedCount, Is.EqualTo(n + 1)); Assert.That(puzzle.Rack.Count, Is.EqualTo(rack));
                        Assert.That(puzzle.AttemptId, Is.EqualTo(attempt)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                    }
                }
                Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won)); Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(12)); Assert.That(peak, Is.LessThanOrEqualTo(4)); if (!hints) Assert.That(peak, Is.EqualTo(4));
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(WorkshopLives.Count, Is.EqualTo(5)); Assert.That(puzzle.CoinReward, Is.EqualTo(seed == 0 ? 15 : 3));
                input.ResetExperiment(); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
            }
            Assert.That(WorkshopEconomy.Coins, Is.EqualTo(18));
        }

        [UnityTest] public IEnumerator ToolsAndExtraTrayResumeThenResetWithTheAttempt()
        { EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return CheckTools(); yield return new ExitPlayMode(); }
        private static IEnumerator CheckTools()
        {
            WorkshopRunSave.Clear(Id); PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            WorkshopRunSave.Write("music-room-001", "other", new int[0], 5, "other-attempt");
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
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(input.TotalCount, Is.EqualTo(126));
            Assert.That(WorkshopRunSave.Read("music-room-001").attemptId, Is.EqualTo("other-attempt"));
            ThreeDBoardNavigation.OpenMusicRoom(); yield return null; yield return null;
            Assert.That(GameObject.Find("Electric Guitar Preview").GetComponent<UnityEngine.UI.RawImage>().texture, Is.Not.Null);
        }
static void CaptureUi(string name){var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Camera>();var mode=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);Canvas.ForceUpdateCanvases();}}
[UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
}}
