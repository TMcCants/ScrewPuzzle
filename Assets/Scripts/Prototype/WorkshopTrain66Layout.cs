using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
    public static class WorkshopTrain66Layout
    {
        public const string LevelId="toy-shop-004";
        // Legacy Train seeds are positive random integers. Negative tags cannot collide.
        public static bool UsesLayout(int seed)=>seed<=-400 && seed>=-405;
        public static int PaletteVariant(int seed)=>-seed-400;
        public static int Select()
        {
            var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
            if(!WorkshopLevelProgress.IsCompleted(LevelId))return -400;
            string key="ScrewPuzzle.Train66.Palette.v1";
            int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;
            PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -400-next;
        }
        internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
        {
            int[] counts={9,9,6,6,9,9,6,6,6};
            Vector2[][] panels={
                new[]{new Vector2(-.45f,.20f),new Vector2(-.06f,-.10f),new Vector2(.40f,.24f),new Vector2(.92f,-.16f),new Vector2(1.38f,.16f),new Vector2(1.75f,-.13f)},
                new[]{new Vector2(-.48f,.22f),new Vector2(-.02f,-.12f),new Vector2(.51f,.21f),new Vector2(1.02f,-.15f),new Vector2(1.53f,.18f),new Vector2(1.74f,-.12f),new Vector2(1.22f,.28f),new Vector2(.64f,-.16f),new Vector2(-.27f,.04f)},
                new Vector2[0],new Vector2[0],
                new[]{new Vector2(-.45f,.23f),new Vector2(.03f,.09f),new Vector2(.56f,.25f),new Vector2(1.05f,.12f),new Vector2(1.67f,.22f),new Vector2(-.20f,-.20f),new Vector2(-.57f,-.20f),new Vector2(.95f,-.21f),new Vector2(1.52f,-.15f)},
                new[]{new Vector2(-.48f,.22f),new Vector2(.04f,.10f),new Vector2(.61f,.26f),new Vector2(1.14f,.12f),new Vector2(1.72f,.23f),new Vector2(-.22f,-.21f),new Vector2(.34f,-.12f),new Vector2(.97f,-.24f),new Vector2(1.55f,-.13f)}};
            foreach(var collider in toy.GetComponentsInChildren<Collider>())
            {
                if(!collider.enabled || collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
            }
            for(int f=0;f<parts.Length;f++)
            {
                var original=parts[f].Fasteners;var retained=original.Take(counts[f]).ToArray();
                foreach(var removed in original.Skip(counts[f])){screws.Remove(removed);removed.gameObject.SetActive(false);Object.Destroy(removed.gameObject);}
                for(int n=0;n<retained.Length;n++)
                {
                    Vector3 pos,normal;
                    if(f==0 && n>=6)
                    {var v=new[]{new Vector2(.22f,-.28f),new Vector2(.92f,.36f),new Vector2(1.65f,-.25f)}[n-6];pos=new Vector3(v.x,.90f,v.y);normal=Vector3.up;}
                    else if(f==0 || f==1 || f==4 || f==5)
                    {var v=panels[f][n];pos=new Vector3(v.x,v.y,f==1?1f:-1f);normal=f==1?Vector3.forward:Vector3.back;}
                    else if(f==2)
                    {
                        if(n<3){var v=new[]{new Vector2(.17f,-.40f),new Vector2(-.17f,.12f),new Vector2(.16f,.42f)}[n];pos=new Vector3(-2.35f,v.x,v.y);normal=Vector3.left;}
                        else{pos=new[]{new Vector3(-1.86f,.19f,-.85f),new Vector3(-1.43f,-.08f,-.85f),new Vector3(-1.63f,.22f,.85f)}[n-3];normal=n==5?Vector3.forward:Vector3.back;}
                    }
                    else if(f==3)
                    {var v=new[]{new Vector2(.24f,-.42f),new Vector2(-.12f,-.47f),new Vector2(.13f,.10f),new Vector2(-.18f,.43f),new Vector2(.27f,.48f),new Vector2(-.28f,-.02f)}[n];pos=new Vector3(2.35f,v.x,v.y);normal=Vector3.right;}
                    else if(f==6)
                    {
                        if(n<4){var v=new[]{new Vector2(-.72f,-.44f),new Vector2(-.10f,-.33f),new Vector2(-.54f,.41f),new Vector2(.03f,.30f)}[n];pos=new Vector3(v.x,1.75f,v.y);normal=Vector3.up;}
                        else{pos=n==4?new Vector3(-1.1f,1.13f,.30f):new Vector3(-.56f,.55f,-.85f);normal=n==4?Vector3.left:Vector3.back;}
                    }
                    else if(f==7)
                    {float side=n<3?-1:1;float axle=new[]{-1.65f,.20f,1.35f}[n%3];pos=new Vector3(axle,-.76f,side*1.05f);normal=side*Vector3.forward;}
                    else
                    {
                        if(n<3){var v=new[]{new Vector2(-.36f,.20f),new Vector2(.42f,-.05f),new Vector2(1.53f,.17f)}[n];pos=new Vector3(v.x,v.y,-.20f);normal=Vector3.back;}
                        else{pos=new[]{new Vector3(1.47f,-.75f,-.32f),new Vector3(.23f,-.75f,.31f),new Vector3(-1.64f,-.75f,-.10f)}[n-3];normal=Vector3.down;}
                    }
                    var screw=retained[n];Vector3 outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*2,-outward);
                    Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
                    foreach(var collider in parts[f].GetComponentsInChildren<Collider>())
                        if(collider.enabled && collider.GetComponentInParent<Radio3DScrew>()==null && collider.Raycast(ray,out var hit,5) && hit.distance<nearest){nearest=hit.distance;surface=hit;}
                    if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Train surface for "+screw.name);
                    screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);
                    screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
                    int cover=f==4?0:f==5?4:f==8 && n<3?5:-1;
                    screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
                }
                parts[f].Configure(retained,f==0?Vector3.back:f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.up:f==7?Vector3.down:Vector3.back);
            }
        }
    }
}
