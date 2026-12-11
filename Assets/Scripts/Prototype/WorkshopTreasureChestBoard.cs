using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildTreasureChest(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Treasure Chest").transform;var recipe=new WorkshopTreasureChestRecipe();plates=new Radio3DPlate[recipe.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var wood=ArcadeFinish(new Color(.43f,.21f,.075f),.015f,.38f);var lightWood=Material(new Color(.62f,.34f,.13f));var grain=Material(new Color(.18f,.075f,.025f));
   var brass=ArcadeFinish(new Color(.70f,.49f,.20f),.38f,.56f);var gold=ArcadeFinish(new Color(.89f,.69f,.31f),.38f,.62f);
   var turquoise=ArcadeFinish(new Color(.025f,.49f,.49f),.18f,.68f);var dark=Material(new Color(.025f,.033f,.037f));var ivory=Material(new Color(.96f,.94f,.84f));
   ChestLid(plates[0].transform,wood,grain,gold);
   RoundedBody("Brass Front Lock Plate",plates[1].transform,new Vector3(0,.15f,-1.22f),new Vector3(1.50f,1.20f,.14f),.10f,brass);
   var eye=Shape("Dark Keyhole Eye",PrimitiveType.Cylinder,plates[1].transform,new Vector3(0,.25f,-1.305f),new Vector3(.19f,.012f,.19f),dark);eye.localRotation=Quaternion.Euler(90,0,0);
   RoundedBody("Keyhole Stem",plates[1].transform,new Vector3(0,.12f,-1.305f),new Vector3(.075f,.20f,.018f),.015f,dark);
   RoundedBody("Upper Compartment Floor",plates[2].transform,new Vector3(0,.78f,0),new Vector3(3.20f,.12f,1.80f),.055f,lightWood);
   RoundedBody("Lock Chamber Bed",plates[3].transform,new Vector3(0,.15f,-.75f),new Vector3(1.20f,1.10f,.10f),.045f,turquoise);
   KitTube("Lock Chamber Hub",plates[3].transform,new Vector3(0,.15f,-.83f),Vector3.forward,.10f,0,.07f,gold);
   // Genuine opening behind the lock plate; the chamber is exposed when the plate falls.
   foreach(float side in new[]{-1f,1f})RoundedBody("Front Wood Stile",plates[4].transform,new Vector3(side*1.225f,.175f,-1.06f),new Vector3(1.09f,1.65f,.17f),.055f,wood);
   RoundedBody("Front Lower Rail",plates[4].transform,new Vector3(0,-.535f,-1.06f),new Vector3(1.36f,.23f,.17f),.04f,wood);
   RoundedBody("Front Upper Rail",plates[4].transform,new Vector3(0,.90f,-1.06f),new Vector3(1.36f,.20f,.17f),.035f,wood);
   foreach(float x in new[]{-1.52f,1.52f})RoundedBody("Turquoise Front Inlay",plates[4].transform,new Vector3(x,.15f,-1.155f),new Vector3(.06f,.90f,.022f),.018f,turquoise);
   RoundedBody("Rear Wooden Panel",plates[5].transform,new Vector3(0,.175f,1.06f),new Vector3(3.54f,1.65f,.17f),.06f,wood);
   foreach(int f in new[]{6,7})RoundedBody("Side Wooden Panel",plates[f].transform,new Vector3(f==6?-1.70f:1.70f,.175f,0),new Vector3(.17f,1.65f,2.13f),.065f,wood);
   foreach(int f in new[]{4,5})foreach(float x in new[]{-1.65f,1.65f})RoundedBody("Vertical Brass Corner",plates[f].transform,new Vector3(x,.17f,f==4?-1.16f:1.16f),new Vector3(.12f,1.54f,.035f),.025f,brass);
   foreach(int f in new[]{6,7})foreach(float z in new[]{-.97f,.97f})RoundedBody("Side Brass Corner",plates[f].transform,new Vector3(f==6?-1.80f:1.80f,.17f,z),new Vector3(.035f,1.54f,.12f),.025f,brass);
   RoundedBody("Heavy Wooden Base",plates[8].transform,new Vector3(0,-.65f,0),new Vector3(3.70f,.18f,2.40f),.10f,wood);
   RoundedBody("Base Brass Lip",plates[8].transform,new Vector3(0,-.72f,0),new Vector3(3.76f,.075f,2.46f),.075f,brass);
   foreach(int f in new[]{9,10}){
    float side=f==9?-1:1;RoundedBody("Handle Backing",plates[f].transform,new Vector3(side*1.88f,.15f,0),new Vector3(.14f,.36f,1.15f),.055f,brass);
    KitTube("Brass Ring Handle",plates[f].transform,new Vector3(side*1.99f,.15f,0),Vector3.right,.56f,.39f,.16f,gold);
   }
   RoundedBody("Hidden Treasure Tray",plates[11].transform,new Vector3(0,.33f,0),new Vector3(2.80f,.12f,1.50f),.055f,turquoise);
   foreach(float x in new[]{-.65f,.65f})ChestGem(plates[11].transform,new Vector3(x,.51f,0),.19f,turquoise,gold);
   RoundedBody("Inner Lock Mechanism",plates[12].transform,new Vector3(0,.15f,-.35f),new Vector3(1.02f,.94f,.10f),.04f,brass);
   KitTube("Inner Lock Rotor",plates[12].transform,new Vector3(0,.15f,-.43f),Vector3.forward,.12f,0,.06f,turquoise);
   foreach(float x in new[]{-1.10f,1.10f}){
    RoundedBody("Rear Hinge Leaf",plates[13].transform,new Vector3(x,1.0f,1.20f),new Vector3(.36f,.85f,.10f),.045f,brass);
    KitTube("Hinge Barrel",plates[13].transform,new Vector3(x,1.0f,1.24f),Vector3.right,.12f,0,.44f,gold);
   }
   foreach(float x in new[]{-1.35f,1.35f})foreach(float z in new[]{-1.05f,.75f}){
    RoundedBody("Wooden Chest Foot",plates[14].transform,new Vector3(x,-.90f,z),new Vector3(.52f,.78f,.50f),.10f,wood);
    RoundedBody("Foot Brass Band",plates[14].transform,new Vector3(x,-1.18f,z),new Vector3(.54f,.10f,.52f),.035f,brass);
   }
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled||collider is MeshCollider)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=ChestSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=recipe.Colors[f][n];var screw=Screw(recipe.Names[f]+" "+n,toy,pos,normal,palette[c],dark);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==1||f==3||f==12?Vector3.back:f==8||f==14?Vector3.down:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one;toy.localRotation=Quaternion.Euler(-12,-25,0);
  }
  private static float ChestArch(float z)=>1f+.75f*Mathf.Sqrt(Mathf.Max(0,1-z*z/1.21f));
  private void ChestLid(Transform parent,Material wood,Material grain,Material brass){
   const int steps=80;var v=new List<Vector3>();var t=new List<int>();
   for(int side=0;side<2;side++)for(int k=0;k<=steps;k++){float z=Mathf.Lerp(-1.10f,1.10f,k/(float)steps),y=ChestArch(z)-(side==0?0:.13f);v.Add(new Vector3(-1.80f,y,z));v.Add(new Vector3(1.80f,y,z));}
   int offset=(steps+1)*2;
   for(int side=0;side<2;side++)for(int k=0;k<steps;k++){int a=side*offset+k*2,b=a+2;t.AddRange(side==0?new[]{a,b,a+1,a+1,b,b+1}:new[]{a,a+1,b,a+1,b+1,b});}
   for(int k=0;k<steps;k++)foreach(int j in new[]{0,1}){int a=k*2+j,b=a+2;t.AddRange(j==0?new[]{a,a+offset,b,b,a+offset,b+offset}:new[]{a,b,a+offset,b,b+offset,a+offset});}
   foreach(int k in new[]{0,steps}){int a=k*2;t.AddRange(k==0?new[]{a,a+1,a+offset,a+1,a+offset+1,a+offset}:new[]{a,a+offset,a+1,a+1,a+offset,a+offset+1});}PianoMesh("Arched Wooden Lid",parent,v,t,wood);
   foreach(float x in new[]{-1.80f,1.80f}){v=new List<Vector3>{new Vector3(x,1f,0)};t=new List<int>();for(int k=0;k<=steps;k++){float z=Mathf.Lerp(-1.10f,1.10f,k/(float)steps);v.Add(new Vector3(x,ChestArch(z),z));}for(int k=1;k<v.Count-1;k++)t.AddRange(x<0?new[]{0,k+1,k}:new[]{0,k,k+1});PianoMesh("Lid End Grain",parent,v,t,wood);}
   foreach(float x in new[]{-1.15f,1.15f}){v=new List<Vector3>();t=new List<int>();for(int k=0;k<=steps;k++){float z=Mathf.Lerp(-1.09f,1.09f,k/(float)steps);v.Add(new Vector3(x-.085f,ChestArch(z)+.018f,z));v.Add(new Vector3(x+.085f,ChestArch(z)+.018f,z));if(k<steps){int a=k*2;t.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});}}PianoMesh("Curved Brass Lid Band",parent,v,t,brass);}
   foreach(float z in new[]{-.90f,-.48f,-.24f,.24f,.48f,.90f})KitRod("Lid Plank Joint",parent,new Vector3(-1.72f,ChestArch(z)+.006f,z),new Vector3(1.72f,ChestArch(z)+.006f,z),.012f,grain);
  }
  private void ChestGem(Transform parent,Vector3 center,float r,Material gem,Material setting){
   KitTube("Gem Setting",parent,center-Vector3.up*.07f,Vector3.up,r*.85f,0,.06f,setting);
   var v=new List<Vector3>{center+Vector3.up*r,center-Vector3.up*r*.55f,center+Vector3.right*r,center+Vector3.forward*r,center-Vector3.right*r,center-Vector3.forward*r};var t=new List<int>();for(int k=0;k<4;k++){int a=2+k,b=2+(k+1)%4;t.AddRange(new[]{0,b,a,1,a,b});}PianoMesh("Cut Turquoise Treasure",parent,v,t,gem);
  }
  private static Vector3 ChestSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f==0){float z=-.72f+(n/4)*.72f;normal=new Vector3(0,1,.75f*z/(1.21f*Mathf.Sqrt(1-z*z/1.21f))).normalized;return new Vector3(-1.42f+(n%4)*.9466667f+(n/4==1?.045f:0),ChestArch(z)+.10f,z);}
   if(f==1){normal=Vector3.back;return new Vector3(-.60f+(n%4)*.40f,-.25f+(n/4)*.40f,-1.40f);}
   if(f==2)return new Vector3(-1.20f+(n%4)*.80f,.94f,-.62f+(n/4)*.62f);
   if(f==3){normal=Vector3.back;return new Vector3(-.45f+(n%4)*.30f,-.25f+(n/4)*.40f,-.93f);}
   if(f==4){normal=Vector3.back;return n<6?new Vector3(n<3?-1.25f:1.25f,-.38f+(n%3)*.48f,-1.29f):new Vector3(-.55f+(n-6)*.55f,.90f,-1.29f);}
   if(f==5){normal=Vector3.forward;return new Vector3(-1.25f+(n%3)*1.25f,-.34f+(n/3)*.54f,1.30f);}
   if(f==6||f==7){normal=f==6?Vector3.left:Vector3.right;return new Vector3(f==6?-1.92f:1.92f,-.34f+(n/3)*.54f,-.72f+(n%3)*.72f);}
   if(f==8){normal=n==4?Vector3.up:Vector3.down;return new Vector3(-1.35f+(n%3)*1.35f,n==4?-.45f:-.88f,-.75f+(n/3)*.75f);}
   if(f==9||f==10){normal=f==9?Vector3.left:Vector3.right;float a=(n*40+12)*Mathf.Deg2Rad;return new Vector3(f==9?-2.20f:2.20f,.15f+Mathf.Sin(a)*.49f,Mathf.Cos(a)*.49f);}
   if(f==11)return new Vector3(-1f+(n%3),.48f,n<3?-.45f:.45f);
   if(f==12){normal=Vector3.back;return new Vector3(-.34f+(n%3)*.34f,n<3?-.12f:.40f,-.52f);}
   if(f==13){normal=Vector3.forward;return new Vector3(n<3?-1.10f:1.10f,.72f+(n%3)*.28f,1.48f);}
   normal=Vector3.back;return new Vector3(n<3?-1.35f:1.35f,-1.14f+(n%3)*.27f,-1.45f);
  }
 }
}
