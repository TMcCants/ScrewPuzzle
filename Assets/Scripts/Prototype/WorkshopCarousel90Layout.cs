using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopCarousel90Layout
 {
  public const string LevelId="toy-shop-018";
  public static bool UsesLayout(int seed)=>seed<=-1200&&seed>=-1205;
  public static int PaletteVariant(int seed)=>-seed-1200;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -1200;
   const string key="ScrewPuzzle.Carousel90.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -1200-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={6,18,6,6,6,18,9,9,3,9};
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
     if(f==0)
     {
      float a=new[]{17f,143f,263f,76f,202f,323f}[n]*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
      if(n<3)pos=radial*.34f+Vector3.up*2.0f;else{normal=radial;pos=radial*.70f+Vector3.up*1.76f;}
     }
     else if(f==1)
     {
      if(n<3){float a=new[]{43f,167f,281f}[n]*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.34f,1.90f,Mathf.Sin(a)*.34f);}
      else if(n<12){float a=new[]{9f,48f,88f,129f,170f,212f,253f,294f,335f}[n-3]*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));normal=(Vector3.up+radial*(.77f/1.75f)).normalized;pos=radial*(n%2==0?1.34f:1.16f)+Vector3.up*1.90f;}
      else{float a=new[]{26f,83f,147f,209f,268f,329f}[n-12]*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));pos=normal*1.95f+Vector3.up*.99f;}
     }
     else if(f>=2&&f<=4)
     {
      var frame=parts[f].transform.Find("Carousel Horse Frame");Vector3 p;
      if(n<2)p=new Vector3(n==0?-.25f:.25f,.98f,n==0?-.07f:.14f);
      else{normal=frame.localRotation*(n<4?Vector3.back:Vector3.forward);p=new[]{new Vector3(-.16f,.02f,-.40f),new Vector3(.16f,.06f,-.40f),new Vector3(-.15f,.05f,.40f),new Vector3(.16f,0,.40f)}[n-2];}
      pos=frame.localPosition+frame.localRotation*p;
     }
     else if(f==5)
     {
      if(n<9){float a=(-83+n*40)*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*1.05f,-.48f,Mathf.Sin(a)*1.05f);}
      else if(n<15){float a=new[]{13f,69f,127f,191f,251f,307f}[n-9]*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));pos=normal*1.70f+Vector3.up*(-.72f);}
      else{float a=new[]{29f,164f,279f}[n-15]*Mathf.Deg2Rad;pos=new Vector3(Mathf.Cos(a)*.46f,-.48f,Mathf.Sin(a)*.46f);}
     }
     else if(f==6||f==7)
     {
      float a=(n<6?(f==6?11:17)+n*60:new[]{34f,173f,284f}[n-6])*Mathf.Deg2Rad;
      float r=n<6?(f==6?.60f:.55f):(f==6?.27f:.23f);pos=new Vector3(Mathf.Cos(a)*r,f==6?-.87f:-1.07f,Mathf.Sin(a)*r);
     }
     else if(f==8)
     {
      normal=Vector3.forward;pos=new[]{new Vector3(-.30f,-1.39f,1.98f),new Vector3(.02f,-1.54f,1.98f),new Vector3(.31f,-1.40f,1.98f)}[n];
     }
     else
     {
      normal=Vector3.down;var v=new[]{new Vector2(-.57f,-.46f),new Vector2(0,-.51f),new Vector2(.58f,-.40f),new Vector2(-.48f,-.06f),new Vector2(.20f,.02f),new Vector2(.60f,-.02f),new Vector2(-.62f,.43f),new Vector2(-.13f,.48f),new Vector2(.46f,.45f)}[n];pos=new Vector3(v.x,-1.95f,v.y);
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Carousel surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==1&&n<3?0:f>=2&&f<=4&&n<2?1:f==5&&n<9?1:f==6?5:f==7?6:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==8?Vector3.forward:f==9?Vector3.down:Vector3.up);
   }
  }
 }
}
