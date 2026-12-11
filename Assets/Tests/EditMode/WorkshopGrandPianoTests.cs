using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {public class WorkshopGrandPianoTests:WorkshopRunTestIsolation {
const string Id="music-room-006",Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
[Serializable]public class Geometry{public string[] names;public Node[] nodes;}
[Serializable]public class Node{public string name;public int group,color;public int[] covers,screwCovers;public string baseline;public Vector3 p,n;public bool accessible;}
[UnityTest]public IEnumerator GeometryAndMounts(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
static IEnumerator Inspect(){PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,30);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));WorkshopRunSave.Clear(Id);Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();WorkshopCarReplayTests.Capture("GrandPianoFront");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(-12,150,0);WorkshopCarReplayTests.Capture("GrandPianoRear");input.Radio.rotation=Quaternion.Euler(80,0,0);WorkshopCarReplayTests.Capture("GrandPianoUnder");input.Radio.rotation=rotation;var nodes=all.Select(h=>new Node{name=h.name,color=(int)h.ColorId,group=Array.FindIndex(parts,p=>p.Fasteners.Contains(h)),p=input.Radio.InverseTransformPoint(h.transform.position),n=input.Radio.InverseTransformDirection(h.transform.up),accessible=h.IsAccessible}).ToArray();foreach(var part in parts)part.gameObject.SetActive(false);foreach(var head in all)head.gameObject.SetActive(false);for(int i=0;i<all.Length;i++){var head=all[i];head.gameObject.SetActive(true);nodes[i].baseline=head.LockReason;var covers=new List<int>();var heads=new List<int>();for(int f=0;f<parts.Length;f++){parts[f].gameObject.SetActive(true);if(!head.IsAccessible)covers.Add(f);parts[f].gameObject.SetActive(false);}for(int j=0;j<all.Length;j++){if(j==i)continue;all[j].gameObject.SetActive(true);if(!head.IsAccessible)heads.Add(j);all[j].gameObject.SetActive(false);}nodes[i].covers=covers.ToArray();nodes[i].screwCovers=heads.ToArray();head.gameObject.SetActive(false);}foreach(var part in parts)part.gameObject.SetActive(true);foreach(var head in all)head.gameObject.SetActive(true);System.IO.File.WriteAllText(Output+"GrandPianoGeometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes},true));Assert.That(all.Length,Is.EqualTo(144));Assert.That(parts.Length,Is.EqualTo(15));Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"Own geometry blocks a fastener");AuditSurfaces(parts);var r=new WorkshopGrandPianoRecipe();foreach(var route in new[]{r.SolutionIndices,r.AlternateSolutionIndices}){var removed=new HashSet<int>();var left=r.Counts.ToArray();int first=-1;foreach(int i in route){Assert.That(nodes[i].covers.All(f=>left[f]==0),Is.True,nodes[i].name);Assert.That(nodes[i].screwCovers.All(removed.Contains),Is.True,nodes[i].name);removed.Add(i);if(--left[nodes[i].group]==0&&first<0)first=nodes[i].group;}Assert.That(first,Is.EqualTo(route==r.SolutionIndices?0:1));}foreach(int f in new[]{0,1})Assert.That(parts[f].Fasteners.Count(h=>h.ColorId!=ScrewColorId.Yellow&&h.ColorId!=ScrewColorId.Green),Is.EqualTo(4));foreach(var part in parts.Where((part,f)=>f>1&&part.Fasteners.All(h=>h.IsAccessible)))Assert.That(part.Fasteners.Count(h=>h.ColorId!=ScrewColorId.Yellow&&h.ColorId!=ScrewColorId.Green),Is.GreaterThan(4));var pairs=Neighbors(nodes);Assert.That(pairs.Count,Is.EqualTo(198));Assert.That(pairs.Count(pair=>{var i=pair.Split(',').Select(int.Parse).ToArray();return nodes[i[0]].color==nodes[i[1]].color;}),Is.LessThanOrEqualTo(4));CaptureShelf(input);}
        private static void CaptureShelf(Radio3DInteraction input)
        {
            var transforms = input.Radio.GetComponentsInChildren<Transform>(); var layers = transforms.Select(t => t.gameObject.layer).ToArray();
            var rotation = input.Radio.rotation; input.Radio.rotation = Quaternion.Euler(-22, -24, 0);
            var obj = new GameObject("Tabletop GrandPiano Shelf Camera"); var view = obj.AddComponent<Camera>();
            var target = new RenderTexture(1024, 512, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; var texture = new Texture2D(1024, 512, TextureFormat.RGBA32, false); var previous = RenderTexture.active;
            try
            {
                foreach (var t in transforms) t.gameObject.layer = 31;
                view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = Color.clear; view.cullingMask = 1 << 31; view.orthographic = true; var bounds = new Bounds(input.Radio.position, Vector3.zero); foreach(var renderer in input.Radio.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                view.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / 2f) * 1.08f;
                view.transform.position = bounds.center + Vector3.back * 10; view.transform.LookAt(bounds.center);
                view.targetTexture = target; view.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 1024, 512), 0, 0); texture.Apply();
                System.IO.File.WriteAllBytes(Output + "GrandPianoShelf.png", texture.EncodeToPNG());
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

[Test]public void Level30FollowsSaxophoneAndPreservesApprovedCollections(){Assert.That(WorkshopLevels.Find(Id).Number,Is.EqualTo(30));Assert.That(WorkshopLevels.Next("music-room-005").Id,Is.EqualTo(Id));Assert.That(WorkshopLevels.Find(Id).CollectionId,Is.EqualTo(WorkshopCollections.MusicRoom));PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);foreach(var l in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(l.Id));PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,29);Assert.That(WorkshopLevelProgress.IsUnlocked(Id),Is.False);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("music-room-005"),1);Assert.That(WorkshopLevelProgress.IsUnlocked(Id),Is.True);Assert.That(WorkshopCollections.Levels(WorkshopCollections.ToyShop).Count(),Is.EqualTo(12));Assert.That(WorkshopCollections.Levels(WorkshopCollections.RetroDiner).Count(),Is.EqualTo(6));Assert.That(WorkshopCollections.Levels(WorkshopCollections.VintageArcade).Count(),Is.EqualTo(6));Assert.That(WorkshopCollections.Levels(WorkshopCollections.MusicRoom).Count(),Is.EqualTo(6));Assert.That(ThreeDBoardNavigation.BuildScenes(ThreeDBoardNavigation.Home).Length,Is.EqualTo(WorkshopLevels.All.Count+7));Assert.That(ThreeDBoardNavigation.NextScene(Id),Is.EqualTo(WorkshopLevels.Next(Id)?.Scene ?? ThreeDBoardNavigation.MusicSelector));}
[Test]public void TwoOpeningsAndSixPalettesHaveBalancedFreeFourHoleRoutes(){var r=new WorkshopGrandPianoRecipe();foreach(var group in r.Colors)Assert.That(group.Distinct().Count(),Is.GreaterThanOrEqualTo(Math.Min(4,group.Length)));foreach(var route in new[]{r.SolutionIndices,r.AlternateSolutionIndices}){Assert.That(route.Distinct().Count(),Is.EqualTo(144));for(int v=0;v<6;v++){var colors=r.Colors.SelectMany(a=>a).Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,v)).ToArray();var orders=r.Orders.Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,v)).ToArray();for(int c=0;c<5;c++){int expected=Enumerable.Range(0,5).Where(source=>(int)WorkshopReplayLayout.Map((ScrewColorId)source,v)==c).Select(source=>source==2||source==4?27:30).Single();Assert.That(colors.Count(x=>(int)x==c),Is.EqualTo(expected));Assert.That(orders.Count(x=>(int)x==c),Is.EqualTo(expected/3));}int next=2,peak=0;var active=new[]{orders[0],orders[1]};var counts=new int[2];var rack=new List<ScrewColorId>();Action<int> fill=i=>{if(++counts[i]==3){counts[i]=0;active[i]=next<orders.Length?orders[next++]:(ScrewColorId)(-1);}};foreach(int i in route){int t=Array.IndexOf(active,colors[i]);if(t<0)rack.Add(colors[i]);else fill(t);bool again;do{again=false;for(int n=0;n<rack.Count;n++){t=Array.IndexOf(active,rack[n]);if(t<0)continue;rack.RemoveAt(n);fill(t);again=true;break;}}while(again);peak=Math.Max(peak,rack.Count);Assert.That(rack.Count,Is.LessThan(5));}Assert.That(rack,Is.Empty);Assert.That(peak,Is.EqualTo(4));Assert.That(next,Is.EqualTo(48));}}}
[UnityTest]public IEnumerator AllSavedPalettesUseLiveColorsOrdersAndOpeningRoutes(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Palettes();yield return new ExitPlayMode();}
static IEnumerator Palettes(){PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,30);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);var r=new WorkshopGrandPianoRecipe();for(int v=0;v<6;v++){WorkshopRunSave.Write(Id,"palette",new int[0],v,"new-palette");ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>().ToDictionary(h=>h.name);var colors=r.Colors.SelectMany(a=>a).ToArray();for(int i=0;i<r.FlatNames.Length;i++)Assert.That(heads[r.FlatNames[i]].ColorId,Is.EqualTo(WorkshopReplayLayout.Map((ScrewColorId)colors[i],v)));CollectionAssert.AreEqual(v%2==0?r.Solution:r.AlternateSolution,input.PreferredHintOrder);var orders=(ScrewColorId[])typeof(Radio3DPuzzle).GetField("traySequence",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(p);CollectionAssert.AreEqual(r.Orders.Select(c=>WorkshopReplayLayout.Map((ScrewColorId)c,v)),orders);string attempt=p.AttemptId;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.LayoutSeed,Is.EqualTo(v));Assert.That(p.AttemptId,Is.EqualTo(attempt));Assert.That(p.RemovedCount,Is.Zero);}}
[UnityTest]public IEnumerator CollectionPlayUnlocksAfterSaxophoneAndRetryKeepsItsOwnSave(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Navigation();yield return new ExitPlayMode();}
static IEnumerator ScrollLastCard(){Canvas.ForceUpdateCanvases();var scroll=Object.FindFirstObjectByType<UnityEngine.UI.ScrollRect>();var rect=scroll.viewport;Vector2 start=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){position=start,button=UnityEngine.EventSystems.PointerEventData.InputButton.Left};var hits=new List<UnityEngine.EventSystems.RaycastResult>();UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty);Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IBeginDragHandler>(hits[0].gameObject),Is.EqualTo(scroll.gameObject));UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.beginDragHandler);pointer.position=start+Vector2.up*600;pointer.delta=Vector2.up*600;UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.dragHandler);UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.endDragHandler);scroll.StopMovement();yield return null;Canvas.ForceUpdateCanvases();Assert.That(scroll.content.anchoredPosition.y,Is.GreaterThan(0));}
static void Click(string name){Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var pointer=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<UnityEngine.EventSystems.RaycastResult>();UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);Assert.That(hits,Is.Not.Empty,name);Assert.That(UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject),Is.EqualTo(target),name);UnityEngine.EventSystems.ExecuteEvents.Execute(target,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);}
static IEnumerator Navigation(){WorkshopPolishTests.SetGameView(540,960);yield return null;yield return null;PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);foreach(var l in WorkshopLevels.All)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(l.Id));PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,29);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear(Id);WorkshopRunSave.Write("music-room-005","other",new int[0],5,"keep-saxophone");ThreeDBoardNavigation.OpenMusicRoom();yield return null;yield return null;Assert.That(GameObject.Find("Grand Piano Preview").GetComponent<UnityEngine.UI.RawImage>().texture,Is.Not.Null);Assert.That(GameObject.Find("Start Grand Piano").GetComponent<UnityEngine.UI.Button>().interactable,Is.False);Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.False);WorkshopLevelProgress.Complete("music-room-005");ThreeDBoardNavigation.OpenMusicRoom();yield return null;yield return null;Assert.That(GameObject.Find("Start Grand Piano").GetComponent<UnityEngine.UI.Button>().interactable,Is.True);yield return ScrollLastCard();CaptureUi("GrandPianoCollection");Click("Start Grand Piano");yield return null;yield return null;Time.timeScale=20;var p=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(p.GetComponent<GrandPiano3DPrototypeBootstrap>(),Is.Not.Null);string attempt=p.AttemptId;var waiting=Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DScrew>().Where(h=>h.IsAccessible&&!p.HasMatchingTray(h.ColorId)).Take(5).ToArray();foreach(var h in waiting){Assert.That(p.TryAdd(h),Is.True);yield return WorkshopArcadeCabinetTests.Settle(p);}Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));p.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);Assert.That(p.AttemptId,Is.Not.EqualTo(attempt));Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopRunSave.Read("music-room-005").attemptId,Is.EqualTo("keep-saxophone"));}
        [UnityTest, Timeout(480000)] public IEnumerator PhoneTapsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(540, 960); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(false); yield return new ExitPlayMode(); }
        [UnityTest, Timeout(480000)] public IEnumerator TabletHintsResumeAndComplete()
        { WorkshopPolishTests.SetGameView(1280, 800); EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return Solve(true); yield return new ExitPlayMode(); }
        [UnityTest,Timeout(360000)]public IEnumerator ExposedInteriorPhoneCampaign()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false,new[]{0});yield return new ExitPlayMode();}
        private static IEnumerator Solve(bool hints,int[] seeds=null)
        {
            WorkshopPolishTests.SetGameView(hints ? 1280 : 540, hints ? 800 : 960); yield return null; yield return null;
            Assert.That(Screen.width, Is.EqualTo(hints ? 1280 : 540), "Play-mode test resolution");
            PlayerPrefs.SetString(WorkshopEconomy.Key, "{\"coins\":0,\"bonusPolicy\":1}"); PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey, 1);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            foreach (int seed in seeds ?? new[] { 0, 5 })
            {
                WorkshopRunSave.Clear(Id); if (seed == 0) PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); else { PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id), 1); WorkshopRunSave.Write(Id, "seeded", new int[0], seed, "seeded"); }
                Assert.That(ThreeDBoardNavigation.OpenLevel(Id), Is.True); yield return null; yield return null; Time.timeScale = 12;
                var input = Object.FindFirstObjectByType<Radio3DInteraction>(); var puzzle = input.GetComponent<Radio3DPuzzle>();
                var recipe = new WorkshopGrandPianoRecipe(); var solution = seed%2==0?recipe.Solution:recipe.AlternateSolution; Assert.That(input.TotalCount, Is.EqualTo(144)); Assert.That(puzzle.TotalPlateCount, Is.EqualTo(15)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                AuditSurfaces(input.Radio.GetComponentsInChildren<Radio3DPlate>());
                GameObject.Find("Turn Toy Tip")?.SetActive(false);
                WorkshopCarReplayTests.Capture("GrandPiano" + (hints ? "Tablet" : "Phone") + seed);
                string attempt = puzzle.AttemptId; int peak = 0;
                for (int n = 0; n < 144; n++)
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
                    if (n == 3 || n == 71)
                    {
                        int rack = puzzle.Rack.Count; ThreeDBoardNavigation.OpenHome(); yield return null; yield return null;
                        ThreeDBoardNavigation.OpenLevel(Id); yield return null; yield return null;
                        input = Object.FindFirstObjectByType<Radio3DInteraction>(); puzzle = input.GetComponent<Radio3DPuzzle>();
                        Assert.That(puzzle.RemovedCount, Is.EqualTo(n + 1)); Assert.That(puzzle.Rack.Count, Is.EqualTo(rack));
                        Assert.That(puzzle.AttemptId, Is.EqualTo(attempt)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
                    }
                }
                Assert.That(puzzle.State, Is.EqualTo(Radio3DPuzzle.PuzzleState.Won)); Assert.That(puzzle.ReleasedPlateCount, Is.EqualTo(15)); Assert.That(peak, Is.LessThanOrEqualTo(4)); if (!hints) Assert.That(peak, Is.EqualTo(4));
                Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(WorkshopLives.Count, Is.EqualTo(5)); Assert.That(puzzle.CoinReward, Is.EqualTo(seed == 0 ? 15 : 3));
                input.ResetExperiment(); Assert.That(puzzle.RemovedCount, Is.Zero); Assert.That(puzzle.CurrentRackCapacity, Is.EqualTo(5)); Assert.That(puzzle.LayoutSeed, Is.EqualTo(seed));
            }
            Assert.That(WorkshopEconomy.Coins, Is.EqualTo(seeds==null?18:seeds.Sum(seed=>seed==0?15:3)));
        }

        [UnityTest] public IEnumerator ToolsAndExtraTrayResumeThenResetWithTheAttempt()
        { EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio); yield return new EnterPlayMode(); yield return CheckTools(); yield return new ExitPlayMode(); }
        private static IEnumerator CheckTools()
        {
            WorkshopRunSave.Clear(Id); PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id)); PlayerPrefs.DeleteKey(WorkshopLives.Key);
            WorkshopRunSave.Write("music-room-005", "other", new int[0], 5, "other-attempt");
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
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen, Is.False); Assert.That(input.TotalCount, Is.EqualTo(144));
            Assert.That(WorkshopRunSave.Read("music-room-005").attemptId, Is.EqualTo("other-attempt"));
            ThreeDBoardNavigation.OpenMusicRoom(); yield return null; yield return null;
            Assert.That(GameObject.Find("Grand Piano Preview").GetComponent<UnityEngine.UI.RawImage>().texture, Is.Not.Null);
        }
static void CaptureUi(string name){var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Camera>();var mode=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+name+".png",texture.EncodeToPNG());}finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);Canvas.ForceUpdateCanvases();}}
[UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
}}
