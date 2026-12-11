using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopSoda114Layout
 {
  public const string LevelId="retro-diner-006";
  public static bool UsesMixedColors(int seed)=>seed<=-1810&&seed>=-1815;
  public static bool UsesLayout(int seed)=>seed<=-1800&&seed>=-1805 || UsesMixedColors(seed);
  public static int PaletteVariant(int seed)=>-seed-(UsesMixedColors(seed)?1810:1800);
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1810;
   const string key="ScrewPuzzle.Soda114.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1810-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,18,15,12,9,15,9,12,9,9};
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
      if(n<4)pos=new Vector3(new[]{-1.16f,-.39f,.39f,1.16f}[n],.91f,-1.20f);
      else pos=new Vector3(n==4?-.78f:.78f,.63f,-1.35f);
     }
     else if(f==1)
     {
      if(n<6)pos=new Vector3(new[]{-1.09f,-.65f,-.21f,.24f,.68f,1.10f}[n],1.28f+new[]{.01f,-.01f,.015f,-.015f,.005f,0}[n],-1.10f);
      else if(n<12){normal=Vector3.up;pos=new Vector3(new[]{-.96f,.02f,.98f}[n%3],1.90f,n<9?-.28f:.35f);}
      else if(n<15){normal=Vector3.forward;pos=new Vector3(new[]{-.98f,0,.99f}[n%3],1.30f,.95f);}
      else{normal=n<17?Vector3.left:Vector3.right;pos=new Vector3(n<17?-1.80f:1.80f,1.29f,n==15?-.25f:n==16?.35f:.05f);}
     }
     else if(f==2)
     {
      pos=new Vector3(new[]{-1.08f,-.54f,.02f,.56f,1.09f}[n%5]+(n/5==1?.025f:0),new[]{.10f,.48f,.86f}[n/5]+new[]{.01f,-.01f,.005f,-.015f,.015f}[n%5],-.90f);
     }
     else if(f==3)
     {
      pos=new Vector3(new[]{-.96f,-.32f,.34f,.97f}[n%4]+(n/4==1?.025f:0),new[]{.10f,.49f,.85f}[n/4]+new[]{.01f,-.015f,.015f,0}[n%4],-.60f);
     }
     else if(f==4)
     {
      pos=new Vector3(new[]{-.88f,.01f,.89f}[n%3]+(n/3==1?.025f:0),new[]{.12f,.49f,.85f}[n/3]+new[]{.01f,-.01f,.015f}[n%3],-.25f);
     }
     else if(f==5)
     {
      if(n<10)pos=new Vector3(new[]{-1.08f,-.54f,.01f,.55f,1.08f}[n%5]+(n<5?0:.02f),n<5?-.87f:-.49f,-1.20f);
      else if(n<13){normal=Vector3.up;pos=new Vector3(new[]{-.98f,.02f,.99f}[n-10],-.80f,-1.10f);}
      else{normal=n==13?Vector3.left:Vector3.right;pos=new Vector3(n==13?-1.60f:1.60f,-.69f,-.83f);}
     }
     else if(f==6)
     {
      if(n<8)pos=new Vector3(new[]{-.98f,-.33f,.34f,.99f}[n%4]+(n<4?0:.015f),n<4?-.47f:-.85f,-.75f);
      else pos=new Vector3(0,-.47f,-.75f);
     }
     else if(f==7)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-1.05f,-.35f,.36f,1.05f}[n%4]+(n/4==1?.025f:0),new[]{.04f,.50f,.94f}[n/4]+new[]{.01f,-.005f,.015f,0}[n%4],.85f);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.92f,.01f,.93f}[n%3]+(n/3==1?.025f:0),new[]{.08f,.50f,.92f}[n/3]+new[]{.01f,-.01f,.015f}[n%3],.60f);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.80f,-.40f),new Vector2(.01f,-.41f),new Vector2(.80f,-.38f),new Vector2(-.76f,.01f),new Vector2(.05f,-.01f),new Vector2(.82f,.02f),new Vector2(-.81f,.40f),new Vector2(-.04f,.41f),new Vector2(.77f,.39f)}[n];pos=new Vector3(v.x,-1.90f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Soda surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==7||f==8?Vector3.forward:f==9?Vector3.down:Vector3.back);
   }
  }
 }
}
