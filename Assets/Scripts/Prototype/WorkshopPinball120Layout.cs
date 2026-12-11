using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopPinball120Layout
 {
  public const string LevelId="vintage-arcade-001";
  public static bool UsesLayout(int seed)=>seed<=-1900&&seed>=-1905;
  public static int PaletteVariant(int seed)=>-seed-1900;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1900;
   const string key="ScrewPuzzle.Pinball120.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1900-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,18,12,9,9,18,15,12,9,12};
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
      if(n<4)pos=new Vector3(new[]{-1.10f,-.37f,.38f,1.10f}[n],.08f,-2.75f);
      else{normal=Vector3.up;pos=new Vector3(n==4?-.70f:.70f,.35f,-2.42f);}
     }
     else if(f==1)
     {
      if(n<6)pos=new Vector3(new[]{-1.12f,-.67f,-.22f,.24f,.69f,1.13f}[n],1.85f,1.60f);
      else if(n<12){normal=Vector3.up;pos=new Vector3(new[]{-.98f,.02f,.99f}[n%3],2.30f,n<9?2.02f:2.39f);}
      else if(n<16){normal=Vector3.forward;pos=new Vector3(new[]{-1.02f,-.33f,.35f,1.02f}[n-12],1.82f,3.10f);}
      else{normal=n==16?Vector3.left:Vector3.right;pos=new Vector3(n==16?-1.70f:1.70f,1.85f,2.20f);}
     }
     else if(f==2)
     {
      if(n<5)pos=new Vector3(new[]{-1.10f,-.65f,0,.65f,1.10f}[n],-.22f,-2.65f);
      else if(n<10)pos=new Vector3(new[]{-1.10f,-.65f,0,.65f,1.10f}[n-5],n==7?-.64f:-.65f,-2.65f);
      else{normal=n==10?Vector3.left:Vector3.right;pos=new Vector3(n==10?-1.55f:1.55f,-.45f,-2.26f);}
     }
     else if(f==3)
     {
      if(n<8)pos=new Vector3(new[]{-.96f,-.32f,.34f,.97f}[n%4]+(n<4?0:.025f),n<4?-.23f:-.67f,-2.40f);
      else pos=new Vector3(0,-.55f,-2.40f);
     }
     else if(f==4)
     {
      normal=n<6?Vector3.back:Vector3.forward;pos=new Vector3((n<6?new[]{-.84f,.01f,.85f}[n%3]:new[]{-.60f,.02f,.62f}[n%3]),n<3?-.65f:n<6?-.23f:-.60f,n<6?-2.00f:-1.35f);
     }
     else if(f==5||f==6)
     {
      var frame=toy.Find(f==5?"Playfield Assembly/Sloped Playfield Frame":"Bumper Bank Assembly/Bumper Bank Frame");Vector3 p;
      normal=frame.localRotation*Vector3.up;
      if(f==6)p=new Vector3(new[]{-.88f,.02f,.89f}[n%3]+(n/3==2?.025f:0),-.10f,new[]{-1.70f,-.88f,-.05f,.78f,1.65f}[n/3]);
      else if(n<5)p=new Vector3(new[]{-.96f,-.48f,0,.48f,.96f}[n],.35f,-1.80f);
      else if(n<10)p=new Vector3(new[]{-.97f,-.49f,.02f,.51f,.97f}[n-5],.35f,1.83f);
      else if(n<16)p=new Vector3(n<13?-1.13f:1.13f,.35f,new[]{-1.12f,.04f,1.12f}[(n-10)%3]);
      else p=new Vector3(n==16?-.28f:.28f,.35f,-.25f);
      pos=frame.localPosition+frame.localRotation*p;
     }
     else if(f==7)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-1.04f,-.34f,.36f,1.04f}[n%4]+(n/4==1?.025f:0),new[]{.77f,1.18f,1.59f}[n/4]+new[]{.01f,-.005f,.015f,0}[n%4],2.85f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.86f,.01f,.87f}[n%3]+(n/3==1?.025f:0),new[]{.80f,1.22f,1.60f}[n/3]+new[]{.01f,-.01f,.015f}[n%3],2.65f);
     }
     else
     {
      normal=Vector3.down;pos=new Vector3(new[]{-.90f,-.30f,.32f,.91f}[n%4]+(n/4==1?.025f:0),-1.20f,new[]{-1.25f,.02f,1.25f}[n/4]+new[]{.01f,-.01f,.015f,0}[n%4]);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Pinball surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==5||f==6?toy.InverseTransformDirection(retained[0].transform.up):f==7||f==8?Vector3.forward:f==9?Vector3.down:Vector3.back);
   }
  }
 }
}
