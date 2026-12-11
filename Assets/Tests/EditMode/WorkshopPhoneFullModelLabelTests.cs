using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
namespace ScrewPuzzle.Tests
{
 public sealed class WorkshopPhoneFullModelLabelTests:WorkshopRunTestIsolation
 {
  [UnityTest] public IEnumerator Full114ScrewPhoneHidesBackNumbersAcrossRotationAndFontRebuild()
  {
   PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();
   foreach(int seed in new[]{-8100,-8105}){
    WorkshopRunSave.Clear(WorkshopPhone114Layout.LevelId);WorkshopRunSave.Write(WorkshopPhone114Layout.LevelId,WorkshopPhone114Layout.Signature,new int[0],seed,"phone-label-audit");
    ThreeDBoardNavigation.OpenLevel(WorkshopPhone114Layout.LevelId);yield return null;yield return null;
    var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();
    Assert.That(input.TotalCount,Is.EqualTo(114));Assert.That(puzzle.RemovedCount,Is.Zero);
    var labels=input.Radio.GetComponentsInChildren<TextMesh>();Assert.That(labels.Length,Is.EqualTo(11));
    // Point the dial directly toward the actual game camera. Do not isolate the text or change layers.
    input.Radio.rotation=Quaternion.FromToRotation(new Vector3(0,.6f,-.8f),-input.View.transform.forward);yield return null;yield return null;
    Assert.That(labels.Count(t=>t.GetComponent<Renderer>().enabled),Is.GreaterThan(5),"Front dial detail must remain readable");
    if(seed==-8100)WorkshopCarReplayTests.Capture("Phone114-FrontLabelsFixed");
    foreach(float pitch in new[]{-35f,0f,35f})foreach(float yaw in new[]{135f,180f,225f}){
     input.Radio.rotation=Quaternion.Euler(pitch,yaw,18);yield return null;yield return null;
     foreach(var text in labels){var r=text.GetComponent<Renderer>();if(Vector3.Dot(-text.transform.forward,input.View.transform.position-text.transform.position)<=0)Assert.That(r.enabled,Is.False,text.name+" shows from behind at "+pitch+","+yaw);}
    }
    // Reproduce a font/material reset: even a two-sided font cannot leak back labels.
    input.Radio.rotation=Quaternion.FromToRotation(new Vector3(0,.6f,-.8f),input.View.transform.forward);
    foreach(var text in labels)text.GetComponent<Renderer>().sharedMaterial=text.font.material;
    yield return null;yield return null;Assert.That(labels.All(t=>!t.GetComponent<Renderer>().enabled),Is.True);
    if(seed==-8100)WorkshopCarReplayTests.Capture("Phone114-BackLabelsFixed");
    Assert.That(input.TotalCount,Is.EqualTo(114));Assert.That(puzzle.RemovedCount,Is.Zero);
   }
   yield return new ExitPlayMode();
  }
  [UnityTearDown] public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
