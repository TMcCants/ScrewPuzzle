using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopCoffee96Layout
 {
  public const string LevelId="retro-diner-003";
  public static bool UsesLayout(int seed)=>seed<=-1500&&seed>=-1505;
  public static int PaletteVariant(int seed)=>-seed-1500;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1500;
   const string key="ScrewPuzzle.Coffee96.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1500-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={18,9,18,12,6,9,9,6,9};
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
      if(n==3){normal=Vector3.left;pos=new Vector3(-1.10f,1.44f,.24f);}
      else if(n<6){var v=new[]{new Vector2(-.68f,1.78f),new Vector2(-.12f,1.72f),new Vector2(.52f,1.78f),new Vector2(-.79f,1.10f),new Vector2(.04f,1.40f),new Vector2(.61f,1.39f)}[n];pos=new Vector3(v.x,v.y,-.50f);}
      else if(n<12){normal=Vector3.forward;pos=new Vector3(new[]{-.63f,.01f,.64f}[n%3],n<9?1.34f:1.76f,.95f);}
      else if(n<15){normal=Vector3.up;pos=new Vector3(new[]{-.61f,.03f,.62f}[n%3],2.10f,new[]{.18f,.44f,.11f}[n%3]);}
      else{normal=Vector3.right;pos=new Vector3(1.10f,new[]{1.19f,1.49f,1.79f}[n%3],.27f);}
     }
     else if(f==1)
     {
      if(n<3)pos=new Vector3(new[]{-.29f,.01f,.30f}[n],.55f,-1.25f);
      else if(n<6){normal=Vector3.up;float a=(30+(n-3)*120)*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.32f,.95f,-.62f+Mathf.Sin(a)*.32f);}
      else{float a=(new[]{205,290,335}[n-6])*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));pos=new Vector3(0,.35f,-.62f)+normal*.55f;}
     }
     else if(f==2)
     {
      if(n<6){var v=new[]{new Vector2(-.51f,.62f),new Vector2(.02f,.55f),new Vector2(.53f,.66f),new Vector2(-.51f,1.04f),new Vector2(.05f,1.12f),new Vector2(.52f,1.05f)}[n];pos=new Vector3(v.x,v.y,-.65f);}
      else if(n<9){normal=Vector3.up;pos=new Vector3(new[]{-.55f,.03f,.56f}[n%3],1.40f,new[]{.38f,.40f,.39f}[n%3]);}
      else if(n<12){normal=Vector3.forward;pos=new Vector3(new[]{-.56f,.01f,.55f}[n%3],.80f,.95f);}
      else{normal=n<15?Vector3.left:Vector3.right;pos=new Vector3(n<15?-.95f:.95f,new[]{.58f,.89f,1.18f}[n%3],n<15?-.11f:-.08f);}
     }
     else if(f==3)
     {
      if(n<3){normal=Vector3.up;float a=(25+n*120)*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.31f,.21f,-.60f+Mathf.Sin(a)*.31f);}
      else if(n<6)pos=new Vector3(new[]{-.29f,.01f,.30f}[n%3],-.70f,-1.30f);
      else if(n<9){float a=(25+(n-6)*115)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));pos=new Vector3(0,-.43f,-.60f)+normal*.70f;}
      else{normal=Vector3.left;pos=new Vector3(-1.0f,new[]{-.15f,-.44f,-.73f}[n%3],-.52f);}
     }
     else if(f==4)
     {
      if(n<3){normal=Vector3.up;pos=new Vector3(new[]{-.39f,.02f,.40f}[n],-.86f,new[]{-.87f,-.52f,-.84f}[n]);}
      else pos=new Vector3(new[]{-.40f,0,.40f}[n%3],-1.03f,-1.22f);
     }
     else if(f==5)
     {
      normal=Vector3.forward;pos=new Vector3(new[]{-.54f,.01f,.55f}[n%3]+(n/3==1?.035f:0),new[]{.30f,.65f,1.00f}[n/3]+new[]{.01f,-.015f,.02f}[n%3],.70f);
     }
     else if(f==6)
     {
      normal=n<6?Vector3.forward:Vector3.back;pos=new Vector3((n<6?new[]{-.46f,.02f,.47f}[n%3]:new[]{-.49f,-.17f,.15f}[n%3]),n<3?.39f:n<6?.81f:.60f,n<6?.40f:-.20f);
     }
     else if(f==7)
     {
      normal=n<3?Vector3.back:Vector3.forward;pos=new Vector3(n%3==1?.51f:.48f,new[]{.36f,.66f,.95f}[n%3],n<3?-.35f:.15f);
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.57f,-.52f),new Vector2(.01f,-.54f),new Vector2(.56f,-.47f),new Vector2(-.55f,.02f),new Vector2(.04f,-.03f),new Vector2(.58f,.07f),new Vector2(-.58f,.51f),new Vector2(-.04f,.53f),new Vector2(.53f,.48f)}[n];pos=new Vector3(v.x,-1.65f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Coffee surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     screw.Initialize(screw.ColorId);
    }
    parts[f].Configure(retained,f==5||f==6?Vector3.forward:f==8?Vector3.down:Vector3.back);
   }
  }
 }
}
