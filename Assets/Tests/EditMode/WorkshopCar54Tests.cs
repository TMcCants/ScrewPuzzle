using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
 public class WorkshopCar54Tests:WorkshopRunTestIsolation
 {
 const string Id=WorkshopCarReplay.LevelId,Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
 [UnityTest]public IEnumerator GeometryAndMounts(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
        [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
        [Serializable]public class Node{public string name;public int group;public int[] covers,screwCovers;public string baseline;}
        private static IEnumerator Inspect()
        {
            PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-002")); WorkshopRunSave.Clear("toy-shop-002");WorkshopRunSave.Write(Id,"legacy",new int[0],200,"legacy"); ThreeDBoardNavigation.OpenLevel("toy-shop-002"); yield return null; yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();var nodes=new List<Node>();
            WorkshopCarReplayTests.Capture("Car54Front"); var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(15,155,0);WorkshopCarReplayTests.Capture("Car54Rear");input.Radio.rotation=rotation;
            
            foreach(var part in parts)part.gameObject.SetActive(false);foreach(var s in all)s.gameObject.SetActive(false);
            for(int f=0;f<parts.Length;f++)foreach(var s in parts[f].Fasteners)
            {
                s.gameObject.SetActive(true);var node=new Node{name=s.name,group=f,baseline=s.LockReason};var covers=new List<int>();var screwCovers=new List<int>();
                for(int p=0;p<parts.Length;p++){parts[p].gameObject.SetActive(true);if(!s.IsAccessible)covers.Add(p);parts[p].gameObject.SetActive(false);}
                for(int h=0;h<all.Length;h++){if(all[h]==s)continue;all[h].gameObject.SetActive(true);if(!s.IsAccessible)screwCovers.Add(h);all[h].gameObject.SetActive(false);}
                node.covers=covers.ToArray();node.screwCovers=screwCovers.ToArray();nodes.Add(node);s.gameObject.SetActive(false);
            }
            foreach(var p in parts)p.gameObject.SetActive(true);foreach(var s in all)s.gameObject.SetActive(true);
            System.IO.File.WriteAllText(Output+"Car54Geometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes.ToArray()},true));
            Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)).Select(n=>n.name+": "+n.baseline),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty);
        }



 [Test]public void FourRecipesBalanceAllFiveColorsAndWholeTrays()
 {
     foreach(int seed in Enumerable.Range(200,4))
     {
         var r=new WorkshopCar54Recipe(seed);Assert.That(r.Colors.Sum(a=>a.Length),Is.EqualTo(54));Assert.That(r.Solution.Distinct().Count(),Is.EqualTo(54));Assert.That(r.Orders.Length,Is.EqualTo(18));
         foreach(int c in Enumerable.Range(0,5))Assert.That(r.Colors.SelectMany(a=>a).Count(v=>v==c),Is.EqualTo(r.Orders.Count(v=>v==c)*3));
         foreach(var part in r.Colors)Assert.That(part.Distinct().Count(),Is.GreaterThanOrEqualTo(2));
     }
 }
 [Test]public void NewSeedsKeepOldSavesAndDiscoveryRewardsCompatible()
 {
     PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);WorkshopRunSave.Clear(Id);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));
     Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(400));
     foreach(int seed in new[]{0,4,101,103,200,201,203})
     {WorkshopRunSave.Write(Id,"signature",new int[0],seed,"attempt");Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(seed));WorkshopRunSave.Clear(Id);}
     Assert.That(WorkshopEconomy.RewardWin(Id,"old-variation",101),Is.EqualTo(8));
     Assert.That(WorkshopEconomy.RewardWin(Id,"same-new-version",201),Is.EqualTo(3),"Updating geometry must not award a paid discovery twice");
     Assert.That(WorkshopEconomy.RewardWin(Id,"new-two",202),Is.EqualTo(8));
     PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);WorkshopCarReplay.Remember(202,"new-two");Assert.That(WorkshopCarReplay.Select(),Is.EqualTo(403));
 }
 [UnityTest,Timeout(360000)]public IEnumerator PhoneSolutionsAndResume(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
 [UnityTest,Timeout(360000)]public IEnumerator TabletHintsAndResume(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
 private static IEnumerator Solve(bool hints)
 {
     PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);
     foreach(int seed in Enumerable.Range(200,4))
     {
         if(seed==200)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));else PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);
         WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,"legacy",new int[0],seed,"legacy");if(seed>200)WorkshopCarReplay.Remember(seed,"unpaid");
         Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;Time.timeScale=12;
         var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopCar54Recipe(seed);
         Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(input.TotalCount,Is.EqualTo(54));Assert.That(p.TotalPlateCount,Is.EqualTo(13));
         var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var palette=parts.SelectMany(a=>a.Fasteners).ToDictionary(s=>s.name,s=>s.ColorId);
         AuditSurfaces(parts);
         foreach(var part in parts)for(int a=0;a<part.Fasteners.Length;a++)for(int b=a+1;b<part.Fasteners.Length;b++)
         {var x=part.Fasteners[a];var y=part.Fasteners[b];if(Vector3.Dot(x.transform.up,y.transform.up)>.99f)Assert.That(Vector3.Distance(x.transform.position,y.transform.position),Is.GreaterThan(.25f),x.name+" overlaps "+y.name);}
         WorkshopCarReplayTests.Capture("Car54-"+seed+(hints?"Tablet":"Phone"));
         string attempt=p.AttemptId;int peak=0;bool resumedFull=false,resumedDeep=false;
         for(int n=0;n<54;n++)
         {
             var s=hints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();
             Assert.That(s,Is.Not.Null,"Hint "+n);Assert.That(s.name,Is.EqualTo(r.Solution[n]));
             Assert.That(s.IsAccessible,Is.True,s.name+": "+s.LockReason);
             Assert.That(input.FrameScrewForHint(s),Is.True,s.name+" needs a reachable view");
             var point=input.View.WorldToScreenPoint(s.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(s));
             input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,s.name);yield return WorkshopArcadeCabinetTests.Settle(p);
             peak=Mathf.Max(peak,p.Rack.Count);Assert.That(p.Rack.Count,Is.LessThan(5));
             if(!resumedFull && p.Rack.Count==(seed==200?3:4) || !resumedDeep && n==27)
             {
                 if(p.Rack.Count==(seed==200?3:4))resumedFull=true;if(n==27)resumedDeep=true;int count=p.Rack.Count;
                 ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                 input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                 Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.RemovedCount,Is.EqualTo(n+1));Assert.That(p.Rack.Count,Is.EqualTo(count));Assert.That(p.AttemptId,Is.EqualTo(attempt));
                 foreach(var h in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(h.ColorId,Is.EqualTo(palette[h.name]));
             }
         }
         Assert.That(resumedFull && resumedDeep,Is.True);Assert.That(peak,Is.EqualTo(seed==200?3:4));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(p.ReleasedPlateCount,Is.EqualTo(13));
         Assert.That(p.Trays[2].IsOpen||p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(p.CoinReward,Is.EqualTo(seed==200?15:8));
         input.ResetExperiment();Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(input.TotalCount,Is.EqualTo(54));
     }
     Assert.That(WorkshopEconomy.Coins,Is.EqualTo(39));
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
             Assert.That(Vector3.Distance(point,screw.transform.position-screw.transform.up*.04f),Is.LessThan(.015f),screw.name+" floats above its rendered part");
         }
         foreach(var copy in copies)Object.DestroyImmediate(copy);
     }
 }

 [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}


