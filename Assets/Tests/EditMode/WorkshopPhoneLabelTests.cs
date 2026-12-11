using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopPhoneLabelTests:WorkshopRunTestIsolation
 {
  [UnityTest] public IEnumerator DialNumbersRenderOnlyOnFrontAndRespectSolidOcclusion()
  {
   EditorSceneManager.OpenScene(ThreeDBoardNavigation.Telephone);yield return new EnterPlayMode();yield return null;yield return null;
   var label=Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).First(t=>t.name.StartsWith("Dial Label ") && t.text=="2");
   var renderer=label.GetComponent<MeshRenderer>();Assert.That(renderer.sharedMaterial.shader.name,Is.EqualTo("ScrewPuzzle/RegisterDepthText"));
   int layer=label.gameObject.layer;var cameraObject=new GameObject("Label visibility audit camera");var camera=cameraObject.AddComponent<Camera>();
   var target=new RenderTexture(128,128,24);var pixels=new Texture2D(128,128,TextureFormat.RGB24,false);var previous=RenderTexture.active;GameObject cover=null;Material coverMaterial=null;
   try{
    renderer.enabled=true;label.gameObject.layer=31;camera.cullingMask=1<<31;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.white;camera.orthographic=true;camera.orthographicSize=.25f;camera.nearClipPlane=.01f;camera.farClipPlane=10;camera.targetTexture=target;
    var normal=-label.transform.forward;var center=renderer.bounds.center;
    foreach(float turn in new[]{0f,90f,180f,270f}){
     var rotation=Quaternion.AngleAxis(turn,label.transform.up);camera.transform.position=center+rotation*normal*3;camera.transform.LookAt(center,label.transform.up);
     int ink=InkPixels(camera,target,pixels);
     if(turn==0)Assert.That(ink,Is.GreaterThan(10),"Front number must remain readable");
     if(turn==180)Assert.That(ink,Is.Zero,"Number must not render from behind");
    }
    camera.transform.position=center+normal*3;camera.transform.LookAt(center,label.transform.up);
    cover=GameObject.CreatePrimitive(PrimitiveType.Cube);cover.layer=31;cover.transform.position=center+normal*.5f;cover.transform.rotation=label.transform.rotation;cover.transform.localScale=Vector3.one;
    coverMaterial=new Material(Shader.Find("Unlit/Color"));coverMaterial.color=Color.white;cover.GetComponent<Renderer>().sharedMaterial=coverMaterial;
    Assert.That(InkPixels(camera,target,pixels),Is.Zero,"Numbers must not show through a solid part");
   }finally{label.gameObject.layer=layer;camera.targetTexture=null;RenderTexture.active=previous;Object.Destroy(cameraObject);if(cover!=null)Object.Destroy(cover);if(coverMaterial!=null)Object.Destroy(coverMaterial);Object.Destroy(pixels);target.Release();Object.Destroy(target);}
   yield return new ExitPlayMode();
  }
  private static int InkPixels(Camera camera,RenderTexture target,Texture2D pixels)
  {camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,128,128),0,0);pixels.Apply();return pixels.GetPixels32().Count(c=>c.r<128 && c.g<128 && c.b<128);}
  [UnityTearDown] public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();}
 }
}
