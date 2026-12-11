using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildDivingHelmet(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Diving Helmet").transform;var recipe=new WorkshopDivingHelmetRecipe();plates=new Radio3DPlate[recipe.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var brass=ArcadeFinish(new Color(.67f,.46f,.17f),.40f,.57f);var gold=ArcadeFinish(new Color(.87f,.66f,.29f),.38f,.63f);
   var copper=ArcadeFinish(new Color(.59f,.25f,.13f),.30f,.54f);var ivory=Material(new Color(.96f,.94f,.84f));var dark=Material(new Color(.025f,.033f,.037f));
   var glass=ArcadeFinish(new Color(.08f,.48f,.67f),.30f,.85f);var teal=Material(new Color(.035f,.28f,.25f));var chrome=ArcadeFinish(new Color(.72f,.79f,.78f),.45f,.60f);
   KitTube("Front Brass Window Ring",plates[0].transform,new Vector3(0,.55f,-1.11f),Vector3.forward,.99f,.74f,.12f,gold);
   KitTube("Blue Front Window",plates[0].transform,new Vector3(0,.55f,-1.115f),Vector3.forward,.75f,0,.035f,glass);
   KitTube("Front Window Bead",plates[0].transform,new Vector3(0,.55f,-1.155f),Vector3.forward,.77f,.73f,.025f,brass);
   KitTube("Rear Copper Service Cover",plates[1].transform,new Vector3(0,.55f,1.10f),Vector3.forward,.97f,0,.12f,copper);
   KitTube("Rear Cover Raised Boss",plates[1].transform,new Vector3(0,.55f,1.18f),Vector3.forward,.56f,0,.06f,brass);
   RoundedBody("Rear Service Handle",plates[1].transform,new Vector3(0,.55f,1.25f),new Vector3(.54f,.10f,.10f),.045f,gold);
   foreach(int f in new[]{2,3}){
    float z=f==2?-.56f:.56f;KitTube(f==2?"Breathing Chamber Bed":"Rear Valve Bed",plates[f].transform,new Vector3(0,.55f,z),Vector3.forward,.76f,0,.10f,f==2?teal:chrome);
    KitTube("Inner Chamber Hub",plates[f].transform,new Vector3(0,.55f,z+(f==2?-.10f:.10f)),Vector3.forward,.14f,0,.10f,gold);
   }
   HelmetShell(plates[4].transform,brass);
   foreach(int f in new[]{5,6}){
    float side=f==5?-1:1;KitTube("Side Brass Window Ring",plates[f].transform,new Vector3(side*1.20f,.55f,0),Vector3.right,.65f,.47f,.14f,gold);
    KitTube("Blue Side Window",plates[f].transform,new Vector3(side*1.16f,.55f,0),Vector3.right,.49f,0,.06f,glass);
   }
   KitTube("Upper Neck Collar",plates[7].transform,new Vector3(0,-.57f,0),Vector3.up,1.03f,.73f,.26f,gold);
   KitTube("Lower Neck Flange",plates[7].transform,new Vector3(0,-.76f,0),Vector3.up,1.10f,.73f,.22f,brass);
   RoundedBody("Copper Shoulder Plate",plates[8].transform,new Vector3(0,-1.05f,0),new Vector3(3.64f,.34f,2.64f),.32f,copper);
   RoundedBody("Shoulder Plate Lower Lip",plates[8].transform,new Vector3(0,-1.23f,0),new Vector3(3.72f,.10f,2.72f),.24f,brass);
   RoundedBody("Air Inlet Housing",plates[9].transform,new Vector3(-1.30f,-.22f,.20f),new Vector3(.30f,.90f,1.00f),.065f,copper);
   KitTube("Air Hose Coupling",plates[9].transform,new Vector3(-1.35f,-.28f,.77f),Vector3.forward,.20f,0,.28f,gold);
   var hose=new[]{new Vector3(-1.35f,-.28f,.90f),new Vector3(-1.52f,-.47f,1.14f),new Vector3(-1.55f,-.80f,1.43f),new Vector3(-1.26f,-1.05f,1.61f),new Vector3(-.72f,-1.09f,1.61f)};
   for(int k=0;k<hose.Length-1;k++){KitRod("Rubber Air Hose",plates[9].transform,hose[k],hose[k+1],.15f,dark);for(int j=0;j<4;j++){var p=Vector3.Lerp(hose[k],hose[k+1],(j+.4f)/4);KitTube("Hose Rib",plates[9].transform,p,(hose[k+1]-hose[k]).normalized,.092f,.070f,.025f,brass);}}
   RoundedBody("Exhaust Valve Housing",plates[10].transform,new Vector3(1.30f,.85f,.25f),new Vector3(.30f,.90f,.90f),.065f,copper);
   KitRod("Valve Stem",plates[10].transform,new Vector3(1.30f,1.20f,.25f),new Vector3(1.30f,1.62f,.25f),.10f,chrome);
   KitTube("Exhaust Handwheel",plates[10].transform,new Vector3(1.30f,1.62f,.25f),Vector3.right,.25f,.20f,.08f,gold);
   for(int k=0;k<4;k++){float a=k*90*Mathf.Deg2Rad;KitRod("Handwheel Spoke",plates[10].transform,new Vector3(1.30f,1.62f,.25f),new Vector3(1.30f,1.62f+Mathf.Sin(a)*.23f,.25f+Mathf.Cos(a)*.23f),.025f,gold);}
   foreach(int f in new[]{11,12}){float z=f==11?-.19f:.19f;KitTube(f==11?"Breathing Regulator":"Rear Plumbing",plates[f].transform,new Vector3(0,.55f,z),Vector3.forward,.64f,0,.09f,f==11?copper:teal);KitTube("Regulator Center",plates[f].transform,new Vector3(0,.55f,z+(f==11?-.065f:.065f)),Vector3.forward,.18f,0,.06f,gold);}
   foreach(float side in new[]{-1f,1f}){
    var p=plates[13].transform;RoundedBody("Front Coupling Bed",p,new Vector3(side*.88f,-.44f,-.85f),new Vector3(.46f,.90f,.22f),.065f,brass);
    KitTube("Front Copper Coupling",p,new Vector3(side*.88f,-.44f,-1.00f),Vector3.forward,.12f,0,.30f,copper);
    RoundedBody("Collar Clamp",plates[14].transform,new Vector3(side*1.23f,-.96f,-1.35f),new Vector3(.48f,.76f,.28f),.075f,gold);
   }
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled||collider is MeshCollider)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=HelmetSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=recipe.Colors[f][n];var screw=Screw(recipe.Names[f]+" "+n,toy,pos,normal,palette[c],dark);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==0||f==2||f==11?Vector3.back:f==1||f==3||f==12?Vector3.forward:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*1.05f;toy.localRotation=Quaternion.Euler(-10,-26,0);
  }
  private static Vector3 HelmetCircle(float angle){float a=angle*Mathf.Deg2Rad;return new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);}
  private static Vector3 HelmetDirection(float polar,float azimuth){float p=polar*Mathf.Deg2Rad,a=azimuth*Mathf.Deg2Rad;return new Vector3(Mathf.Sin(p)*Mathf.Sin(a),Mathf.Cos(p),Mathf.Sin(p)*Mathf.Cos(a));}
  private void HelmetShell(Transform parent,Material brass){
   const int rings=84,sides=128;var vertices=new List<Vector3>();var triangles=new List<int>();int stride=sides+1,offset=(rings+1)*stride;
   for(int side=0;side<2;side++)for(int j=0;j<=rings;j++)for(int k=0;k<=sides;k++)vertices.Add(new Vector3(0,.55f,0)+HelmetDirection(j*143f/rings,k*360f/sides)*(side==0?1.25f:1.16f));
   for(int side=0;side<2;side++)for(int j=0;j<rings;j++)for(int k=0;k<sides;k++){
    var d=HelmetDirection((j+.5f)*143f/rings,(k+.5f)*360f/sides)*1.25f;
    bool frontOrRear=d.x*d.x+d.y*d.y<.88f*.88f,sidePort=d.y*d.y+d.z*d.z<.53f*.53f;
    if(frontOrRear||sidePort)continue;int a=side*offset+j*stride+k,b=a+stride;triangles.AddRange(side==0?new[]{a,b,a+1,a+1,b,b+1}:new[]{a,a+1,b,a+1,b+1,b});
   }
   for(int k=0;k<sides;k++){int a=rings*stride+k;triangles.AddRange(new[]{a,a+offset,a+1,a+1,a+offset,a+offset+1});}
   PianoMesh("Aged Brass Shell With Real Openings",parent,vertices,triangles,brass);
  }
  private static Vector3 HelmetSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f==0||f==1){normal=f==0?Vector3.back:Vector3.forward;return new Vector3(0,.55f,f==0?-1.25f:1.25f)+HelmetCircle(n*30+15)*.86f;}
   if(f==2||f==3){normal=f==2?Vector3.back:Vector3.forward;return new Vector3(0,.55f,f==2?-.69f:.69f)+HelmetCircle(n<8?n*45+10:(n-8)*90+32)*(n<8?.59f:.27f);}
   if(f==4){var d=HelmetDirection(new[]{20f,43f,65f}[n/3],n<6?new[]{15f,140f,265f}[n%3]+(n/3)*33:new[]{45f,135f,225f}[n%3]);normal=d;return new Vector3(0,.55f,0)+d*1.34f;}
   if(f==5||f==6){normal=f==5?Vector3.left:Vector3.right;float a=(n*40+10)*Mathf.Deg2Rad;return new Vector3(f==5?-1.36f:1.36f,.55f+Mathf.Sin(a)*.57f,Mathf.Cos(a)*.57f);}
   if(f==7){var p=HelmetCircle(n*40+12);return new Vector3(p.x*.90f,-.30f,p.y*.90f);}
   if(f==8){var p=new[]{new Vector2(-1.35f,-1),new Vector2(0,-1),new Vector2(1.35f,-1),new Vector2(-1.35f,1),new Vector2(0,1),new Vector2(1.35f,1),new Vector2(-1.5f,0),new Vector2(1.5f,0),new Vector2(0,-.55f)}[n];return new Vector3(p.x,-.78f,p.y);}
   if(f==9){normal=Vector3.left;return new Vector3(-1.55f,-.52f+(n/3)*.30f,-.16f+(n%3)*.36f);}
   if(f==10){normal=Vector3.right;return new Vector3(1.55f,.52f+(n/3)*.33f,-.08f+(n%3)*.33f);}
   if(f==11||f==12){normal=f==11?Vector3.back:Vector3.forward;return new Vector3(0,.55f,f==11?-.32f:.32f)+HelmetCircle(n*60+17)*.48f;}
   if(f==13){normal=Vector3.back;return new Vector3(n<3?-.88f:.88f,-.71f+(n%3)*.27f,-1.22f);}
   normal=Vector3.back;return new Vector3(n<3?-1.23f:1.23f,-1.22f+(n%3)*.26f,-1.58f);
  }
 }
}
