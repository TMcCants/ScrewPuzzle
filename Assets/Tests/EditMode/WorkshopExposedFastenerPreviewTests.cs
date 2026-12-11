using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopExposedFastenerPreviewTests:WorkshopRunTestIsolation
 {
  [UnityTest] public IEnumerator DanceTileFastenersSitAboveBlocks()
  {
   WorkshopPolishTests.SetGameView(540,960);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
   WorkshopLevelProgress.Complete("vintage-arcade-007");WorkshopRunSave.Clear("vintage-arcade-008");PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("vintage-arcade-008"));
   Assert.That(ThreeDBoardNavigation.OpenLevel("vintage-arcade-008"),Is.True);yield return null;yield return null;
   var input=Object.FindFirstObjectByType<Radio3DInteraction>();input.Radio.rotation=Quaternion.identity;yield return null;yield return null;
   Assert.That(input.TotalCount,Is.EqualTo(120));
   var pads=input.Radio.GetComponentsInChildren<Radio3DPlate>().Where(p=>p.name=="Left Dance Platform Assembly" || p.name=="Right Dance Platform Assembly").ToArray();Assert.That(pads.Length,Is.EqualTo(2));
   foreach(var pad in pads)Assert.That(pad.Fasteners.Length,Is.EqualTo(12));
   var heads=pads.SelectMany(p=>p.Fasteners).ToArray();foreach(var head in heads){Assert.That(input.Radio.InverseTransformPoint(head.transform.position).y,Is.GreaterThanOrEqualTo(-.706f));Assert.That(head.IsAccessible,Is.True,head.name+": "+head.LockReason);}
   CapturePads(input,heads);yield return new ExitPlayMode();
  }
  private static void CapturePads(Radio3DInteraction input,Radio3DScrew[] heads)
  {
   var nodes=new System.Collections.Generic.HashSet<Transform>();
   foreach(var part in input.Radio.GetComponentsInChildren<Radio3DPlate>().Where(p=>p.name=="Left Dance Platform Assembly" || p.name=="Right Dance Platform Assembly"))foreach(var node in part.GetComponentsInChildren<Transform>())nodes.Add(node);
   foreach(var head in heads)foreach(var node in head.GetComponentsInChildren<Transform>())nodes.Add(node);
   var original=nodes.ToDictionary(t=>t,t=>t.gameObject.layer);var renderers=nodes.Select(t=>t.GetComponent<Renderer>()).Where(r=>r!=null).ToArray();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
   var obj=new GameObject("Pad detail camera");var view=obj.AddComponent<Camera>();var target=new RenderTexture(1024,768,24);var image=new Texture2D(1024,768,TextureFormat.RGB24,false);var previous=RenderTexture.active;
   try{
    foreach(var node in nodes)node.gameObject.layer=31;view.cullingMask=1<<31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.98f,.95f,.87f);view.orthographic=true;view.orthographicSize=Mathf.Max(bounds.extents.z,bounds.extents.x/(1024f/768))*1.15f;view.transform.position=bounds.center+new Vector3(0,6,-1.5f);view.transform.LookAt(bounds.center,Vector3.forward);view.targetTexture=target;view.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,1024,768),0,0);image.Apply();System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/Dance-PadMounting-Detail.png",image.EncodeToPNG());
   }finally{foreach(var row in original)row.Key.gameObject.layer=row.Value;view.targetTexture=null;RenderTexture.active=previous;Object.Destroy(obj);Object.Destroy(image);target.Release();Object.Destroy(target);}
  }
  [UnityTearDown]public IEnumerator Leave(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
