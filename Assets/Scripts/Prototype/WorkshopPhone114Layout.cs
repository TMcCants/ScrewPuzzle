using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopPhone114Layout
 {
  public const string LevelId="toy-shop-014";
  public const string Signature="phone114-v1/";public static bool UsesLayout(int seed)=>seed<=-8100&&seed>=-8105;public static int PaletteVariant(int seed)=>-seed-8100;public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return -8100;const string key="ScrewPuzzle.Phone114.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -8100-next;}
internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={12,6,6,6,12,30,12,12,18};
   var dialNormal=new Vector3(0,.60f,-.80f);var dialUp=new Vector3(0,.80f,.60f);var center=new Vector3(0,-.05f,-.66f);
   foreach(var collider in toy.GetComponentsInChildren<Collider>())
   {
    if(!collider.enabled||collider is MeshCollider||collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
    var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
   }
   for(int f=0;f<parts.Length;f++)
   {
    var old=parts[f].Fasteners;var retained=old.Take(counts[f]).ToArray();
    foreach(var removed in old.Skip(counts[f])){screws.Remove(removed);removed.gameObject.SetActive(false);Object.Destroy(removed.gameObject);}
    for(int n=0;n<retained.Length;n++)
    {
     Vector3 pos,normal=Vector3.up;
     if(f==0)
     {
      if(n>=9){if(n==9){normal=Vector3.back;pos=new Vector3(.12f,1.27f,-.12f);}else if(n==10){normal=Vector3.forward;pos=new Vector3(-.12f,1.32f,.65f);}else{normal=Vector3.up;pos=new Vector3(-.99f,1.7f,.25f);}}
      else if(n<5){var v=new[]{new Vector2(-.63f,.18f),new Vector2(-.29f,.31f),new Vector2(.05f,.19f),new Vector2(.38f,.30f),new Vector2(.71f,.19f)}[n];pos=new Vector3(v.x,1.7f,v.y);}
      else{normal=n<7?Vector3.back:Vector3.forward;pos=new[]{new Vector3(-.50f,1.27f,-.12f),new Vector3(.43f,1.27f,-.12f),new Vector3(-.39f,1.32f,.65f),new Vector3(.54f,1.32f,.65f)}[n-5];}
     }
     else if(f==1)
     {
      if(n<3){pos=new[]{new Vector3(-.55f,1.02f,.15f),new Vector3(.04f,1.02f,.33f),new Vector3(.56f,1.02f,.17f)}[n];}
      else{normal=Vector3.forward;pos=new Vector3(new[]{-.53f,-.05f,.52f}[n-3],.78f,.75f);}
     }
     else if(f==2||f==3)
     {
      float side=f==2?-1:1;
      if(n<2){normal=side*Vector3.right;pos=new Vector3(side*1.95f,n==0?.99f:.88f,n==0?.05f:.49f);}
      else{normal=n%2==0?Vector3.back:Vector3.forward;var v=new[]{new Vector2(1.31f,.93f),new Vector2(1.26f,.90f),new Vector2(1.45f,.73f),new Vector2(1.42f,.71f)}[n-2];pos=new Vector3(side*v.x,v.y,n%2==0?-.30f:.80f);}
     }
     else if(f==4)
     {
      if(n<6){float a=new[]{18f,77f,139f,195f,253f,317f}[n]*Mathf.Deg2Rad;normal=dialNormal;pos=center+(Vector3.right*Mathf.Cos(a)+dialUp*Mathf.Sin(a))*(n%2==0?.98f:1f)+normal*.4f;}
      else{pos=new Vector3(n<9?-1.25f:1.25f,.65f,new[]{0f,.30f,.58f}[(n-6)%3]);}
     }
     else if(f==5)
     {
      if(n>=21){if(n<26){normal=Vector3.forward;var v=new[]{new Vector2(-1.26f,-.55f),new Vector2(-.62f,-.20f),new Vector2(.02f,-.59f),new Vector2(.67f,-.21f),new Vector2(1.26f,-.56f)}[n-21];pos=new Vector3(v.x,v.y,1.3f);}else{int k=n-26;float side=k<2?-1:1;normal=side*Vector3.right;var v=k%2==0?new Vector2(-.28f,-.30f):new Vector2(-.68f,.05f);pos=new Vector3(side*1.9f,v.x,v.y);}}
      else if(n<7){normal=Vector3.forward;var v=new[]{new Vector2(-1.24f,-.19f),new Vector2(-.57f,-.54f),new Vector2(.08f,-.15f),new Vector2(.78f,-.60f),new Vector2(1.27f,-.24f),new Vector2(-.91f,-.78f),new Vector2(.51f,-.79f)}[n];pos=new Vector3(v.x,v.y,1.3f);}
      else if(n<15){float side=n<11?-1:1;normal=side*Vector3.right;var v=new[]{new Vector2(-.25f,-.87f),new Vector2(-.72f,-.55f),new Vector2(-.42f,.40f),new Vector2(-.81f,.83f)}[(n-7)%4];pos=new Vector3(side*1.9f,v.x,v.y);}
      else
      {
       normal=dialNormal;var v=n<19?new[]{new Vector2(-1.32f,-.42f),new Vector2(1.32f,-.35f),new Vector2(-1.32f,.41f),new Vector2(1.32f,.43f)}[n-15]:new[]{new Vector2(-.51f,-.23f),new Vector2(.48f,.24f)}[n-19];
       pos=center-dialNormal*.23f-dialUp*.15f+Vector3.right*v.x+dialUp*v.y+normal*.5f;
      }
     }
     else if(f==6)
     {
      if(n>=9){normal=n<11?Vector3.back:Vector3.left;pos=n==9?new Vector3(-.15f,-.79f,-.50f):n==10?new Vector3(.65f,-.79f,-.50f):new Vector3(-1.35f,-.79f,.18f);}
      else if(n<6){float a=(new[]{82f,209f,326f}[n%3]+(n<3?7:-8))*Mathf.Deg2Rad;pos=new Vector3((n<3?-.61f:.61f)+Mathf.Cos(a)*.23f,.03f,.28f+Mathf.Sin(a)*.23f);}
      else{normal=n==6?Vector3.back:Vector3.forward;pos=new[]{new Vector3(-.80f,-.79f,-.5f),new Vector3(.03f,-.79f,.95f),new Vector3(.82f,-.79f,.95f)}[n-6];}
     }
     else if(f==7)
     {
      if(n<6){var v=new[]{new Vector2(-.78f,-.09f),new Vector2(-.06f,-.17f),new Vector2(.72f,.02f),new Vector2(-.65f,.62f),new Vector2(.15f,.68f),new Vector2(.79f,.56f)}[n];pos=new Vector3(v.x,-1.0f,v.y);}
      else{normal=Vector3.down;var v=new[]{new Vector2(-.71f,.08f),new Vector2(.05f,.58f),new Vector2(.73f,.13f),new Vector2(-.95f,.60f),new Vector2(0,-.08f),new Vector2(.94f,.63f)}[n-6];pos=new Vector3(v.x,-1.65f,v.y);}
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-1.34f,-1.18f),new Vector2(-.70f,-1.14f),new Vector2(.04f,-1.10f),new Vector2(.72f,-1.13f),new Vector2(1.36f,-1.18f),new Vector2(-1.28f,1.17f),new Vector2(-.58f,1.09f),new Vector2(.18f,1.04f),new Vector2(.89f,1.08f),new Vector2(1.49f,1.17f),new Vector2(-1.59f,-.19f),new Vector2(1.61f,.09f),new Vector2(-1.25f,-.51f),new Vector2(-.45f,-.54f),new Vector2(.35f,-.49f),new Vector2(1.20f,-.55f),new Vector2(-.95f,1.01f),new Vector2(.48f,.99f)}[n];pos=new Vector3(v.x,-1.5f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Phone surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==1&&n<3?0:f==2||f==3?1:f==4&&n>=6?1:f==5&&n>=19&&n<21?4:f==6?5:f==7&&n<6?8:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==8?Vector3.down:Vector3.up);
   }
  }
 }
}

