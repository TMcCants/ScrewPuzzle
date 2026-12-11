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
    // Visual proposal only: does not modify the live Robot recipe or player saves.
    public class WorkshopRobot60PreviewTests:WorkshopRunTestIsolation
    {
        const string Output="C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        [UnityTest]public IEnumerator RenderComparison()
        {
            WorkshopPolishTests.SetGameView(800,960);EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();yield return Preview();yield return new ExitPlayMode();
        }
        private static IEnumerator Preview()
        {
            WorkshopRunSave.Clear("toy-shop-003");WorkshopRunSave.Write("toy-shop-003","legacy-preview",new int[0],0,"legacy-preview");PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey("toy-shop-003"));
            Assert.That(ThreeDBoardNavigation.OpenLevel("toy-shop-003"),Is.True);yield return null;yield return null;
            var input=Object.FindFirstObjectByType<Radio3DInteraction>();var toy=input.Radio;var parts=toy.GetComponentsInChildren<Radio3DPlate>();
            Assert.That(parts.Sum(p=>p.Fasteners.Length),Is.EqualTo(90));Capture(input,"Robot90Before");
            int[] counts={9,9,6,6,9,9,6,6};
            Vector2[][] panels={
                new[]{new Vector2(-.88f,.54f),new Vector2(-.12f,.68f),new Vector2(.73f,.43f),new Vector2(-.66f,.10f),new Vector2(.22f,.18f),new Vector2(.99f,-.08f),new Vector2(-.93f,-.44f),new Vector2(-.40f,-.76f),new Vector2(.62f,-.77f)},
                new[]{new Vector2(-.82f,.55f),new Vector2(-.09f,.67f),new Vector2(.74f,.36f),new Vector2(-.55f,.06f),new Vector2(.27f,.11f),new Vector2(.98f,-.15f),new Vector2(-.91f,-.44f),new Vector2(-.25f,-.70f),new Vector2(.56f,-.64f)},
                new Vector2[0],new Vector2[0],
                new[]{new Vector2(-.85f,.59f),new Vector2(-.10f,.68f),new Vector2(.72f,.40f),new Vector2(-.63f,.12f),new Vector2(.29f,.15f),new Vector2(.98f,-.19f),new Vector2(-.91f,-.49f),new Vector2(-.29f,-.75f),new Vector2(.64f,-.70f)},
                new[]{new Vector2(-.92f,.54f),new Vector2(-.20f,.63f),new Vector2(.67f,.50f),new Vector2(-.63f,.08f),new Vector2(.46f,.16f),new Vector2(.98f,-.21f),new Vector2(-.88f,-.48f),new Vector2(-.31f,-.74f),new Vector2(.61f,-.70f)}};
            var palette=new Dictionary<ScrewColorId,Material>();foreach(var s in parts.SelectMany(p=>p.Fasteners))if(!palette.ContainsKey(s.ColorId))palette.Add(s.ColorId,s.transform.Find("Head Visual").GetComponent<Renderer>().sharedMaterial);
            var colors=Enumerable.Range(0,60).Select(i=>(ScrewColorId)(i%5)).ToArray();var random=new System.Random(1160);
            for(int i=59;i>0;i--){int j=random.Next(i+1);var temp=colors[i];colors[i]=colors[j];colors[j]=temp;}
            int next=0;
            // Surface casts use the visible rounded meshes rather than their bounding boxes.
            foreach(var collider in toy.GetComponentsInChildren<Collider>())
            {
                if(!collider.enabled || collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;
                collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
            }
            for(int f=0;f<parts.Length;f++)
            {
                var old=parts[f].Fasteners;var retained=old.Take(counts[f]).ToArray();foreach(var s in old.Skip(counts[f]))s.gameObject.SetActive(false);
                for(int n=0;n<retained.Length;n++)
                {
                    var screw=retained[n];Vector3 pos,normal;
                    if(f==0 || f==1 || f==4 || f==5){var v=panels[f][n];pos=new Vector3(v.x,v.y,f==1?1f:-1f);normal=f==1?Vector3.forward:Vector3.back;}
                    else if(f==2 || f==3)
                    {
                        float side=f==2?-1:1;
                        if(n<3){float y=f==2?new[]{.61f,.20f,-.48f}[n]:new[]{.53f,-.10f,-.58f}[n];float z=f==2?new[]{-.38f,.44f,-.30f}[n]:new[]{.41f,-.42f,.15f}[n];pos=new Vector3(side*2.1f,y,z);normal=side*Vector3.right;}
                        else if(n==3){pos=new Vector3(side*2.2f,f==2?.13f:.16f,f==2?.17f:.22f);normal=side*Vector3.right;}
                        else if(n==4){pos=new Vector3(side*1.74f,f==2?-.22f:-.20f,f==2?-.40f:-.43f);normal=Vector3.back;}
                        else{pos=new Vector3(side*.62f,f==2?-1.24f:-1.27f,-.75f);normal=Vector3.back;}
                    }
                    else if(f==6)
                    {
                        pos=new[]{new Vector3(-.58f,2.15f,-.28f),new Vector3(.45f,2.15f,.17f),new Vector3(-1.4f,1.47f,.02f),new Vector3(1.4f,1.52f,.03f),new Vector3(-.53f,1.32f,.90f),new Vector3(.39f,1.62f,.90f)}[n];
                        normal=n<2?Vector3.up:n==2?Vector3.left:n==3?Vector3.right:Vector3.forward;
                    }
                    else
                    {
                        var v=new[]{new Vector2(-.82f,-.28f),new Vector2(-.42f,-.20f),new Vector2(-.62f,.10f),new Vector2(.45f,-.34f),new Vector2(.78f,-.14f),new Vector2(.60f,.12f)}[n];pos=new Vector3(v.x,-1.6f,v.y);normal=Vector3.down;
                    }
                    Vector3 outward=toy.TransformDirection(normal);Vector3 origin=toy.TransformPoint(pos);Physics.SyncTransforms();var ray=new Ray(origin+outward*2,-outward);float nearest=float.PositiveInfinity;RaycastHit surface=default;
                    foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled && collider.GetComponentInParent<Radio3DScrew>()==null && collider.Raycast(ray,out var hit,5) && hit.distance<nearest){nearest=hit.distance;surface=hit;}
                    Assert.That(nearest,Is.LessThan(float.PositiveInfinity),screw.name+" missing surface");
                    screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
                    var color=colors[next++];screw.Recolor(color,palette[color]);screw.Initialize(color,f==4?parts[0]:f==5?parts[4]:null);
                }
                parts[f].Configure(retained,f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.up:f==7?Vector3.down:Vector3.back);
            }
            Assert.That(next,Is.EqualTo(60));Physics.SyncTransforms();Capture(input,"Robot60Preview");
            toy.localRotation=Quaternion.Euler(0,155,0);Capture(input,"Robot60RearPreview");
        }
        private static void Capture(Radio3DInteraction input,string name)
        {
            var camera=input.View;camera.rect=new Rect(0,0,1,1);camera.fieldOfView=42;camera.aspect=800f/960;
            camera.transform.position=input.Radio.position+new Vector3(0,.35f,-6.7f);camera.transform.LookAt(input.Radio.position+Vector3.up*.35f);
            var previous=RenderTexture.active;var target=new RenderTexture(800,960,24);var image=new Texture2D(800,960,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,800,960),0,0);image.Apply();System.IO.File.WriteAllBytes(Output+name+".png",image.EncodeToPNG());}
            finally{camera.targetTexture=null;RenderTexture.active=previous;Object.Destroy(image);target.Release();Object.Destroy(target);}
        }
        [UnityTearDown]public IEnumerator Leave(){if(Application.isPlaying)yield return new ExitPlayMode();WorkshopPolishTests.RestoreGameView();}
    }
}

