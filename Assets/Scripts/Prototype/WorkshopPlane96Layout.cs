using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
    public static class WorkshopPlane96Layout
    {
        public const string LevelId="toy-shop-005";
        public const string Signature="plane96-v1/";
public static bool UsesLayout(int seed)=>seed<=-5100&&seed>=-5105;public static int PaletteVariant(int seed)=>-seed-5100;
public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return -5100;const string key="ScrewPuzzle.Plane96.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -5100-next;}
internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
        {
            int[] counts={18,18,6,6,12,12,9,6,9};
            Vector2[] upper={new Vector2(-.48f,.82f),new Vector2(.13f,.70f),new Vector2(.73f,.90f),new Vector2(-.25f,1.32f),new Vector2(.48f,1.49f),new Vector2(-.08f,1.91f)};
            Vector2[] lower={new Vector2(-.42f,1.02f),new Vector2(.34f,1.19f),new Vector2(-.15f,1.70f),new Vector2(.65f,.74f)};
            Vector2[] spring={new Vector2(-1.08f,.16f),new Vector2(-.57f,.04f),new Vector2(-.02f,.17f),new Vector2(.55f,.03f),new Vector2(1.11f,.16f),new Vector2(-1.20f,-.17f),new Vector2(-.92f,-.25f),new Vector2(.94f,-.23f),new Vector2(1.24f,-.11f)};
            Vector2[] gearbox={new Vector2(-1.10f,.15f),new Vector2(-.59f,.12f),new Vector2(-.26f,-.015f),new Vector2(.54f,.14f),new Vector2(1.10f,.16f),new Vector2(-1.20f,-.17f),new Vector2(-.92f,-.25f),new Vector2(.94f,-.23f),new Vector2(1.24f,-.11f)};
            foreach(var collider in toy.GetComponentsInChildren<Collider>())
            {
                if(!collider.enabled || collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
            }
            for(int f=0;f<parts.Length;f++)
            {
                var old=parts[f].Fasteners;var retained=old.Take(counts[f]).ToArray();
                foreach(var removed in old.Skip(counts[f])){screws.Remove(removed);removed.gameObject.SetActive(false);Object.Destroy(removed.gameObject);}
                for(int n=0;n<retained.Length;n++)
                {
                    Vector3 pos,normal;
                    if(f<2){float side=f==0?-1:1;
if(n<9){var v=n<6?upper[n]:new[]{new Vector2(.55f,1.15f),new Vector2(-.40f,1.65f),new Vector2(.40f,1.95f)}[n-6];pos=new Vector3(v.x,.65f,side*v.y);normal=Vector3.up;}
else if(n<16){int k=n-9;var v=k<4?lower[k]:new[]{new Vector2(-.50f,1.40f),new Vector2(.39f,1.78f),new Vector2(.08f,.62f)}[k-4];pos=new Vector3(v.x,-.65f,side*v.y);normal=Vector3.down;}
else{pos=new Vector3(n==16?-1.10f:.93f,n==16?.16f:.23f,side*.90f);normal=side*Vector3.forward;}}
                    else if(f==2)
                    {
                        if(n<3){var v=new[]{new Vector2(-.20f,-.22f),new Vector2(.18f,.24f),new Vector2(.03f,-.08f)}[n];pos=new Vector3(-2.1f,v.x,v.y);normal=Vector3.left;}
                        else if(n<5){pos=n==3?new Vector3(-1.64f,.65f,-.65f):new Vector3(-1.30f,.65f,.61f);normal=Vector3.up;}
                        else{pos=new Vector3(-1.54f,.78f,-.30f);normal=Vector3.back;}
                    }
                    else if(f==3)
                    {var v=new[]{new Vector2(.18f,-.29f),new Vector2(.20f,.27f),new Vector2(-.22f,-.27f),new Vector2(-.25f,.25f),new Vector2(-.02f,.02f),new Vector2(.42f,0)}[n];pos=new Vector3(2.6f,v.x,v.y);normal=Vector3.right;}
                    else if(f==4 || f==5){float[] xs={-1.15f,-.70f,-.24f,.24f,.70f,1.15f,-1.22f,-.76f,-.30f,.18f,.66f,1.13f};float[] ys={.17f,.10f,.17f,.08f,.17f,.12f,-.22f,-.25f,-.16f,-.27f,-.18f,-.25f};var v=new Vector2(xs[n],ys[n]);if(f==5&&n==2)v.y=-.01f;if(f==5&&n==8)v=new Vector2(-.37f,-.29f);pos=new Vector3(v.x,v.y,-.90f);normal=Vector3.back;}
                    else if(f==6)
                    {
                        if(n<3){pos=new[]{new Vector3(-1.12f,.95f,-.30f),new Vector3(.55f,.95f,.20f),new Vector3(1.15f,.95f,-.12f)}[n];normal=Vector3.up;}
                        else if(n<6){var v=new[]{new Vector2(-1f,.03f),new Vector2(.02f,-.19f),new Vector2(.99f,.09f)}[n-3];pos=new Vector3(v.x,v.y,-.15f);normal=Vector3.back;}else{var v=new[]{new Vector2(-1.1f,.25f),new Vector2(.30f,-.30f),new Vector2(1.10f,.30f)}[n-6];pos=new Vector3(v.x,.95f,v.y);normal=Vector3.up;}
                    }
                    else if(f==7)
                    {
                        if(n<2){float side=n==0?-1:1;pos=new Vector3(.65f,-.80f,side*.95f);normal=side*Vector3.forward;}
                        else{var v=new[]{new Vector2(-1.15f,.05f),new Vector2(-.44f,-.08f),new Vector2(.20f,.10f),new Vector2(1.13f,-.04f)}[n-2];pos=new Vector3(v.x,-.9f,v.y);normal=Vector3.down;}
                    }
                    else
                    {
                        if(n<3){var v=new[]{new Vector2(-1.15f,.29f),new Vector2(-.10f,-.30f),new Vector2(1.12f,.29f)}[n];pos=new Vector3(v.x,-.75f,v.y);normal=Vector3.down;}
                        else if(n<6){var v=new[]{new Vector2(-.95f,-.08f),new Vector2(-.05f,.05f),new Vector2(.95f,-.18f)}[n-3];pos=new Vector3(v.x,v.y,.2f);normal=Vector3.back;}else{var v=new[]{new Vector2(-.65f,-.25f),new Vector2(.35f,.25f),new Vector2(1f,-.28f)}[n-6];pos=new Vector3(v.x,-.75f,v.y);normal=Vector3.down;}
                    }
                    var screw=retained[n];Vector3 outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);
                    Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
                    foreach(var collider in parts[f].GetComponentsInChildren<Collider>())
                        if(collider.enabled && collider.GetComponentInParent<Radio3DScrew>()==null && collider.Raycast(ray,out var hit,7) && hit.distance<nearest){nearest=hit.distance;surface=hit;}
                    if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Airplane surface for "+screw.name);
                    screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
                    int cover=f==4?0:f==5?4:f==6&&n>=3&&n<6?5:f==8&&n>=3&&n<6?6:-1;
                    screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
                }
                parts[f].Configure(retained,f==0?Vector3.back:f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.up:f==7?Vector3.down:Vector3.back);
            }
        }
    }
}

