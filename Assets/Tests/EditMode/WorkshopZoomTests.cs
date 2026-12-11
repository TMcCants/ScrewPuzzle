using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
namespace ScrewPuzzle.Tests
{
    public class WorkshopZoomTests : WorkshopRunTestIsolation
    {
        [UnityTest] public IEnumerator AllToys_ZoomWithoutMovingTrays_AndReset()
        {
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode(); yield return null;
            foreach(var scene in new[]{ThreeDBoardNavigation.Radio,ThreeDBoardNavigation.ToyCar,ThreeDBoardNavigation.ToyRobot,ThreeDBoardNavigation.ToyTrain,ThreeDBoardNavigation.ToyPlane,ThreeDBoardNavigation.Gumball})
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
                yield return null; yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();
                var slider=GameObject.Find("Zoom Slider").GetComponent<Slider>();
                Assert.That(slider.handleRect.rect.height,Is.InRange(48f,64f),"Handle must stay inside the zoom bar");
                var tray=GameObject.Find("Holding Rack").transform;
                var position=tray.position; var scale=tray.lossyScale;
                float normal=input.View.fieldOfView;
                slider.value=1.6f; yield return null;
                Assert.That(input.View.fieldOfView,Is.LessThan(normal));
                Assert.That(tray.position,Is.EqualTo(position)); Assert.That(tray.lossyScale,Is.EqualTo(scale));
                var orientation=input.Radio.rotation;
                Vector2 point=RectTransformUtility.WorldToScreenPoint(null,slider.transform.position);
                input.BeginPointer(point); input.MovePointer(point+Vector2.right*100); input.EndPointer(point+Vector2.right*100);
                Assert.That(Quaternion.Angle(orientation,input.Radio.rotation),Is.LessThan(.01f),"Slider gesture rotated the toy");
                slider.value=.7f; yield return null;
                Assert.That(input.View.fieldOfView,Is.GreaterThan(normal));
                GameObject.Find("Fit Toy").GetComponent<Button>().onClick.Invoke(); yield return null;
                Assert.That(input.View.fieldOfView,Is.EqualTo(normal).Within(.01));
            }
            yield return new ExitPlayMode();
        }
        [UnityTearDown] public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();}
    }
}
