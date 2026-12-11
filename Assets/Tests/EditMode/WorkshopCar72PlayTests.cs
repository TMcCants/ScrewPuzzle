using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
 public class WorkshopCar72PlayTests:WorkshopRunTestIsolation
 {
 const string Id=WorkshopCarReplay.LevelId,Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
 [UnityTest,Timeout(360000)]public IEnumerator PhoneSolutionsAndResume(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(false);yield return new ExitPlayMode();}
 [UnityTest,Timeout(360000)]public IEnumerator TabletHintsAndResume(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(true);yield return new ExitPlayMode();}
 private static IEnumerator Solve(bool hints)
 {
     PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopCarReplay.SelectionKey);
     foreach(int seed in Enumerable.Range(400,4))
     {
         if(seed==400)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));else PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);
         WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,WorkshopCar72Layout.Signature,new int[0],seed,"new-pilot");if(seed>400)WorkshopCarReplay.Remember(seed,"unpaid");
         Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;Time.timeScale=12;
         var input=Object.FindFirstObjectByType<Radio3DInteraction>();var p=input.GetComponent<Radio3DPuzzle>();var r=new WorkshopCar72Recipe(seed);
         Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(input.TotalCount,Is.EqualTo(72));Assert.That(p.TotalPlateCount,Is.EqualTo(13));
         var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var palette=parts.SelectMany(a=>a.Fasteners).ToDictionary(s=>s.name,s=>s.ColorId);
         AuditSurfaces(parts);
         foreach(var part in parts)for(int a=0;a<part.Fasteners.Length;a++)for(int b=a+1;b<part.Fasteners.Length;b++)
         {var x=part.Fasteners[a];var y=part.Fasteners[b];if(Vector3.Dot(x.transform.up,y.transform.up)>.99f)Assert.That(Vector3.Distance(x.transform.position,y.transform.position),Is.GreaterThan(.25f),x.name+" overlaps "+y.name);}
         WorkshopCarReplayTests.Capture("Car72-"+seed+(hints?"Tablet":"Phone"));
         string attempt=p.AttemptId;int peak=0;bool resumedFull=false,resumedDeep=false;
         for(int n=0;n<72;n++)
         {
             var s=hints?input.FindHint():GameObject.Find(r.Solution[n]).GetComponent<Radio3DScrew>();
             Assert.That(s,Is.Not.Null,"Hint "+n);if(!hints)Assert.That(s.name,Is.EqualTo(r.Solution[n]));
             Assert.That(s.IsAccessible,Is.True,s.name+": "+s.LockReason);
             Assert.That(input.FrameScrewForHint(s),Is.True,s.name+" needs a reachable view");
             var point=input.View.WorldToScreenPoint(s.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(s));
             input.BeginPointer(point);input.EndPointer(point);Assert.That(s.IsRemoved,Is.True,s.name);yield return WorkshopArcadeCabinetTests.Settle(p);
             peak=Mathf.Max(peak,p.Rack.Count);Assert.That(p.Rack.Count,Is.LessThan(5));
             if(!resumedFull && (hints?n==3:p.Rack.Count>=3) || !resumedDeep && n==27)
             {
                 if(hints?n==3:p.Rack.Count>=3)resumedFull=true;if(n==27)resumedDeep=true;int count=p.Rack.Count;
                 ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                 input=Object.FindFirstObjectByType<Radio3DInteraction>();p=input.GetComponent<Radio3DPuzzle>();
                 Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.RemovedCount,Is.EqualTo(n+1));Assert.That(p.Rack.Count,Is.EqualTo(count));Assert.That(p.AttemptId,Is.EqualTo(attempt));
                 foreach(var h in input.Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(h.ColorId,Is.EqualTo(palette[h.name]));
             }
         }
         Assert.That(resumedFull && resumedDeep,Is.True);Assert.That(peak,Is.LessThanOrEqualTo(4));if(!hints)Assert.That(peak,Is.EqualTo(4));Assert.That(p.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(p.ReleasedPlateCount,Is.EqualTo(13));
         Assert.That(p.Trays[2].IsOpen||p.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));Assert.That(p.CoinReward,Is.EqualTo(seed==400?15:8));
         input.ResetExperiment();Assert.That(p.RemovedCount,Is.Zero);Assert.That(p.LayoutSeed,Is.EqualTo(seed));Assert.That(p.CurrentRackCapacity,Is.EqualTo(5));Assert.That(input.TotalCount,Is.EqualTo(72));
     }
     Assert.That(WorkshopEconomy.Coins,Is.EqualTo(39));
 }
 private static void AuditSurfaces(Radio3DPlate[] parts){WorkshopCarWhacGeometryTests.AuditSurfaces(parts);}
 [UnityTearDown] public IEnumerator Cleanup(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
}}
