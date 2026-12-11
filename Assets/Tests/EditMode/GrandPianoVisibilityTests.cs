using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests
{
 public sealed class GrandPianoVisibilityTests:WorkshopRunTestIsolation
 {
  [Serializable]public class Finding{public string screw,occluder,owner;public int route,step,sample;}
  [Serializable]public class Report{public Finding[] findings;}
  private sealed class Surface{public MeshRenderer source;public MeshCollider collider;}
  [UnityTest,Timeout(360000)]public IEnumerator AuditEveryAccessibleHeadAgainstRenderedInterior()
  {
   PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
   WorkshopRunSave.Clear("music-room-006");PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("music-room-006"));Assert.That(ThreeDBoardNavigation.OpenLevel("music-room-006"),Is.True);yield return null;yield return null;
   var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var screws=parts.SelectMany(p=>p.Fasteners).ToDictionary(h=>h.name);var audit=new GameObject("External rendered-surface audit");var surfaces=new List<Surface>();var findings=new List<Finding>();
   try{
    foreach(var renderer in input.Radio.GetComponentsInChildren<MeshRenderer>()){
     if(renderer.GetComponentInParent<Radio3DScrew>()!=null || !renderer.enabled)continue;
     var filter=renderer.GetComponent<MeshFilter>();if(filter==null || filter.sharedMesh==null)continue;
     var obj=new GameObject("Audit "+renderer.name);obj.transform.SetParent(audit.transform,false);obj.transform.SetPositionAndRotation(renderer.transform.position,renderer.transform.rotation);obj.transform.localScale=renderer.transform.lossyScale;var collider=obj.AddComponent<MeshCollider>();collider.sharedMesh=filter.sharedMesh;surfaces.Add(new Surface{source=renderer,collider=collider});
    }
    foreach(var part in parts)for(int a=0;a<part.Fasteners.Length;a++)for(int b=a+1;b<part.Fasteners.Length;b++)
     if(Vector3.Dot(part.Fasteners[a].transform.up,part.Fasteners[b].transform.up)>.99f)Assert.That(Vector3.Distance(part.Fasteners[a].transform.position,part.Fasteners[b].transform.position),Is.GreaterThan(.22f),part.Fasteners[a].name+" overlaps "+part.Fasteners[b].name);
    var recipe=new WorkshopGrandPianoRecipe();var routes=new[]{recipe.Solution,recipe.AlternateSolution};
    for(int route=0;route<routes.Length;route++){
     foreach(var part in parts)part.gameObject.SetActive(true);foreach(var screw in screws.Values)screw.gameObject.SetActive(true);var left=recipe.Counts.ToArray();Physics.SyncTransforms();
     for(int step=0;step<routes[route].Length;step++){
      var screw=screws[routes[route][step]];Assert.That(screw.IsAccessible,Is.True,screw.name+": "+screw.LockReason);int group=Array.FindIndex(parts,p=>p.Fasteners.Contains(screw));
      var visual=screw.transform.Find("Head Visual");Vector3 center=visual.TransformPoint(Vector3.up*.8f);float offset=.06f*input.Radio.lossyScale.x;
      var samples=new[]{Vector3.zero,screw.transform.right*offset,-screw.transform.right*offset,screw.transform.forward*offset,-screw.transform.forward*offset};
      for(int sample=0;sample<samples.Length;sample++){
       var origin=center+samples[sample]+screw.transform.up*4;var ray=new Ray(origin,-screw.transform.up);
       foreach(var surface in surfaces){if(!surface.source.gameObject.activeInHierarchy || !surface.source.enabled)continue;
        if(surface.collider.Raycast(ray,out var hit,3.999f))findings.Add(new Finding{screw=screw.name,owner=parts[group].name,occluder=surface.source.name,route=route,step=step,sample=sample});
       }
      }
      screw.gameObject.SetActive(false);if(--left[group]==0)parts[group].gameObject.SetActive(false);
      if(route==0 && step==23){yield return null;yield return null;CaptureInterior(input);}
      if(step%20==0)yield return null;
     }
    }
    System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/GrandPianoVisibilityAudit.json",JsonUtility.ToJson(new Report{findings=findings.ToArray()},true));
    Assert.That(findings,Is.Empty,"Accessible screw heads must not be covered by rendered interior parts.");
   }finally{System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/GrandPianoVisibilityAudit.json",JsonUtility.ToJson(new Report{findings=findings.ToArray()},true));Object.Destroy(audit);}
   yield return new ExitPlayMode();
  }
  [UnityTest,Timeout(360000)]public IEnumerator AlternateRouteKeepsColorsTraysAndResume()
  {
   PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);PlayerPrefs.DeleteKey(WorkshopLives.Key);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Time.timeScale=100;
   PlayerPrefs.SetString(WorkshopEconomy.Key,"{\"coins\":0,\"bonusPolicy\":1}");PlayerPrefs.SetInt(WorkshopTestCoins.InitialGrantKey,1);PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("music-room-006"),1);WorkshopRunSave.Write("music-room-006","seeded",new int[0],5,"alternate-visibility-check");
   Assert.That(ThreeDBoardNavigation.OpenLevel("music-room-006"),Is.True);yield return null;yield return null;var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();string attempt=puzzle.AttemptId;var recipe=new WorkshopGrandPianoRecipe();
   for(int n=0;n<recipe.AlternateSolution.Length;n++){
    var head=GameObject.Find(recipe.AlternateSolution[n]).GetComponent<Radio3DScrew>();Assert.That(head.IsAccessible,Is.True,head.name+": "+head.LockReason);Assert.That(puzzle.TryAdd(head),Is.True,head.name);float deadline=Time.realtimeSinceStartup+8;while(puzzle.IsBusy && Time.realtimeSinceStartup<deadline)yield return null;Assert.That(puzzle.IsBusy,Is.False);yield return null;Assert.That(puzzle.Rack.Count,Is.LessThan(5));
    if(n==71){ThreeDBoardNavigation.OpenHome();yield return null;yield return null;ThreeDBoardNavigation.OpenLevel("music-room-006");yield return null;yield return null;puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.RemovedCount,Is.EqualTo(72));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));}
   }
   Assert.That(puzzle.State,Is.EqualTo(Radio3DPuzzle.PuzzleState.Won));Assert.That(puzzle.ReleasedPlateCount,Is.EqualTo(15));Assert.That(puzzle.CoinReward,Is.EqualTo(WorkshopEconomy.FirstClearReward));Assert.That(WorkshopEconomy.Coins,Is.EqualTo(WorkshopEconomy.FirstClearReward));yield return new ExitPlayMode();
  }
  private static void CaptureInterior(Radio3DInteraction input)
  {
   var nodes=input.Radio.GetComponentsInChildren<Transform>(true);var layers=nodes.Select(t=>t.gameObject.layer).ToArray();var rotation=input.Radio.rotation;
   var obj=new GameObject("Grand Piano interior detail camera");var view=obj.AddComponent<Camera>();var target=new RenderTexture(1200,1000,24);var pixels=new Texture2D(1200,1000,TextureFormat.RGB24,false);var previous=RenderTexture.active;
   try{
    input.Radio.rotation=Quaternion.identity;foreach(var node in nodes)node.gameObject.layer=31;
    view.cullingMask=1<<31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.98f,.95f,.87f);view.orthographic=true;view.orthographicSize=2.35f*input.Radio.lossyScale.x;
    var center=input.Radio.TransformPoint(new Vector3(-.1f,.65f,.55f));view.transform.position=center+input.Radio.TransformVector(new Vector3(0,6,-1.5f));view.transform.LookAt(center,input.Radio.forward);view.targetTexture=target;view.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,1200,1000),0,0);pixels.Apply();System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/GrandPiano-ExposedInterior-Detail.png",pixels.EncodeToPNG());
   }finally{for(int n=0;n<nodes.Length;n++)nodes[n].gameObject.layer=layers[n];input.Radio.rotation=rotation;view.targetTexture=null;RenderTexture.active=previous;Object.Destroy(obj);Object.Destroy(pixels);target.Release();Object.Destroy(target);}
  }
  [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
