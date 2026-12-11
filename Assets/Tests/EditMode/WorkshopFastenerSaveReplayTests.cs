using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    // Exercise the real synchronous saved-action path, tray rules, assembly release,
    // victory and disk resume without waiting through thousands of flight animations.
    public sealed class WorkshopFastenerSaveReplayTests:WorkshopRunTestIsolation
    {
        [Serializable] private sealed class Unlocks { public int version=2;public string[] unlocked; }
        [Serializable] private sealed class Result { public string level;public int seed,removed,assemblies; }
        [Serializable] private sealed class Report { public Result[] clears; }
        [UnityTest,Timeout(1200000)] public IEnumerator AllBoardsKeepSolutionsAndMidGameSaves()
        {
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();
            yield return ReplayBoards();
            yield return new ExitPlayMode();
        }
        private static IEnumerator ReplayBoards()
        {
            PlayerPrefs.SetString(WorkshopProgressionPaths.Key,JsonUtility.ToJson(new Unlocks{unlocked=WorkshopLevels.All.Select(l=>l.Id).ToArray()}));
            PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var restore=typeof(Radio3DPuzzle).GetMethod("RestoreAction",flags);
            var check=typeof(Radio3DPuzzle).GetMethod("CheckVictory",flags);
            var signature=typeof(Radio3DPuzzle).GetProperty("SaveSignature",flags);
            var targets=typeof(Radio3DPuzzle).GetField("screws",flags);
            var results=new List<Result>();
            foreach(var level in WorkshopLevels.All)
            {
                int baselineSeed=0;string layoutSignature="";
                for(int variant=0;variant<2;variant++)
                {
                    WorkshopRunSave.Clear(level.Id);PlayerPrefs.DeleteKey(WorkshopLives.Key);
                    if(variant==0)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
                    else
                    {
                        int alternateSeed=baselineSeed<0?baselineSeed-5:baselineSeed+5;
                        WorkshopRunSave.Write(level.Id,layoutSignature+"audit-seed",Array.Empty<int>(),alternateSeed,"visibility-replay");
                    }
                    Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True,level.Id);yield return null;yield return null;
                    var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();var input=Object.FindFirstObjectByType<Radio3DInteraction>();
                    if(variant==0){baselineSeed=puzzle.LayoutSeed;layoutSignature=puzzle.ColorLayoutSignature;}
                    int seed=puzzle.LayoutSeed;var heads=(Radio3DScrew[])targets.GetValue(puzzle);
                    var order=input.PreferredHintOrder;
                    Assert.That(order,Is.Not.Null,level.Id+" needs an authored solution");
                    Assert.That(order.Length,Is.EqualTo(heads.Length),level.Id);
                    var indices=heads.Select((h,n)=>new {h.name,n}).ToDictionary(h=>h.name,h=>h.n);
                    var actions=new List<int>();string attempt=puzzle.AttemptId;string save=(string)signature.GetValue(puzzle);
                    for(int n=0;n<order.Length;n++)
                    {
                        int action=indices[order[n]];
                        Assert.That((bool)restore.Invoke(puzzle,new object[]{action}),Is.True,level.Id+" seed "+seed+" move "+n+" "+order[n]);
                        actions.Add(action);
                        Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Playing),level.Id+" rack overflow");
                        if(n==order.Length/2)
                        {
                            WorkshopRunSave.Write(level.Id,save,actions.ToArray(),seed,attempt);
                            ThreeDBoardNavigation.OpenHome();yield return null;
                            Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
                            Assert.That(puzzle.RemovedCount,Is.EqualTo(actions.Count),level.Id+" lost checkpoint");
                            Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.LayoutSeed,Is.EqualTo(seed));
                            Assert.That((string)signature.GetValue(puzzle),Is.EqualTo(save),level.Id+" save signature changed");
                        }
                        if(n%30==0)yield return null;
                    }
                    check.Invoke(puzzle,null);
                    Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won),level.Id);
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(order.Length));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(puzzle.TotalPlateCount));
                    results.Add(new Result{level=level.Id,seed=seed,removed=puzzle.RemovedCount,assemblies=puzzle.TotalPlateCount});
                    System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/AllBoardsFastenerSaveReplays.json",JsonUtility.ToJson(new Report{clears=results.ToArray()},true));
                    Debug.Log("Fastener save replay passed: "+level.Number+" "+level.Name+" seed="+seed);
                    yield return null;
                }
            }
            Assert.That(results.Count,Is.EqualTo(WorkshopLevels.All.Count*2));
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}
