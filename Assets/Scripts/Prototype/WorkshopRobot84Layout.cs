using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
    public static class WorkshopRobot84Layout
    {
        public const string LevelId="toy-shop-003";
        public const string Signature="robot84-v1/";
        public static bool UsesLayout(int seed)=>seed>=500&&seed<=505;
        public static int PaletteVariant(int seed)=>seed-500;
        public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return 500;const string key="ScrewPuzzle.WorkshopRobot84.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return 500+next;}
        internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
        {
            int[] counts={12,12,9,9,12,12,9,9};
            Vector2[][] panels={
                new[]{new Vector2(-.88f,.54f),new Vector2(-.12f,.68f),new Vector2(.73f,.43f),new Vector2(-.66f,.10f),new Vector2(.22f,.18f),new Vector2(.99f,-.08f),new Vector2(-.93f,-.44f),new Vector2(-.40f,-.76f),new Vector2(.62f,-.77f)},
                new[]{new Vector2(-.82f,.55f),new Vector2(-.09f,.67f),new Vector2(.74f,.36f),new Vector2(-.55f,.06f),new Vector2(.27f,.11f),new Vector2(.98f,-.15f),new Vector2(-.91f,-.44f),new Vector2(-.25f,-.70f),new Vector2(.56f,-.64f)},
                new Vector2[0],new Vector2[0],
                new[]{new Vector2(-.85f,.59f),new Vector2(-.10f,.68f),new Vector2(.72f,.40f),new Vector2(-.63f,.12f),new Vector2(.29f,.15f),new Vector2(.98f,-.19f),new Vector2(-.91f,-.49f),new Vector2(-.29f,-.75f),new Vector2(.64f,-.70f)},
                new[]{new Vector2(-.92f,.54f),new Vector2(-.20f,.63f),new Vector2(.67f,.50f),new Vector2(-.63f,.08f),new Vector2(.46f,.16f),new Vector2(.98f,-.21f),new Vector2(-.88f,-.48f),new Vector2(-.31f,-.74f),new Vector2(.61f,-.70f)}};
            // Surface casts use the visible rounded meshes rather than their bounding boxes.
            foreach(var collider in toy.GetComponentsInChildren<Collider>())
            {
                if(!collider.enabled || collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;
                collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
            }
            for(int f=0;f<parts.Length;f++)
            {
                var old=parts[f].Fasteners;var retained=old.Take(counts[f]).ToArray();foreach(var s in old.Skip(counts[f])){screws.Remove(s);s.gameObject.SetActive(false);Object.Destroy(s.gameObject);}
                for(int n=0;n<retained.Length;n++)
                {
                    var screw=retained[n];Vector3 pos,normal;
                    if(f==0||f==1||f==4||f==5){var v=n<9?panels[f][n]:new[]{new Vector2(-.10f,-.25f),new Vector2(.65f,-.27f),new Vector2(.05f,-.69f)}[n-9];if(f==0&&n==9)v=new Vector2(-1f,.12f);if(f==0&&n==10)v=new Vector2(.98f,-.44f);pos=new Vector3(v.x,v.y,f==1?1f:-1f);normal=f==1?Vector3.forward:Vector3.back;}
                    else if(f==2||f==3){float side=f==2?-1:1;
                    if(n<3){float y=f==2?new[]{.61f,.20f,-.48f}[n]:new[]{.53f,-.10f,-.58f}[n];float z=f==2?new[]{-.38f,.44f,-.30f}[n]:new[]{.41f,-.42f,.15f}[n];pos=new Vector3(side*2.1f,y,z);normal=side*Vector3.right;}
                    else if(n==3){pos=new Vector3(side*2.2f,f==2?.13f:.16f,f==2?.17f:.22f);normal=side*Vector3.right;}
                    else if(n==4){pos=new Vector3(side*1.74f,f==2?-.22f:-.20f,f==2?-.40f:-.43f);normal=Vector3.back;}
                    else if(n==5){pos=new Vector3(side*.62f,-1.24f,-.75f);normal=Vector3.back;}
                    else if(n==6){pos=new Vector3(side*.62f,-1.25f,.65f);normal=Vector3.forward;}
                    else if(n==7){pos=new Vector3(side*1.2f,-1.25f,-.18f);normal=side*Vector3.right;}
                    else {pos=new Vector3(side*2.1f,-.65f,.40f);normal=side*Vector3.right;}}
                    else if(f==6){pos=new[]{new Vector3(-.58f,2.15f,-.28f),new Vector3(.45f,2.15f,.17f),new Vector3(-1.4f,1.47f,.02f),new Vector3(1.4f,1.52f,.03f),new Vector3(-.53f,1.32f,.90f),new Vector3(.39f,1.62f,.90f),new Vector3(-.68f,1.72f,.90f),new Vector3(0,1.42f,.90f),new Vector3(.68f,1.23f,.90f)}[n];normal=n<2?Vector3.up:n==2?Vector3.left:n==3?Vector3.right:Vector3.forward;}
                    else {normal=Vector3.down;if(n<6){var v=new[]{new Vector2(-.82f,-.28f),new Vector2(-.42f,-.20f),new Vector2(-.62f,.10f),new Vector2(.45f,-.34f),new Vector2(.78f,-.14f),new Vector2(.60f,.12f)}[n];pos=new Vector3(v.x,-1.6f,v.y);}else pos=new Vector3((n-7)*.60f,-1.3f,.60f);}
                    Vector3 outward=toy.TransformDirection(normal);Vector3 origin=toy.TransformPoint(pos);Physics.SyncTransforms();var ray=new Ray(origin+outward*2,-outward);float nearest=float.PositiveInfinity;RaycastHit surface=default;
                    foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled && collider.GetComponentInParent<Radio3DScrew>()==null && collider.Raycast(ray,out var hit,5) && hit.distance<nearest){nearest=hit.distance;surface=hit;}
                    if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException(screw.name+" missing surface");
                    screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
                    screw.Initialize(screw.ColorId,f==4?parts[0]:f==5?parts[4]:null);
                }
                parts[f].Configure(retained,f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.up:f==7?Vector3.down:Vector3.back);
            }
        }
    }
}


