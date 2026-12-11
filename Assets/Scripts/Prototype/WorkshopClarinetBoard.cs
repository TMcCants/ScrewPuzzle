using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public partial class Radio3DPrototypeBootstrap {
 private static readonly float[] ClarinetKeyY={.75f,1.45f,2.15f,-1.85f,-1.15f,-.45f};
 protected void BuildClarinet(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
 Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");toy=new GameObject("Rotating Ebony Clarinet").transform;var r=new WorkshopClarinetRecipe();plates=new Radio3DPlate[r.Names.Length];for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
 var ebony=ArcadeFinish(new Color(.026f,.020f,.016f),.05f,.52f);var silver=ArcadeFinish(new Color(.76f,.82f,.87f),.57f,.66f);var dark=ArcadeFinish(new Color(.19f,.23f,.26f),.35f,.48f);var brass=ArcadeFinish(new Color(.64f,.44f,.16f),.32f,.50f);var ivory=Material(new Color(.97f,.92f,.78f));var black=Material(new Color(.012f,.013f,.015f));
 for(int f=0;f<10;f++){int stage=f/2,bank=f%2;float z=new[]{-.88f,-.62f,-.38f,.04f,.24f}[stage];for(int k=0;k<3;k++){float y=ClarinetKeyY[bank*3+k];KitTube(stage==0?"Silver Key Cup":stage==1?"Key Bridge Plate":stage==2?"Linkage Mount":stage==3?"Spring Saddle":"Tone Sleeve",plates[f].transform,new Vector3(0,y,z),Vector3.back,stage==0?.34f:.30f,0,.10f,stage<2?silver:stage==2?dark:brass);if(stage==0)KitTube("Rolled Key Cup Edge",plates[f].transform,new Vector3(0,y,z-.05f),Vector3.back,.35f,.30f,.045f,silver);if(stage==2||stage==3){KitRod("Silver Key Lever",plates[f].transform,new Vector3(-.25f,y-.23f,z+.02f),new Vector3(.25f,y+.23f,z+.02f),.035f,silver,true);}}}
 RoundedBody("Shared Register Action Bed",plates[13].transform,new Vector3(0,.15f,-.17f),new Vector3(.65f,4.98f,.12f),.06f,dark);
 foreach(float x in new[]{-.22f,.22f})KitRod("Register Action Rod",plates[13].transform,new Vector3(x,-2.18f,-.25f),new Vector3(x,2.48f,-.25f),.035f,silver,true);
 var body=new List<Vector3>();for(int i=0;i<=128;i++)body.Add(new Vector3(0,Mathf.Lerp(-2.60f,2.55f,i/128f),0));ClarinetTube("Ebony Bore with Open Tone Holes",plates[10].transform,body.ToArray(),System.Array.ConvertAll(body.ToArray(),v=>.46f),.065f,ebony,true);
 foreach(float y in new[]{-2.55f,.32f,2.48f})KitTube("Silver Joint Ferrule",plates[10].transform,new Vector3(0,y,0),Vector3.up,.48f,.39f,.10f,silver);
 var mouth=new List<Vector3>();var radii=new List<float>();for(int i=0;i<=32;i++){float t=i/32f;mouth.Add(new Vector3(-.13f*t,2.56f+1.35f*t,0));radii.Add(.34f-.18f*t);}ClarinetTube("Tapered Black Mouthpiece",plates[11].transform,mouth.ToArray(),radii.ToArray(),.06f,ebony);
 foreach(float y in new[]{2.73f,3.08f})KitTube("Silver Mouthpiece Ligature",plates[11].transform,new Vector3(-.06f,y,0),Vector3.up,y<3?.35f:.30f,y<3?.29f:.24f,.10f,silver);
 KitRod("Ivory Reed",plates[11].transform,new Vector3(-.08f,3.22f,-.24f),new Vector3(-.15f,3.94f,-.14f),.045f,ivory,true);
 var bell=new List<Vector3>();var bellR=new List<float>();for(int i=0;i<=40;i++){float t=i/40f;bell.Add(new Vector3(0,-2.60f-1.22f*t,0));bellR.Add(.46f+.40f*Mathf.Pow(t,2.4f));}ClarinetTube("Open Ebony Bell",plates[12].transform,bell.ToArray(),bellR.ToArray(),.07f,ebony);KitTube("Silver Bell Lip",plates[12].transform,new Vector3(0,-3.82f,0),Vector3.up,.89f,.77f,.10f,silver);
 RoundedBody("Rear Thumb Rest Mount",plates[14].transform,new Vector3(.65f,-.9f,.65f),new Vector3(.90f,.90f,.14f),.10f,silver);KitRod("Thumb Rest Support",plates[14].transform,new Vector3(0,-.90f,.43f),new Vector3(.65f,-.90f,.60f),.11f,silver);RoundedBody("Thumb Rest Pad",plates[14].transform,new Vector3(.65f,-1.42f,.65f),new Vector3(.92f,.15f,.38f),.06f,ebony);
 foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
 screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
 for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var pos=ClarinetSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);}plates[f].Configure(heads,f==10||f==14?Vector3.forward:Vector3.back);}
 foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-8,-20,-12);
 }
 private static Vector3 ClarinetSocket(int f,int n,out Vector3 normal){normal=Vector3.back;
 if(f<10){int stage=f/2,per=stage<3?4:3;float a=(n%per*360f/per+15+stage*17)*Mathf.Deg2Rad,rad=stage<3?.23f:.205f;float z=new[]{-.88f,-.62f,-.38f,.04f,.24f}[stage];return new Vector3(Mathf.Sin(a)*rad,ClarinetKeyY[(f%2)*3+n/per]+Mathf.Cos(a)*rad,z-.12f);}
 if(f==10){normal=Vector3.forward;return new Vector3(-.28f+(n%3)*.28f,-1.95f+(n/3)*2.0f,.56f);}
 if(f==11){float y=2.77f+(n/3)*.37f,t=(y-2.56f)/1.35f,a=(n%3*120+15)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Sin(a),0,-Mathf.Cos(a));return new Vector3(-.13f*t,y,0)+normal*(.34f-.18f*t+.07f);}
 if(f==12){float t=.18f+(n/3)*.31f,a=(n%3*120+15)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Sin(a),0,-Mathf.Cos(a));return new Vector3(0,-2.60f-1.22f*t,0)+normal*(.46f+.40f*Mathf.Pow(t,2.4f)+.07f);}
 if(f==13)return new Vector3(0,-2.05f+n*.525f,-.31f);
 normal=Vector3.forward;return new Vector3(.37f+(n%3)*.28f,-1.18f+(n/3)*.28f,.82f);
 }
  private void ClarinetTube(string name,Transform parent,Vector3[] points,float[] radii,float thickness,Material material,bool toneHoles=false){
   const int sides=48;int stride=sides+1,offset=points.Length*stride;var vertices=new List<Vector3>();var triangles=new List<int>();
   for(int layer=0;layer<2;layer++)for(int i=0;i<points.Length;i++){
    var tangent=(points[Mathf.Min(i+1,points.Length-1)]-points[Mathf.Max(0,i-1)]).normalized;var across=Vector3.Cross(tangent,Vector3.forward).normalized;var depth=Vector3.Cross(across,tangent).normalized;
    for(int j=0;j<=sides;j++){float a=j*Mathf.PI*2/sides;vertices.Add(points[i]+(depth*Mathf.Cos(a)+across*Mathf.Sin(a))*(radii[i]-(layer==0?0:thickness)));}
   }
   for(int layer=0;layer<2;layer++)for(int i=0;i<points.Length-1;i++)for(int j=0;j<sides;j++){
    float a=(j+.5f)*Mathf.PI*2/sides,midY=(points[i].y+points[i+1].y)*.5f,x=Mathf.Sin(a)*(radii[i]+radii[i+1])*.5f;bool hole=false;
    if(toneHoles&&Mathf.Cos(a)<0)foreach(float y in ClarinetKeyY)if((midY-y)*(midY-y)+x*x<.32f*.32f){hole=true;break;}if(hole)continue;
    int k=layer*offset+i*stride+j,b=k+stride;triangles.AddRange(layer==0?new[]{k,k+1,b,k+1,b+1,b}:new[]{k,b,k+1,k+1,b,b+1});
   }
   foreach(int i in new[]{0,points.Length-1})for(int j=0;j<sides;j++){int a=i*stride+j,b=a+offset;triangles.AddRange(i==0?new[]{a,b,a+1,a+1,b,b+1}:new[]{a,a+1,b,a+1,b+1,b});}
   var mesh=new Mesh{name=name+" Hollow Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
  }
}}
