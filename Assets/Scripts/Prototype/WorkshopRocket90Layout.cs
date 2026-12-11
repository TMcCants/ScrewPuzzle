using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopRocket90Layout
 {
  public const string LevelId="toy-shop-017";
  public static bool UsesLayout(int seed)=>seed<=-1100&&seed>=-1105;
  public static int PaletteVariant(int seed)=>-seed-1100;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1100;
   const string key="ScrewPuzzle.Rocket90.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1100-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={9,6,12,6,12,6,18,6,6,9};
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
      if(n<3)pos=new Vector3((n-1)*.30f,1.48f,-.90f);
      else{float a=new[]{-74f,-12f,53f,119f,183f,247f}[n-3]*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));normal=(radial+Vector3.up*(.72f/1.05f)).normalized;pos=radial*(n%2==0?.30f:.54f)+Vector3.up*(n%2==0?1.91f:1.60f);}
     }
     else if(f==1)
     {
      if(n<3){var v=new[]{new Vector2(-.33f,.38f),new Vector2(.02f,.44f),new Vector2(.34f,.34f)}[n];pos=new Vector3(v.x,v.y,-.42f);}
      else{normal=Vector3.forward;var v=new[]{new Vector2(-.32f,.62f),new Vector2(.02f,.57f),new Vector2(.33f,.66f)}[n-3];pos=new Vector3(v.x,v.y,.12f);}
     }
     else if(f==2||f==4)
     {
      float side=f==2?-1:1;
      if(n<5){var v=new[]{new Vector2(.78f,-.40f),new Vector2(.78f,-.78f),new Vector2(1.07f,-.90f),new Vector2(.80f,-1.18f),new Vector2(1.22f,-1.18f)}[n];pos=new Vector3(side*v.x,v.y,-.95f);}
      else if(n<9){normal=Vector3.forward;var v=new[]{new Vector2(.79f,-.48f),new Vector2(.84f,-.88f),new Vector2(1.18f,-1.17f),new Vector2(.77f,-1.19f)}[n-5];pos=new Vector3(side*v.x,v.y,.50f);}
      else{float y=new[]{-.42f,-.80f,-1.15f}[n-9];normal=new Vector3(side,.567f,0).normalized;pos=new Vector3(side*(.64f-y*.567f),y,new[]{-.35f,.07f,-.28f}[n-9]);}
     }
     else if(f==3||f==5)
     {
      float x=f==3?-.42f:.42f;
      if(n<3){var v=new[]{new Vector2(-.04f,-.70f),new Vector2(.035f,-.37f),new Vector2(-.025f,-.07f)}[n];pos=new Vector3(x+v.x,v.y,-.35f);}
      else{normal=Vector3.forward;var v=new[]{new Vector2(.025f,-.67f),new Vector2(-.035f,-.34f),new Vector2(.04f,-.03f)}[n-3];pos=new Vector3(x+v.x,v.y,.20f);}
     }
     else if(f==6)
     {
      if(n<2)pos=new Vector3(n==0?-.18f:.18f,1.11f,-.80f);
      else if(n<8){float x=n<5?-.57f:.57f;pos=new Vector3(x,new[]{-.90f,-.28f,.80f,-.87f,-.22f,.87f}[n-2],-.80f);}
      else{normal=Vector3.forward;var v=new[]{new Vector2(-.47f,-.91f),new Vector2(.04f,-.87f),new Vector2(.48f,-.89f),new Vector2(-.47f,-.28f),new Vector2(.47f,-.25f),new Vector2(-.48f,.63f),new Vector2(0,.73f),new Vector2(.49f,.61f),new Vector2(-.34f,1.10f),new Vector2(.34f,1.10f)}[n-8];pos=new Vector3(v.x,v.y,.85f);}
     }
     else if(f==7)
     {
      if(n<3){var v=new[]{new Vector2(-.34f,-1.04f),new Vector2(.02f,-.99f),new Vector2(.35f,-1.06f)}[n];pos=new Vector3(v.x,v.y,-.40f);}
      else{normal=Vector3.up;pos=new Vector3(new[]{-.33f,.03f,.35f}[n-3],-.70f,-.10f);}
     }
     else if(f==8)
     {
      if(n<3){pos=new Vector3(new[]{-.32f,.02f,.34f}[n],new[]{-1.10f,-1.03f,-1.08f}[n],-.15f);}
      else{normal=Vector3.down;float a=new[]{17f,141f,267f}[n-3]*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.22f,-1.80f,.12f+Mathf.Sin(a)*.22f);}
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.49f,-.40f),new Vector2(-.02f,-.47f),new Vector2(.45f,-.36f),new Vector2(-.42f,.04f),new Vector2(.16f,-.05f),new Vector2(.50f,.11f),new Vector2(-.52f,.44f),new Vector2(-.10f,.43f),new Vector2(.39f,.46f)}[n];pos=new Vector3(v.x,-2.20f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Rocket surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==1||f==3||f==5||f==7?6:f==8&&n<3?7:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==9?Vector3.down:Vector3.back);
   }
  }
 }
}
