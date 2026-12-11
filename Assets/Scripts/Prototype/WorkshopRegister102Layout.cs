using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopRegister102Layout
 {
  public const string LevelId="retro-diner-004";
  public static bool UsesLayout(int seed)=>seed<=-1600&&seed>=-1605;
  public static int PaletteVariant(int seed)=>-seed-1600;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1600;
   const string key="ScrewPuzzle.Register102.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1600-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,18,12,12,9,6,6,15,9,9};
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
      if(n<3)pos=new Vector3((n-1)*.32f,-.40f,-1.40f);
      else if(n<5)pos=new Vector3(n==3?-.22f:.22f,-.72f,-1.40f);
      else{normal=Vector3.up;pos=new Vector3(0,-.20f,-1.22f);}
     }
     else if(f==1)
     {
      if(n>=4&&n<8){normal=Vector3.up;pos=new Vector3(new[]{-1.10f,-.36f,.40f,1.10f}[n-4],1.0f,.65f);}
      else if(n<12)
      {
       var frame=toy.Find("Key Panel Assembly/Sloped Keyboard Frame");Vector3 p;
       if(n<8)p=new Vector3(new[]{-1.20f,-.48f,.48f,1.20f}[n%4],.22f,n<4?-.65f:.65f);
       else p=new Vector3(n<10?-1.29f:1.29f,.22f,n%2==0?-.20f:.23f);
       normal=frame.localRotation*Vector3.up;pos=frame.localPosition+frame.localRotation*p;
      }
      else{normal=Vector3.forward;pos=new Vector3(new[]{-1.07f,-.64f,-.21f,.22f,.65f,1.08f}[n-12],.55f+new[]{.015f,-.015f,.02f,-.01f,.01f,-.02f}[n-12],.95f);}
     }
     else if(f==2)
     {
      if(n<6)pos=new Vector3(new[]{-1.17f,-.70f,-.24f,.24f,.71f,1.18f}[n],new[]{-.48f,-.45f,-.49f,-.47f,-.46f,-.48f}[n],-1.20f);
      else if(n<10)pos=new Vector3(new[]{-1.05f,-.60f,.60f,1.05f}[n-6],-.80f,-1.20f);
      else{normal=n==10?Vector3.left:Vector3.right;pos=new Vector3(n==10?-1.55f:1.55f,-.65f,-.95f);}
     }
     else if(f==3)
     {
      if(n<8)pos=new Vector3(new[]{-1.00f,-.34f,.35f,1.01f}[n%4]+(n<4?0:.10f),n<4?-.50f:-.80f,-.90f);
      else{normal=n<10?Vector3.left:Vector3.right;pos=new Vector3(n<10?-1.45f:1.45f,-.65f,n%2==0?-.42f:.29f);}
     }
     else if(f==4)
     {
      if(n<6)pos=new Vector3(new[]{-.90f,0,.90f}[n%3]+(n<3?0:.20f),n<3?-.51f:-.79f,-.60f);
      else{normal=Vector3.up;pos=new Vector3(new[]{-.95f,.04f,.95f}[n%3],-.48f,.28f);}
     }
     else if(f==5)
     {
      if(n<4)pos=new Vector3(n%2==0?-1.03f:-.47f,n<2?1.01f:1.35f,-.65f);
      else{normal=Vector3.left;pos=new Vector3(-1.40f,1.18f,n==4?-.19f:.17f);}
     }
     else if(f==6)
     {
      normal=n<3?Vector3.back:Vector3.forward;pos=new Vector3(new[]{-1.00f,-.75f,-.50f}[n%3],n%3==1?1.08f:1.28f,n<3?-.35f:.40f);
     }
     else if(f==7)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-1.03f,-.51f,.01f,.54f,1.04f}[n%5]+(n/5==1?.035f:0),new[]{.20f,.54f,.87f}[n/5]+new[]{.015f,-.015f,.02f,-.01f,.01f}[n%5],.75f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.83f,-.10f,.65f,-.60f,.18f,.90f,-.84f,-.06f,.65f}[n],new[]{.34f,.56f,.78f}[n/3]+new[]{.015f,-.01f,.02f}[n%3],.45f);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.80f,-.52f),new Vector2(.01f,-.54f),new Vector2(.80f,-.47f),new Vector2(-.76f,.02f),new Vector2(.05f,-.03f),new Vector2(.82f,.07f),new Vector2(-.81f,.51f),new Vector2(-.04f,.53f),new Vector2(.77f,.48f)}[n];pos=new Vector3(v.x,-1.60f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Register surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==7||f==8?Vector3.forward:f==9?Vector3.down:Vector3.back);
   }
  }
 }
}
