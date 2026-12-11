using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopArcade126Layout
 {
  public const string LevelId="vintage-arcade-002";
  public static bool UsesLayout(int seed)=>seed<=-2000&&seed>=-2005;
  public static int PaletteVariant(int seed)=>-seed-2000;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -2000;
   const string key="ScrewPuzzle.Arcade126.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -2000-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,9,12,12,6,12,9,15,9,9,18,9};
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
     if(f==0||f==6)
     {
      var frame=toy.Find(f==0?"Control Deck Assembly/Control Frame":"Control Electronics Assembly/Electronics Frame");Vector3 p;
      if(f==6){normal=frame.localRotation*Vector3.up;p=new Vector3(new[]{-.91f,.02f,.92f}[n%3],0,new[]{-.31f,0,.31f}[n/3]);}
      else if(n<4){normal=frame.localRotation*Vector3.back;p=new Vector3(new[]{-.92f,-.30f,.32f,.93f}[n],-.20f+new[]{.015f,-.015f,.01f,-.01f}[n],-.80f);}
      else{normal=frame.localRotation*Vector3.up;p=new Vector3(n==4?-.92f:.04f,.40f,-.31f);}
      pos=frame.localPosition+frame.localRotation*p;
     }
     else if(f==1)
     {
      if(n<6)pos=new Vector3(new[]{-.80f,.02f,.81f}[n%3],n<3?1.80f:2.25f,-1.10f);
      else if(n<8)pos=new Vector3(n==6?-1.00f:1.00f,2.03f,-1.10f);
      else{normal=Vector3.forward;pos=new Vector3(0,2.03f,.10f);}
     }
     else if(f==2||f==5)
     {
      var frame=toy.Find(f==2?"Screen Bezel Assembly/Screen Frame":"Monitor Assembly/Monitor Frame");normal=frame.localRotation*Vector3.back;Vector3 p;
      if(n<8)p=new Vector3(new[]{-.90f,-.30f,.32f,.91f}[n%4],n<4?.80f:-.80f,-.40f);
      else p=new Vector3(n<10?-1.04f:1.04f,n%2==0?-.31f:.32f,-.40f);
      pos=frame.localPosition+frame.localRotation*p;
     }
     else if(f==3)
     {
      pos=new Vector3(new[]{-.86f,-.28f,.30f,.88f}[n%4]+(n/4==1?.02f:0),new[]{-.68f,-1.10f,-1.48f}[n/4]+new[]{.01f,-.01f,.015f,0}[n%4],-1.30f);
     }
     else if(f==4)
     {
      normal=n<3?Vector3.back:Vector3.forward;pos=new Vector3(new[]{-.85f,.02f,.86f}[n%3],1.78f,n<3?-.50f:.35f);
     }
     else if(f==7)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.82f,.03f,.83f}[n%3]+(n/3%2==1?.025f:0),new[]{-1.84f,-.82f,.52f,1.65f,2.10f}[n/3]+new[]{.02f,-.02f,.01f}[n%3],1.15f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.78f,.02f,.79f}[n%3],new[]{-1.72f,-1.29f,-.88f}[n/3]+new[]{.01f,-.015f,.015f}[n%3],.95f);
     }
     else if(f==9)
     {
      pos=new Vector3(n%3==1?(n/3==1?.18f:.04f):(n%3==0?-.80f:.81f),new[]{-.94f,-.45f,.03f}[n/3]+new[]{.01f,-.01f,.015f}[n%3],-.10f);
     }
     else if(f==10)
     {
      if(n<14){normal=n<7?Vector3.left:Vector3.right;var v=new[]{new Vector2(-1.75f,-.55f),new Vector2(-1.70f,.55f),new Vector2(-.90f,-.55f),new Vector2(-.60f,.50f),new Vector2(.45f,.55f),new Vector2(1.40f,.40f),new Vector2(2.03f,.05f)}[n%7];pos=new Vector3(n<7?-1.50f:1.50f,v.x,v.y);}
      else{normal=Vector3.down;pos=new Vector3(n%2==0?-.60f:.60f,-2.60f,n<16?-.35f:.35f);}
     }
     else
     {
      if(n<6)pos=new Vector3(new[]{-.86f,.02f,.87f}[n%3],n<3?-1.74f:-2.04f,-1.20f);
      else{normal=Vector3.down;pos=new Vector3(new[]{-.76f,.02f,.77f}[n%3],-2.40f,.05f);}
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Arcade surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==0?toy.Find("Control Deck Assembly/Control Frame").localRotation*Vector3.up:toy.InverseTransformDirection(retained[0].transform.up));
   }
  }
 }
}
