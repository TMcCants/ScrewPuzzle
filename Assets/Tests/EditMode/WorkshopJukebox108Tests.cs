using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
 public class WorkshopJukebox108Tests:WorkshopRunTestIsolation
 {
 const string Id=WorkshopJukebox108Layout.LevelId,Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
 [UnityTest]public IEnumerator GeometryAndMounts(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        private static IEnumerator Inspect()
        {
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("retro-diner-005")); WorkshopRunSave.Clear("retro-diner-005"); ThreeDBoardNavigation.OpenLevel("retro-diner-005"); yield return null; yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();var nodes=new List<Node>();
            WorkshopCarReplayTests.Capture("Jukebox108Front"); var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(15,155,0);WorkshopCarReplayTests.Capture("Jukebox108Rear");input.Radio.rotation=rotation;
            input.Radio.rotation=Quaternion.Euler(80,0,0);WorkshopCarReplayTests.Capture("Jukebox108Under");input.Radio.rotation=rotation;

            
            foreach(var part in parts)part.gameObject.SetActive(false);foreach(var s in all)s.gameObject.SetActive(false);
            for(int f=0;f<parts.Length;f++)foreach(var s in parts[f].Fasteners)
            {
                s.gameObject.SetActive(true);var node=new Node{name=s.name,group=f,baseline=s.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                for(int p=0;p<parts.Length;p++){parts[p].gameObject.SetActive(true);if(!s.IsAccessible)covers.Add(p);parts[p].gameObject.SetActive(false);}
                for(int h=0;h<all.Length;h++){if(all[h]==s)continue;all[h].gameObject.SetActive(true);if(!s.IsAccessible)screwCovers.Add(h);all[h].gameObject.SetActive(false);}
                node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);s.gameObject.SetActive(false);
            }
            foreach(var p in parts)p.gameObject.SetActive(true);foreach(var s in all)s.gameObject.SetActive(true);
            System.IO.File.WriteAllText(Output+"Jukebox108Geometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
            Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty);
            Assert.That(nodes.Count,Is.EqualTo(108));Assert.That(parts.Length,Is.EqualTo(10));
            Assert.That(nodes.Where(n=>n.group==0||n.group==1).SelectMany(n=>n.covers),Is.Empty,"Console and crown cannot depend on layers beneath them");
            foreach(var head in parts[5].Fasteners)
            {
                var p=input.Radio.InverseTransformPoint(head.transform.position);
                Assert.That(Vector2.Distance(new Vector2(p.x,p.y),new Vector2(0,1.03f)),Is.GreaterThan(.38f),"Keep record label clear");
                foreach(float x in new[]{-.77f,.77f})foreach(float y in new[]{.76f,.95f,1.14f})
                {
                    float dx=Mathf.Max(0,Mathf.Abs(p.x-x)-.19f),dy=Mathf.Max(0,Mathf.Abs(p.y-y)-.065f);
                    Assert.That(new Vector2(dx,dy).magnitude,Is.GreaterThan(.14f),"Keep song cards clear");
                }
            }
            foreach(var head in parts[0].Fasteners.Take(2))Assert.That(Mathf.Abs(input.Radio.InverseTransformPoint(head.transform.position).x),Is.GreaterThan(.70f),"Keep selector buttons clear");
        }

 [Test]public void PaletteMappingsPreserveBalancedFreeTrayRecipes()
 {
     var r=new WorkshopJukebox108Recipe();Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(108));Assert.That(r.Orders.Length,Is.EqualTo(36));
     for(int variant=0;variant<6;variant++)foreach(int c in Enumerable.Range(0,5))
     {
         int heads=r.Colors.SelectMany(a=>a).Count(v=>(int)WorkshopReplayLayout.Map((ScrewColorId)v,variant)==c);
         int orders=r.Orders.Count(v=>(int)WorkshopReplayLayout.Map((ScrewColorId)v,variant)==c);
         Assert.That(heads,Is.InRange(21,24));Assert.That(heads,Is.EqualTo(orders*3));
     }
 }
 [Test]public void ConsoleRequiresFourWaitingHolesBeforeTheNextOrders()
 {
     var r=new WorkshopJukebox108Recipe();CollectionAssert.AreEqual(new[]{2,4,2,4,2,4},r.Orders.Take(6));
     var initial=r.Colors[0].Concat(r.Colors[1]).Concat(r.Colors[2].Where((_,n)=>n!=13))
         .Concat(r.Colors[5].Where((_,n)=>new[]{1,2,8,10}.Contains(n)))
         .Concat(r.Colors[7].Where((_,n)=>n<4||n>=8)).Concat(r.Colors[9]).ToArray();
     foreach(int c in new[]{2,4})Assert.That(initial.Count(v=>v==c),Is.EqualTo(8),"Ninth match requires opening a real layer");
     Assert.That(r.Colors[0].Count(c=>c!=2&&c!=4),Is.EqualTo(4));
     foreach(int f in new[]{1,9})Assert.That(r.Colors[f].Count(c=>c!=2&&c!=4),Is.GreaterThan(4),"Crown/base cannot bypass console with four waiting holes");
     foreach(var colors in r.Colors)Assert.That(colors.Distinct().Count(),Is.GreaterThanOrEqualTo(4));
 }
 [Test]public void SeedsPreserveLegacyAndNewLayouts()
 {
     foreach(int seed in new[]{0,1,int.MaxValue,-1700,-1701,-1705})
     {WorkshopRunSave.Write(Id,"signature",new int[0],seed,"attempt");Assert.That(WorkshopJukebox108Layout.Select(),Is.EqualTo(seed));WorkshopRunSave.Clear(Id);}
     PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));Assert.That(WorkshopJukebox108Layout.Select(),Is.EqualTo(-1700));
 }
 [UnityTest,Timeout(360000)]public IEnumerator PhoneSolutionsAndResume(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
 [UnityTest,Timeout(360000)]public IEnumerator TabletHintsAndResume(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
 private static IEnumerator Solve(bool hints)
 {
     PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);
     foreach(int seed in new[]{-1700,-1705})
     {
         if(seed==-1700)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));else PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);
         WorkshopRunSave.Clear(Id);if(seed!=-1700)WorkshopRunSave.Write(Id,"new-recipe-build",new int[0],seed,"seeded");
         Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;Time.timeScale=12;
         var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopJukebox108Recipe();
         Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(input.TotalCount,Is.EqualTo(108));Assert.That(p.TotalPlateCount,Is.EqualTo(10));
         var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var palette=parts.SelectMany(a=>a.Fasteners).ToDictionary(s=>s.name,s=>s.ColorId);
         AuditSurfaces(parts);
         foreach(var part in parts)for(int a=0;a<part.Fasteners.Length;a++)for(int b=a+1;b<part.Fasteners.Length;b++)
         {var x=part.Fasteners[a];var y=part.Fasteners[b];if(Vector3.Dot(x.transform.up,y.transform.up)>.99f)Assert.That(Vector3.Distance(x.transform.position,y.transform.position),Is.GreaterThan(.25f),x.name+" overlaps "+y.name);}
         WorkshopCarReplayTests.Capture("Jukebox108-"+(-seed)+(hints?"Tablet":"Phone"));
         string attempt=p.AttemptId;int peak=0;bool resumedFull=false,resumedDeep=false;
         for(int n=0;n<108;n++)
         {
             var s=hints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();
             Assert.That(s,Is.Not.Null,"Hint "+n);Assert.That(s.name,Is.EqualTo(r.Solution[n]));
             Assert.That(s.IsAccessible,Is.True,s.name+": "+s.LockReason);
             Assert.That(input.FrameScrewForHint(s),Is.True,s.name+" needs a reachable view");
             var point=input.View.WorldToScreenPoint(s.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(s));
             input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,s.name);yield return WorkshopArcadeCabinetTests.Settle(p);
             peak=Mathf.Max(peak,p.Rack.Count);Assert.That(p.Rack.Count,Is.LessThan(5));
             if(!resumedFull && p.Rack.Count==4 || !resumedDeep && n==54)
             {
                 if(p.Rack.Count==4)resumedFull=true;if(n==54)resumedDeep=true;int count=p.Rack.Count;
                 ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                 input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                 Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.RemovedCount,Is.EqualTo(n+1));Assert.That(p.Rack.Count,Is.EqualTo(count));Assert.That(p.AttemptId,Is.EqualTo(attempt));
                 foreach(var h in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(h.ColorId,Is.EqualTo(palette[h.name]));
             }
         }
         Assert.That(resumedFull && resumedDeep,Is.True);Assert.That(peak,Is.EqualTo(4));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(p.ReleasedPlateCount,Is.EqualTo(10));
         Assert.That(p.Trays[2].IsOpen||p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(p.CoinReward,Is.EqualTo(seed==-1700?15:3));
         input.ResetExperiment();Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(input.TotalCount,Is.EqualTo(108));
     }
     Assert.That(WorkshopEconomy.Coins,Is.EqualTo(18));
 }
 private static void AuditSurfaces(Radio3DPlate[] parts)
 {
     foreach(var part in parts)
     {
         var copies=new List<GameObject>();var meshes=new List<MeshCollider>();
         foreach(var renderer in part.GetComponentsInChildren<MeshRenderer>())
         {
             if(!renderer.enabled || renderer.GetComponentInParent<Radio3DScrew>()!=null)continue;var filter=renderer.GetComponent<MeshFilter>();if(filter==null)continue;
             var copy=new GameObject("Temporary surface audit");copy.transform.SetParent(renderer.transform,false);var collider=copy.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;copies.Add(copy);meshes.Add(collider);
         }
         Physics.SyncTransforms();
         foreach(var screw in part.Fasteners)
         {
             var ray=new Ray(screw.transform.position+screw.transform.up*2,-screw.transform.up);float nearest=float.PositiveInfinity;Vector3 point=Vector3.zero;
             foreach(var mesh in meshes)if(mesh.Raycast(ray,out var hit,4)&&hit.distance<nearest){nearest=hit.distance;point=hit.point;}
             Assert.That(nearest,Is.LessThan(float.PositiveInfinity),screw.name+" lacks a rendered mount");
             Assert.That(Vector3.Distance(point,screw.transform.position-screw.transform.up*(.04f*part.transform.parent.lossyScale.x)),Is.LessThan(.015f),screw.name+" floats above its rendered part");
         }
         foreach(var copy in copies)Object.DestroyImmediate(copy);
     }
 }


 [UnityTest,Timeout(240000)]public IEnumerator LegacyOneHundredNinetyTwoScrewSaveStillResumesAndCompletes(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Legacy();yield return new ExitPlayMode();}
 private static IEnumerator Legacy()
 {
     PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Write(Id,"legacy-rebuild",new int[0],0,"legacy");
     ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;Time.timeScale=12;
     var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();Assert.That(input.TotalCount,Is.EqualTo(192));Assert.That(p.LayoutSeed,Is.EqualTo(0));
     var expected=new WorkshopJukeboxSodaRecipe(true);var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();
     for(int f=0;f<parts.Length;f++)for(int n=0;n<parts[f].Fasteners.Length;n++)Assert.That(parts[f].Fasteners[n].ColorId,Is.EqualTo((ScrewColorId)expected.Colors[f][n]),"Exact legacy palette");
     for(int n=0;n<192;n++)
     {
         Assert.That(p.TryAdd(GameObject.Find(new WorkshopJukeboxSodaRecipe(true).Solution[n]).GetComponent<Radio3DScrew>()),Is.True);
         yield return WorkshopArcadeCabinetTests.Settle(p);
         if(n==11){string attempt=p.AttemptId;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();Assert.That(input.TotalCount,Is.EqualTo(192));Assert.That(p.LayoutSeed,Is.EqualTo(0));Assert.That(p.RemovedCount,Is.EqualTo(12));Assert.That(p.AttemptId,Is.EqualTo(attempt));}
     }
     Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
 }
 [UnityTest]public IEnumerator OverflowLossRetryAndZeroMoveSaveKeepOneHundredEightScrews(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Lose();yield return new ExitPlayMode();}
 private static IEnumerator Lose()
 {
     PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));WorkshopRunSave.Clear(Id);
     ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;Time.timeScale=12;
     var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();Assert.That(WorkshopRunSave.Read(Id).layoutSeed,Is.EqualTo(-1700));
     var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible&&!p.HasMatchingTray(s.ColorId)).Take(5).ToArray();Assert.That(waiting.Length,Is.EqualTo(5));
     foreach(var s in waiting){Assert.That(p.TryAdd(s),Is.True);yield return WorkshopArcadeCabinetTests.Settle(p);}
     Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));p.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));Assert.That(p.Retry(),Is.True);Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));
     string attempt=p.AttemptId;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
     input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();Assert.That(input.TotalCount,Is.EqualTo(108));Assert.That(p.LayoutSeed,Is.EqualTo(-1700));Assert.That(p.AttemptId,Is.EqualTo(attempt));Assert.That(p.RemovedCount,Is.Zero);
 }

 [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}

