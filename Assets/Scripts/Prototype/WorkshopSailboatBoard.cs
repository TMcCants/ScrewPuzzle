using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildSailboat(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Sailboat").transform;var r=new WorkshopSailboatRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var navy=ArcadeFinish(new Color(.025f,.15f,.32f),.10f,.55f);var ivory=Material(new Color(.98f,.95f,.84f));var white=ArcadeFinish(new Color(.95f,.97f,.94f),.03f,.47f);
   var teak=Material(new Color(.61f,.34f,.14f));var grain=Material(new Color(.29f,.14f,.055f));var brass=ArcadeFinish(new Color(.87f,.63f,.24f),.32f,.60f);
   var chrome=ArcadeFinish(new Color(.78f,.85f,.87f),.45f,.65f);var black=Material(new Color(.025f,.033f,.037f));var rope=Material(new Color(.72f,.64f,.46f));var circuit=Material(new Color(.04f,.29f,.20f));
   RoundedBody("Navy Cabin Roof",plates[0].transform,new Vector3(0,.86f,.65f),new Vector3(1.72f,.15f,1.40f),.12f,navy);
   foreach(float x in new[]{-.72f,.72f})RoundedBody("Roof Teak Handrail",plates[0].transform,new Vector3(x,.97f,.65f),new Vector3(.09f,.10f,.88f),.035f,teak);
   RoundedBody("Foredeck Hatch",plates[1].transform,new Vector3(0,.44f,-1.65f),new Vector3(1.13f,.14f,1.05f),.075f,teak);
   RoundedBody("Hatch Window",plates[1].transform,new Vector3(0,.517f,-1.65f),new Vector3(.38f,.015f,.48f),.035f,navy);
   foreach(int f in new[]{2,3}){
    float z=f==2?.65f:-1.65f,w=f==2?1.46f:1.18f,d=f==2?1.30f:1.10f;var p=plates[f].transform;
    float y=f==2?.60f:.22f;
    foreach(float x in new[]{-w*.5f,w*.5f})RoundedBody("Cabin or Hatch Coaming",p,new Vector3(x,y,z),new Vector3(.13f,f==2?.49f:.33f,d),.045f,white);
    foreach(float end in new[]{z-d*.5f,z+d*.5f})RoundedBody("End Coaming",p,new Vector3(0,y,end),new Vector3(w,f==2?.49f:.33f,.12f),.04f,white);
    RoundedBody("Interior Mounting Bed",p,new Vector3(0,f==2?.36f:.055f,z),new Vector3(f==2?1.32f:1.05f,.09f,f==2?1.16f:.94f),.035f,teak);
    if(f==2)foreach(float x in new[]{-.805f,.805f})for(int k=0;k<2;k++)RoundedBody("Navy Cabin Window",p,new Vector3(x,.66f,.33f+k*.56f),new Vector3(.018f,.20f,.34f),.035f,navy).GetComponent<Collider>().enabled=false;
   }
   SailCloth(plates[4].transform,new Vector2(3.72f,-.16f),new Vector2(1.15f,-.12f),new Vector2(1.15f,1.74f),ivory,navy);
   SailCloth(plates[5].transform,new Vector2(3.10f,-.25f),new Vector2(.72f,-2.61f),new Vector2(1.07f,-.30f),ivory,navy);
   KitRod("Ivory Mast",plates[6].transform,new Vector3(0,.32f,-.20f),new Vector3(0,3.90f,-.20f),.135f,white);
   KitRod("Teak Boom",plates[6].transform,new Vector3(0,1.12f,-.20f),new Vector3(0,1.16f,1.91f),.14f,teak);
   foreach(float y in new[]{1.12f,2.18f,3.36f})RoundedBody("Mast Collar",plates[6].transform,new Vector3(0,y,-.24f),new Vector3(.48f,.50f,.27f),.055f,navy);
   RoundedBody("Cockpit Floor",plates[7].transform,new Vector3(0,.37f,1.94f),new Vector3(1.65f,.13f,1.15f),.065f,teak);
   foreach(float x in new[]{-.83f,.83f})RoundedBody("Cockpit Teak Bench",plates[7].transform,new Vector3(x,.47f,1.94f),new Vector3(.23f,.20f,1.13f),.06f,teak);
   SailHull(plates[8].transform,navy,white,teak);
   // Genuine deck openings allow the cabin and foredeck mechanisms to be uncovered.
   BoatDeck(plates[8].transform,teak);
   var keel=plates[9].transform;BoatFin("Navy Keel",keel,new[]{new Vector2(-.43f,-.68f),new Vector2(-.43f,.72f),new Vector2(-1.55f,.52f),new Vector2(-1.55f,-.28f)},.085f,navy);
   var bulb=Shape("Weighted Keel Bulb",PrimitiveType.Capsule,keel,new Vector3(0,-1.63f,.05f),new Vector3(.35f,.70f,.35f),brass);bulb.localRotation=Quaternion.Euler(90,0,0);
   var rudder=plates[10].transform;BoatFin("Navy Rudder",rudder,new[]{new Vector2(.22f,2.83f),new Vector2(-.15f,2.96f),new Vector2(-1.0f,3.20f),new Vector2(-1.10f,2.82f)},.085f,navy);
   KitRod("Rudder Stock",rudder,new Vector3(0,-.15f,2.85f),new Vector3(0,.43f,2.85f),.14f,chrome);
   KitRod("Teak Tiller",rudder,new Vector3(0,.43f,2.85f),new Vector3(0,.50f,1.75f),.15f,teak);
   RoundedBody("Cabin Wiring Board",plates[11].transform,new Vector3(0,.12f,.65f),new Vector3(1.06f,.10f,.91f),.04f,circuit);
   foreach(float x in new[]{-.26f,.26f})RoundedBody("Cabin Terminal",plates[11].transform,new Vector3(x,.20f,.65f),new Vector3(.16f,.10f,.38f),.025f,brass);
   RoundedBody("Bilge Pump Bed",plates[12].transform,new Vector3(0,-.17f,-1.65f),new Vector3(.90f,.10f,.76f),.045f,chrome);
   Shape("Bilge Pump Motor",PrimitiveType.Cylinder,plates[12].transform,new Vector3(0,-.03f,-1.65f),new Vector3(.20f,.11f,.20f),navy);
   foreach(float x in new[]{-.95f,.95f}){
    var p=plates[13].transform;RoundedBody("Teak Cleat Bed",p,new Vector3(x,.36f,-.65f),new Vector3(.50f,.12f,.33f),.04f,teak);
    KitRod("Brass Cleat",p,new Vector3(x-.18f,.54f,-.65f),new Vector3(x+.18f,.54f,-.65f),.08f,brass);
    KitRod("Cleat Stem",p,new Vector3(x,.40f,-.65f),new Vector3(x,.54f,-.65f),.08f,brass);
   }
   var fittings=plates[13].transform;RoundedBody("Helm Binnacle",fittings,new Vector3(.65f,.61f,2.07f),new Vector3(.51f,.39f,.20f),.07f,navy);
   KitTube("Brass Helm Wheel",fittings,new Vector3(.65f,.91f,2.17f),Vector3.forward,.24f,.205f,.05f,brass);
   for(int k=0;k<6;k++){float a=k*60*Mathf.Deg2Rad;KitRod("Helm Spoke",fittings,new Vector3(.65f,.91f,2.17f),new Vector3(.65f+Mathf.Sin(a)*.24f,.91f+Mathf.Cos(a)*.24f,2.17f),.025f,brass,true);}
   RoundedBody("Transom Nameplate",fittings,new Vector3(0,.20f,2.67f),new Vector3(.70f,.18f,.04f),.025f,brass);
   ArcadeText("L U N Y X",fittings,new Vector3(0,.20f,2.70f),Quaternion.Euler(0,180,0),.026f,navy.color);
   var rigs=plates[14].transform;
   foreach(float z in new[]{-.25f,1.25f})foreach(float side in new[]{-1f,1f}){
    float x=side*BoatWidth(z);RoundedBody("Chrome Chainplate",rigs,new Vector3(x,.35f,z),new Vector3(.13f,.40f,.29f),.035f,chrome);
    KitRod("Side Shroud",rigs,new Vector3(x,.56f,z),new Vector3(0,3.60f,-.20f),.024f,rope);
   }
   RoundedBody("Forestay Anchor",rigs,new Vector3(0,.40f,-2.80f),new Vector3(.31f,.30f,.22f),.05f,chrome);
   KitRod("Forestay",rigs,new Vector3(0,.60f,-2.80f),new Vector3(0,3.60f,-.20f),.024f,rope);
   KitRod("Teak Bowsprit",rigs,new Vector3(0,.47f,-2.45f),new Vector3(0,.65f,-3.20f),.10f,teak);
   RoundedBody("Backstay Anchor",rigs,new Vector3(0,.62f,2.66f),new Vector3(.30f,.30f,.22f),.045f,chrome);
   KitRod("Backstay",rigs,new Vector3(0,.77f,2.66f),new Vector3(0,3.60f,-.20f),.024f,rope);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=BoatSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==4||f==5?Vector3.left:f==8?Vector3.down:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-10,-48,0);
  }
  private static Vector3 BoatSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f==0)return new Vector3(-.60f+(n%4)*.40f,.99f,.20f+(n/4)*.45f);
   if(f==1)return new Vector3(-.42f+(n%4)*.28f,.56f,-2.05f+(n/4)*.40f);
   if(f==2)return new Vector3(-.48f+(n%4)*.32f,.46f,.23f+(n/4)*.40f);
   if(f==3)return new Vector3(-.42f+(n%4)*.28f,.15f,-1.96f+(n/4)*.31f);
   if(f==4||f==5){normal=Vector3.left;var p=BoatSailPoint(f,n);return new Vector3(-.12f,p.x,p.y);}
   if(f==6){normal=Vector3.back;float y=new[]{1.12f,2.18f,3.36f}[n/3];return new Vector3(n%3==0?-.16f:n%3==1?.16f:0,y+(n%3==2?.18f:-.14f),-.42f);}
   if(f==7){if(n==5){normal=Vector3.right;return new Vector3(1.02f,.47f,1.80f);}return new Vector3(n==7?-.25f:(n%3-1)*.83f,.65f,1.48f+(n/3)*.44f);}
   if(f==8){if(n<6){float z=new[]{-1.90f,-.45f,1.20f}[n%3];normal=n<3?Vector3.left:Vector3.right;return new Vector3((n<3?-1:1)*(BoatWidth(z)+.05f),.02f,z);}normal=Vector3.forward;return new Vector3(-.40f+(n-6)*.4f,-.04f,2.74f);}
   if(f==9){if(n<6){normal=n<3?Vector3.left:Vector3.right;return new Vector3(n<3?-.13f:.13f,new[]{-.85f,-1.18f,-1.48f}[n%3],new[]{-.33f,.03f,.40f}[n%3]);}normal=Vector3.down;return new Vector3(0,-1.87f,-.40f+(n-6)*.45f);}
   if(f==10){if(n<8){normal=n<4?Vector3.left:Vector3.right;return new Vector3(n<4?-.13f:.13f,.10f+(n%4)*-.30f,new[]{2.87f,2.93f,3.0f,3.0f}[n%4]);}return new Vector3(0,.60f,2.35f);}
   if(f==11)return new Vector3(-.40f+(n%3)*.40f,.23f,n<3?.40f:.85f);
   if(f==12)return new Vector3(-.30f+(n%3)*.30f,-.05f,n<3?-1.84f:-1.46f);
   if(f==13){if(n<4)return new Vector3((n<2?-.95f:.95f)+(n%2==0?-.15f:.15f),.46f,-.65f);normal=Vector3.back;return new Vector3(n==4?.49f:.81f,.59f,1.92f);}
   if(n<4){float z=n<2?-.25f:1.25f;normal=n%2==0?Vector3.left:Vector3.right;return new Vector3((n%2==0?-1:1)*(BoatWidth(z)+.11f),.32f,z);}normal=n==4?Vector3.back:Vector3.forward;return new Vector3(0,n==4?.38f:.62f,n==4?-2.98f:2.84f);
  }
  private static Vector2 BoatSailPoint(int f,int n){
   var a=f==4?new Vector2(3.72f,-.16f):new Vector2(3.10f,-.25f);var b=f==4?new Vector2(1.15f,-.12f):new Vector2(.72f,-2.61f);var c=f==4?new Vector2(1.15f,1.74f):new Vector2(1.07f,-.30f);
   var weights=new[]{new Vector2(.76f,.12f),new Vector2(.60f,.20f),new Vector2(.44f,.30f),new Vector2(.29f,.53f),new Vector2(.13f,.73f),new Vector2(.13f,.54f),new Vector2(.13f,.32f),new Vector2(.13f,.12f),new Vector2(.34f,.12f)};
   return a*weights[n].x+b*weights[n].y+c*(1-weights[n].x-weights[n].y);
  }
  private void SailCloth(Transform parent,Vector2 a,Vector2 b,Vector2 c,Material canvas,Material trim){
   const int steps=18;var vertices=new List<Vector3>();var tris=new List<int>();var index=new int[steps+1,steps+1];
   for(int i=0;i<=steps;i++)for(int j=0;j<=steps-i;j++){float u=i/(float)steps,v=j/(float)steps,w=1-u-v;var p=a*u+b*v+c*w;index[i,j]=vertices.Count;vertices.Add(new Vector3(-.065f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*v)*Mathf.Sin(Mathf.PI*w),p.x,p.y));}
   for(int i=0;i<steps;i++)for(int j=0;j<steps-i;j++){int x=index[i,j],y=index[i+1,j],z=index[i,j+1];tris.AddRange(new[]{x,y,z});if(j<steps-i-1){int q=index[i+1,j+1];tris.AddRange(new[]{y,q,z});}}
   int frontCount=vertices.Count;var front=tris.ToArray();vertices.AddRange(vertices.ToArray());for(int k=0;k<front.Length;k+=3)tris.AddRange(new[]{front[k]+frontCount,front[k+2]+frontCount,front[k+1]+frontCount});
   PianoMesh("Billowed Canvas Sail",parent,vertices,tris,canvas);
   foreach(var edge in new[]{new[]{a,b},new[]{b,c},new[]{c,a}})KitRod("Canvas Bound Edge",parent,new Vector3(0,edge[0].x,edge[0].y),new Vector3(0,edge[1].x,edge[1].y),.030f,trim);
   for(int k=0;k<3;k++){float t=.25f+k*.21f;Vector2 p=Vector2.Lerp(a,b,t),q=Vector2.Lerp(a,c,t);KitRod("Sail Batten",parent,new Vector3(-.02f,p.x,p.y),new Vector3(-.02f,q.x,q.y),.020f,trim,true);}
  }
  private static readonly float[] BoatZ={-2.80f,-2.45f,-1.80f,-.80f,.30f,1.40f,2.30f,2.65f};
  private static readonly float[] BoatWidths={.025f,.55f,.95f,1.18f,1.20f,1.10f,.90f,.70f};
  private static readonly float[] BoatDepths={.25f,.50f,.70f,.82f,.82f,.70f,.53f,.43f};
  private static float BoatWidth(float z)=>BoatProfile(z,BoatWidths);
  private static float BoatProfile(float z,float[] values){for(int i=1;i<BoatZ.Length;i++)if(z<=BoatZ[i])return Mathf.Lerp(values[i-1],values[i],Mathf.InverseLerp(BoatZ[i-1],BoatZ[i],z));return values[values.Length-1];}
  private void SailHull(Transform parent,Material navy,Material white,Material teak){
   const int slices=100;var cross=new[]{new Vector2(-1,0),new Vector2(-1,-.18f),new Vector2(-.87f,-.62f),new Vector2(-.50f,-.93f),new Vector2(0,-1),new Vector2(.50f,-.93f),new Vector2(.87f,-.62f),new Vector2(1,-.18f),new Vector2(1,0)};int stride=cross.Length,offset=(slices+1)*stride;
   var vertices=new List<Vector3>();var tris=new List<int>();
   for(int side=0;side<2;side++)for(int i=0;i<=slices;i++){float z=Mathf.Lerp(-2.8f,2.65f,i/(float)slices),w=BoatWidth(z),d=BoatProfile(z,BoatDepths);foreach(var p in cross)vertices.Add(new Vector3(p.x*Mathf.Max(.012f,w-(side==1?.07f:0)),.32f+p.y*(d-(side==1?.07f:0)),z));}
   for(int side=0;side<2;side++)for(int i=0;i<slices;i++)for(int j=0;j<stride-1;j++){int a=side*offset+i*stride+j,b=a+stride;tris.AddRange(side==0?new[]{a,a+1,b,a+1,b+1,b}:new[]{a,b,a+1,a+1,b,b+1});}
   for(int i=0;i<slices;i++)foreach(int j in new[]{0,stride-1}){int a=i*stride+j,b=a+stride;tris.AddRange(j==0?new[]{a,a+offset,b,b,a+offset,b+offset}:new[]{a,b,a+offset,b,b+offset,a+offset});}
   foreach(int i in new[]{0,slices})for(int j=0;j<stride-1;j++){int a=i*stride+j,b=a+offset;tris.AddRange(i==0?new[]{a,a+1,b,a+1,b+1,b}:new[]{a,b,a+1,a+1,b,b+1});}PianoMesh("Navy Hollow Hull",parent,vertices,tris,navy);
   var transom=new List<Vector3>();var transomTris=new List<int>();foreach(float zFace in new[]{2.645f,2.69f}){int start=transom.Count;transom.Add(new Vector3(0,.17f,zFace));foreach(var p in cross)transom.Add(new Vector3(p.x*.70f,.32f+p.y*.43f,zFace));for(int j=0;j<cross.Length;j++){int a=start+1+j,b=start+1+(j+1)%cross.Length;transomTris.AddRange(zFace>2.66f?new[]{start,a,b}:new[]{start,b,a});}}PianoMesh("Navy Transom",parent,transom,transomTris,navy);
   foreach(float side in new[]{-1f,1f}){vertices=new List<Vector3>();tris=new List<int>();for(int i=0;i<=slices;i++){float z=Mathf.Lerp(-2.78f,2.64f,i/(float)slices),d=BoatProfile(z,BoatDepths);foreach(float t in new[]{.04f,.16f})vertices.Add(new Vector3(side*(BoatWidth(z)+.004f),.32f-d*t,z));if(i<slices){int k=i*2;tris.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3,k,k+1,k+2,k+1,k+3,k+2});}}PianoMesh("Ivory Hull Stripe",parent,vertices,tris,white);}
  }
  private void BoatDeck(Transform parent,Material teak){
   var xs=new[]{-1.14f,-1f,-.85f,-.70f,-.68f,-.57f,-.4f,-.2f,0,.2f,.4f,.57f,.68f,.70f,.85f,1f,1.14f};var zs=new[]{-2.70f,-2.5f,-2.2f,-2f,-1.8f,-1.6f,-1.4f,-1.05f,-.75f,-.5f,-.1f,0,.3f,.6f,.9f,1.3f,1.6f,1.9f,2.2f,2.5f,2.65f};var vertices=new List<Vector3>();var tris=new List<int>();
   for(int i=0;i<xs.Length-1;i++)for(int j=0;j<zs.Length-1;j++){float x=(xs[i]+xs[i+1])*.5f,z=(zs[j]+zs[j+1])*.5f;if(Mathf.Abs(x)<.68f&&z>-.1f&&z<1.3f||Mathf.Abs(x)<.57f&&z>-2.2f&&z<-1.05f)continue;if(Mathf.Max(Mathf.Abs(xs[i]),Mathf.Abs(xs[i+1]))>Mathf.Min(BoatWidth(zs[j]),BoatWidth(zs[j+1]))-.03f)continue;int k=vertices.Count;vertices.AddRange(new[]{new Vector3(xs[i],.32f,zs[j]),new Vector3(xs[i+1],.32f,zs[j]),new Vector3(xs[i],.32f,zs[j+1]),new Vector3(xs[i+1],.32f,zs[j+1])});tris.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});}PianoMesh("Teak Deck With Open Wells",parent,vertices,tris,teak);
  }
  private void BoatFin(string name,Transform parent,Vector2[] yz,float halfWidth,Material material){var vertices=new List<Vector3>();foreach(float x in new[]{-halfWidth,halfWidth})foreach(var p in yz)vertices.Add(new Vector3(x,p.x,p.y));var tris=new List<int>();for(int i=1;i<yz.Length-1;i++)tris.AddRange(new[]{0,i+1,i,yz.Length,yz.Length+i,yz.Length+i+1});for(int i=0;i<yz.Length;i++){int j=(i+1)%yz.Length;tris.AddRange(new[]{i,j,i+yz.Length,j,j+yz.Length,i+yz.Length});}PianoMesh(name,parent,vertices,tris,material);}
 }
}
