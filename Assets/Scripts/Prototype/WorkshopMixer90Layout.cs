using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopMixer90Layout
 {
  public const string LevelId="retro-diner-002";
  public static bool UsesLayout(int seed)=>seed<=-1400&&seed>=-1405;
  public static int PaletteVariant(int seed)=>-seed-1400;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1400;
   const string key="ScrewPuzzle.Mixer90.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1400-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={18,9,18,9,9,6,6,6,9};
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
      float angle=(new[]{35f,95f,155f,215f,275f,335f}[n%6]+(n/6==1?13f:-4f))*Mathf.Deg2Rad;
      var radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));normal=(radial-Vector3.up*.087f).normalized;
      pos=new Vector3(0,new[]{-.80f,-.45f,-.10f}[n/6]+new[]{.025f,-.025f,.015f,-.018f,.03f,-.01f}[n%6],-.60f)+radial*.50f;
     }
     else if(f==1)
     {
      if(n<3)pos=new Vector3(new[]{-.49f,-.48f,-.49f}[n],new[]{-.24f,-.54f,-.84f}[n],-.85f);
      else{normal=n<6?Vector3.left:Vector3.right;pos=new Vector3(n<6?-.70f:.70f,new[]{-.81f,-.51f,-.21f}[n%3],n<6?-.62f:-.50f);}
     }
     else if(f==2)
     {
      if(n<6)pos=new Vector3(new[]{-.44f,0,.43f}[n%3],new[]{.98f,.90f,1.02f,1.43f,1.34f,1.44f}[n],-.75f);
      else if(n<12){normal=Vector3.up;pos=new Vector3(new[]{-.43f,.02f,.44f}[n%3],1.9f,n<9?-.22f:.44f);}
      else{normal=n<15?Vector3.left:Vector3.right;pos=new Vector3(n<15?-.90f:.90f,new[]{.94f,1.25f,1.55f}[n%3],n<15?-.16f:-.10f);}
     }
     else if(f==3||f==4)
     {
      normal=f==3?Vector3.forward:Vector3.back;pos=new Vector3(new[]{-.37f,.01f,.38f}[n%3]+(n/3==1?.025f:0),(f==4?new[]{.98f,1.27f,1.56f}[n/3]+new[]{.005f,-.005f,0}[n%3]:new[]{.91f,1.23f,1.52f}[n/3]+new[]{.025f,-.025f,.01f}[n%3]),f==3?.80f:-.35f);
     }
     else if(f==5)
     {
      if(n<3)pos=new Vector3(new[]{-.28f,0,.28f}[n],1.58f,-1.05f);
      else{normal=Vector3.up;pos=new Vector3(new[]{-.28f,0,.28f}[n-3],1.85f,-.73f);}
     }
     else if(f==6)
     {
      if(n<3)pos=new Vector3(new[]{-.28f,0,.28f}[n],.65f,-.80f);
      else{normal=Vector3.up;float a=(n-3)*120f*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.25f,.95f,-.30f+Mathf.Sin(a)*.25f);}
     }
     else if(f==7)
     {
      normal=n<3?Vector3.back:Vector3.forward;pos=new Vector3(new[]{-.38f,.02f,.38f}[n%3],-1.17f,n<3?-1.3f:.05f);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.53f,-.51f),new Vector2(.02f,-.53f),new Vector2(.54f,-.47f),new Vector2(-.51f,.01f),new Vector2(.04f,-.04f),new Vector2(.55f,.07f),new Vector2(-.55f,.51f),new Vector2(-.03f,.53f),new Vector2(.51f,.48f)}[n];pos=new Vector3(v.x,-1.85f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Mixer surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==3?Vector3.forward:f==8?Vector3.down:Vector3.back);
   }
  }
 }
}
