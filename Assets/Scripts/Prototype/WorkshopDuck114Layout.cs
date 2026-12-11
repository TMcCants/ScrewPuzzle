using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopDuck114Layout
 {
  public const string LevelId="toy-shop-015";
  public const string Signature="duck114-v1/";public static bool UsesLayout(int seed)=>seed<=-9100&&seed>=-9105;public static int PaletteVariant(int seed)=>-seed-9100;public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return -9100;const string key="ScrewPuzzle.Duck114.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -9100-next;}
internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={12,12,30,9,3,6,12,12,18};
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
     if(f<2)
     {
      if(n>=9){normal=Vector3.down;pos=new Vector3(f==0?-1.24f:1.24f,-.75f,new[]{-.38f,.10f,.55f}[n-9]);}
      else{var v=f==0?new[]{new Vector2(-.30f,-.22f),new Vector2(.10f,-.43f),new Vector2(.43f,-.14f),new Vector2(-.32f,.18f),new Vector2(.06f,0),new Vector2(.39f,.28f),new Vector2(-.25f,.52f),new Vector2(.10f,.62f),new Vector2(.43f,-.40f)}[n]:
       new[]{new Vector2(-.28f,-.30f),new Vector2(.08f,-.45f),new Vector2(.43f,-.20f),new Vector2(-.05f,-.15f),new Vector2(.49f,.10f),new Vector2(.43f,.42f),new Vector2(-.46f,-.02f),new Vector2(-.18f,.65f),new Vector2(.18f,.69f)}[n];
      normal=f==0?Vector3.left:Vector3.right;pos=new Vector3(f==0?-1.6f:1.6f,v.x,v.y);}
     }
     else if(f==2)
     {
      if(n>=21){if(n<27){int k=(n-21)%3;normal=n<24?Vector3.left:Vector3.right;var v=new[]{new Vector2(-.50f,.30f),new Vector2(.50f,.42f),new Vector2(0,1.03f)}[k];pos=new Vector3(n<24?-1.4f:1.4f,v.x,v.y);}else{normal=Vector3.forward;var v=new[]{new Vector2(-.28f,-.55f),new Vector2(.32f,.32f),new Vector2(0,-.13f)}[n-27];pos=new Vector3(v.x,v.y,1.7f);}}
      else if(n<12)
      {
       var v=n<6?new[]{new Vector2(-.22f,-.32f),new Vector2(.21f,-.20f),new Vector2(-.26f,.16f),new Vector2(.24f,.30f),new Vector2(-.16f,.61f),new Vector2(.22f,.72f)}[n]:
        new[]{new Vector2(-.28f,-.31f),new Vector2(-.23f,.10f),new Vector2(-.28f,.82f),new Vector2(.24f,-.22f),new Vector2(.28f,.15f),new Vector2(.25f,.82f)}[n-6];
       normal=n<6?Vector3.left:Vector3.right;pos=new Vector3(n<6?-1.4f:1.4f,v.x,v.y);
      }
      else if(n<18)
      {
       normal=n<15?Vector3.back:Vector3.forward;var v=new[]{new Vector2(-.51f,-.25f),new Vector2(.06f,.14f),new Vector2(.52f,-.32f),new Vector2(-.52f,-.24f),new Vector2(.04f,.20f),new Vector2(.54f,-.30f)}[n-12];pos=new Vector3(v.x,v.y,n<15?-1.4f:1.7f);
      }
      else{normal=Vector3.forward;var v=new[]{new Vector2(-.32f,1.12f),new Vector2(.31f,1.18f),new Vector2(.03f,1.46f)}[n-18];pos=new Vector3(v.x,v.y,.05f);}
     }
     else if(f==3)
     {
      if(n>=6){normal=n==6?Vector3.left:n==7?Vector3.right:Vector3.forward;pos=n==6?new Vector3(-.7f,.74f,1.13f):n==7?new Vector3(.7f,.76f,1.28f):new Vector3(-.02f,.89f,1.75f);}
      else if(n<3){float a=new[]{19f,151f,267f}[n]*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.20f,1.08f,1.2f+Mathf.Sin(a)*.16f);}
      else{normal=Vector3.forward;var v=new[]{new Vector2(-.20f,.62f),new Vector2(.04f,.54f),new Vector2(.22f,.72f)}[n-3];pos=new Vector3(v.x,v.y,1.75f);}
     }
     else if(f==4){var v=new[]{new Vector2(.36f,.12f),new Vector2(.76f,.14f),new Vector2(.54f,.56f)}[n];pos=new Vector3(v.x,.25f,v.y);}
     else if(f==5){var v=new[]{new Vector2(.37f,.10f),new Vector2(.74f,.07f),new Vector2(.39f,.37f),new Vector2(.76f,.34f),new Vector2(.37f,.62f),new Vector2(.74f,.61f)}[n];pos=new Vector3(v.x,-.12f,v.y);}
     else if(f==6)
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.60f,-.38f),new Vector2(.01f,-.43f),new Vector2(.59f,-.30f),new Vector2(-.56f,.12f),new Vector2(.05f,.08f),new Vector2(.63f,.19f),new Vector2(-.58f,.63f),new Vector2(.08f,.66f),new Vector2(.60f,.59f),new Vector2(-.30f,-.18f),new Vector2(.32f,.42f),new Vector2(-.26f,.42f)}[n];pos=new Vector3(v.x,-1.1f,v.y);
     }
     else if(f==7)
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.52f,-.35f),new Vector2(.02f,-.40f),new Vector2(.53f,-.28f),new Vector2(-.49f,.13f),new Vector2(.04f,.10f),new Vector2(.54f,.18f),new Vector2(-.51f,.63f),new Vector2(.06f,.65f),new Vector2(.52f,.60f),new Vector2(-.25f,-.15f),new Vector2(.30f,.40f),new Vector2(-.26f,.42f)}[n];pos=new Vector3(v.x,-.80f,v.y);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.78f,-.92f),new Vector2(-.32f,-.64f),new Vector2(-.64f,-.20f),new Vector2(.32f,-.93f),new Vector2(.78f,-.62f),new Vector2(.51f,-.16f),new Vector2(-.62f,.38f),new Vector2(.02f,.29f),new Vector2(.62f,.42f),new Vector2(-.51f,.78f),new Vector2(.09f,.82f),new Vector2(.56f,.80f),new Vector2(-.80f,-.50f),new Vector2(-.15f,-.95f),new Vector2(.15f,-.60f),new Vector2(.83f,.08f),new Vector2(-.80f,.63f),new Vector2(.33f,.58f)}[n];pos=new Vector3(v.x,-1.6f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Duck surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==2&&n<6?0:f==2&&n<12?1:f==4?2:f==5?4:f==6?8:f==7?6:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==0?Vector3.left:f==1?Vector3.right:f>=6?Vector3.down:Vector3.up);
   }
  }
 }
}
