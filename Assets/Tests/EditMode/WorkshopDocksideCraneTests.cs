using System;using System.Collections;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {
 public sealed class WorkshopDocksideCraneTests:WorkshopRunTestIsolation {
 const string Id="seaside-workshop-012";
 [UnityTest,Timeout(900000)]public IEnumerator PhoneRouteMountsAndResume(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(0);yield return new ExitPlayMode();}
        private static void CaptureShelf(Radio3DInteraction input)
        {
            var transforms = input.Radio.GetComponentsInChildren<Transform>(); var layers = transforms.Select(t => t.gameObject.layer).ToArray();
            var rotation = input.Radio.rotation; input.Radio.rotation = Quaternion.Euler(-8, -18, 0);
            var obj = new GameObject("Tabletop DocksideCrane Shelf Camera"); var view = obj.AddComponent<Camera>();
            var target = new RenderTexture(1024, 512, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; var texture = new Texture2D(1024, 512, TextureFormat.RGBA32, false); var previous = RenderTexture.active;
            try
            {
                foreach (var t in transforms) t.gameObject.layer = 31;
                view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = Color.clear; view.cullingMask = 1 << 31; view.orthographic = true; var bounds = new Bounds(input.Radio.position, Vector3.zero); foreach(var renderer in input.Radio.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                view.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / 2f) * 1.08f;
                view.transform.position = bounds.center + Vector3.back * 10; view.transform.LookAt(bounds.center);
                view.targetTexture = target; view.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 1024, 512), 0, 0); texture.Apply();
                System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/DocksideCraneShelf.png", texture.EncodeToPNG());
            }
            finally { for (int i = 0; i < transforms.Length; i++) transforms[i].gameObject.layer = layers[i]; input.Radio.rotation = rotation; view.targetTexture = null; RenderTexture.active = previous; target.Release(); Object.Destroy(texture); Object.Destroy(target); Object.Destroy(obj); }
        }

 [UnityTest,Timeout(900000)]public IEnumerator TabletReplayHintsAndResume(){WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Solve(5);yield return new ExitPlayMode();}
 static IEnumerator Solve(int seed){PlayerPrefs.DeleteKey(WorkshopLives.Key);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("seaside-workshop-011"),1);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopRunSave.Clear(Id);if(seed==0)PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(Id));else PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey(Id),1);if(seed!=0)WorkshopRunSave.Write(Id,"seeded",new int[0],seed,"seeded");Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;Time.timeScale=12;
 var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();Assert.That(parts.Length,Is.EqualTo(21));Assert.That(input.TotalCount,Is.EqualTo(189));
 WorkshopCarReplayTests.Capture(seed==0?"DocksideCranePhone":"DocksideCraneTablet");CaptureShelf(input);WorkshopTicketRedemptionPlayTests.AuditSurfaces(parts);var recipe=new WorkshopDocksideCraneRecipe();string attempt=puzzle.AttemptId;int peak=0;bool savedFullRack=false;
 for(int n=0;n<189;n++){Time.timeScale=12;var screw=seed==0?GameObject.Find((seed%2==0?recipe.Solution:recipe.AlternateSolution)[n]).GetComponent<Radio3DScrew>():input.FindHint();Assert.That(screw,Is.Not.Null,"Hint at "+n);Assert.That(screw.IsAccessible,Is.True,screw.name+": "+screw.LockReason);Assert.That(input.FrameScrewForHint(screw),Is.True,screw.name);var point=input.View.WorldToScreenPoint(screw.transform.position);Assert.That(input.PickTapScrew(point),Is.EqualTo(screw),screw.name);input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True,screw.name);yield return WorkshopArcadeCabinetTests.Settle(puzzle);peak=Math.Max(peak,puzzle.Rack.Count);Assert.That(puzzle.Rack.Count,Is.LessThan(5));
 if(!savedFullRack&&puzzle.Rack.Count==4||n==95){if(puzzle.Rack.Count==4)savedFullRack=true;int rack=puzzle.Rack.Count;ThreeDBoardNavigation.OpenHome();yield return null;yield return null;Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;input=Object.FindFirstObjectByType<Radio3DInteraction>();puzzle=input.GetComponent<Radio3DPuzzle>();Assert.That(puzzle.RemovedCount,Is.EqualTo(n+1));Assert.That(puzzle.Rack.Count,Is.EqualTo(rack));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));}}
 Assert.That(peak,Is.EqualTo(4));Assert.That(savedFullRack,Is.True);Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(21));Assert.That(puzzle.Trays[2].IsOpen||puzzle.Trays[3].IsOpen,Is.False);Assert.That(WorkshopLives.Count,Is.EqualTo(5));
 yield return null;foreach(var level in WorkshopCollections.Levels(WorkshopCollections.SeasideWorkshop))WorkshopLevelProgress.Complete(level.Id);DocksideCraneNavigationTests.Click("Next Toy");yield return null;yield return null;Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path,Is.EqualTo(ThreeDBoardNavigation.SeasideSelector));Assert.That(WorkshopCollections.Status(WorkshopCollections.SeasideWorkshop),Is.EqualTo("12 OF 12 LEVELS COMPLETE"));
 }
 }
}

