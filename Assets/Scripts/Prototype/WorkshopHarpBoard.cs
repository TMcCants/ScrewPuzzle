using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public partial class Radio3DPrototypeBootstrap {
 private static float HarpNeckY(float x){float t=x+2.5f;return 3.30f-.12f*t-.045f*t*t;}
 private static float HarpSoundY(float x)=>-3f+.90f*(x+2.4f);
 private static float HarpStringX(int bank,int n)=>bank==2?-.05f+n*.40f:-2.15f+n*.35f;
 protected void BuildHarp(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
  Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
  toy=new GameObject("Rotating Concert Harp").transform;var r=new WorkshopHarpRecipe();plates=new Radio3DPlate[r.Names.Length];for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
  var maple=ArcadeFinish(new Color(.48f,.19f,.045f),.06f,.60f);var spruce=ArcadeFinish(new Color(.82f,.52f,.20f),.02f,.52f);var gold=ArcadeFinish(new Color(.91f,.65f,.21f),.43f,.65f);var brass=ArcadeFinish(new Color(.43f,.26f,.07f),.32f,.52f);var silver=ArcadeFinish(new Color(.77f,.82f,.85f),.55f,.67f);var pearl=Material(new Color(.98f,.94f,.82f));var black=Material(new Color(.018f,.015f,.012f));
  RoundedBody("Carved Pillar Face",plates[0].transform,new Vector3(-2.55f,0,-.88f),new Vector3(.84f,5.75f,.16f),.12f,maple);
  foreach(float x in new[]{-2.88f,-2.22f})KitRod("Gold Pillar Inlay",plates[0].transform,new Vector3(x,-2.65f,-.972f),new Vector3(x,2.65f,-.972f),.025f,gold,true);
  HarpNeckRibbon("Curved Maple Neck Face",plates[1].transform,-.70f,.16f,.57f,maple);
  foreach(int f in new[]{2,3})for(int k=0;k<6;k++){
   float x=HarpStringX(f,k),top=HarpNeckY(x)-.32f,bottom=HarpSoundY(x);
   foreach(float y in new[]{top,bottom}){RoundedBody("String Anchor Shoe",plates[f].transform,new Vector3(x,y,-.82f),new Vector3(.30f,.26f,.13f),.04f,gold);KitTube("String Anchor Eye",plates[f].transform,new Vector3(x,y,-.92f),Vector3.back,.065f,.025f,.045f,silver);}
   KitRod(f==2?"Treble Harp String":"Bass Harp String",plates[f].transform,new Vector3(x,top-.13f,-.94f),new Vector3(x,bottom+.13f,-.94f),f==2?.016f:.024f,f==2?silver:gold,true);
  }
  HarpSoundRibbon("Spruce Soundboard",plates[4].transform,-.45f,.20f,.65f,spruce);
  HarpSoundRibbon("Maple Soundbox Back",plates[5].transform,.51f,.16f,.95f,maple);
  var start=new Vector3(-2.20f,HarpSoundY(-2.20f),.05f);var end=new Vector3(2.42f,HarpSoundY(2.42f),.05f);var tangent=(end-start).normalized;var across=new Vector3(-tangent.y,tangent.x,0);
  foreach(float side in new[]{-1f,1f}){var wall=RoundedBody("Soundbox Side Wall",plates[5].transform,(start+end)*.5f+across*side*.43f,new Vector3(.10f,(end-start).magnitude,.94f),.035f,maple);wall.localRotation=Quaternion.FromToRotation(Vector3.up,tangent);}
  RoundedBody("Harp Pedestal Foot",plates[5].transform,new Vector3(-2.05f,-3.18f,-.02f),new Vector3(2.80f,.56f,1.65f),.22f,maple);
  foreach(float x in new[]{-3.10f,-1.00f})RoundedBody("Pedestal Gold Shoe",plates[5].transform,new Vector3(x,-3.42f,-.02f),new Vector3(.38f,.12f,1.38f),.05f,gold);
  HarpNeckRibbon("Hidden Neck Core",plates[6].transform,-.40f,.16f,.54f,spruce);
  RoundedBody("Pillar Inner Sleeve",plates[7].transform,new Vector3(-2.55f,0,-.58f),new Vector3(.80f,5.70f,.16f),.09f,spruce);
  RoundedBody("Pillar Rear Spine",plates[7].transform,new Vector3(-2.55f,0,.65f),new Vector3(.90f,5.75f,.19f),.12f,maple);
  foreach(float y in new[]{-2.86f,2.86f})KitTube("Pillar Gold Capital",plates[7].transform,new Vector3(-2.55f,y,-.04f),Vector3.up,.57f,.37f,.22f,gold);
  RoundedBody("Action Rod Mounting Bed",plates[8].transform,new Vector3(-2.55f,0,-.28f),new Vector3(.69f,5.62f,.14f),.07f,brass);
  foreach(float x in new[]{-2.76f,-2.34f})KitRod("Silver Action Rod",plates[8].transform,new Vector3(x,-2.55f,-.38f),new Vector3(x,2.55f,-.38f),.045f,silver,true);
  RoundedBody("Regulation Linkage Bed",plates[9].transform,new Vector3(-2.55f,0,.02f),new Vector3(.63f,5.52f,.12f),.065f,gold);
  for(int k=0;k<11;k++)KitRod("Alternating Regulation Link",plates[9].transform,new Vector3(-2.77f+(k%2)*.44f,-2.38f+k*.43f,-.065f),new Vector3(-2.77f+((k+1)%2)*.44f,-1.95f+k*.43f,-.065f),.045f,silver,true);
  RoundedBody("Pedal Action Cam Bed",plates[10].transform,new Vector3(-2.55f,0,.30f),new Vector3(.59f,5.35f,.12f),.065f,brass);
  for(int k=0;k<9;k++)KitTube("Pedal Action Cam",plates[10].transform,new Vector3(-2.55f,-2.15f+k*.53f,.21f),Vector3.back,.16f,.135f,.055f,gold);
  for(int k=0;k<7;k++){float x=-3.02f+k*.29f;KitRod("Pedal Connection",plates[10].transform,new Vector3(x,-2.95f,-.20f),new Vector3(x,-3.19f,-1.10f),.075f,silver);RoundedBody("Brass Harp Pedal",plates[10].transform,new Vector3(x,-3.19f,-1.20f),new Vector3(.20f,.11f,.43f),.055f,gold);}
  HarpNeckRibbon("Tuning Gear Bed",plates[11].transform,-.10f,.14f,.49f,brass);
  for(int k=0;k<12;k++){float x=-2.25f+k*4.5f/11;KitTube("Tuning Gear",plates[11].transform,new Vector3(x,HarpNeckY(x),-.21f),Vector3.back,.16f,.135f,.065f,gold);}
  foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
  screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
  for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var pos=HarpSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:pearl;}screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);}plates[f].Configure(heads,f==5?Vector3.forward:Vector3.back);}
  foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-9,-22,0);
 }
 private static Vector3 HarpSocket(int f,int n,out Vector3 normal){normal=Vector3.back;
  if(f==0)return new Vector3(-2.55f,-2.30f+n*.575f,-1.02f);
  if(f==1){float x=-2.30f+n*.55f;return new Vector3(x,HarpNeckY(x),-.84f);}
  if(f==2||f==3){float x=HarpStringX(f,n%6);return new Vector3(x,n<6?HarpNeckY(x)-.32f:HarpSoundY(x),-.99f);}
  if(f==4||f==5){float x=-2.10f+n*4.2f/11;normal=f==5?Vector3.forward:Vector3.back;return new Vector3(x,HarpSoundY(x),f==5?.68f:-.62f);}
  if(f==6||f==11){float x=-2.25f+n*4.5f/11;return new Vector3(x,HarpNeckY(x),f==6?-.54f:-.30f);}
  if(f==7)return new Vector3(-2.55f,-2.40f+n*.435f,-.74f);
  if(f==8)return new Vector3(-2.55f,-2.37f+n*.43f,-.44f);
  if(f==9)return new Vector3(-2.55f,-2.35f+n*.425f,-.12f);
  return new Vector3(-2.55f,-2.15f+n*.53f,.12f);
 }
 private void HarpNeckRibbon(string name,Transform parent,float z,float depth,float width,Material material){var path=new List<Vector2>();for(int i=0;i<=64;i++){float x=Mathf.Lerp(-2.65f,2.52f,i/64f);path.Add(new Vector2(x,HarpNeckY(x)));}HarpRibbon(name,parent,path,z,depth,width,material);}
 private void HarpSoundRibbon(string name,Transform parent,float z,float depth,float width,Material material){var path=new List<Vector2>();for(int i=0;i<=32;i++){float x=Mathf.Lerp(-2.30f,2.52f,i/32f);path.Add(new Vector2(x,HarpSoundY(x)));}HarpRibbon(name,parent,path,z,depth,width,material);}
 private void HarpRibbon(string name,Transform parent,List<Vector2> path,float z,float depth,float width,Material material){
  var v=new List<Vector3>();var t=new List<int>();System.Action<Vector3,Vector3,Vector3,Vector3,bool> quad=(a,b,c,d,reverse)=>{int n=v.Count;v.AddRange(new[]{a,b,c,d});t.AddRange(reverse?new[]{n,n+2,n+1,n,n+3,n+2}:new[]{n,n+1,n+2,n,n+2,n+3});};
  for(int i=0;i<path.Count-1;i++){Vector2 a=path[i],b=path[i+1],dir=(b-a).normalized,side=new Vector2(-dir.y,dir.x)*width*.5f;var l0=new Vector3(a.x+side.x,a.y+side.y,z-depth*.5f);var r0=new Vector3(a.x-side.x,a.y-side.y,z-depth*.5f);var l1=new Vector3(b.x+side.x,b.y+side.y,z-depth*.5f);var r1=new Vector3(b.x-side.x,b.y-side.y,z-depth*.5f);var d=Vector3.forward*depth;quad(l0,r0,r1,l1,true);quad(l0+d,r0+d,r1+d,l1+d,false);quad(l0,l1,l1+d,l0+d,false);quad(r0,r1,r1+d,r0+d,true);if(i==0)quad(l0,l0+d,r0+d,r0,false);if(i==path.Count-2)quad(l1,l1+d,r1+d,r1,true);}
  PianoMesh(name,parent,v,t,material);
 }
}}
