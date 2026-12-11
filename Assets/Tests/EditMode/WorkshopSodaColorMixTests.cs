using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopSodaColorMixTests:WorkshopRunTestIsolation
    {
        const string Id=WorkshopSoda114Layout.LevelId;
        [Serializable]class Evidence{public int variants,edges,oldMatchingNeighbors,newMatchingNeighbors;}
        [UnityTest]public IEnumerator NearbyHeadsHaveDifferentColorsAcrossAllSixPalettes_AndZeroMoveSavesStayStable()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Review();yield return new ExitPlayMode();}
        static IEnumerator Review()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,24);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);
            var oldRecipe=new WorkshopSoda114Recipe();var fresh=new WorkshopSoda114Recipe(true);int edges=0,oldMatches=0;
            for(int variant=0;variant<6;variant++)
            {
                WorkshopRunSave.Write(Id,"seeded",new int[0],-1810-variant,"palette-seed");Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var heads=parts.SelectMany(p=>p.Fasteners).ToArray();
                var group=heads.Select(s=>Array.FindIndex(parts,p=>p.Fasteners.Contains(s))).ToArray();
                var points=heads.Select(s=>input.Radio.InverseTransformPoint(s.transform.position)).ToArray();var normals=heads.Select(s=>input.Radio.InverseTransformDirection(s.transform.up)).ToArray();
                var accessible=heads.Select(s=>s.IsAccessible).ToArray();var pairs=new HashSet<string>();
                Action<int,int> add=(a,b)=>pairs.Add(Math.Min(a,b)+","+Math.Max(a,b));
                for(int a=0;a<heads.Length;a++)
                {
                    var neighbors=Enumerable.Range(0,heads.Length).Where(b=>a!=b && group[a]==group[b] && Vector3.Dot(normals[a],normals[b])>.92f && Vector3.Distance(points[a],points[b])<1.35f).OrderBy(b=>Vector3.Distance(points[a],points[b])).ToArray();
                    for(int k=0;k<neighbors.Length;k++)if(k<2 || Vector3.Distance(points[a],points[neighbors[k]])<.82f)add(a,neighbors[k]);
                    for(int b=0;b<a;b++)if(accessible[a]&&accessible[b]&&group[a]!=group[b]&&Vector3.Dot(normals[a],normals[b])>.92f&&Vector3.Distance(points[a],points[b])<.48f)add(a,b);
                }
                Assert.That(pairs.Count,Is.EqualTo(204));edges=pairs.Count;oldMatches=0;
                foreach(var pair in pairs)
                {
                    var ids=pair.Split(',').Select(int.Parse).ToArray();int a=ids[0],b=ids[1];Assert.That(heads[a].ColorId,Is.Not.EqualTo(heads[b].ColorId),heads[a].name+" clusters with "+heads[b].name);
                    if(oldRecipe.Colors.SelectMany(c=>c).ElementAt(a)==oldRecipe.Colors.SelectMany(c=>c).ElementAt(b))oldMatches++;
                }
                Assert.That(oldMatches,Is.EqualTo(44));
                for(int f=0;f<parts.Length;f++)for(int n=0;n<parts[f].Fasteners.Length;n++)Assert.That(parts[f].Fasteners[n].ColorId,Is.EqualTo(WorkshopReplayLayout.Map((ScrewColorId)fresh.Colors[f][n],variant)));
                if(variant==0)
                {
                    WorkshopCarReplayTests.Capture("SodaColorsAfterFront");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(15,155,0);WorkshopCarReplayTests.Capture("SodaColorsAfterRear");input.Radio.rotation=Quaternion.Euler(80,0,0);WorkshopCarReplayTests.Capture("SodaColorsAfterUnder");input.Radio.rotation=rotation;
                    string attempt=puzzle.AttemptId;var colors=heads.ToDictionary(s=>s.name,s=>s.ColorId);ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
                    puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.LayoutSeed,Is.EqualTo(-1810));Assert.That(puzzle.RemovedCount,Is.Zero);
                    foreach(var head in Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DScrew>())Assert.That(head.ColorId,Is.EqualTo(colors[head.name]));
                }
            }
            System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/SodaColorAdjacency.json",JsonUtility.ToJson(new Evidence{variants=6,edges=edges,oldMatchingNeighbors=oldMatches,newMatchingNeighbors=0},true));
        }
        [UnityTest]public IEnumerator OldSavedColorsResumeExactly_AndExplicitRestartLoadsNewMixWithoutSpendingStock()
        {WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return RestartFlow();yield return new ExitPlayMode();}
        static IEnumerator RestartFlow()
        {
            PlayerPrefs.SetInt(WorkshopLevelProgress.MigrationKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UniqueToysKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.UnlockKey,24);
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));
            PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":1000,\"drills\":2,\"bonusPolicy\":2,\"gifts\":[\"retro-diner-006\"],\"drillGifts\":[\"retro-diner-006\"]}");
            WorkshopRunSave.Write(Id,"seeded",new int[0],-1800,"old-palette");ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
            var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Time.timeScale=12;Assert.That(puzzle.LayoutSeed,Is.EqualTo(-1800));
            Assert.That(puzzle.TryAdd(GameObject.Find(new WorkshopSoda114Recipe().Solution[0]).GetComponent<Radio3DScrew>()),Is.True);yield return WorkshopArcadeCabinetTests.Settle(puzzle);
            Click("Drill Booster");yield return null;string attempt=puzzle.AttemptId;Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(6));
            ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.LayoutSeed,Is.EqualTo(-1800));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            var parts=Object.FindFirstObjectByType<Radio3DInteraction>().Radio.GetComponentsInChildren<Radio3DPlate>();var old=new WorkshopSoda114Recipe();
            for(int f=0;f<parts.Length;f++)for(int n=0;n<parts[f].Fasteners.Length;n++)Assert.That(parts[f].Fasteners[n].ColorId,Is.EqualTo((ScrewColorId)old.Colors[f][n]));
            Click("Open Play Settings");yield return null;Click("Restart");yield return null;yield return null;yield return null;
            puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(WorkshopSoda114Layout.UsesMixedColors(puzzle.LayoutSeed),Is.True);Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));Assert.That(puzzle.AttemptId,Is.Not.EqualTo(attempt));
            Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.EqualTo(1));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(1000));Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            // The shared Restart handler keeps the other approved boards' existing behavior.
            WorkshopRunSave.Clear("toy-shop-002");ThreeDBoardNavigation.OpenLevel("toy-shop-002");yield return null;yield return null;
            var car=Object.FindFirstObjectByType<Radio3DPuzzle>();int seed=car.LayoutSeed;Click("Drill Booster");yield return null;Click("Open Play Settings");yield return null;Click("Restart");yield return null;yield return null;
            Assert.That(Object.FindFirstObjectByType<Radio3DPuzzle>(),Is.SameAs(car));Assert.That(car.LayoutSeed,Is.EqualTo(seed));Assert.That(car.CurrentRackCapacity,Is.EqualTo(5));Assert.That(WorkshopEconomy.Stock(WorkshopBooster.Drill),Is.Zero);
        }
        static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var target=GameObject.Find(name);Assert.That(target,Is.Not.Null,name);var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,target.transform.position)};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(target),name);ExecuteEvents.Execute(target,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
