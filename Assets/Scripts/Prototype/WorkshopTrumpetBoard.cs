using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
 public partial class Radio3DPrototypeBootstrap
 {
  private static readonly float[] TrumpetValveX={-1.2f,0,1.2f};
  private static float TrumpetBellRadius(float t)=>.25f+.95f*Mathf.Pow(t,2.6f);
  protected void BuildTrumpet(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
  {
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Brass Trumpet").transform;var r=new WorkshopTrumpetRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var gold=ArcadeFinish(new Color(.88f,.58f,.15f),.42f,.66f);var trim=ArcadeFinish(new Color(.98f,.77f,.30f),.52f,.72f);
   var brass=ArcadeFinish(new Color(.48f,.27f,.07f),.40f,.50f);var silver=ArcadeFinish(new Color(.78f,.84f,.87f),.62f,.72f);
   var pearl=ArcadeFinish(new Color(.98f,.95f,.84f),.02f,.46f);var black=Material(new Color(.018f,.020f,.023f));
   for(int k=0;k<3;k++){
    float x=TrumpetValveX[k];
    KitTube("Pearl Valve Button",plates[0].transform,new Vector3(x,1.50f,-.40f),Vector3.up,.37f,0,.12f,pearl);
    KitTube("Button Gold Rim",plates[0].transform,new Vector3(x,1.50f,-.40f),Vector3.up,.39f,.34f,.10f,trim);
    KitRod("Valve Button Stem",plates[0].transform,new Vector3(x,1.11f,-.40f),new Vector3(x,1.45f,-.40f),.13f,silver);
    KitTube("Upper Valve Casing",plates[1].transform,new Vector3(x,.65f,-.40f),Vector3.up,.36f,.27f,.94f,gold);
    foreach(float y in new[]{.21f,1.10f})KitTube("Valve Cap Ferrule",plates[1].transform,new Vector3(x,y,-.40f),Vector3.up,.39f,.25f,.08f,trim);
    KitTube("Lower Valve Casing",plates[6].transform,new Vector3(x,-.55f,-.40f),Vector3.up,.36f,.27f,1.45f,gold);
    KitTube("Valve Bottom Cap",plates[6].transform,new Vector3(x,-1.28f,-.40f),Vector3.up,.39f,0,.10f,brass);
    KitTube("Revealed Silver Piston",plates[9].transform,new Vector3(x,-.48f,-.40f),Vector3.up,.22f,0,1.43f,silver);
    foreach(float y in new[]{-.96f,-.40f,.16f})KitTube("Piston Port Band",plates[9].transform,new Vector3(x,y,-.40f),Vector3.up,.224f,.215f,.07f,brass);
    var points=new List<Vector3>();for(int i=0;i<=24;i++){float a=(180f+i*180f/24)*Mathf.Deg2Rad;points.Add(new Vector3(x+.40f*Mathf.Cos(a),-1.35f+.40f*Mathf.Sin(a),.30f));}
    SaxTube("Independent Valve Slide Bow",plates[7].transform,points.ToArray(),System.Array.ConvertAll(points.ToArray(),v=>.16f),.055f,gold);
    foreach(float dx in new[]{-.4f,.4f})KitRod("Valve Slide Leg",plates[7].transform,new Vector3(x+dx,-.40f,.30f),new Vector3(x+dx,-1.35f,.30f),.32f,gold);
   }
   // Open silver cup and its receiver are distinct from the leadpipe.
   var mouthPoints=new List<Vector3>();var mouthRadii=new List<float>();
   for(int i=0;i<=20;i++){float t=i/20f;mouthPoints.Add(new Vector3(-4.35f+.52f*t,-.15f,-.80f));mouthRadii.Add(.20f+.23f*Mathf.Pow(1-t,2));}
   SaxTube("Silver Mouthpiece Cup",plates[2].transform,mouthPoints.ToArray(),mouthRadii.ToArray(),.055f,silver);
   KitTube("Mouthpiece Stem",plates[2].transform,new Vector3(-3.60f,-.15f,-.80f),Vector3.right,.20f,.13f,.62f,silver);
   KitTube("Silver Cup Lip",plates[2].transform,new Vector3(-4.35f,-.15f,-.80f),Vector3.right,.45f,.37f,.09f,silver);
   KitTube("Long Leadpipe",plates[3].transform,new Vector3(-1.30f,-.15f,-.80f),Vector3.right,.19f,.13f,4.00f,gold);
   foreach(float x in new[]{-3.22f,.65f})KitTube("Leadpipe Receiver Ferrule",plates[3].transform,new Vector3(x,-.15f,-.80f),Vector3.right,.23f,.12f,.14f,trim);
   var tuning=new List<Vector3>();for(int i=0;i<=32;i++){float a=(90f-i*180f/32)*Mathf.Deg2Rad;tuning.Add(new Vector3(1.90f+.525f*Mathf.Cos(a),-.675f+.525f*Mathf.Sin(a),-.80f));}
   SaxTube("Main Tuning U Bend",plates[4].transform,tuning.ToArray(),System.Array.ConvertAll(tuning.ToArray(),v=>.19f),.055f,gold);
   foreach(float y in new[]{-.15f,-1.20f})KitTube("Tuning Slide Parallel Leg",plates[4].transform,new Vector3(1.30f,y,-.80f),Vector3.right,.19f,.13f,1.20f,gold);
   var bellPoints=new List<Vector3>();var bellRadii=new List<float>();for(int i=0;i<=64;i++){float t=i/64f;bellPoints.Add(new Vector3(1.20f+2.60f*t,.70f,.35f));bellRadii.Add(TrumpetBellRadius(t));}
   SaxTube("Open Flared Trumpet Bell",plates[5].transform,bellPoints.ToArray(),bellRadii.ToArray(),.065f,gold);
   KitTube("Rolled Trumpet Bell Lip",plates[5].transform,new Vector3(3.80f,.70f,.35f),Vector3.right,1.23f,1.13f,.10f,trim);
   var bow=new List<Vector3>();for(int i=0;i<=40;i++){float a=(90f+i*180f/40)*Mathf.Deg2Rad;bow.Add(new Vector3(-2.40f+.95f*Mathf.Cos(a),-.25f+.95f*Mathf.Sin(a),.35f));}
   SaxTube("Bell Return U Bow",plates[8].transform,bow.ToArray(),System.Array.ConvertAll(bow.ToArray(),v=>.25f),.065f,gold);
   KitTube("Long Bell Shank",plates[8].transform,new Vector3(-.60f,.70f,.35f),Vector3.right,.25f,.18f,3.60f,gold);
   KitTube("Lower Bell Return",plates[8].transform,new Vector3(-1.80f,-1.20f,.35f),Vector3.right,.25f,.18f,1.20f,gold);
   RoundedBody("Water Key Bed",plates[10].transform,new Vector3(1.10f,-1.20f,-.43f),new Vector3(1.14f,.62f,.12f),.08f,brass);
   KitRod("Water Key Lever",plates[10].transform,new Vector3(.60f,-1.55f,-.40f),new Vector3(1.70f,-1.55f,-.40f),.08f,silver);
   KitTube("Water Key Cork",plates[10].transform,new Vector3(1.70f,-1.35f,-.42f),Vector3.up,.13f,0,.14f,pearl);
   for(int k=0;k<3;k++){
    float x=TrumpetValveX[k];RoundedBody("Bell Stay Mount",plates[11].transform,new Vector3(x,.40f,.74f),new Vector3(.48f,.98f,.14f),.09f,gold);
    KitRod("Bell Stay Brace",plates[11].transform,new Vector3(x,.40f,.70f),new Vector3(x,.70f,.35f),.09f,brass);
   }
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=TrumpetSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:pearl;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==0?Vector3.up:f==11?Vector3.forward:Vector3.back);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-12,-24,28);
  }
  private static Vector3 TrumpetSocket(int f,int n,out Vector3 normal)
  {
   normal=Vector3.back;
   if(f==0){normal=Vector3.up;float a=(n%3*120+15)*Mathf.Deg2Rad;return new Vector3(TrumpetValveX[n/3]+Mathf.Cos(a)*.245f,1.62f,-.40f+Mathf.Sin(a)*.245f);}
   if(f==1)return new Vector3(TrumpetValveX[n/3],.32f+(n%3)*.30f,-.82f);
   if(f==2){float a=(n%3*120+20)*Mathf.Deg2Rad;normal=new Vector3(0,Mathf.Sin(a),-Mathf.Cos(a));return new Vector3(n<3?-3.80f:-3.40f,-.15f,-.80f)+normal*.24f;}
   if(f==3)return new Vector3(-3.10f+n*.45f,-.15f,-1.05f);
   if(f==4){if(n<3)return new Vector3(.85f+n*.38f,-.15f,-1.05f);if(n<6){float a=(60-(n-3)*60)*Mathf.Deg2Rad;return new Vector3(1.90f+.525f*Mathf.Cos(a),-.675f+.525f*Mathf.Sin(a),-1.05f);}return new Vector3(.85f+(n-6)*.38f,-1.20f,-1.05f);}
   if(f==5){float t=new[]{.15f,.52f,.86f}[n/5],a=(n%5*72+11)*Mathf.Deg2Rad;normal=new Vector3(0,Mathf.Sin(a),-Mathf.Cos(a));return new Vector3(1.20f+2.60f*t,.70f,.35f)+normal*(TrumpetBellRadius(t)+.08f);}
   if(f==6)return new Vector3(TrumpetValveX[n/5],-1.10f+(n%5)*.28f,-.85f);
   if(f==7){int k=n/5,j=n%5;float x=TrumpetValveX[k];if(j<4)return new Vector3(x+(j<2?-.40f:.40f),j%2==0?-.65f:-1.10f,.07f);return new Vector3(x,-1.75f,.07f);}
   if(f==8){if(n<3)return new Vector3(-2.05f+n*1.20f,.70f,.02f);if(n<6){float a=(120+(n-3)*60)*Mathf.Deg2Rad;return new Vector3(-2.40f+.95f*Mathf.Cos(a),-.25f+.95f*Mathf.Sin(a),.02f);}return new Vector3(-2.40f+(n-6)*.40f,-1.20f,.02f);}
   if(f==9)return new Vector3(TrumpetValveX[n/5],-.98f+(n%5)*.28f,-.72f);
   if(f==10)return new Vector3(.72f+(n%3)*.38f,n<3?-1.37f:-1.03f,-.55f);
   normal=Vector3.forward;return new Vector3(TrumpetValveX[n/3],.12f+(n%3)*.28f,.90f);
  }
 }
}
