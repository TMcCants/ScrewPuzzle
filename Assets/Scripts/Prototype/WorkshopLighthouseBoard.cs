using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildLighthouse(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Lighthouse").transform;var recipe=new WorkshopLighthouseRecipe();plates=new Radio3DPlate[recipe.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var ivory=ArcadeFinish(new Color(.96f,.91f,.78f),.03f,.42f);var red=ArcadeFinish(new Color(.68f,.055f,.035f),.05f,.5f);
   var navy=ArcadeFinish(new Color(.025f,.15f,.23f),.15f,.52f);var brass=ArcadeFinish(new Color(.87f,.62f,.22f),.35f,.6f);
   var stone=Material(new Color(.43f,.48f,.47f));var dark=Material(new Color(.025f,.035f,.04f));var teak=Material(new Color(.57f,.31f,.12f));
   var glass=ArcadeFinish(new Color(.46f,.82f,.85f),.25f,.85f);var circuit=Material(new Color(.035f,.27f,.20f));
   LighthouseFrustum("Navy Lantern Cap",plates[0].transform,2.55f,3.15f,1.12f,.10f,0,navy);
   KitTube("Cap Brass Eave",plates[0].transform,new Vector3(.65f,2.55f,0),Vector3.up,1.15f,.90f,.08f,brass);
   KitRod("Lightning Finial",plates[0].transform,new Vector3(.65f,3.12f,0),new Vector3(.65f,3.55f,0),.065f,brass);
   Shape("Finial Ball",PrimitiveType.Sphere,plates[0].transform,new Vector3(.65f,3.38f,0),Vector3.one*.17f,brass);
   for(int side=0;side<2;side++){
    var roof=RoundedBody("Cottage Slate Roof",plates[1].transform,new Vector3(-1.50f,-.45f,side==0?-.46f:.46f),new Vector3(2.25f,.12f,1.05f),.05f,navy);
    roof.localRotation=Quaternion.Euler(side==0?-26:26,0,0);
    for(int k=0;k<3;k++){var rib=RoundedBody("Roof Standing Seam",roof,new Vector3(-.75f+k*.75f,.065f,0),new Vector3(.025f,.025f,.94f),.008f,brass);}
   }
   RoundedBody("Cottage Ridge",plates[1].transform,new Vector3(-1.50f,-.20f,0),new Vector3(2.30f,.10f,.10f),.04f,navy);
   KitTube("Beacon Brass Mount",plates[2].transform,new Vector3(.65f,2.12f,0),Vector3.up,.76f,0,.12f,brass);
   KitTube("Fresnel Lens",plates[2].transform,new Vector3(.65f,2.34f,0),Vector3.up,.17f,0,.32f,glass);
   for(int k=0;k<5;k++)KitTube("Lens Prism Band",plates[2].transform,new Vector3(.65f,2.21f+k*.065f,0),Vector3.up,.18f,.16f,.014f,ivory);
   RoundedBody("Cottage Floor",plates[3].transform,new Vector3(-1.5f,-1.30f,0),new Vector3(1.85f,.12f,1.48f),.045f,teak);
   KitTube("Lantern Gallery Floor",plates[4].transform,new Vector3(.65f,1.28f,0),Vector3.up,1.04f,0,.12f,navy);
   for(int k=0;k<6;k++){var dir=LighthouseRadial(k*60);KitRod("Lantern Mullion",plates[4].transform,new Vector3(.65f,1.30f,0)+dir*.87f,new Vector3(.65f,2.52f,0)+dir*.87f,.115f,brass);}
   KitTube("Lantern Upper Ring",plates[4].transform,new Vector3(.65f,2.48f,0),Vector3.up,.96f,.83f,.10f,brass);
   for(int k=0;k<4;k++){float y=-.45f+k*.41f;LighthouseFrustum("Upper Tower Stripe",plates[5].transform,y,y+.41f,LighthouseRadius(y),LighthouseRadius(y+.41f),.12f,k%2==0?red:ivory);}
   for(int k=0;k<4;k++){float y=-2.09f+k*.41f;LighthouseFrustum("Lower Tower Stripe",plates[6].transform,y,y+.41f,LighthouseRadius(y),LighthouseRadius(y+.41f),.12f,k%2==0?ivory:red);}
   KitTube("Balcony Walkway",plates[7].transform,new Vector3(.65f,1.12f,0),Vector3.up,1.46f,.86f,.12f,ivory);
   KitTube("Brass Balcony Rail",plates[7].transform,new Vector3(.65f,1.57f,0),Vector3.up,1.41f,1.37f,.055f,brass);
   for(int k=0;k<12;k++){var dir=LighthouseRadial(k*30);KitRod("Balcony Stanchion",plates[7].transform,new Vector3(.65f,1.17f,0)+dir*1.39f,new Vector3(.65f,1.57f,0)+dir*1.39f,.035f,brass);}
   foreach(float z in new[]{-.85f,.85f}){
    RoundedBody("Cottage Long Wall",plates[8].transform,new Vector3(-1.5f,-1.50f,z),new Vector3(2.03f,1.20f,.15f),.045f,ivory);
    for(int k=0;k<2;k++){var window=RoundedBody("Cottage Blue Window",plates[8].transform,new Vector3(-1.98f+k*.96f,-1.35f,z*1.10f),new Vector3(.32f,.34f,.025f),.025f,glass);window.GetComponent<Collider>().enabled=false;}
   }
   foreach(float x in new[]{-2.44f,-.56f})RoundedBody("Cottage End Wall",plates[8].transform,new Vector3(x,-1.50f,0),new Vector3(.15f,1.2f,1.7f),.045f,ivory);
   RoundedBody("Rock Island Plinth",plates[9].transform,new Vector3(0,-2.26f,0),new Vector3(5.65f,.34f,4.5f),.22f,stone);
   RoundedBody("Plinth Lower Edge",plates[9].transform,new Vector3(0,-2.46f,0),new Vector3(5.75f,.12f,4.6f),.12f,navy);
   for(int k=0;k<3;k++)RoundedBody("Entry Stone Step",plates[10].transform,new Vector3(.65f,-2.02f+k*.18f,-1.95f+k*.35f),new Vector3(1.0f,.18f,.35f),.035f,stone);
   KitTube("Beacon Wiring Bed",plates[11].transform,new Vector3(.65f,1.66f,0),Vector3.up,.66f,0,.10f,circuit);
   foreach(float x in new[]{.48f,.82f})RoundedBody("Beacon Contact",plates[11].transform,new Vector3(x,1.75f,0),new Vector3(.10f,.08f,.22f),.02f,brass);
   RoundedBody("Cottage Mechanism Bed",plates[12].transform,new Vector3(-1.50f,-1.72f,0),new Vector3(1.50f,.10f,1.10f),.04f,circuit);
   RoundedBody("Fog Horn Mount",plates[13].transform,new Vector3(1.65f,-1.93f,-1.60f),new Vector3(1.05f,.20f,.80f),.055f,navy);
   KitRod("Fog Horn Pedestal",plates[13].transform,new Vector3(1.65f,-1.82f,-1.60f),new Vector3(1.65f,-1.40f,-1.60f),.13f,brass);
   KitTube("Brass Fog Horn",plates[13].transform,new Vector3(1.65f,-1.30f,-1.60f),Vector3.forward,.25f,.18f,.60f,brass);
   RoundedBody("Navy Power Cabinet",plates[14].transform,new Vector3(2.15f,-1.54f,1.12f),new Vector3(.72f,1.04f,.70f),.06f,navy);
   var door=RoundedBody("Power Cabinet Panel",plates[14].transform,new Vector3(2.15f,-1.54f,1.48f),new Vector3(.60f,.90f,.035f),.035f,ivory);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled||collider is MeshCollider)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=LighthouseSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=recipe.Colors[f][n];var screw=Screw(recipe.Names[f]+" "+n,toy,pos,normal,palette[c],dark);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==5||f==6?Vector3.right:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.90f;toy.localRotation=Quaternion.Euler(-12,-28,0);
  }
  private static float LighthouseRadius(float y)=>Mathf.Lerp(1.20f,.80f,Mathf.InverseLerp(-2.09f,1.19f,y));
  private static Vector3 LighthouseRadial(float degrees){float a=degrees*Mathf.Deg2Rad;return new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));}
  private void LighthouseFrustum(string name,Transform parent,float bottom,float top,float r0,float r1,float thickness,Material material){
   const int steps=96;var verts=new List<Vector3>();var tris=new List<int>();var profile=new[]{new Vector2(r0,bottom),new Vector2(r1,top),new Vector2(Mathf.Max(.001f,r1-thickness),top),new Vector2(Mathf.Max(.001f,r0-thickness),bottom)};
   for(int p=0;p<4;p++)for(int k=0;k<=steps;k++){var d=LighthouseRadial(k*360f/steps);verts.Add(new Vector3(.65f+d.x*profile[p].x,profile[p].y,d.z*profile[p].x));}
   for(int p=0;p<4;p++)for(int k=0;k<steps;k++){int a=p*(steps+1)+k,b=((p+1)%4)*(steps+1)+k;tris.AddRange(new[]{a,a+1,b,a+1,b+1,b});}PianoMesh(name,parent,verts,tris,material);
  }
  private static Vector3 LighthouseSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f==0){var d=LighthouseRadial(n%6*60+(n<6?12:37));float r=n<6?.82f:.43f;normal=(d*.60f+Vector3.up*1.02f).normalized;return new Vector3(.65f,2.55f+(1.12f-r)*.60f/1.02f,0)+d*r;}
   if(f==1){int side=n/6;normal=Quaternion.Euler(side==0?-26:26,0,0)*Vector3.up;var local=new Vector3(-.78f+(n%3)*.78f,.10f,n%6/3==0?-.26f:.26f);return new Vector3(-1.5f,-.45f,side==0?-.46f:.46f)+Quaternion.Euler(side==0?-26:26,0,0)*local;}
   if(f==2){float a=n<8?n*45+10:(n-8)*90+32;return new Vector3(.65f,2.22f,0)+LighthouseRadial(a)*(n<8?.62f:.27f);}
   if(f==3)return new Vector3(-2.10f+(n%4)*.40f,-1.18f,-.48f+(n/4)*.48f);
   if(f==4){var d=LighthouseRadial((n/3)*120);normal=d;return new Vector3(.65f,1.48f+(n%3)*.40f,0)+d*.97f;}
   if(f==5||f==6){float y=f==5?-.16f+(n/3)*.47f:-1.83f+(n/3)*.48f;var d=LighthouseRadial((n%3)*120+(n/3)*17+27);normal=(d+Vector3.up*.122f).normalized;return new Vector3(.65f,y,0)+d*(LighthouseRadius(y)+.08f);}
   if(f==7)return new Vector3(.65f,1.22f,0)+LighthouseRadial(n*40+16)*1.20f;
   if(f==8){if(n<6){normal=n<3?Vector3.back:Vector3.forward;return new Vector3(-2.10f+(n%3)*.60f,-1.78f,n<3?-1f:1f);}normal=Vector3.left;return new Vector3(-2.57f,-1.55f,-.55f+(n-6)*.55f);}
   if(f==9){var points=new[]{new Vector2(-2.48f,-1.85f),new Vector2(-1.45f,-1.85f),new Vector2(-.40f,-1.85f),new Vector2(2.48f,-1.90f),new Vector2(2.48f,-.6f),new Vector2(2.48f,1.90f),new Vector2(1.25f,1.90f),new Vector2(-.3f,1.90f),new Vector2(-2.48f,1.90f)};return new Vector3(points[n].x,-2.04f,points[n].y);}
   if(f==10)return new Vector3(.33f+(n%3)*.32f,-1.88f+(n/3)*.18f,-1.95f+(n/3)*.35f);
   if(f==11)return new Vector3(.65f,1.78f,0)+LighthouseRadial(n*60+17)*.49f;
   if(f==12)return new Vector3(-2.02f+(n%3)*.52f,-1.60f,n<3?-.36f:.36f);
   if(f==13)return new Vector3(1.24f+(n%3)*.41f,-1.78f,n<3?-1.85f:-1.35f);
   normal=n<3?Vector3.forward:Vector3.right;return n<3?new Vector3(2.15f,-1.87f+n*.33f,1.56f):new Vector3(2.58f,-1.87f+(n-3)*.33f,1.12f);
  }
 }
}
