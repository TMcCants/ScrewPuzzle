using System;using System.Collections;using System.Collections.Generic;using System.Linq;using NUnit.Framework;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.TestTools;using Object=UnityEngine.Object;
namespace ScrewPuzzle.Tests { public sealed class WorkshopPlaneGumballGeometryTests:WorkshopRunTestIsolation {
 static string Id="toy-shop-005",Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
 [Serializable]public class Geometry{public string[] names;public Node[] nodes;}
 [Serializable]public class Node{public string name;public int group,color;public int[] covers,screwCovers;public string baseline;public Vector3 p,n;public bool accessible;}
 [UnityTest]public IEnumerator PlaneMounts(){Id="toy-shop-005";WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return Inspect();yield return new ExitPlayMode();}
 [UnityTest]public IEnumerator GumballMounts(){Id="toy-shop-006";WorkshopPolishTests.SetGameView(540,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Id="toy-shop-006";yield return Inspect();yield return new ExitPlayMode();}
 static IEnumerator Inspect(){PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey,1);WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,Id=="toy-shop-005"?WorkshopPlane96Layout.Signature:WorkshopGumball102Layout.Signature,new int[0],Id=="toy-shop-005"?-5100:-6100,"geometry");Assert.That(ThreeDBoardNavigation.OpenLevel(Id),Is.True);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var parts=input.Radio.GetComponentsInChildren<Radio3DPlate>();var all=parts.SelectMany(p=>p.Fasteners).ToArray();WorkshopCarReplayTests.Capture((Id=="toy-shop-005"?"Plane96":"Gumball102")+"Front");var rotation=input.Radio.rotation;input.Radio.rotation=Quaternion.Euler(-10,155,0);WorkshopCarReplayTests.Capture((Id=="toy-shop-005"?"Plane96":"Gumball102")+"Rear");input.Radio.rotation=Quaternion.Euler(80,0,0);WorkshopCarReplayTests.Capture((Id=="toy-shop-005"?"Plane96":"Gumball102")+"Under");input.Radio.rotation=rotation;
 var nodes=all.Select(h=>new Node{name=h.name,color=(int)h.ColorId,group=Array.FindIndex(parts,p=>p.Fasteners.Contains(h)),p=input.Radio.InverseTransformPoint(h.transform.position),n=input.Radio.InverseTransformDirection(h.transform.up),accessible=h.IsAccessible}).ToArray();foreach(var part in parts)part.gameObject.SetActive(false);foreach(var head in all)head.gameObject.SetActive(false);for(int i=0;i<all.Length;i++){var head=all[i];head.gameObject.SetActive(true);nodes[i].baseline=head.LockReason;var covers=new List<int>();var heads=new List<int>();for(int f=0;f<parts.Length;f++){parts[f].gameObject.SetActive(true);if(!head.IsAccessible)covers.Add(f);parts[f].gameObject.SetActive(false);}for(int j=0;j<all.Length;j++){if(j==i)continue;all[j].gameObject.SetActive(true);if(!head.IsAccessible)heads.Add(j);all[j].gameObject.SetActive(false);}nodes[i].covers=covers.ToArray();nodes[i].screwCovers=heads.ToArray();head.gameObject.SetActive(false);}foreach(var part in parts)part.gameObject.SetActive(true);foreach(var head in all)head.gameObject.SetActive(true);System.IO.File.WriteAllText(Output+ (Id=="toy-shop-005"?"Plane96":"Gumball102")+"Geometry.json",JsonUtility.ToJson(new Geometry{names=parts.Select(p=>p.name).ToArray(),nodes=nodes},true));var removed=new HashSet<int>();var left=parts.Select(p=>p.Fasteners.Length).ToArray();for(int step=0;step<all.Length;step++){int next=Enumerable.Range(0,all.Length).Where(i=>!removed.Contains(i)&&nodes[i].covers.All(f=>left[f]==0)&&nodes[i].screwCovers.All(j=>removed.Contains(j))).DefaultIfEmpty(-1).First();Assert.That(next,Is.GreaterThanOrEqualTo(0),"Physical dependency cycle");removed.Add(next);left[nodes[next].group]--;}Assert.That(all.Length,Is.EqualTo(Id=="toy-shop-005"?96:102));Assert.That(nodes.Where(n=>!string.IsNullOrEmpty(n.baseline)),Is.Empty);Assert.That(nodes.Where(n=>n.covers.Contains(n.group)).Select(n=>n.name),Is.Empty,"Own part blocking");
 AuditSurfaces(parts);CaptureShelf(input);
 }
        internal static void AuditSurfaces(Radio3DPlate[] parts)
        {
            foreach (var part in parts)
            {
                var copies = new List<GameObject>(); var meshes = new List<MeshCollider>();
                foreach (var renderer in part.GetComponentsInChildren<MeshRenderer>())
                {
                    if (!renderer.enabled || renderer.GetComponentInParent<Radio3DScrew>() != null) continue;
                    var filter = renderer.GetComponent<MeshFilter>(); if (filter == null) continue;
                    var copy = new GameObject("Temporary rendered-surface audit"); copy.transform.SetParent(renderer.transform, false);
                    var collider = copy.AddComponent<MeshCollider>(); collider.sharedMesh = filter.sharedMesh; copies.Add(copy); meshes.Add(collider);
                }
                Physics.SyncTransforms();
                foreach (var screw in part.Fasteners)
                {
                    var ray = new Ray(screw.transform.position + screw.transform.up * 2, -screw.transform.up);
                    float nearest = float.PositiveInfinity; Vector3 point = Vector3.zero;
                    foreach (var mesh in meshes) if (mesh.Raycast(ray, out var hit, 4) && hit.distance < nearest) { nearest = hit.distance; point = hit.point; }
                    Assert.That(nearest, Is.LessThan(float.PositiveInfinity), screw.name + " lacks rendered mount");
                    Assert.That(Vector3.Distance(point, screw.transform.position - screw.transform.up * (.045f * part.transform.parent.lossyScale.x)), Is.LessThan(.012f), screw.name + " must sit flush");
                    if(screw.transform.Find("Contrast Rim")!=null)Assert.That(screw.transform.Find("Contrast Rim").GetComponent<Collider>(), Is.Null);
                    if(screw.transform.Find("Contrast Shadow")!=null)Assert.That(screw.transform.Find("Contrast Shadow").GetComponent<Collider>(), Is.Null);
                }
                foreach (var copy in copies) Object.DestroyImmediate(copy);
                for (int a = 0; a < part.Fasteners.Length; a++) for (int b = a + 1; b < part.Fasteners.Length; b++)
                    if (Vector3.Dot(part.Fasteners[a].transform.up, part.Fasteners[b].transform.up) > .99f)
                        Assert.That(Vector3.Distance(part.Fasteners[a].transform.position, part.Fasteners[b].transform.position), Is.GreaterThan(.22f), part.Fasteners[a].name + " overlaps " + part.Fasteners[b].name);
            }
        }

 static void CaptureShelf(Radio3DInteraction input){var transforms=input.Radio.GetComponentsInChildren<Transform>();var layers=transforms.Select(t=>t.gameObject.layer).ToArray();var obj=new GameObject("Waffle Shelf Camera");var view=obj.AddComponent<Camera>();var target=new RenderTexture(1024,512,24,RenderTextureFormat.ARGB32){antiAliasing=4};var texture=new Texture2D(1024,512,TextureFormat.RGBA32,false);var old=RenderTexture.active;try{foreach(var t in transforms)t.gameObject.layer=31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=Color.clear;view.cullingMask=1<<31;view.orthographic=true;var bounds=new Bounds(input.Radio.position,Vector3.zero);foreach(var r in input.Radio.GetComponentsInChildren<Renderer>())bounds.Encapsulate(r.bounds);view.orthographicSize=Mathf.Max(bounds.extents.y,bounds.extents.x/2)*1.08f;view.transform.position=bounds.center+Vector3.back*10;view.transform.LookAt(bounds.center);view.targetTexture=target;view.Render();RenderTexture.active=target;texture.ReadPixels(new Rect(0,0,1024,512),0,0);texture.Apply();System.IO.File.WriteAllBytes(Output+ (Id=="toy-shop-005"?"Plane96":"Gumball102")+"Shelf.png",texture.EncodeToPNG());}finally{for(int i=0;i<transforms.Length;i++)transforms[i].gameObject.layer=layers[i];view.targetTexture=null;RenderTexture.active=old;target.Release();Object.Destroy(texture);Object.Destroy(target);Object.Destroy(obj);}}
 [UnityTest]public IEnumerator GumballPhysicalBlockingDoesNotChangeWhenRotated(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();Id="toy-shop-006";yield return RotationAudit();yield return new ExitPlayMode();}
 [UnityTest]public IEnumerator PhysicalBlockingDoesNotChangeWhenRotated(){EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);yield return new EnterPlayMode();yield return RotationAudit();yield return new ExitPlayMode();}
 static IEnumerator RotationAudit(){WorkshopRunSave.Clear(Id);WorkshopRunSave.Write(Id,Id=="toy-shop-005"?WorkshopPlane96Layout.Signature:WorkshopGumball102Layout.Signature,new int[0],Id=="toy-shop-005"?-5100:-6100,"rotation");ThreeDBoardNavigation.OpenLevel(Id);yield return null;yield return null;var input=Object.FindFirstObjectByType<Radio3DInteraction>();var heads=input.Radio.GetComponentsInChildren<Radio3DPlate>().SelectMany(p=>p.Fasteners).ToArray();var differences=new List<string>();for(int phase=0;phase<2;phase++){if(phase==1){var panels=input.Radio.GetComponentsInChildren<Radio3DPlate>();for(int f=0;f<4;f++){panels[f].gameObject.SetActive(false);foreach(var h in panels[f].Fasteners)h.gameObject.SetActive(false);}}var baseline=heads.Select(h=>h.IsAccessible).ToArray();foreach(float pitch in new[]{-60f,0f,60f})foreach(float yaw in new[]{0f,45f,90f,135f,180f,270f}){input.Radio.rotation=Quaternion.Euler(pitch,yaw,0);for(int i=0;i<heads.Length;i++)if(heads[i].gameObject.activeSelf && heads[i].IsAccessible!=baseline[i])differences.Add(heads[i].name+" pose="+pitch+","+yaw+" lock="+heads[i].LockReason);}}System.IO.File.WriteAllLines(Output+ (Id=="toy-shop-005"?"Plane96":"Gumball102")+"RotationAudit.txt",differences);Assert.That(differences,Is.Empty,"Blocking must stay physical through rotation");}
 [UnityTearDown]public IEnumerator Clean(){Time.timeScale=1;if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
} }




