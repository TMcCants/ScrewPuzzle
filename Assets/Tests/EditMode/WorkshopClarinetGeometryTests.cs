using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests {
 public sealed class WorkshopClarinetGeometryTests:WorkshopRunTestIsolation {
 [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
 [Serializable]public class Node{public string name;public int group,color;public int[] covers,screwCovers;public string baseline;public Vector3 p,n;public bool accessible;}
 [UnityTest,Timeout(360000)]public IEnumerator GeometryAndRenderedMounts(){WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
 static IEnumerator Inspect(){PlayerPrefs.SetInt(WorkshopLevelProgress.CompletionKey("music-room-009"),1);PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopRunSave.Clear("music-room-010");Assert.That(ThreeDBoardNavigation.OpenLevel("music-room-010"),Is.True);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();WorkshopCarReplayTests.Capture("ClarinetPhone");CaptureShelf(input);var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(-8,160,-12);WorkshopCarReplayTests.Capture("ClarinetRear");input.Radio.rotation=rotation;
 var nodes=all.Select(h=>new Node{name=h.name,color=(int)h.ColorId,group=Array.FindIndex(parts,p=>p.Fasteners.Contains(h)),p=input.Radio.InverseTransformPoint(h.transform.position),n=input.Radio.InverseTransformDirection(h.transform.up),accessible=h.IsAccessible}).ToArray();foreach(var part in parts)part.gameObject.SetActive(false);foreach(var head in all)head.gameObject.SetActive(false);
 for(int i=0;i<all.Length;i++){var head=all[i];head.gameObject.SetActive(true);nodes[i].baseline=head.LockReason;var covers=new List<int>();var heads=new List<int>();for(int f=0;f<parts.Length;f++){parts[f].gameObject.SetActive(true);if(!head.IsAccessible)covers.Add(f);parts[f].gameObject.SetActive(false);}for(int j=0;j<all.Length;j++){if(j==i)continue;all[j].gameObject.SetActive(true);if(!head.IsAccessible)heads.Add(j);all[j].gameObject.SetActive(false);}nodes[i].covers=covers.ToArray();nodes[i].screwCovers=heads.ToArray();head.gameObject.SetActive(false);}
 foreach(var part in parts)part.gameObject.SetActive(true);foreach(var head in all)head.gameObject.SetActive(true);System.IO.File.WriteAllText("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ClarinetGeometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes},true));Assert.That(all.Length,Is.EqualTo(153));Assert.That(parts.Length,Is.EqualTo(15));Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"Own geometry blocks a fastener");WorkshopTicketRedemptionPlayTests.AuditSurfaces(parts);var recipe=new WorkshopClarinetRecipe();foreach(var route in new[]{recipe.SolutionIndices,recipe.AlternateSolutionIndices}){var removed=new HashSet<int>();var left=recipe.Counts.ToArray();foreach(int i in route){Assert.That(nodes[i].covers.All(f=>left[f]==0),Is.True,nodes[i].name);Assert.That(nodes[i].screwCovers.All(removed.Contains),Is.True,nodes[i].name);removed.Add(i);left[nodes[i].group]--;}}foreach(int group in new[]{8,9})foreach(var node in nodes.Where(n=>n.group==group))foreach(int cover in group==8?new[]{0,2,4,6,13}:new[]{1,3,5,7,13})Assert.That(node.covers,Does.Contain(cover),node.name);
 }
        private static void CaptureShelf(Radio3DInteraction input)
        {
            var transforms = input.Radio.GetComponentsInChildren<Transform>(); var layers = transforms.Select(t => t.gameObject.layer).ToArray();
            var rotation = input.Radio.rotation; input.Radio.rotation = Quaternion.Euler(-8, -20, -12);
            var obj = new GameObject("Tabletop Clarinet Shelf Camera"); var view = obj.AddComponent<Camera>();
            var target = new RenderTexture(1024, 512, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; var texture = new Texture2D(1024, 512, TextureFormat.RGBA32, false); var previous = RenderTexture.active;
            try
            {
                foreach (var t in transforms) t.gameObject.layer = 31;
                view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = Color.clear; view.cullingMask = 1 << 31; view.orthographic = true; var bounds = new Bounds(input.Radio.position, Vector3.zero); foreach(var renderer in input.Radio.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                view.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / 2f) * 1.08f;
                view.transform.position = bounds.center + Vector3.back * 10; view.transform.LookAt(bounds.center);
                view.targetTexture = target; view.Render(); RenderTexture.active = target; texture.ReadPixels(new Rect(0, 0, 1024, 512), 0, 0); texture.Apply();
                System.IO.File.WriteAllBytes("C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/ClarinetShelf.png", texture.EncodeToPNG());
            }
            finally { for (int i = 0; i < transforms.Length; i++) transforms[i].gameObject.layer = layers[i]; input.Radio.rotation = rotation; view.targetTexture = null; RenderTexture.active = previous; target.Release(); Object.Destroy(texture); Object.Destroy(target); Object.Destroy(obj); }
        }

 [UnityTearDown]public IEnumerator Clean(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
 }
}
