using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopScaleLabelTests:WorkshopRunTestIsolation
 {
  [UnityTest] public IEnumerator Full105ScrewScaleHidesBackPrintAndKeepsFrontNumbers()
  {
   WorkshopPolishTests.SetGameView(540,960);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
   WorkshopLevelProgress.Complete("retro-diner-007");Assert.That(ThreeDBoardNavigation.OpenLevel("retro-diner-008"),Is.True);yield return null;yield return null;
   var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
   var labels=input.Radio.GetComponentsInChildren<TextMesh>();Assert.That(labels.Length,Is.EqualTo(6));Assert.That(input.TotalCount,Is.EqualTo(105));
   input.Radio.rotation=Quaternion.FromToRotation(Vector3.back,-input.View.transform.forward);yield return null;yield return null;
   Assert.That(labels.Count(t=>t.GetComponent<Renderer>().enabled),Is.GreaterThanOrEqualTo(4),"Front scale numbers must remain visible");WorkshopCarReplayTests.Capture("Scale105-FrontLabelsFixed");
   foreach(float pitch in new[]{-45f,0f,45f})foreach(float yaw in new[]{135f,180f,225f}){
    input.Radio.rotation=Quaternion.Euler(pitch,yaw,18);yield return null;yield return null;
    foreach(var label in labels)if(Vector3.Dot(-label.transform.forward,input.View.transform.position-label.transform.position)<=0)Assert.That(label.GetComponent<Renderer>().enabled,Is.False,label.name);
   }
   input.Radio.rotation=Quaternion.Euler(-20,180,12);foreach(var label in labels)label.GetComponent<Renderer>().sharedMaterial=label.font.material;
   yield return null;yield return null;Assert.That(labels.All(t=>!t.GetComponent<Renderer>().enabled),Is.True);WorkshopCarReplayTests.Capture("Scale105-BackLabelsFixed");
   Assert.That(input.TotalCount,Is.EqualTo(105));Assert.That(puzzle.RemovedCount,Is.Zero);
   yield return new ExitPlayMode();
  }
  [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
