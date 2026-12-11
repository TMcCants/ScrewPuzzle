using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    public sealed class SeasideControlsPolishTests : WorkshopRunTestIsolation
    {
        [UnityTest] public IEnumerator Phone_HintClearsToysAndControlsRetainProgress()
        {
            WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(540,960);yield return null;yield return null;yield return Review();yield return new ExitPlayMode();
        }
        [UnityTest] public IEnumerator Tablet_HintClearsToysAndControlsRetainProgress()
        {
            WorkshopPolishTests.SetGameView(1280,800);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return Review();yield return new ExitPlayMode();
        }
        [UnityTest]public IEnumerator TextSizesFollowOrientationWithoutChangingAttempt(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();WorkshopPolishTests.SetGameView(540,960);Assert.That(ThreeDBoardNavigation.OpenLevel("seaside-workshop-001"),Is.True);yield return null;yield return null;var puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();string attempt=puzzle.AttemptId;foreach(var size in new[]{new[]{540,960},new[]{1280,800},new[]{540,960}}){WorkshopPolishTests.SetGameView(size[0],size[1]);yield return null;yield return null;Canvas.ForceUpdateCanvases();bool wide=Screen.width>Screen.height;var tip=GameObject.Find("Turn Toy Tip").GetComponent<Text>();var title=GameObject.Find("Compact Level Title").GetComponent<Text>();var progress=Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t=>t.text.StartsWith("Cleared "));Assert.That(progress.fontSize,Is.EqualTo(wide?28:25));Assert.That(tip.fontSize,Is.EqualTo(wide?30:24));Assert.That(title.fontSize,Is.EqualTo(wide?32:30));Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.RemovedCount,Is.Zero);}yield return new ExitPlayMode();}
        private static IEnumerator Review()
        {
            yield return null;yield return null;
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);
            // Radio's existing coaching placement is preserved.
            Assert.That(GameObject.Find("Turn Toy Tip").GetComponent<RectTransform>().anchoredPosition.y,Is.EqualTo(430));
            foreach(var level in WorkshopCollections.Levels(WorkshopCollections.SeasideWorkshop))
            {
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                var input=Object.FindFirstObjectByType<Radio3DInteraction>();var puzzle=input.GetComponent<Radio3DPuzzle>();
                var tip=GameObject.Find("Turn Toy Tip").GetComponent<Text>();Canvas.ForceUpdateCanvases();
                Assert.That(tip.fontSize,Is.EqualTo(Screen.width>Screen.height?30:24));
                var title=GameObject.Find("Compact Level Title").GetComponent<Text>();var progress=Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t=>t.text.StartsWith("Cleared "));Assert.That(progress.fontSize,Is.EqualTo(Screen.width>Screen.height?28:25));Assert.That(progress.preferredWidth,Is.LessThanOrEqualTo(progress.rectTransform.rect.width+1));Assert.That(title.fontSize,Is.EqualTo(Screen.width>Screen.height?32:30));Assert.That(title.preferredWidth,Is.LessThanOrEqualTo(title.rectTransform.rect.width+1));
                Assert.That(tip.preferredWidth,Is.LessThanOrEqualTo(tip.rectTransform.rect.width+1));Assert.That(tip.raycastTarget,Is.False);var hint=ScreenRect(tip.rectTransform);
                Assert.That(hint.yMin,Is.GreaterThan(0));Assert.That(hint.yMax,Is.LessThan(Screen.height));
                foreach(string name in new[]{"Tray 1","Tray 2","Tray 3","Tray 4","Holding Rack"})
                    Assert.That(hint.Overlaps(ScreenRect(GameObject.Find(name).GetComponent<RectTransform>())),Is.False,level.Name+" coaching overlaps "+name);
                var projected=new List<Vector2>();
                foreach(var mesh in input.Radio.GetComponentsInChildren<MeshFilter>())
                    if(mesh.GetComponent<Renderer>()!=null && mesh.GetComponent<Renderer>().enabled) foreach(var vertex in mesh.sharedMesh.vertices)projected.Add(input.View.WorldToScreenPoint(mesh.transform.TransformPoint(vertex)));
                var toy=Rect.MinMaxRect(projected.Min(p=>p.x),projected.Min(p=>p.y),projected.Max(p=>p.x),projected.Max(p=>p.y));
                WorkshopCarReplayTests.Capture("SeasidePolish-"+level.Number+"-"+Screen.width+"x"+Screen.height);
                Assert.That(hint.Overlaps(toy),Is.False,level.Name+" coaching covers the toy");
                var rack=ScreenRect(GameObject.Find("Holding Rack").GetComponent<RectTransform>());
                Assert.That(MeshCoversRack(input),Is.False,level.Name+" visible toy covers an overflow hole at its fitted view");
                string attempt=puzzle.AttemptId;var rotation=input.Radio.rotation;
                Vector2 point=new Vector2(Screen.width*.5f,Screen.height*.48f);
                input.BeginPointer(point);input.MovePointer(point+Vector2.right*90);input.EndPointer(point+Vector2.right*90);input.CancelPointer();
                Assert.That(Quaternion.Angle(rotation,input.Radio.rotation),Is.GreaterThan(1));Assert.That(tip.gameObject.activeSelf,Is.False);
                Assert.That(puzzle.RemovedCount,Is.Zero,"Dragging must not remove a screw");
                var zoom=GameObject.Find("Zoom Slider").GetComponent<Slider>();float fov=input.View.fieldOfView;
                zoom.value=zoom.maxValue;yield return null;yield return null;Assert.That(input.View.fieldOfView,Is.LessThan(fov));
                Click("Fit Toy");yield return null;Assert.That(zoom.value,Is.EqualTo(1));
                Assert.That(Quaternion.Angle(rotation,input.Radio.rotation),Is.LessThan(.01f));
                Click("Open Play Settings");Assert.That(GameObject.Find("Play Settings").activeSelf,Is.True);
                yield return null; // Let the newly enabled settings graphics join UI raycasts.
                Click("Close Settings");yield return null;
                Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.RemovedCount,Is.Zero);
                var screw=input.FindHint();Assert.That(screw,Is.Not.Null);point=input.View.WorldToScreenPoint(screw.transform.position);
                input.BeginPointer(point);input.EndPointer(point);Assert.That(screw.IsRemoved,Is.True);
                yield return WorkshopArcadeCabinetTests.Settle(puzzle);
                ThreeDBoardNavigation.OpenHome();yield return null;yield return null;
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id),Is.True);yield return null;yield return null;
                puzzle=Object.FindFirstObjectByType<Radio3DPuzzle>();Assert.That(puzzle.AttemptId,Is.EqualTo(attempt));Assert.That(puzzle.RemovedCount,Is.EqualTo(1));
            }
        }
        private static bool MeshCoversRack(Radio3DInteraction input)
        {
            var circles=Object.FindObjectsByType<Image>(FindObjectsSortMode.None).Where(i=>i.gameObject.activeInHierarchy&&i.name.StartsWith("Holding Socket ")).Select(i=>ScreenRect(i.rectTransform)).ToArray();
            foreach(var filter in input.Radio.GetComponentsInChildren<MeshFilter>()){
                var renderer=filter.GetComponent<Renderer>();if(renderer==null||!renderer.enabled)continue;
                var points=filter.sharedMesh.vertices.Select(v=>(Vector2)input.View.WorldToScreenPoint(filter.transform.TransformPoint(v))).ToArray();var indices=filter.sharedMesh.triangles;
                for(int k=0;k<indices.Length;k+=3){var a=points[indices[k]];var b=points[indices[k+1]];var c=points[indices[k+2]];
                    foreach(var circle in circles){var q=circle.center;float radius=Mathf.Min(circle.width,circle.height)*.5f-1f;
                        if(Mathf.Max(a.x,Mathf.Max(b.x,c.x))<q.x-radius||Mathf.Min(a.x,Mathf.Min(b.x,c.x))>q.x+radius||Mathf.Max(a.y,Mathf.Max(b.y,c.y))<q.y-radius||Mathf.Min(a.y,Mathf.Min(b.y,c.y))>q.y+radius)continue;
                        float x=Cross(b-a,q-a),y=Cross(c-b,q-b),z=Cross(a-c,q-c);
                        if((x>0&&y>0&&z>0)||(x<0&&y<0&&z<0)||Segment(q,a,b)<radius||Segment(q,b,c)<radius||Segment(q,c,a)<radius)return true;
                    }
                }
            }return false;
        }
        private static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        private static float Segment(Vector2 p,Vector2 a,Vector2 b){var d=b-a;return Vector2.Distance(p,a+d*(d.sqrMagnitude<.0001f?0:Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude)));}
        private static Rect ScreenRect(RectTransform rect)
        {
            var corners=new Vector3[4];rect.GetWorldCorners(corners);
            var points=corners.Select(c=>RectTransformUtility.WorldToScreenPoint(null,c)).ToArray();
            return Rect.MinMaxRect(points.Min(p=>p.x),points.Min(p=>p.y),points.Max(p=>p.x),points.Max(p=>p.y));
        }
        private static void Click(string name)
        {
            Canvas.ForceUpdateCanvases();var button=GameObject.Find(name).GetComponent<Button>();
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,button.transform.position)};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits,Is.Not.Empty,name);Assert.That(hits[0].gameObject,Is.EqualTo(button.gameObject),name);
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }
        [UnityTearDown] public IEnumerator Leave()
        {Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}
