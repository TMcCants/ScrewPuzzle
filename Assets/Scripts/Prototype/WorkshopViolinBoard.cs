using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
 public partial class Radio3DPrototypeBootstrap
 {
  // The belly is meshed around two open sound holes; ribs form an open shell.
  private static float ViolinWidth(float y)
  {
   float[] ys={-2.8f,-2.55f,-2.1f,-1.6f,-1.1f,-.65f,-.2f,.3f,.75f,1.15f,1.35f};
   float[] widths={.12f,1.05f,1.62f,1.67f,1.20f,.86f,.98f,1.37f,1.28f,.70f,.12f};
   for(int i=1;i<ys.Length;i++)if(y<=ys[i])return Mathf.Lerp(widths[i-1],widths[i],Mathf.InverseLerp(ys[i-1],ys[i],y));
   return .12f;
  }
  protected void BuildViolin(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
  {
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Amber Violin").transform;var r=new WorkshopViolinRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var spruce=ArcadeFinish(new Color(.71f,.30f,.065f),.06f,.64f);var maple=ArcadeFinish(new Color(.39f,.105f,.025f),.07f,.66f);
   var edge=Material(new Color(.14f,.045f,.012f));var ebony=ArcadeFinish(new Color(.025f,.018f,.015f),.06f,.48f);
   var ivory=Material(new Color(.94f,.86f,.62f));var steel=ArcadeFinish(new Color(.74f,.78f,.82f),.65f,.64f);var black=Material(new Color(.012f,.013f,.015f));
   // Strings and their narrow removable tuning rail sit above the ebony fingerboard.
   foreach(float x in new[]{-.18f,-.06f,.06f,.18f})KitRod("Silver Violin String",plates[0].transform,new Vector3(x,-2.42f,-1.06f),new Vector3(x,3.55f,-1.06f),.018f,steel,true);
   RoundedBody("String Anchor Rail",plates[0].transform,new Vector3(.48f,.50f,-1.02f),new Vector3(.32f,5.85f,.10f),.045f,ebony);
   RoundedBody("Sculpted Ebony Chin Rest",plates[1].transform,new Vector3(-1.02f,-2.05f,-.90f),new Vector3(1.05f,.90f,.22f),.22f,ebony);
   RoundedBody("Ebony Tailpiece",plates[2].transform,new Vector3(0,-2.02f,-.85f),new Vector3(.72f,1.12f,.18f),.18f,ebony);
   foreach(float x in new[]{-.18f,-.06f,.06f,.18f})KitTube("Fine Tuner",plates[2].transform,new Vector3(x,-1.56f,-.99f),Vector3.back,.045f,0,.10f,steel);
   RoundedBody("Long Ebony Fingerboard",plates[3].transform,new Vector3(0,1.95f,-.83f),new Vector3(.72f,3.2f,.17f),.09f,ebony);
   RoundedBody("Carved Maple Bridge",plates[4].transform,new Vector3(0,-.62f,-.77f),new Vector3(1.35f,.82f,.25f),.13f,ivory);
   foreach(float x in new[]{-.43f,.43f})RoundedBody("Bridge Foot",plates[4].transform,new Vector3(x,-1.08f,-.65f),new Vector3(.31f,.15f,.42f),.035f,ivory);
   ViolinFace("Arched Spruce Belly",plates[5].transform,-.50f,.12f,spruce,true);
   ViolinFace("Flamed Maple Back",plates[6].transform,.36f,.12f,maple,false);
   ViolinRibs(plates[7].transform,maple);
   for(int i=0;i<120;i++)
   {
    float y0=Mathf.Lerp(-2.8f,1.35f,i/120f),y1=Mathf.Lerp(-2.8f,1.35f,(i+1)/120f);
    foreach(float side in new[]{-1f,1f}){
     var a=new Vector3(side*ViolinWidth(y0),y0,-.13f);var b=new Vector3(side*ViolinWidth(y1),y1,-.13f);
     
     foreach(float z in new[]{-.575f,.435f})KitRod("Dark Purfling Border",plates[z<0?5:6].transform,new Vector3(a.x*.97f,a.y,z),new Vector3(b.x*.97f,b.y,z),.035f,edge,true);
    }
   }
   RoundedBody("Maple Neck",plates[8].transform,new Vector3(0,2.30f,-.15f),new Vector3(.80f,2.55f,.52f),.17f,maple);
   RoundedBody("Scroll Pegbox",plates[9].transform,new Vector3(0,4.02f,-.20f),new Vector3(1.00f,1.43f,.62f),.29f,maple);
   foreach(float y in new[]{3.65f,4.18f})foreach(float side in new[]{-1f,1f}){
    KitRod("Ebony Tuning Peg",plates[9].transform,new Vector3(0,y,-.22f),new Vector3(side*.80f,y,-.22f),.12f,ebony);
    Shape("Oval Peg Grip",PrimitiveType.Sphere,plates[9].transform,new Vector3(side*.83f,y,-.22f),new Vector3(.18f,.34f,.28f),ebony);
   }
   KitTube("Carved Scroll Volute",plates[9].transform,new Vector3(0,4.62f,-.22f),Vector3.right,.32f,.15f,.83f,maple);
   RoundedBody("Interior Spruce Bass Bar",plates[10].transform,new Vector3(-.24f,-.75f,-.13f),new Vector3(.80f,2.65f,.22f),.10f,ivory);
   RoundedBody("Soundpost Mounting Bed",plates[11].transform,new Vector3(.53f,-.82f,.02f),new Vector3(.85f,1.76f,.16f),.10f,ivory);
   KitRod("Wooden Soundpost",plates[11].transform,new Vector3(.53f,-.82f,-.40f),new Vector3(.53f,-.82f,.26f),.12f,ivory);
   // Match solid blockers to rendered geometry, including the waist and sound holes.
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){
    var heads=new Radio3DScrew[r.Counts[f]];
    for(int n=0;n<heads.Length;n++){
     Vector3 normal;var pos=ViolinSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
     foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}
     screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
    }
    plates[f].Configure(heads,f==6?Vector3.forward:Vector3.back);
   }
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.85f;toy.localRotation=Quaternion.Euler(-12,-18,-24);
  }
  private static Vector3 ViolinSocket(int f,int n,out Vector3 normal)
  {
   normal=Vector3.back;int col=n%3,row=n/3;
   if(f==0)return new Vector3(.48f,-2.10f+n*.65f,-1.10f);
   if(f==1)return new Vector3(-1.34f+col*.32f,-2.32f+row*.27f,-1.10f);
   if(f==2)return new Vector3(-.28f+col*.28f,-2.38f+row*.34f,-1.0f);
   if(f==3)return new Vector3(-.28f+col*.28f,.70f+row*1.20f,-.96f);
   if(f==4)return new Vector3(-.45f+col*.45f,-.90f+row*.28f,-.95f);
   if(f==5||f==6){normal=f==5?Vector3.back:Vector3.forward;return new Vector3(-1.0f+col, row==0?-2.1f:row==1?-1.55f:.50f,f==5?-.70f:.55f);}
   if(f==7){float y=-2.35f+n*.40f;normal=n%2==0?Vector3.left:Vector3.right;return new Vector3(normal.x*(ViolinWidth(y)+.14f),y,-.10f);}
   if(f==8){normal=Vector3.forward;return new Vector3(-.28f+col*.28f,1.50f+row*.75f,.25f);}
   if(f==9)return new Vector3(-.28f+col*.28f,3.60f+row*.42f,-.60f);
   if(f==10)return new Vector3(-.52f+col*.28f,-1.75f+row*.84f,-.30f);
   return new Vector3(.25f+col*.28f,-1.40f+row*.56f,-.12f);
  }

  private void ViolinRibs(Transform parent,Material material)
  {
   var v=new List<Vector3>();var tris=new List<int>();
   System.Action<Vector3,Vector3,Vector3,Vector3,bool> quad=(a,b,c,d,reverse)=>{int n=v.Count;v.AddRange(new[]{a,b,c,d});if(reverse)tris.AddRange(new[]{n,n+2,n+1,n,n+3,n+2});else tris.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});};
   for(int i=0;i<120;i++){
    float y0=Mathf.Lerp(-2.8f,1.35f,i/120f),y1=Mathf.Lerp(-2.8f,1.35f,(i+1)/120f);
    foreach(float side in new[]{-1f,1f}){
     float o0=side*ViolinWidth(y0),o1=side*ViolinWidth(y1),i0=side*Mathf.Max(.01f,ViolinWidth(y0)-.12f),i1=side*Mathf.Max(.01f,ViolinWidth(y1)-.12f);bool reverse=side<0;
     quad(new Vector3(o0,y0,-.44f),new Vector3(o1,y1,-.44f),new Vector3(o1,y1,.30f),new Vector3(o0,y0,.30f),reverse);
     quad(new Vector3(i0,y0,-.44f),new Vector3(i1,y1,-.44f),new Vector3(i1,y1,.30f),new Vector3(i0,y0,.30f),!reverse);
     quad(new Vector3(o0,y0,-.44f),new Vector3(i0,y0,-.44f),new Vector3(i1,y1,-.44f),new Vector3(o1,y1,-.44f),reverse);
     quad(new Vector3(o0,y0,.30f),new Vector3(i0,y0,.30f),new Vector3(i1,y1,.30f),new Vector3(o1,y1,.30f),!reverse);
    }
   }
   PianoMesh("Bent Maple Rib Garland",parent,v,tris,material);
  }
  private void ViolinFace(string name,Transform parent,float z,float depth,Material material,bool holes)
  {
   var vertices=new List<Vector3>();var triangles=new List<int>();
   // Disjoint closed strips leave real apertures in the belly.
   for(int i=0;i<100;i++){
    float y0=Mathf.Lerp(-2.8f,1.35f,i/100f),y1=Mathf.Lerp(-2.8f,1.35f,(i+1)/100f),ym=(y0+y1)*.5f;
    float w0=ViolinWidth(y0),w1=ViolinWidth(y1);
    var cuts=new List<float>{-1,1};
    if(holes&&ym> -1.40f&&ym<.12f){float shift=.07f*Mathf.Sin((ym+1.4f)*5);float w=(w0+w1)*.5f;cuts=new List<float>{-1,(-.66f+shift-.065f)/w,(-.66f+shift+.065f)/w,(.66f-shift-.065f)/w,(.66f-shift+.065f)/w,1};}
    for(int k=0;k<cuts.Count;k+=2){int a=vertices.Count;float l=cuts[k],r=cuts[k+1];
     foreach(float h in new[]{z-depth*.5f,z+depth*.5f}){vertices.Add(new Vector3(l*w0,y0,h));vertices.Add(new Vector3(r*w0,y0,h));vertices.Add(new Vector3(r*w1,y1,h));vertices.Add(new Vector3(l*w1,y1,h));}
     triangles.AddRange(new[]{a,a+2,a+1,a,a+3,a+2,a+4,a+5,a+6,a+4,a+6,a+7,a,a+1,a+5,a,a+5,a+4,a+1,a+2,a+6,a+1,a+6,a+5,a+2,a+3,a+7,a+2,a+7,a+6,a+3,a,a+4,a+3,a+4,a+7});
    }
   }
   // Separate face vertices keep slab edges from bending the wood surface normals.
   var flat=new List<Vector3>();var indices=new List<int>();foreach(int index in triangles){indices.Add(flat.Count);flat.Add(vertices[index]);}
   PianoMesh(name,parent,flat,indices,material);
  }
 }
}
