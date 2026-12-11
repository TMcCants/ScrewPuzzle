using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildAccordion(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates) {
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Accordion").transform;var r=new WorkshopAccordionRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var teal=ArcadeFinish(new Color(.025f,.48f,.49f),.22f,.68f);var ivory=ArcadeFinish(new Color(.98f,.94f,.81f),.02f,.4f);
   var chrome=ArcadeFinish(new Color(.78f,.86f,.87f),.60f,.78f);var black=Material(new Color(.022f,.028f,.031f));
   var fold=Material(new Color(.13f,.22f,.23f));var burgundy=Material(new Color(.32f,.065f,.09f));var brass=ArcadeFinish(new Color(.73f,.49f,.17f),.45f,.6f);var wood=Material(new Color(.43f,.22f,.095f));
   // Separate end grilles expose genuine reed blocks and valve beds.
   RoundedBody("Treble Chrome Grille",plates[0].transform,new Vector3(-1.95f,0,-.88f),new Vector3(1.02f,3.36f,.15f),.1f,chrome);
   RoundedBody("Treble Enamel Inlay",plates[0].transform,new Vector3(-1.95f,0,-.97f),new Vector3(.72f,3.04f,.035f),.05f,teal);
   for(int i=0;i<9;i++)for(int j=0;j<2;j++){
    var slot=RoundedBody("Treble Sound Slot",plates[0].transform,new Vector3(-1.95f+(j==0?-.17f:.17f),-1.14f+i*.285f,-1.0f),new Vector3(.10f,.19f,.025f),.035f,black);slot.GetComponent<Collider>().enabled=false;
   }
   RoundedBody("Bass Chrome Grille",plates[1].transform,new Vector3(2.25f,0,.88f),new Vector3(1.74f,3.36f,.15f),.12f,chrome);
   RoundedBody("Bass Enamel Inlay",plates[1].transform,new Vector3(2.25f,0,.97f),new Vector3(1.47f,3.04f,.035f),.08f,teal);
   for(int y=0;y<7;y++)for(int x=0;x<5;x++){var hole=Shape("Bass Sound Perforation",PrimitiveType.Sphere,plates[1].transform,new Vector3(1.70f+x*.27f,-1.0f+y*.33f,1.0f),new Vector3(.09f,.09f,.025f),black);hole.GetComponent<Collider>().enabled=false;}
   RoundedBody("Piano Keyboard Bed",plates[2].transform,new Vector3(-2.96f,0,-.89f),new Vector3(.76f,3.43f,.19f),.09f,black);
   for(int i=0;i<18;i++){
    float y=-1.48f+i*.174f;RoundedBody("Ivory Piano Key",plates[2].transform,new Vector3(-2.96f,y,-1.01f),new Vector3(.59f,.159f,.12f),.018f,ivory);
    if(i%7!=2&&i%7!=6)RoundedBody("Ebony Piano Key",plates[2].transform,new Vector3(-2.77f,y+.085f,-1.1f),new Vector3(.29f,.085f,.11f),.018f,black);
   }
   foreach(float x in new[]{-3.29f,-2.63f})RoundedBody("Keyboard Chrome Rail",plates[2].transform,new Vector3(x,0,-1.04f),new Vector3(.13f,3.37f,.12f),.04f,chrome);
   RoundedBody("Bass Button Board",plates[3].transform,new Vector3(2.25f,0,-.90f),new Vector3(1.74f,3.36f,.16f),.12f,teal);
   for(int y=0;y<10;y++)for(int x=0;x<4;x++){
    var button=Shape("Pearl Bass Button",PrimitiveType.Sphere,plates[3].transform,new Vector3(1.91f+x*.23f,-1.26f+y*.28f+(x%2)*.07f,-1.04f),new Vector3(.14f,.14f,.11f),ivory);
    button.GetComponent<Collider>().enabled=false;
   }
   // Hollow end frames have backs and edge walls, not invisible blocking slabs.
   foreach(int f in new[]{4,5}){
    float x=f==4?-2.43f:2.25f;float w=f==4?1.88f:1.84f;var p=plates[f].transform;
    RoundedBody("Pearlescent End Back",p,new Vector3(x,0,f==4?.73f:-.73f),new Vector3(w,3.43f,.15f),.11f,teal);
    foreach(float y in new[]{-1.68f,1.68f})RoundedBody("End Top and Bottom",p,new Vector3(x,y,0),new Vector3(w,.18f,1.48f),.07f,teal);
    foreach(float edge in new[]{x-w*.5f,x+w*.5f})RoundedBody("End Sidewall",p,new Vector3(edge,0,0),new Vector3(.14f,3.34f,1.48f),.07f,teal);
    foreach(float z in new[]{-.77f,.77f})foreach(float y in new[]{-1.55f,1.55f})RoundedBody("End Chrome Trim",p,new Vector3(x,y,z),new Vector3(w,.055f,.045f),.022f,chrome);
    RoundedBody("Strap Upper Anchor",p,new Vector3(x,1.78f,.23f),new Vector3(.50f,.10f,.28f),.04f,chrome);
    RoundedBody("Rubber Rest Foot",p,new Vector3(x,-1.83f,.15f),new Vector3(.69f,.18f,.56f),.07f,black);
   }
   // Each visible fold belongs to a removable front or rear bellows section.
   foreach(int f in new[]{6,7}){
    float z=f==6?-.67f:.67f;var p=plates[f].transform;
    RoundedBody("Bellows Cloth",p,new Vector3(-.08f,0,z),new Vector3(2.64f,3.24f,.13f),.03f,fold);
    for(int i=0;i<13;i++){
     float x=-1.31f+i*.205f;RoundedBody("Wine Bellows Pleat",p,new Vector3(x,0,z+(f==6?-.10f:.10f)),new Vector3(.09f,3.20f,.16f),.035f,burgundy);
     foreach(float y in new[]{-1.59f,1.59f})RoundedBody("Bellows Corner Binding",p,new Vector3(x,y,z+(f==6?-.12f:.12f)),new Vector3(.10f,.12f,.10f),.03f,ivory);
    }
    foreach(float y in new[]{-1.34f,1.34f})RoundedBody("Bellows Fastening Tape",p,new Vector3(-.08f,y,z+(f==6?-.22f:.22f)),new Vector3(2.61f,.15f,.10f),.03f,black);
   }
   foreach(int f in new[]{8,9}){
    float x=f==8?-1.95f:2.25f,z=f==8?-.42f:.42f;var p=plates[f].transform;
    RoundedBody("Maple Reed Block",p,new Vector3(x,0,z),new Vector3(f==8?.95f:1.5f,2.99f,.13f),.04f,wood);
    for(int i=0;i<10;i++){
     float y=-1.24f+i*.27f;RoundedBody("Brass Reed Tongue",p,new Vector3(x,y,z+(f==8?-.09f:.09f)),new Vector3(f==8?.61f:1.12f,.09f,.035f),.015f,brass);
    }
   }
   foreach(int f in new[]{10,11}){
    float x=f==10?-1.95f:2.25f,z=f==10?-.08f:.08f;var p=plates[f].transform;
    RoundedBody("Valve Bed",p,new Vector3(x,0,z),new Vector3(f==10?.95f:1.50f,2.99f,.10f),.04f,chrome);
    for(int n=0;n<7;n++)RoundedBody("Leather Valve Flap",p,new Vector3(x,-1.16f+n*.37f,z+(f==10?-.07f:.07f)),new Vector3(f==10?.51f:.87f,.16f,.025f),.02f,black);
   }
   var frame=plates[12].transform;
   foreach(float y in new[]{-1.56f,1.56f}){
    RoundedBody("Bellows Inner Frame",frame,new Vector3(-.08f,y,0),new Vector3(2.64f,.17f,1.16f),.035f,black);
    for(int i=0;i<13;i++)RoundedBody("Upper Lower Bellows Pleat",frame,new Vector3(-1.31f+i*.205f,y,0),new Vector3(.08f,.21f,1.13f),.025f,burgundy);
   }
   RoundedBody("Bellows Inner Front Rail",frame,new Vector3(-.08f,0,-.25f),new Vector3(2.50f,2.60f,.08f),.035f,wood);
   RoundedBody("Air Release Valve",plates[13].transform,new Vector3(-.08f,0,.25f),new Vector3(2.47f,2.59f,.10f),.04f,brass);
   for(int i=0;i<5;i++)RoundedBody("Air Valve Leather Pallet",plates[13].transform,new Vector3(-.91f+i*.42f,0,.32f),new Vector3(.19f,1.73f,.035f),.04f,black);
   ArcadeText("L U N Y X",plates[1].transform,new Vector3(2.25f,1.14f,1.015f),Quaternion.Euler(0,180,0),.035f,ivory.color);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){
    if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;
   }
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){
    var heads=new Radio3DScrew[r.Counts[f]];
    for(int n=0;n<heads.Length;n++){
     Vector3 normal;var pos=AccordionSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
     foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}
     screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
    }
    plates[f].Configure(heads,f==1||f==7||f==9||f==11||f==13?Vector3.forward:Vector3.back);
   }
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.85f;toy.localRotation=Quaternion.Euler(-12,-20,0);
  }
  private static Vector3 AccordionSocket(int f,int n,out Vector3 normal){
   normal=Vector3.back;
   if(f==0||f==1){if(f==1)normal=Vector3.forward;return new Vector3((f==0?-1.95f:2.25f)+(n%3-1)*(f==0?.34f:.55f),new[]{-1.35f,-.46f,.43f,1.32f}[n/3]+(n%3==1?.035f:-.015f),f==0?-.98f:1.0f);}
   if(f==2||f==3){return new Vector3(f==2?(n%2==0?-3.29f:-2.63f):(n%2==0?1.52f:2.98f),-1.40f+(n/2)*.56f+(n%2==0?.018f:-.018f),f==2?-1.12f:-1.0f);}
   if(f==4){if(n<9){normal=Vector3.forward;return new Vector3(-3.04f+(n%3)*.61f,-1.23f+(n/3)*1.22f+(n%3==1?.04f:0),.83f);}normal=Vector3.left;return new Vector3(-3.44f,-1.04f+(n-9)*1.04f,.18f+(n%2)*.12f);}
   if(f==5){if(n<9)return new Vector3(1.68f+(n%3)*.57f,-1.23f+(n/3)*1.22f+(n%3==1?.04f:0),-.82f);normal=Vector3.right;return new Vector3(3.26f,-1.04f+(n-9)*1.04f,.18f+(n%2)*.12f);}
   if(f==6||f==7){normal=f==6?Vector3.back:Vector3.forward;return new Vector3(-1.13f+(n%5)*.53f,(n<5?-1.34f:1.34f)+(n%2)*.012f,f==6?-.96f:.96f);}
   if(f==8||f==9){normal=f==8?Vector3.back:Vector3.forward;return new Vector3((f==8?-1.95f:2.25f)+(n%3-1)*(f==8?.34f:.50f),-1.05f+(n/3)*1.05f+(n%3==1?.055f:0),f==8?-.53f:.53f);}
   if(f==10||f==11){normal=f==10?Vector3.back:Vector3.forward;return new Vector3((f==10?-1.95f:2.25f)+(n%2==0?-.31f:.31f),-1.07f+(n/2)*1.07f+(n%2)*.04f,f==10?-.15f:.15f);}
   normal=f==12?Vector3.back:Vector3.forward;return new Vector3(-.94f+(n%3)*.86f,(n<3?-.94f:.94f)+(n%3)*.025f,f==12?-.31f:.34f);
  }
 }
}
