using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {
public sealed class ConsoleWarningRegressionTests:WorkshopRunTestIsolation {
[UnityTest] public IEnumerator LegacyScrewPointerRaycastSelectsOnlyLeftClick() {
 EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 yield return new EnterPlayMode();
 yield return Review();
 yield return new ExitPlayMode();
}
static IEnumerator Review(){
 new GameObject("Legacy radio").AddComponent<RadioLevelBootstrap>();
 yield return null; yield return null;
 var camera=Camera.main; Assert.That(camera,Is.Not.Null,"Legacy camera exists"); Assert.That(camera.GetComponent<Physics2DRaycaster>(),Is.Not.Null);
 var screws=Object.FindObjectsByType<Screw>(FindObjectsSortMode.None);
 Assert.That(screws,Is.Not.Empty);
 var screw=screws[0];
 Assert.That(screw,Is.Not.Null);
 var dependency=screw.GetComponent<ScrewDependency>();
 if(dependency!=null)dependency.Configure(new Screw[0]);
 var point=camera.WorldToScreenPoint(screw.transform.position);
 Assert.That(EventSystem.current,Is.Not.Null,"Legacy event system exists"); var data=new PointerEventData(EventSystem.current){position=point,button=PointerEventData.InputButton.Right};
 var hits=new List<RaycastResult>(); camera.GetComponent<Physics2DRaycaster>().Raycast(data,hits);
 Assert.That(hits.Any(h=>h.gameObject==screw.gameObject),Is.True,"Screw must be reachable through pointer raycasting");
 ExecuteEvents.Execute(screw.gameObject,data,ExecuteEvents.pointerClickHandler); Assert.That(screw.IsRemovedFromObject,Is.False);
 data.button=PointerEventData.InputButton.Left;
 ExecuteEvents.Execute(screw.gameObject,data,ExecuteEvents.pointerClickHandler); Assert.That(screw.IsRemovedFromObject,Is.True);
 yield return new ExitPlayMode();
}
[UnityTearDown]public IEnumerator Cleanup(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();}
}}
