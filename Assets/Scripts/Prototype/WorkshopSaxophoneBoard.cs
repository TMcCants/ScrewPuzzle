using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  private static readonly float[] SaxKeyY={2.05f,1.25f,.45f,-.40f,-1.20f,-2.00f};
  protected void BuildSaxophone(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Alto Saxophone").transform;var r=new WorkshopSaxophoneRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var gold=ArcadeFinish(new Color(.95f,.68f,.20f),.34f,.60f);var trim=ArcadeFinish(new Color(.98f,.78f,.31f),.48f,.70f);
   var brass=ArcadeFinish(new Color(.58f,.33f,.085f),.45f,.50f);var chrome=ArcadeFinish(new Color(.76f,.82f,.84f),.65f,.76f);
   var ivory=ArcadeFinish(new Color(.98f,.95f,.83f),.02f,.43f);var black=Material(new Color(.022f,.023f,.026f));
   // Pads and cups, not cages: removing a cup reveals its hinge bank and linkage.
   foreach(int f in new[]{0,1,2,3})for(int k=0;k<3;k++){
    var center=new Vector3(-.55f,SaxKeyY[(f%2)*3+k],f<2?-.70f:-.49f);var p=plates[f].transform;
    KitTube(f<2?"Gold Key Cup":"Key Hinge Bank",p,center,Vector3.back,f<2?.365f:.33f,0,f<2?.13f:.10f,f<2?gold:brass);
    if(f<2){KitTube("Key Cup Rolled Edge",p,center+Vector3.back*.065f,Vector3.back,.37f,.325f,.045f,trim);KitTube("Pearl Finger Touch",p,center+Vector3.back*.095f,Vector3.back,.145f,0,.045f,ivory);}
    else {KitRod("Key Hinge Arm",p,center+new Vector3(.20f,0,.045f),center+new Vector3(.43f,.11f,.045f),.09f,chrome);}
   }
   // Continuous tapered tube with real tone holes under the key banks.
   var bodyPoints=new List<Vector3>();var bodyRadii=new List<float>();
   for(int i=0;i<=96;i++){float y=Mathf.Lerp(-2.13f,2.50f,i/96f);bodyPoints.Add(new Vector3(-.55f,y,0));bodyRadii.Add(SaxBodyRadius(y));}
   SaxTube("Tapered Sax Body",plates[5].transform,bodyPoints.ToArray(),bodyRadii.ToArray(),.065f,gold,true);
   foreach(float y in new[]{-2.09f,2.45f})KitTube("Body Ferrule",plates[5].transform,new Vector3(-.55f,y,0),Vector3.up,SaxBodyRadius(y)+.026f,SaxBodyRadius(y)-.015f,.12f,trim);
   foreach(int f in new[]{8,9})for(int k=0;k<3;k++){
    var center=new Vector3(-.55f,SaxKeyY[(f-8)*3+k],-.18f);var p=plates[f].transform;
    KitTube("Linkage Mounting Plate",p,center,Vector3.back,.28f,0,.075f,chrome);
    KitRod("Gold Key Lever",p,center+new Vector3(-.12f,-.18f,.055f),center+new Vector3(.16f,.17f,.055f),.065f,trim);
    KitRod("Needle Spring",p,center+new Vector3(.08f,-.19f,.075f),center+new Vector3(-.12f,.17f,.075f),.025f,black,true);
   }
   var bow=new List<Vector3>();var bowR=new List<float>();
   for(int i=0;i<=48;i++){float a=(180f+i*180f/48)*Mathf.Deg2Rad;bow.Add(new Vector3(.40f+.95f*Mathf.Cos(a),-2.13f+.95f*Mathf.Sin(a),0));bowR.Add(.45f);}
   SaxTube("Sweeping U Bow",plates[7].transform,bow.ToArray(),bowR.ToArray(),.065f,gold);
   var bell=new List<Vector3>();var bellR=new List<float>();
   for(int i=0;i<=32;i++){float t=i/32f;bell.Add(SaxBellCenter(t));bellR.Add(SaxBellRadius(t));}
   SaxTube("Open Flared Bell",plates[4].transform,bell.ToArray(),bellR.ToArray(),.065f,gold);
   var lip=SaxBellCenter(1);var axis=(SaxBellCenter(1)-SaxBellCenter(.98f)).normalized;
   KitTube("Rolled Bell Lip",plates[4].transform,lip,axis,1.00f,.91f,.09f,trim);
   // Engraving sits on the front of the bell, clear of the colored heads.
   ArcadeText("L U N Y X",plates[4].transform,SaxBellCenter(.62f)+new Vector3(0,.02f,-SaxBellRadius(.62f)-.025f),Quaternion.identity,.029f,brass.color);
   var neck=new[]{new Vector3(-.55f,2.48f,0),new Vector3(-.55f,2.72f,0),new Vector3(-.67f,3.02f,0),new Vector3(-.92f,3.27f,0),new Vector3(-1.25f,3.37f,0),new Vector3(-1.60f,3.30f,0),new Vector3(-1.88f,3.10f,0)};
   SaxTube("Curved Sax Neck",plates[6].transform,neck,new[]{.30f,.29f,.275f,.255f,.235f,.215f,.19f},.055f,gold);
   KitRod("Black Mouthpiece",plates[6].transform,new Vector3(-1.82f,3.14f,0),new Vector3(-2.38f,2.79f,0),.35f,black);
   KitRod("Ivory Reed",plates[6].transform,new Vector3(-1.93f,3.04f,-.17f),new Vector3(-2.42f,2.73f,-.17f),.055f,ivory,true);
   KitRod("Mouthpiece Ligature",plates[6].transform,new Vector3(-1.95f,3.06f,-.01f),new Vector3(-2.04f,3.00f,-.01f),.405f,trim);
   RoundedBody("Neck Octave Saddle",plates[6].transform,new Vector3(-.55f,2.24f,.60f),new Vector3(.80f,1.06f,.13f),.08f,gold);
   RoundedBody("Octave Mechanism",plates[10].transform,new Vector3(-.55f,2.24f,.36f),new Vector3(.69f,1.02f,.11f),.06f,chrome);
   KitRod("Octave Lever",plates[10].transform,new Vector3(-.55f,1.84f,.43f),new Vector3(-.55f,2.68f,.43f),.08f,trim);
   RoundedBody("Bell Brace Bed",plates[11].transform,new Vector3(.48f,-.66f,.12f),new Vector3(.98f,.68f,.12f),.07f,brass);
   KitRod("Bell Body Brace",plates[11].transform,new Vector3(-.16f,-.66f,.24f),new Vector3(1.18f,-.66f,.24f),.13f,gold);
   for(int k=0;k<3;k++){
    var center=new Vector3(-1.41f,.62f+k*.65f,-.08f);var p=plates[12].transform;
    RoundedBody("Palm Key Touch",p,center,new Vector3(.65f,.29f,.13f),.12f,gold);
    KitRod("Palm Key Arm",p,center+Vector3.forward*.1f,new Vector3(-.86f,center.y+.15f,.06f),.075f,chrome);
    Shape("Pearl Palm Touch",PrimitiveType.Sphere,p,center+Vector3.back*.10f,new Vector3(.18f,.16f,.06f),ivory).GetComponent<Collider>().enabled=false;
   }
   RoundedBody("Bow Spring Bed",plates[13].transform,new Vector3(.40f,-2.80f,.11f),new Vector3(1.30f,.55f,.11f),.07f,chrome);
   for(int k=0;k<4;k++)KitRod("Bow Return Spring",plates[13].transform,new Vector3(-.03f+k*.28f,-2.94f,.18f),new Vector3(.08f+k*.28f,-2.65f,.18f),.03f,black,true);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=SaxSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==5||f==6||f==10?Vector3.forward:Vector3.back);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-8,-18,0);
  }
  private static float SaxBodyRadius(float y)=>Mathf.Lerp(.49f,.30f,Mathf.InverseLerp(-2.13f,2.50f,y));
  private static Vector3 SaxBellCenter(float t)=>new Vector3(1.35f-.12f*t,-2.13f+2.32f*t,-.40f*t*t);
  private static float SaxBellRadius(float t)=>.45f+.49f*Mathf.Pow(t,2.5f);
  private static Vector3 SaxSocket(int f,int n,out Vector3 normal){
   normal=Vector3.back;
   if(f<4||f==8||f==9){int bank=f<4?f%2:f-8;int per=f<2||f>=8?3:4;float a=(n%per*360f/per+(f<2?18f:f<4?45f:27f))*Mathf.Deg2Rad;float radius=f<2?.265f:f<4?.245f:.205f;return new Vector3(-.55f+Mathf.Sin(a)*radius,SaxKeyY[bank*3+n/per]+Mathf.Cos(a)*radius,f<2?-.80f:f<4?-.56f:-.24f);}
   if(f==4){float t=new[]{.20f,.48f,.78f}[n/4];var p=SaxBellCenter(t);normal=n%4<2?Vector3.back:Vector3.forward;float x=n%2==0?-.27f:.27f;return p+new Vector3(x,(n%2)*.04f,(n%4<2?-1:1)*Mathf.Sqrt(SaxBellRadius(t)*SaxBellRadius(t)-x*x));}
   if(f==5){if(n<6){normal=Vector3.forward;float y=-1.76f+n*.79f;return new Vector3(-.55f,y,SaxBodyRadius(y)+.03f);}float h=-1.33f+(n%3)*1.50f;normal=n<9?Vector3.left:Vector3.right;return new Vector3(-.55f+(n<9?-1:1)*(SaxBodyRadius(h)+.04f),h,.035f);}
   if(f==6){if(n<6){var p=new[]{new Vector3(-.55f,2.65f,0),new Vector3(-.66f,2.98f,0),new Vector3(-.95f,3.27f,0),new Vector3(-1.29f,3.36f,0),new Vector3(-1.62f,3.28f,0),new Vector3(-1.995f,3.03f,0)}[n];return p+Vector3.back*(n<2?.31f:n<4?.27f:n==4?.23f:.23f);}normal=Vector3.forward;return new Vector3(-.82f+(n-6)*.27f,2.24f+(n%2==0?-.32f:.32f),.70f);}
   if(f==7){float a=(n<5?200f+n*32f:214f+(n-5)*36f)*Mathf.Deg2Rad;normal=n<5?Vector3.back:Vector3.forward;return new Vector3(.40f+.95f*Mathf.Cos(a),-2.13f+.95f*Mathf.Sin(a),n<5?-.48f:.48f);}
   if(f==10){normal=Vector3.forward;return new Vector3(-.55f+(n%2==0?-.22f:.22f),1.90f+(n/2)*.34f+(n%2)*.025f,.45f);}
   if(f==11)return new Vector3(.16f+(n%3)*.32f,n<3?-.86f:-.47f,.02f);
   if(f==12)return new Vector3(n%2==0?-1.63f:-1.20f,.62f+(n/2)*.65f+(n%2)*.02f,-.17f);
   return new Vector3(-.03f+(n%3)*.43f,n<3?-2.96f:-2.64f,.02f);
  }
  private void SaxTube(string name,Transform parent,Vector3[] points,float[] radii,float thickness,Material material,bool toneHoles=false){
   const int sides=48;int stride=sides+1,offset=points.Length*stride;var vertices=new List<Vector3>();var triangles=new List<int>();
   for(int layer=0;layer<2;layer++)for(int i=0;i<points.Length;i++){
    var tangent=(points[Mathf.Min(i+1,points.Length-1)]-points[Mathf.Max(0,i-1)]).normalized;var across=Vector3.Cross(tangent,Vector3.forward).normalized;var depth=Vector3.Cross(across,tangent).normalized;
    for(int j=0;j<=sides;j++){float a=j*Mathf.PI*2/sides;vertices.Add(points[i]+(depth*Mathf.Cos(a)+across*Mathf.Sin(a))*(radii[i]-(layer==0?0:thickness)));}
   }
   for(int layer=0;layer<2;layer++)for(int i=0;i<points.Length-1;i++)for(int j=0;j<sides;j++){
    float a=(j+.5f)*Mathf.PI*2/sides,midY=(points[i].y+points[i+1].y)*.5f,x=Mathf.Sin(a)*(radii[i]+radii[i+1])*.5f;bool hole=false;
    if(toneHoles&&Mathf.Cos(a)<0)foreach(float y in SaxKeyY)if((midY-y)*(midY-y)+x*x<.30f*.30f){hole=true;break;}if(hole)continue;
    int k=layer*offset+i*stride+j,b=k+stride;triangles.AddRange(layer==0?new[]{k,k+1,b,k+1,b+1,b}:new[]{k,b,k+1,k+1,b,b+1});
   }
   foreach(int i in new[]{0,points.Length-1})for(int j=0;j<sides;j++){int a=i*stride+j,b=a+offset;triangles.AddRange(i==0?new[]{a,b,a+1,a+1,b,b+1}:new[]{a,a+1,b,a+1,b+1,b});}
   var mesh=new Mesh{name=name+" Hollow Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
  }
 }
}
