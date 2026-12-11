using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopFerris120Layout
 {
  public const string LevelId="toy-shop-016";
  public const string Signature="ferris120-v1/";public static bool UsesLayout(int seed)=>seed<=-10100&&seed>=-10105;public static int PaletteVariant(int seed)=>-seed-10100;public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return -10100;const string key="ScrewPuzzle.Ferris120.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -10100-next;}
internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={12,9,12,9,9,9,24,9,9,18};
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
     if(f<6)
     {
      float a=(90+f*60)*Mathf.Deg2Rad;var pivot=new Vector3(Mathf.Cos(a)*1.35f,.45f+Mathf.Sin(a)*1.35f,0);
      float roof=pivot.y+(f%2==0?.02f:f==3?-.25f:-.53f),seat=roof-.34f;
      float offset=(f-2.5f)*.004f;
      if(n==6){normal=Vector3.back;pos=new Vector3(pivot.x,seat-.18f,-.50f);}
      else if(n==7){normal=Vector3.forward;pos=new Vector3(pivot.x+(f%2==0?-.22f:0),seat+(f%2==0?-.14f:-.10f),.35f);}
      else if(n==8){normal=Vector3.back;pos=new Vector3(pivot.x,seat+.15f,-.50f);}
      else if(n==9){normal=Vector3.forward;pos=new Vector3(pivot.x+.22f,seat-.14f,.35f);}
      else if(n==10){normal=Vector3.back;pos=new Vector3(pivot.x+.18f,roof,-.65f);}
      else if(n==11){normal=Vector3.forward;pos=new Vector3(pivot.x-.18f,roof+.05f,.30f);}
      else if(n<2)pos=new Vector3(pivot.x+(n==0?-.23f:.23f),seat+(n==0?-.04f:.05f)+offset,-.50f);
      else if(f%2==0)
      {
       if(n<4){normal=Vector3.forward;pos=new Vector3(pivot.x+(n==2?-.22f:.22f),seat+.14f-offset,.35f);}
       else{normal=n==4?Vector3.back:Vector3.forward;pos=new Vector3(pivot.x+(n==4?-.18f:.19f),roof+(n==5?.05f:0),n==4?-.65f:.30f);}
      }
      else if(n==2){normal=Vector3.forward;pos=new Vector3(pivot.x-.22f,seat+.04f-offset,.35f);}
      else if(n==3){normal=Vector3.up;pos=new Vector3(pivot.x+.18f,roof+.20f,-.23f);}
      else{float angle=a+(n==4?-.20f:.20f);pos=new Vector3(Mathf.Cos(angle)*1.35f,.45f+Mathf.Sin(angle)*1.35f,-.04f);}
     }
     else if(f==6)
     {
      if(n>=18){if(n<21){float a=(47+(n-18)*120)*Mathf.Deg2Rad;normal=Vector3.forward;pos=new Vector3(Mathf.Cos(a)*.16f,.70f+Mathf.Sin(a)*.16f,.80f);}else{float a=(33+(n-21)*120)*Mathf.Deg2Rad;normal=Vector3.back;pos=new Vector3(Mathf.Cos(a)*.28f,.45f+Mathf.Sin(a)*.28f,-.40f);}}
      else if(n<12){float a=(n==3?165:n==9?375:90+n*30)*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*(n%2==0?1.33f:1.37f),.45f+Mathf.Sin(a)*(n%2==0?1.33f:1.37f),-.40f);}
      else{float a=(17+(n-12)*60)*Mathf.Deg2Rad;normal=Vector3.forward;pos=new Vector3(Mathf.Cos(a)*.42f,.70f+Mathf.Sin(a)*.42f,.80f);}
     }
     else if(f==7)
     {
      normal=Vector3.forward;var v=new[]{new Vector2(-.33f,.35f),new Vector2(.02f,.32f),new Vector2(.33f,.38f),new Vector2(-.30f,.72f),new Vector2(.03f,.68f),new Vector2(.34f,.74f),new Vector2(-.32f,1.07f),new Vector2(.01f,1.05f),new Vector2(.33f,1.08f)}[n];pos=new Vector3(v.x,v.y,.50f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;var v=new[]{new Vector2(-.31f,.38f),new Vector2(.01f,.39f),new Vector2(.31f,.40f),new Vector2(-.30f,.71f),new Vector2(.02f,.69f),new Vector2(.32f,.72f),new Vector2(-.31f,1.02f),new Vector2(.01f,1.01f),new Vector2(.31f,1.03f)}[n];pos=new Vector3(v.x,v.y,.25f);
     }
     else
     {
      normal=Vector3.down;var v=new Vector2(-.70f+(n%6)*.28f+(n%2==0?.012f:-.012f),-.54f+(n/6)*.525f+(n%2==0?.012f:-.012f));pos=new Vector3(v.x,-2.20f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Ferris surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f<6&&f%2==1&&n>=4&&n<6?6:f==7?6:f==8?7:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f<7?Vector3.back:f<9?Vector3.forward:Vector3.down);
   }
  }
 }
}
