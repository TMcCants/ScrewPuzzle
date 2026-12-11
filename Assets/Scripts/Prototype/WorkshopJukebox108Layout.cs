using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopJukebox108Layout
 {
  public const string LevelId="retro-diner-005";
  public static bool UsesLayout(int seed)=>seed<=-1700&&seed>=-1705;
  public static int PaletteVariant(int seed)=>-seed-1700;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1700;
   const string key="ScrewPuzzle.Jukebox108.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1700-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,12,15,12,9,12,12,12,9,9};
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
      if(n<2)pos=new Vector3(n==0?-.90f:.90f,.32f,-1.10f);
      else if(n<4){normal=Vector3.up;pos=new Vector3(n==2?-.45f:.45f,.65f,-.87f);}
      else{normal=n==4?Vector3.left:Vector3.right;pos=new Vector3(n==4?-1.45f:1.45f,.32f,-.87f);}
     }
     else if(f==1)
     {
      float a=new[]{16f,46f,76f,106f,136f,166f}[n%6]*Mathf.Deg2Rad;float radius=n<6?1.38f:1.34f;normal=n<6?Vector3.back:Vector3.forward;pos=new Vector3(Mathf.Cos(a)*radius,.90f+Mathf.Sin(a)*radius,n<6?-.90f:.95f);
     }
     else if(f==2)
     {
      if(n<12)pos=new Vector3(new[]{-.91f,-.31f,.33f,.91f}[n%4]+(n/4==1?.025f:0),new[]{-1.25f,-.72f,-.18f}[n/4]+new[]{.015f,-.02f,.02f,-.01f}[n%4],-1.10f);
      else pos=new Vector3(new[]{-.80f,0,.80f}[n-12],.03f,-1.10f);
     }
     else if(f==3)
     {
      if(n<8)pos=new Vector3(n<4?-.91f:.91f,new[]{-1.24f,-.80f,-.36f,.04f}[n%4]+(n<4?0:.015f),-.85f);
      else pos=new Vector3(n%2==0?-.34f:.35f,n<10?-1.32f:.03f,-.85f);
     }
     else if(f==4)
     {
      pos=new Vector3(new[]{-.85f,0,.86f}[n%3]+(n/3==1?.025f:0),new[]{-1.24f,-.56f,.03f}[n/3]+new[]{.015f,-.015f,.01f}[n%3],-.50f);
     }
     else if(f==5)
     {
      if(n<4)pos=new Vector3(new[]{-.96f,-.32f,.33f,.97f}[n],1.53f,-.90f);
      else if(n<8)pos=new Vector3(new[]{-.99f,-.35f,.36f,1.00f}[n-4],.50f,-.90f);
      else pos=new Vector3(n<10?-1.13f:1.13f,n%2==0?.82f:1.28f,-.90f);
     }
     else if(f==6)
     {
      if(n<2)pos=new Vector3(n==0?-.36f:.36f,1.51f,-.50f);
      else if(n<6)pos=new Vector3(new[]{-.74f,-.25f,.25f,.74f}[n-2],.52f,-.50f);
      else pos=new Vector3(n<9?-.98f:.98f,new[]{.79f,1.17f,1.55f}[n%3],-.50f);
     }
     else if(f==7)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.91f,-.30f,.32f,.92f}[n%4]+(n/4==1?.03f:0),new[]{.26f,.94f,1.42f}[n/4]+new[]{.01f,-.01f,.015f,0}[n%4],.85f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.86f,.01f,.86f}[n%3]+(n/3==1?.025f:0),new[]{.34f,.92f,1.40f}[n/3]+new[]{.01f,-.01f,.015f}[n%3],.55f);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.80f,-.40f),new Vector2(.01f,-.41f),new Vector2(.80f,-.38f),new Vector2(-.76f,.01f),new Vector2(.05f,-.01f),new Vector2(.82f,.02f),new Vector2(-.81f,.40f),new Vector2(-.04f,.41f),new Vector2(.77f,.39f)}[n];pos=new Vector3(v.x,-2.15f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Jukebox surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==7||f==8?Vector3.forward:f==9?Vector3.down:Vector3.back);
   }
  }
 }
}
