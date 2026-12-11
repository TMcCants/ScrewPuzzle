using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopGumball78Layout
 {
  public const string LevelId="toy-shop-006";
  public static bool UsesLayout(int seed)=>seed<=-600&&seed>=-605;
  public static int PaletteVariant(int seed)=>-seed-600;
  public static int Select()
  {
   var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;
   if(!WorkshopLevelProgress.IsCompleted(LevelId))return -600;
   const string key="ScrewPuzzle.Gumball78.Palette.v1";
   int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -600-next;
  }
  internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={9,9,12,9,9,9,9,6,6};
   foreach(var collider in toy.GetComponentsInChildren<Collider>())
   {
    if(!collider.enabled||collider is MeshCollider||collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
    var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;
    collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
   }
   for(int f=0;f<parts.Length;f++)
   {
    var old=parts[f].Fasteners;var retained=old.Take(counts[f]).ToArray();
    foreach(var removed in old.Skip(counts[f])){screws.Remove(removed);removed.gameObject.SetActive(false);Object.Destroy(removed.gameObject);}
    for(int n=0;n<retained.Length;n++)
    {
     Vector3 pos,normal=Vector3.back;
     if(f==0||f==1||f==7)
     {
      var points=f==0?new[]{new Vector2(-.45f,-.43f),new Vector2(.04f,-.44f),new Vector2(.47f,-.51f),new Vector2(-.48f,-.78f),new Vector2(.48f,-.91f),new Vector2(-.43f,-1.38f),new Vector2(.06f,-1.40f),new Vector2(.45f,-1.31f),new Vector2(-.49f,-1.08f)}:
       new[]{new Vector2(-.41f,-.47f),new Vector2(.03f,-.44f),new Vector2(.43f,-.52f),new Vector2(-.44f,-.86f),new Vector2(.44f,-.96f),new Vector2(-.40f,-1.30f),new Vector2(.02f,-1.34f),new Vector2(.40f,-1.29f),new Vector2(-.08f,-1.03f)};
      var v=points[n];pos=new Vector3(v.x,v.y,f==0?-1.1f:f==1?-.95f:-.25f);
     }
     else if(f==2)
     {
      if(n<3){float a=(n*120+17)*Mathf.Deg2Rad;normal=Vector3.up;pos=new Vector3(Mathf.Cos(a)*.43f,2.3f,Mathf.Sin(a)*.43f);}
      else if(n<6){float a=((n-3)*120+43)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));pos=new Vector3(0,.04f,0)+normal*1.3f;}
      else{float a=((n-6)*60+19)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),n%2==0?-.25f:.35f,Mathf.Sin(a)).normalized;pos=new Vector3(0,1.02f,0)+normal*1.3f;}
     }
     else if(f>=3&&f<=5)
     {
      var center=new[]{new Vector3(-.43f,.67f,0),new Vector3(.43f,.67f,0),new Vector3(0,1.43f,0)}[f-3];
      if(n<6){float a=(90+n%3*120+(n<3?8:-11)+(f-4)*6)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a)*.5f,Mathf.Sin(a)*.5f,n<3?-.8660254f:.8660254f);}
      else if(f==3)normal=n==6?new Vector3(-1,.11f,.13f).normalized:n==7?new Vector3(-.12f,-1,.15f).normalized:new Vector3(-1,1,0).normalized;
      else if(f==4)normal=n==6?new Vector3(1,-.09f,.14f).normalized:n==7?new Vector3(.13f,-1,.17f).normalized:new Vector3(1,1,0).normalized;
      else normal=n==6?new Vector3(.13f,1,.15f).normalized:n==7?new Vector3(-1,.12f,-.13f).normalized:new Vector3(1,-.12f,.14f).normalized;
      pos=center+normal*.5f;
     }
     else if(f==6)
     {
      if(n<3){normal=Vector3.forward;var v=new[]{new Vector2(-.52f,-.49f),new Vector2(.10f,-.88f),new Vector2(.53f,-1.29f)}[n];pos=new Vector3(v.x,v.y,.95f);}
      else{float side=n<6?-1:1;normal=Vector3.right*side;var v=new[]{new Vector2(-.47f,-.42f),new Vector2(-.88f,.34f),new Vector2(-1.32f,-.12f),new Vector2(-.45f,.35f),new Vector2(-.94f,-.35f),new Vector2(-1.29f,.12f)}[n-3];pos=new Vector3(side*1.1f,v.x,v.y);}
     }
     else
     {
      if(n<3){normal=Vector3.down;var v=new[]{new Vector2(-.72f,-.42f),new Vector2(.10f,.12f),new Vector2(.73f,-.34f)}[n];pos=new Vector3(v.x,-2.1f,v.y);}
      else{normal=n==3?Vector3.back:n==4?Vector3.left:Vector3.forward;pos=n==3?new Vector3(-.43f,-1.66f,-1.15f):n==4?new Vector3(-1.3f,-1.68f,.20f):new Vector3(.52f,-1.66f,1.1f);}
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Gumball surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==1?0:f>=3&&f<=5?2:f==7?1:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==2?Vector3.up:f==6?Vector3.forward:f==8?Vector3.down:Vector3.back);
   }
  }
 }
}
