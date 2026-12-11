using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopToaster96Layout
 {
  public const string LevelId="retro-diner-001";
  public static bool UsesLayout(int seed)=>seed<=-1300&&seed>=-1305;
  public static int PaletteVariant(int seed)=>-seed-1300;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1300;
   const string key="ScrewPuzzle.Toaster96.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1300-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,18,12,18,12,12,9,9};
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
     Vector3 pos,normal=Vector3.back;
     if(f==0)
     {
      if(n<3)pos=new Vector3(new[]{.72f,1.02f,1.32f}[n],.64f,-1.10f);
      else if(n<5)pos=new Vector3(n==3?.77f:1.12f,.35f,-1.15f);
      else{normal=Vector3.up;pos=new Vector3(1.02f,.90f,-.86f);}
     }
     else if(f==1)
     {
      if(n<3)pos=new Vector3(new[]{.72f,1.02f,1.31f}[n],.64f,-.90f);
      else{var v=new[]{new Vector2(-1.13f,.65f),new Vector2(-.48f,.69f),new Vector2(.18f,.70f),new Vector2(-1.16f,.16f),new Vector2(-.17f,.17f),new Vector2(.44f,.20f),new Vector2(-1.10f,-.28f),new Vector2(-.43f,-.40f),new Vector2(.18f,-.30f),new Vector2(1.15f,-.16f),new Vector2(-1.12f,-.68f),new Vector2(-.50f,-.67f),new Vector2(.15f,-.71f),new Vector2(.77f,-.65f),new Vector2(1.22f,-.56f)}[n-3];pos=new Vector3(v.x,v.y,-.95f);}
     }
     else if(f==3)
     {
      normal=Vector3.forward;
      if(n<3)pos=new Vector3(new[]{-.92f,.03f,.94f}[n],.82f,.95f);
      else{var v=new[]{new Vector2(-1.15f,-.65f),new Vector2(-.56f,-.61f),new Vector2(.10f,-.67f),new Vector2(.75f,-.60f),new Vector2(1.17f,-.64f),new Vector2(-1.13f,-.16f),new Vector2(-.48f,-.12f),new Vector2(.18f,-.20f),new Vector2(.79f,-.09f),new Vector2(1.19f,-.17f),new Vector2(-1.12f,.32f),new Vector2(-.52f,.35f),new Vector2(.13f,.29f),new Vector2(.78f,.36f),new Vector2(1.18f,.30f)}[n-3];pos=new Vector3(v.x,v.y,.95f);}
     }
     else if(f==2||f==4)
     {
      normal=f==2?Vector3.back:Vector3.forward;var v=new[]{new Vector2(-.90f,-.35f),new Vector2(-.30f,-.33f),new Vector2(.32f,-.37f),new Vector2(.91f,-.31f),new Vector2(-.88f,.07f),new Vector2(-.26f,.09f),new Vector2(.35f,.06f),new Vector2(.93f,.10f),new Vector2(-.91f,.40f),new Vector2(-.29f,.42f),new Vector2(.31f,.39f),new Vector2(.90f,.43f)}[n];pos=new Vector3(v.x,v.y,f==2?-.55f:.55f);
     }
     else if(f==5)
     {
      if(n<3)pos=new Vector3((n-1)*.95f,.70f,-.65f);
      else if(n<6){normal=Vector3.forward;pos=new Vector3(new[]{-1.05f,.08f,1.04f}[n-3],.75f,1.0f);}
      else{normal=Vector3.up;var v=new[]{new Vector2(-1.08f,-.70f),new Vector2(.18f,-.70f),new Vector2(1.10f,0),new Vector2(-1.10f,0),new Vector2(-.50f,.70f),new Vector2(.69f,.70f)}[n-6];pos=new Vector3(v.x,1.20f,v.y);}
     }
     else if(f==6)
     {
      if(n<3){normal=Vector3.up;pos=new Vector3(new[]{-.50f,.03f,.52f}[n],.80f,0);}
      else{normal=Vector3.down;var v=new[]{new Vector2(-.74f,-.30f),new Vector2(-.02f,-.31f),new Vector2(.76f,-.28f),new Vector2(-.70f,.30f),new Vector2(.14f,.31f),new Vector2(.73f,.27f)}[n-3];pos=new Vector3(v.x,-.70f,v.y);}
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.75f,-.36f),new Vector2(-.10f,-.41f),new Vector2(.72f,-.32f),new Vector2(-.67f,.04f),new Vector2(.17f,-.02f),new Vector2(.76f,.10f),new Vector2(-.74f,.39f),new Vector2(-.14f,.40f),new Vector2(.63f,.36f)}[n];pos=new Vector3(v.x,-1.35f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Toaster surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==1&&n<3?0:f==2?1:f==3&&n<3?5:f==4?3:f==5&&n<3?1:f==6&&n<3?5:f==6?7:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==3||f==4?Vector3.forward:f==7?Vector3.down:Vector3.back);
   }
  }
 }
}
