using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildSubmarine(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Submarine").transform;var recipe=new WorkshopSubmarineRecipe();plates=new Radio3DPlate[recipe.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var yellow=ArcadeFinish(new Color(.93f,.63f,.085f),.12f,.55f);var ivory=ArcadeFinish(new Color(.95f,.94f,.83f),.05f,.48f);
   var navy=ArcadeFinish(new Color(.025f,.16f,.23f),.15f,.55f);var teal=ArcadeFinish(new Color(.025f,.43f,.44f),.12f,.55f);
   var brass=ArcadeFinish(new Color(.85f,.57f,.19f),.40f,.63f);var chrome=ArcadeFinish(new Color(.76f,.83f,.84f),.45f,.64f);
   var glass=ArcadeFinish(new Color(.12f,.60f,.73f),.28f,.82f);var dark=Material(new Color(.025f,.033f,.037f));var circuit=Material(new Color(.035f,.26f,.18f));
   for(int f=0;f<2;f++){
    float z=f==0?-1.30f:1.30f;RoundedBody("Ivory Access Hatch",plates[f].transform,new Vector3(0,1.015f,z),new Vector3(1.18f,.15f,1.38f),.12f,ivory);
    foreach(float x in new[]{-.52f,.52f})RoundedBody("Hatch Navy Edge",plates[f].transform,new Vector3(x,1.10f,z),new Vector3(.055f,.035f,1.10f),.018f,navy);
    for(int k=0;k<2;k++)RoundedBody("Hatch Hinge",plates[f].transform,new Vector3(.60f,1.03f,z-.35f+k*.70f),new Vector3(.15f,.12f,.22f),.035f,brass);
   }
   for(int f=2;f<4;f++){
    float z=f==2?-1.30f:1.30f;RoundedBody(f==2?"Sonar Interior Bed":"Engine Room Bed",plates[f].transform,new Vector3(0,.55f,z),new Vector3(1.12f,.12f,1.25f),.045f,f==2?teal:chrome);
    foreach(float x in new[]{-.57f,.57f})RoundedBody("Interior Coaming",plates[f].transform,new Vector3(x,.70f,z),new Vector3(.08f,.34f,1.24f),.025f,navy);
    RoundedBody("Instrument Spine",plates[f].transform,new Vector3(0,.66f,z),new Vector3(.075f,.10f,.90f),.025f,brass);
   }
   RoundedBody("Navy Conning Tower",plates[4].transform,new Vector3(0,1.44f,0),new Vector3(.82f,1.15f,.66f),.14f,navy);
   foreach(float x in new[]{-.42f,.42f}){var window=RoundedBody("Tower Window",plates[4].transform,new Vector3(x,1.66f,0),new Vector3(.015f,.16f,.30f),.04f,glass);window.GetComponent<Collider>().enabled=false;}
   KitRod("Periscope Mast",plates[5].transform,new Vector3(-.08f,1.62f,0),new Vector3(-.08f,2.90f,0),.13f,chrome);
   foreach(float y in new[]{1.95f,2.34f,2.73f})KitTube("Periscope Collar",plates[5].transform,new Vector3(-.08f,y,0),Vector3.up,.23f,.06f,.22f,brass);
   KitRod("Periscope Elbow",plates[5].transform,new Vector3(-.08f,2.90f,0),new Vector3(-.08f,2.90f,-.43f),.19f,chrome);
   KitTube("Periscope Eyepiece",plates[5].transform,new Vector3(-.08f,2.90f,-.45f),Vector3.forward,.17f,0,.075f,navy);
   var lens=Shape("Periscope Lens",PrimitiveType.Cylinder,plates[5].transform,new Vector3(-.08f,2.90f,-.50f),new Vector3(.23f,.015f,.23f),glass);lens.localRotation=Quaternion.Euler(90,0,0);
   SubmarineHull(plates[6].transform,-3.25f,0,yellow);SubmarineHull(plates[7].transform,0,3.25f,yellow);
   foreach(int f in new[]{6,7})foreach(float side in new[]{-1f,1f}){
    float z=f==6?-1.15f:1.15f;KitTube("Brass Porthole",plates[f].transform,new Vector3(side*1.015f,.22f,z),Vector3.right,.205f,.145f,.07f,brass);
    var port=Shape("Blue Porthole Glass",PrimitiveType.Cylinder,plates[f].transform,new Vector3(side*1.035f,.22f,z),new Vector3(.29f,.025f,.29f),glass);port.localRotation=Quaternion.Euler(0,0,90);
   }
   foreach(int f in new[]{8,9}){float side=f==8?-1:1;KitTube("Teal Ballast Tank",plates[f].transform,new Vector3(side*1.08f,-.15f,0),Vector3.forward,.245f,0,3.80f,teal);
    foreach(float z in new[]{-1.82f,0,1.82f})KitTube("Ballast Strap",plates[f].transform,new Vector3(side*1.08f,-.15f,z),Vector3.forward,.26f,.23f,.065f,chrome);
   }
   RoundedBody("Vertical Tail Fin",plates[10].transform,new Vector3(0,0,2.78f),new Vector3(.14f,2.24f,.72f),.09f,navy);
   RoundedBody("Horizontal Tail Fin",plates[10].transform,new Vector3(0,0,2.78f),new Vector3(2.48f,.14f,.72f),.09f,navy);
   for(int f=11;f<13;f++){float z=f==11?-1.30f:1.30f;RoundedBody(f==11?"Navigation Wiring":"Engine Wiring",plates[f].transform,new Vector3(0,.20f,z),new Vector3(.98f,.10f,1.06f),.035f,circuit);foreach(float x in new[]{-.18f,.18f})RoundedBody("Brass Terminal",plates[f].transform,new Vector3(x,.29f,z),new Vector3(.07f,.08f,.20f),.015f,brass);}
   KitRod("Propeller Shaft",plates[13].transform,new Vector3(0,0,3.05f),new Vector3(0,0,3.65f),.21f,chrome);
   for(int k=0;k<3;k++){float a=k*120;var d=SubmarineRadial(a);var blade=RoundedBody("Brass Propeller Blade",plates[13].transform,d*.53f+Vector3.forward*3.52f,new Vector3(.36f,.86f,.11f),.15f,brass);blade.localRotation=Quaternion.Euler(0,0,-a);}
   foreach(float side in new[]{-1f,1f})RoundedBody("Forward Dive Plane",plates[14].transform,new Vector3(side*1.15f,-.12f,-2.25f),new Vector3(1.05f,.14f,.72f),.12f,navy);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled||collider is MeshCollider)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=SubmarineSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=recipe.Colors[f][n];var screw=Screw(recipe.Names[f]+" "+n,toy,pos,normal,palette[c],dark);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==6||f==8?Vector3.left:f==7||f==9?Vector3.right:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.90f;toy.localRotation=Quaternion.Euler(-15,-55,0);
  }
  private static Vector3 SubmarineRadial(float degrees){float a=degrees*Mathf.Deg2Rad;return new Vector3(Mathf.Sin(a),Mathf.Cos(a),0);}
  private static float SubmarineRadius(float z){float t=Mathf.Clamp01((Mathf.Abs(z)-2f)/1.25f);return Mathf.Max(.012f,Mathf.Sqrt(1-t*t));}
  private void SubmarineHull(Transform parent,float begin,float end,Material paint){
   const int rings=78,sides=96;var vertices=new List<Vector3>();var triangles=new List<int>();
   // Real openings leave the next machinery layer visible when its hatch is removed.
   for(int side=0;side<2;side++)for(int j=0;j<=rings;j++){float z=Mathf.Lerp(begin,end,j/(float)rings),r=Mathf.Max(.008f,SubmarineRadius(z)-(side==1?.10f:0));for(int k=0;k<=sides;k++){var d=SubmarineRadial(k*360f/sides);vertices.Add(d*r+Vector3.forward*z);}}
   int stride=sides+1,offset=(rings+1)*stride;
   for(int side=0;side<2;side++)for(int j=0;j<rings;j++)for(int k=0;k<sides;k++){
    float z=Mathf.Lerp(begin,end,(j+.5f)/rings),angle=(k+.5f)*360/sides;bool opening=(angle<38||angle>322)&&Mathf.Abs(z-(z<0?-1.3f:1.3f))<.67f;if(opening)continue;
    int a=side*offset+j*stride+k,b=a+stride;triangles.AddRange(side==0?new[]{a,b,a+1,a+1,b,b+1}:new[]{a,a+1,b,a+1,b+1,b});
   }
   PianoMesh("Yellow Pressure Hull",parent,vertices,triangles,paint);
  }
  private static Vector3 SubmarineSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f<4)return new Vector3(-.45f+(n%4)*.30f,f<2?1.15f:.69f,(f==0||f==2?-1.3f:1.3f)-.42f+(n/4)*.42f);
   if(f==4){int side=n/3;normal=side==0?Vector3.left:side==1?Vector3.right:Vector3.back;return new Vector3(side==0?-.49f:side==1?.49f:0,1.04f+(n%3)*.38f,side==2?-.41f:0);}
   if(f==5){float a=(n%3)*120+25;normal=new Vector3(Mathf.Sin(a*Mathf.Deg2Rad),0,Mathf.Cos(a*Mathf.Deg2Rad));return new Vector3(-.08f,1.95f+(n/3)*.39f,0)+normal*.30f;}
   if(f==6||f==7){float z=(f==6?-1:1)*new[]{2.55f,1.94f,.52f}[n/3];var d=SubmarineRadial(new[]{80f,190f,280f}[n%3]+(n/3)*11);normal=d;return d*(SubmarineRadius(z)+.12f)+Vector3.forward*z;}
   if(f==8||f==9){float side=f==8?-1:1,a=new[]{-28f,25f,0,32f,-20f,15f,-28f,25f,0}[n]*Mathf.Deg2Rad;normal=new Vector3(side*Mathf.Cos(a),Mathf.Sin(a),0);return new Vector3(side*1.08f,-.15f,-1.60f+n*.40f)+normal*.32f;}
   if(f==10){if(n<6){normal=n<3?Vector3.left:Vector3.right;return new Vector3(n<3?-.15f:.15f,new[]{-.80f,-.40f,.75f}[n%3],2.78f);}return new Vector3(new[]{-.91f,-.50f,.68f}[n-6],.15f,2.78f);}
   if(f==11||f==12)return new Vector3(-.36f+(n%3)*.36f,.33f,(f==11?-1.3f:1.3f)+(n<3?-.32f:.32f));
   if(f==13){normal=Vector3.forward;return SubmarineRadial((n/2)*120)*(n%2==0?.37f:.70f)+Vector3.forward*3.65f;}
   return new Vector3((n<3?-1:1)*(.83f+(n%3)*.31f),.03f,-2.25f);
  }
 }
}
