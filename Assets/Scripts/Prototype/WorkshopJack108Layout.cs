using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ScrewPuzzle
{
 public static class WorkshopJack108Layout
 {
  public const string LevelId="toy-shop-013";
  public const string Signature="jack108-v1/";public static bool UsesLayout(int seed)=>seed<=-7100&&seed>=-7105;public static int PaletteVariant(int seed)=>-seed-7100;public static int Select(){var run=WorkshopRunSave.Read(LevelId);if(run!=null)return run.layoutSeed;if(!WorkshopLevelProgress.IsCompleted(LevelId))return -7100;const string key="ScrewPuzzle.Jack108.Palette.v1";int next=(PlayerPrefs.GetInt(key,0)+Random.Range(1,6))%6;PlayerPrefs.SetInt(key,next);PlayerPrefs.Save();return -7100-next;}
internal static void Apply(Transform toy,Radio3DPlate[] parts,List<Radio3DScrew> screws)
  {
   int[] counts={15,3,15,33,6,9,12,15};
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
      if(n>=12){var lid=toy.Find("Front Brace Assembly/Open Star Lid");var v=new[]{new Vector2(-.40f,-.15f),new Vector2(.05f,.03f),new Vector2(.50f,-.18f)}[n-12];normal=lid.localRotation*Vector3.forward;pos=lid.localPosition+lid.localRotation*new Vector3(v.x,v.y,.25f);}
      else if(n<8)
      {
       var lid=toy.Find("Front Brace Assembly/Open Star Lid");var v=new[]{new Vector2(-.86f,.17f),new Vector2(.65f,.28f),new Vector2(-.72f,.53f),new Vector2(.89f,.56f),new Vector2(-.82f,-.44f),new Vector2(.77f,-.33f),new Vector2(-.73f,.32f),new Vector2(.86f,.48f)}[n];
       normal=lid.localRotation*(n<4?Vector3.back:Vector3.forward);pos=lid.localPosition+lid.localRotation*new Vector3(v.x,v.y,n<4?-.25f:.25f);
      }
      else{pos=new Vector3(new[]{-.83f,-.27f,.30f,.85f}[n-8],.55f,-1.5f);}
     }
     else if(f==1){normal=Vector3.right;pos=new[]{new Vector3(1.5f,-.84f,-.02f),new Vector3(1.5f,-.13f,.025f),new Vector3(1.5f,.48f,-.015f)}[n];}
     else if(f==2)
     {
      if(n<4)pos=new Vector3(new[]{-.82f,-.26f,.31f,.85f}[n],.55f,-1.4f);
      else{var v=new[]{new Vector2(-.83f,.17f),new Vector2(-.77f,-.38f),new Vector2(-.71f,-.86f),new Vector2(-.14f,-.92f),new Vector2(.48f,-.87f),new Vector2(.84f,-.59f),new Vector2(.79f,.02f),new Vector2(.14f,.23f),new Vector2(-.30f,.20f),new Vector2(.78f,-.28f),new Vector2(-.45f,-.69f)}[n-4];pos=new Vector3(v.x,v.y,-1.4f);}
     }
     else if(f==3)
     {
      if(n<3){normal=Vector3.right;pos=new[]{new Vector3(1.4f,-.84f,-.02f),new Vector3(1.4f,-.13f,.025f),new Vector3(1.4f,.48f,-.015f)}[n];}
      else
      {
       int face=(n-3)/10,i=(n-3)%10;var v=new[]{new Vector2(-.66f,.32f),new Vector2(.55f,.18f),new Vector2(-.71f,-.24f),new Vector2(.63f,-.40f),new Vector2(-.52f,-.82f),new Vector2(.38f,-.91f),new Vector2(-.32f,.20f),new Vector2(.27f,.42f),new Vector2(-.24f,-.57f),new Vector2(.72f,-.88f)}[i];
       if(face<2){normal=face==0?Vector3.right:Vector3.left;pos=new Vector3(face==0?1.4f:-1.4f,v.y,v.x);}
       else{normal=Vector3.forward;pos=new Vector3(v.x,v.y,1.4f);}
      }
     }
     else if(f==4)
     {var v=new[]{new Vector2(-.74f,-.57f),new Vector2(.74f,-.39f),new Vector2(-.74f,.31f),new Vector2(.74f,.36f),new Vector2(0,-.53f),new Vector2(0,.16f)}[n];pos=new Vector3(v.x,v.y,-.9f);}
     else if(f==5)
     {
      if(n<6){var v=new[]{new Vector2(-.38f,-.65f),new Vector2(.06f,-.61f),new Vector2(.39f,-.55f),new Vector2(-.36f,-.10f),new Vector2(.02f,.01f),new Vector2(.38f,-.05f)}[n];pos=new Vector3(v.x,v.y,-.8f);}
      else{normal=Vector3.forward;pos=new[]{new Vector3(-.52f,.99f,.5f),new Vector3(.51f,1.0f,.5f),new Vector3(-.03f,.80f,.5f)}[n-6];}
     }
     else if(f==6)
     {normal=Vector3.forward;var v=new[]{new Vector2(-.70f,.10f),new Vector2(-.09f,.15f),new Vector2(.62f,.04f),new Vector2(-.78f,-.34f),new Vector2(.04f,-.37f),new Vector2(.76f,-.42f),new Vector2(-.66f,-.83f),new Vector2(-.08f,-.90f),new Vector2(.64f,-.79f),new Vector2(-.43f,-.14f),new Vector2(.35f,-.14f),new Vector2(.32f,-.68f)}[n];pos=new Vector3(v.x,v.y,.95f);}
     else
     {
      if(n>=12){normal=Vector3.down;var v=new[]{new Vector2(-.18f,-.13f),new Vector2(.50f,.03f),new Vector2(-.70f,.02f)}[n-12];pos=new Vector3(v.x,-1.7f,v.y);}
      else if(n<6){normal=Vector3.down;var v=new[]{new Vector2(-.69f,-.52f),new Vector2(.05f,-.66f),new Vector2(.75f,-.43f),new Vector2(-.62f,.43f),new Vector2(.02f,.22f),new Vector2(.68f,.56f)}[n];pos=new Vector3(v.x,-1.7f,v.y);}
      else if(n<10){normal=n<8?Vector3.back:Vector3.forward;pos=new Vector3(n%2==0?-.63f:.57f,-1.29f,n<8?-1.4f:1.4f);}
      else{normal=n==10?Vector3.left:Vector3.right;pos=new Vector3(n==10?-1.5f:1.5f,-1.29f,n==10?-.24f:.29f);}
     }
     var screw=retained[n];var outward=toy.TransformDirection(normal);var ray=new Ray(toy.TransformPoint(pos)+outward*3,-outward);Physics.SyncTransforms();float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in parts[f].GetComponentsInChildren<Collider>())if(collider.enabled&&collider.GetComponentInParent<Radio3DScrew>()==null&&collider.Raycast(ray,out var hit,7)&&hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(float.IsPositiveInfinity(nearest))throw new System.InvalidOperationException("No Jack surface for "+screw.name);
     screw.transform.rotation=Quaternion.FromToRotation(Vector3.up,surface.normal);screw.transform.position=surface.point+surface.normal*(.04f*toy.lossyScale.x);
     int cover=f==2&&n<4?0:f==3&&n<3?1:f==4?2:f==5&&n<6?4:f==5?0:f==6?3:-1;screw.Initialize(screw.ColorId,cover<0?null:parts[cover]);
    }
    parts[f].Configure(retained,f==1||f==3?Vector3.right:f==6?Vector3.forward:f==7?Vector3.down:Vector3.back);
   }
  }
 }
}
