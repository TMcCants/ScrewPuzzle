using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
    public sealed class WorkshopAdventurePlanningTests:WorkshopRunTestIsolation
    {
        [Test]public void Train_StartingOrdersNeedTheShellOpened_AndEveryColorFinishesWholeTrays()
        {
            var recipe=new WorkshopAdventureRecipe(true);
            var outer=new[]{0,1,2,3,6,7}.SelectMany(f=>recipe.Colors[f]).ToArray();
            foreach(int color in new[]{0,1})
            {
                Assert.That(recipe.Orders.Take(6).Count(c=>c==color),Is.EqualTo(3));
                Assert.That(outer.Count(c=>c==color),Is.EqualTo(8),"The ninth starting-color match is underneath the shell.");
            }
            Assert.That(recipe.Colors[0].Count(c=>c!=0 && c!=1),Is.EqualTo(4));
            Assert.That(recipe.Colors[8].Skip(6).Any(c=>c==0 || c==1),Is.False,"Exposed underside screws cannot bypass the shell's starting-color bottleneck.");
            foreach(int color in Enumerable.Range(0,5))Assert.That(recipe.Colors.SelectMany(c=>c).Count(c=>c==color),Is.EqualTo(recipe.Orders.Count(c=>c==color)*3));
        }
        [UnityTest,Timeout(300000)]public IEnumerator LegacyRobot_PhysicalLayers_FiveColors_PhoneTapRoute_ResumeAndReset(){return Check(false);}
        [UnityTest,Timeout(300000)]public IEnumerator LegacyTrain_PhysicalLayers_FiveColors_PhoneTapRoute_ResumeAndReset(){return Check(true);}
        [UnityTest]public IEnumerator WaitingColors_CanFillOverflow_AndRescueOrRetryStayOptional()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.ToyRobot);yield return new EnterPlayMode();yield return null;
            foreach(string id in new[]{"toy-shop-003","toy-shop-004"})
            {
                PlayerPrefs.DeleteKey(WorkshopLives.Key);WorkshopRunSave.Clear(id);ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;Time.timeScale=12;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
                var waiting=input.Radio.GetComponentsInChildren<Radio3DScrew>().Where(s=>s.IsAccessible && !puzzle.HasMatchingTray(s.ColorId)).Take(5).ToArray();
                Assert.That(waiting.Length,Is.EqualTo(5),"A careless route has consequences even though a free solution exists.");
                foreach(var screw in waiting){Assert.That(puzzle.TryAdd(screw),Is.True);while(puzzle.IsBusy)yield return null;}
                Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Rescue));Assert.That(puzzle.CanDrill,Is.False);
                puzzle.DeclineRescue();Assert.That(WorkshopLives.Count,Is.EqualTo(4));input.ResetExperiment();
                Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));
            }
            yield return new ExitPlayMode();
        }
        private static IEnumerator Check(bool train)
        {
            if(train)WorkshopRunSave.Write("toy-shop-004","legacy-rebuild",new int[0],1144,"legacy");if(!train)WorkshopRunSave.Write("toy-shop-003","legacy-rebuild",new int[0],0,"legacy");WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(train?ThreeDBoardNavigation.ToyTrain:ThreeDBoardNavigation.ToyRobot);
            yield return new EnterPlayMode();yield return null;yield return null;Time.timeScale=12;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
            string id=puzzle.ProgressId;var heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();
            string label=train?"TrainPlanning":"RobotPlanning";
            Capture(label+"Front");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(0,155,0);Capture(label+"Rear");input.Radio.rotation=Quaternion.Euler(80,0,0);Capture(label+"Under");input.Radio.rotation=rotation;
            Assert.That(heads.Length,Is.EqualTo(train?108:90));Assert.That(heads.Select(s=>s.ColorId).Distinct().Count(),Is.EqualTo(5));
            Assert.That(input.DullBlockedFeedback,Is.True);
            foreach(var color in heads.GroupBy(s=>s.ColorId))Assert.That(color.Count()%3,Is.Zero);
            Assert.That(input.Radio.GetComponentsInChildren<Transform>().Any(t=>t.name.Contains("Retaining Frame")||t.name.Contains("Safety Frame")),Is.False);
            foreach(var plate in input.Radio.GetComponentsInChildren<Radio3DPlate>())foreach(var a in plate.Fasteners)foreach(var b in plate.Fasteners)
                if(a!=b && Vector3.Dot(a.transform.up,b.transform.up)>.99f)Assert.That(Vector3.Distance(a.transform.position,b.transform.position),Is.GreaterThan(.23f),a.name+" overlaps "+b.name);
            Assert.That(GameObject.Find(train?"Boiler 0":"Inner 0").GetComponent<Radio3DScrew>().IsAccessible,Is.False);
            int peak=0;var route=train?ToyTrain3DPrototypeBootstrap.Solution:ToyRobot3DPrototypeBootstrap.Solution;
            for(int n=0;n<route.Length;n++)
            {
                var screw=GameObject.Find(route[n]).GetComponent<Radio3DScrew>();
                Assert.That(screw.IsAccessible,Is.True,"Move "+n+" "+screw.name+": "+screw.LockReason);
                var normal=input.Radio.InverseTransformDirection(screw.transform.up);input.Radio.rotation=Quaternion.FromToRotation(normal,Vector3.back);Physics.SyncTransforms();
                var point=input.View.WorldToScreenPoint(screw.transform.position);
                Assert.That(input.PickScrew(point),Is.EqualTo(screw),"Tap "+n+" "+screw.name);
                input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True,screw.name);
                float end=Time.realtimeSinceStartup+8;while(puzzle.IsBusy && Time.realtimeSinceStartup<end)yield return null;Assert.That(puzzle.IsBusy,Is.False);
                peak=Mathf.Max(peak,puzzle.Rack.Count);Assert.That(puzzle.Rack.Count,Is.LessThan(5),"No rescue needed");
                if(n==route.Length/2)
                {
                    var colors=heads.ToDictionary(s=>s.name,s=>s.ColorId);string attempt=puzzle.AttemptId;
                    ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel(id);yield return null;yield return null;
                    input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();heads=input.Radio.GetComponentsInChildren<Radio3DScrew>();
                    Assert.That(puzzle.RemovedCount,Is.EqualTo(n+1));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));foreach(var h in heads)Assert.That(h.ColorId,Is.EqualTo(colors[h.name]));
                }
            }
            Assert.That(peak,Is.EqualTo(train?4:3));Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));
            Assert.That(puzzle.Trays[2].IsOpen || puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
            Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(train?9:8));
            input.ResetExperiment();Assert.That(puzzle.RemovedCount,Is.Zero);Assert.That(puzzle.ReleasedPlateCount,Is.Zero);Assert.That(puzzle.CurrentRackCapacity,Is.EqualTo(5));
            Assert.That(GameObject.Find(train?"Boiler 0":"Inner 0").GetComponent<Radio3DScrew>().IsAccessible,Is.False);
            yield return new ExitPlayMode();
        }
        private static void Capture(string name)
        {
            var canvas=Object.FindFirstObjectByType<Canvas>();var view=Object.FindFirstObjectByType<Radio3DInteraction>().View;
            var mode=canvas.renderMode;var camera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var target=new RenderTexture(Screen.width,Screen.height,24);var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try{canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=.5f;view.targetTexture=target;Canvas.ForceUpdateCanvases();view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/"+name+".png",texture.EncodeToPNG());}
            finally{view.targetTexture=null;RenderTexture.active=previous;canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;Object.Destroy(texture);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}


