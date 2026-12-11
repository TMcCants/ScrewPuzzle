using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  private static readonly Quaternion PianoLidRotation=Quaternion.Euler(0,0,28);
  private static Vector3 PianoLidPoint(Vector2 p)=>new Vector3(-2,.94f,0)+PianoLidRotation*new Vector3(p.x+2,0,p.y);
  protected void BuildGrandPiano(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Grand Piano").transform;var r=new WorkshopGrandPianoRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var ebony=ArcadeFinish(new Color(.037f,.042f,.048f),.12f,.78f);var edge=ArcadeFinish(new Color(.10f,.105f,.11f),.12f,.66f);
   var ivory=ArcadeFinish(new Color(.98f,.95f,.85f),.01f,.42f);var brass=ArcadeFinish(new Color(.90f,.64f,.22f),.34f,.59f);
   var bronze=ArcadeFinish(new Color(.43f,.25f,.08f),.25f,.50f);var maple=Material(new Color(.58f,.32f,.14f));var copper=Material(new Color(.69f,.38f,.15f));
   var felt=Material(new Color(.48f,.028f,.047f));var black=Material(new Color(.014f,.016f,.018f));var chrome=ArcadeFinish(new Color(.77f,.82f,.85f),.5f,.6f);
   var outline=PianoOutline();
   var lid=new GameObject("Raised Grand Lid").transform;lid.SetParent(plates[0].transform,false);lid.localPosition=new Vector3(-2,.94f,0);lid.localRotation=PianoLidRotation;
   var lidOutline=new List<Vector2>();foreach(var point in outline)lidOutline.Add(point+Vector2.right*2);
   PianoPanel("Polished Wing Lid",lid,lidOutline,0,.12f,ebony);
   for(int i=0;i<outline.Count;i++){var a=outline[i];var b=outline[(i+1)%outline.Count];KitRod("Rolled Lid Edge",lid,new Vector3(a.x+2,.035f,a.y),new Vector3(b.x+2,.035f,b.y),.045f,edge);}
   KitRod("Lid Prop",plates[0].transform,new Vector3(1.12f,.84f,-.15f),PianoLidPoint(new Vector2(1.12f,-.15f))+PianoLidRotation*Vector3.down*.07f,.085f,ebony);
   foreach(float z in new[]{-.9f,.7f,2.0f})KitTube("Lid Brass Hinge",plates[0].transform,new Vector3(-1.98f,.91f,z),Vector3.forward,.075f,0,.31f,brass);
   RoundedBody("Raised Fallboard",plates[1].transform,new Vector3(0,1.13f,-1.65f),new Vector3(4.46f,1.06f,.16f),.10f,ebony);
   RoundedBody("Fallboard Lower Brass Line",plates[1].transform,new Vector3(0,.67f,-1.748f),new Vector3(4.23f,.035f,.025f),.015f,brass);
   ArcadeText("L U N Y X",plates[1].transform,new Vector3(0,1.13f,-1.75f),Quaternion.identity,.055f,brass.color);
   // A real open cast frame covers the anchor screws while leaving the strings visible.
   PianoRing("Cast Harp Perimeter",plates[2].transform,PianoShrink(outline,.90f),.94f,.77f,.13f,brass);
   foreach(var bar in new[]{new Vector3(-.1f,.79f,-.65f),new Vector3(.55f,.79f,.80f),new Vector3(-1.10f,.79f,2.15f)})
    RoundedBody("Harp Anchor Crossbeam",plates[2].transform,bar,new Vector3(bar.z<0?3.25f:1.46f,.15f,.22f),.04f,brass);
   RoundedBody("Harp Bass Spine",plates[2].transform,new Vector3(-1.75f,.79f,.8f),new Vector3(.23f,.15f,3.55f),.04f,brass);
   RoundedBody("Action Front Frame",plates[3].transform,new Vector3(0,1.13f,-1.20f),new Vector3(4.1f,.94f,.14f),.07f,maple);
   for(int k=0;k<25;k++){
    float x=-1.9f+k*.158f;KitRod("Piano Action Lever",plates[3].transform,new Vector3(x,.77f,-1.10f),new Vector3(x,1.38f,-.92f),.045f,ebony,true);
    RoundedBody("Action Felt Stop",plates[3].transform,new Vector3(x,1.39f,-.92f),new Vector3(.08f,.09f,.1f),.025f,felt).GetComponent<Collider>().enabled=false;
   }
   PianoRing("Bent Ebony Case Rim",plates[4].transform,outline,.94f,.62f,.43f,ebony);
   foreach(float x in new[]{-2.17f,2.17f})RoundedBody("Keyboard Cheek",plates[4].transform,new Vector3(x,.68f,-1.99f),new Vector3(.22f,.30f,1.04f),.08f,ebony);
   RoundedBody("Keyboard Bed",plates[5].transform,new Vector3(0,.49f,-2.04f),new Vector3(4.38f,.20f,1.12f),.08f,ebony);
   RoundedBody("Keyboard Front Apron",plates[5].transform,new Vector3(0,.40f,-2.58f),new Vector3(4.38f,.42f,.14f),.07f,ebony);
   for(int k=0;k<28;k++){
    float x=-1.96f+k*.145f;RoundedBody("Ivory Piano Key",plates[5].transform,new Vector3(x,.64f,-2.07f),new Vector3(.138f,.10f,.91f),.018f,ivory);
    if(k%7!=2&&k%7!=6)RoundedBody("Ebony Piano Key",plates[5].transform,new Vector3(x+.0725f,.735f,-1.85f),new Vector3(.075f,.13f,.45f),.018f,black);
   }
   RoundedBody("Keyboard Red Felt",plates[5].transform,new Vector3(0,.70f,-1.62f),new Vector3(4.08f,.045f,.06f),.015f,felt);
   // Two independent string banks and their pin rails rest above the soundboard.
   foreach(int f in new[]{6,7}){
    float x=f==6?-1.10f:.48f,back=f==6?2.15f:.8f;var p=plates[f].transform;
    foreach(float z in new[]{-.65f,back})RoundedBody("String Pin Rail",p,new Vector3(x,.55f,z),new Vector3(1.36f,.13f,.20f),.035f,bronze);
    // Side tuning rails keep fasteners out from underneath the decorative hammer shanks.
    float tuningX=f==6?-.40f:-.10f;
    RoundedBody("Exposed Side Tuning Rail",p,new Vector3(tuningX,.55f,(back-.65f)*.5f),new Vector3(.16f,.13f,back+.78f),.025f,bronze);
    if(f==7)RoundedBody("Exposed Right Tuning Rail",p,new Vector3(.90f,.55f,(back-.65f)*.5f),new Vector3(.16f,.13f,back+.78f),.025f,bronze);
    for(int k=0;k<22;k++){
     float sx=x-.60f+k*.056f;KitRod(f==6?"Copper Bass String":"Steel Treble String",p,new Vector3(sx,.605f,-.65f),new Vector3(sx,.605f,back),f==6?.017f:.012f,f==6?copper:chrome,true);
    }
    RoundedBody("String Bridge",p,new Vector3(x,.51f,f==6?.78f:.05f),new Vector3(1.34f,.16f,.14f),.03f,maple);
   }
   RoundedBody("Hammer Rail",plates[8].transform,new Vector3(0,1.13f,-.85f),new Vector3(3.63f,.94f,.12f),.06f,maple);
   for(int k=0;k<21;k++){
    float x=-1.65f+k*.165f;KitRod("Hammer Shank",plates[8].transform,new Vector3(x,.84f,-.72f),new Vector3(x,1.42f,-.47f),.035f,maple,true);
    RoundedBody("Felt Hammer Head",plates[8].transform,new Vector3(x,1.43f,-.46f),new Vector3(.11f,.17f,.12f),.05f,ivory).GetComponent<Collider>().enabled=false;
   }
   var lyre=plates[9].transform;
   foreach(float y in new[]{-.25f,-.92f})RoundedBody("Lyre Crossbar",lyre,new Vector3(0,y,-1.5f),new Vector3(1.15f,.24f,.20f),.06f,ebony);
   foreach(float x in new[]{-.48f,.48f})KitRod("Lyre Sidepost",lyre,new Vector3(x,-.25f,-1.5f),new Vector3(x,-1.03f,-1.5f),.12f,ebony);
   foreach(float x in new[]{-.33f,0,.33f}){
    KitRod("Brass Pedal Rod",lyre,new Vector3(x,-.25f,-1.5f),new Vector3(x,-1.05f,-1.5f),.10f,brass);
    RoundedBody("Brass Pedal",lyre,new Vector3(x,-1.10f,-1.91f),new Vector3(.23f,.23f,.62f),.075f,brass);
   }
   foreach(float x in new[]{-1.75f,1.75f})PianoLeg(plates[10].transform,new Vector3(x,0,-1.77f),ebony,brass);
   RoundedBody("Front Leg Stretcher",plates[10].transform,new Vector3(0,0,-1.77f),new Vector3(3.55f,.18f,.18f),.04f,ebony);
   PianoLeg(plates[11].transform,new Vector3(-.95f,0,2.24f),ebony,brass);
   RoundedBody("Damper Rail",plates[12].transform,new Vector3(0,1.13f,-.50f),new Vector3(3.52f,.74f,.12f),.05f,ebony);
   for(int k=0;k<18;k++)RoundedBody("Red Damper Felt",plates[12].transform,new Vector3(-1.58f+k*.18f,1.35f,-.38f),new Vector3(.10f,.12f,.15f),.03f,felt).GetComponent<Collider>().enabled=false;
   RoundedBody("Pedal Trapwork Bed",plates[13].transform,new Vector3(0,-.67f,-1.28f),new Vector3(.96f,.62f,.12f),.05f,bronze);
   foreach(float x in new[]{-.33f,0,.33f})KitRod("Pedal Action Link",plates[13].transform,new Vector3(x,-.8f,-1.17f),new Vector3(x,.35f,-.82f),.045f,chrome,true);
   PianoPanel("Maple Soundboard",plates[14].transform,PianoShrink(outline,.91f),.33f,.09f,maple);
   for(int k=0;k<8;k++){
    float z=-.45f+k*.39f;float right=PianoRightEdge(outline,z)-.22f;
    KitRod("Soundboard Wood Grain",plates[14].transform,new Vector3(-1.77f,.378f,z),new Vector3(right,.378f,z+.012f),.012f,bronze,true);
   }
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=PianoSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);
    if(f==4 && n>=9){
     // Follow the curved case's real surface normal rather than burying one rim of the head.
     var ray=new Ray(toy.TransformPoint(pos+normal*2),toy.TransformDirection(-normal));float nearest=float.PositiveInfinity;RaycastHit surface=default;
     foreach(var collider in plates[f].GetComponentsInChildren<Collider>())if(collider.enabled && collider.Raycast(ray,out var hit,4) && hit.distance<nearest){nearest=hit.distance;surface=hit;}
     if(!float.IsPositiveInfinity(nearest)){normal=toy.InverseTransformDirection(surface.normal).normalized;pos=toy.InverseTransformPoint(surface.point)+normal*.045f;}
    }
    int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==0?PianoLidRotation*Vector3.up:f==2||f==6||f==7||f==14?Vector3.up:f==10||f==11?Vector3.down:Vector3.back);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.85f;toy.localRotation=Quaternion.Euler(-22,-24,0);
  }
  private static Vector3 PianoSocket(int f,int n,out Vector3 normal){
   normal=Vector3.back;
   if(f==0){normal=PianoLidRotation*Vector3.up;var pts=new[]{new Vector2(-1.75f,-.77f),new Vector2(-.6f,-1.10f),new Vector2(.6f,-1.10f),new Vector2(1.75f,-1.10f),new Vector2(-1.75f,0),new Vector2(-.55f,0),new Vector2(.8f,0),new Vector2(-1.75f,1.2f),new Vector2(-.7f,1.2f),new Vector2(.35f,1.3f),new Vector2(-1.5f,2.4f),new Vector2(-.45f,2.7f)};return PianoLidPoint(pts[n])+normal*.10f;}
   if(f==1||f==3){float x=f==3 && n<6?(n==4?1.08f:-1.55f+(n%6)*.62f):-1.84f+(n%6)*.736f;return new Vector3(x,(n<6?(f==1?.92f:.96f):(f==1?1.54f:1.41f))+(n%2)*.012f,f==1?-1.76f:-1.30f);}
   if(f==2){normal=Vector3.up;if(n<3){float z=new[]{-.25f,.25f,1.90f}[n];return new Vector3(PianoRightEdge(PianoShrink(PianoOutline(),.90f),z)-.035f,.94f,z);}var pts=new[]{new Vector2(-1.45f,-.65f),new Vector2(-.25f,-.65f),new Vector2(1.05f,-.65f),new Vector2(-.10f,.8f),new Vector2(.22f,.8f),new Vector2(.54f,.8f),new Vector2(-1.65f,2.15f),new Vector2(-1.1f,2.15f),new Vector2(-.55f,2.15f),new Vector2(-1.75f,.20f),new Vector2(-1.75f,1.2f),new Vector2(-1.75f,2.52f)};return new Vector3(pts[n].x,.91f,pts[n].y);}
   if(f==4){if(n==7){normal=Vector3.left;return new Vector3(-2.06f,.63f,-.95f);}if(n<6){normal=Vector3.left;return new Vector3(-2.06f,.63f,-1.30f+n*.70f);}if(n<9)return new Vector3(-1.4f+(n-6)*1.4f,.63f,-1.67f);normal=Vector3.right;float z=new[]{-.50f,.6f,1.5f}[n-9];return new Vector3(PianoRightEdge(PianoOutline(),z)+.05f,.63f,z);}
   if(f==5)return new Vector3(-1.90f+(n%6)*.76f,n<6?.255f:.545f,-2.69f);
   if(f==6||f==7){normal=Vector3.up;if(n>=5)return f==6?new Vector3(-.40f,.66f,-.15f+(n-5)*.60f):new Vector3(n==5||n==7?-.10f:.90f,.66f,n==5||n==8?.20f:-.12f);float x=f==6?-1.62f+n*.26f:-.05f+n*.275f;return new Vector3(x,.66f,f==6?2.15f:.8f);}
   if(f==8)return new Vector3(-1.4f+(n%3)*1.4f,.80f+(n/3)*.33f+(n%2)*.01f,-.95f);
   if(f==9){if(n<6)return new Vector3(-.45f+(n%3)*.45f,n<3?-.25f:-.85f,-1.64f);return new Vector3(-.33f+(n-6)*.33f,-1.10f,-2.26f);}
   if(f==10){if(n<6)return new Vector3(n<3?-1.75f:1.75f,-.2f+(n%3)*-.60f,-1.98f);return new Vector3(-.9f+(n-6)*.9f,0,-1.90f);}
   if(f==11){float y=-.20f+(n%3)*-.60f;normal=n<3?Vector3.back:n<6?Vector3.forward:Vector3.left;return new Vector3(-.95f,y,2.24f)+normal*.23f;}
   if(f==12)return new Vector3(-1.4f+(n%3)*1.4f,n<3?.94f:1.31f,-.60f);
   if(f==13)return new Vector3(-.33f+(n%3)*.33f,n<3?-.50f:-.83f,-1.39f);
   normal=Vector3.up;return new Vector3(n<3?-1.40f+(n%3)*.4f:.10f+(n%3)*.30f,.43f,n<3?2.15f:.80f);
  }
  private void PianoLeg(Transform parent,Vector3 center,Material ebony,Material brass){
   var points=new[]{new Vector3(-.20f,.36f,-.20f),new Vector3(.20f,.36f,-.20f),new Vector3(.20f,.36f,.20f),new Vector3(-.20f,.36f,.20f),new Vector3(-.115f,-1.68f,-.115f),new Vector3(.115f,-1.68f,-.115f),new Vector3(.115f,-1.68f,.115f),new Vector3(-.115f,-1.68f,.115f)};
   for(int i=0;i<points.Length;i++)points[i]+=center;PianoMesh("Tapered Grand Leg",parent,new List<Vector3>(points),new List<int>{0,1,4,1,5,4,1,2,5,2,6,5,2,3,6,3,7,6,3,0,7,0,4,7,3,2,0,2,1,0,4,5,7,5,6,7},ebony);
   RoundedBody("Leg Capital",parent,center+new Vector3(0,.30f,0),new Vector3(.47f,.19f,.47f),.06f,ebony);
   Shape("Brass Caster",PrimitiveType.Sphere,parent,center+new Vector3(0,-1.79f,0),new Vector3(.30f,.28f,.30f),brass);
  }
  private static List<Vector2> PianoOutline(){
   var p=new List<Vector2>{new Vector2(-2,-1.6f),new Vector2(2,-1.6f),new Vector2(2,-.8f)};
   PianoBezier(p,new Vector2(2,-.8f),new Vector2(2,0),new Vector2(.75f,.6f),new Vector2(.65f,1.45f));
   PianoBezier(p,new Vector2(.65f,1.45f),new Vector2(.6f,2.4f),new Vector2(-.15f,3.2f),new Vector2(-.9f,3.1f));
   PianoBezier(p,new Vector2(-.9f,3.1f),new Vector2(-1.6f,3.1f),new Vector2(-2,2.8f),new Vector2(-2,2.15f));return p;
  }
  private static void PianoBezier(List<Vector2> p,Vector2 a,Vector2 b,Vector2 c,Vector2 d){for(int i=1;i<=16;i++){float t=i/16f,u=1-t;p.Add(u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d);}}
  private static List<Vector2> PianoShrink(List<Vector2> source,float scale){var p=new List<Vector2>();var center=new Vector2(-.55f,.5f);foreach(var v in source)p.Add(center+(v-center)*scale);return p;}
  private static float PianoRightEdge(List<Vector2> p,float z){float x=-2;for(int i=0;i<p.Count;i++){var a=p[i];var b=p[(i+1)%p.Count];if((a.y<=z&&b.y>=z||b.y<=z&&a.y>=z)&&Mathf.Abs(b.y-a.y)>.0001f)x=Mathf.Max(x,Mathf.Lerp(a.x,b.x,(z-a.y)/(b.y-a.y)));}return x;}
  private void PianoPanel(string name,Transform parent,List<Vector2> p,float y,float thickness,Material material){
   var vertices=new List<Vector3>();foreach(float h in new[]{y+thickness*.5f,y-thickness*.5f})foreach(var v in p)vertices.Add(new Vector3(v.x,h,v.y));
   var tris=new List<int>();var remaining=new List<int>();for(int i=0;i<p.Count;i++)remaining.Add(i);
   while(remaining.Count>2){bool found=false;for(int k=0;k<remaining.Count;k++){int a=remaining[(k+remaining.Count-1)%remaining.Count],b=remaining[k],c=remaining[(k+1)%remaining.Count];if(PianoCross(p[b]-p[a],p[c]-p[b])<=.000001f)continue;bool inside=false;foreach(int i in remaining)if(i!=a&&i!=b&&i!=c&&PianoCross(p[b]-p[a],p[i]-p[a])>=0&&PianoCross(p[c]-p[b],p[i]-p[b])>=0&&PianoCross(p[a]-p[c],p[i]-p[c])>=0){inside=true;break;}if(inside)continue;tris.AddRange(new[]{a,c,b,a+p.Count,b+p.Count,c+p.Count});remaining.RemoveAt(k);found=true;break;}if(!found)break;}
   for(int i=0;i<p.Count;i++){int j=(i+1)%p.Count;tris.AddRange(new[]{i,j,i+p.Count,j,j+p.Count,i+p.Count});}PianoMesh(name,parent,vertices,tris,material);
  }
  private static float PianoCross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
  private void PianoRing(string name,Transform parent,List<Vector2> outer,float scale,float y,float height,Material material){
   var inner=PianoShrink(outer,scale);int n=outer.Count;var vertices=new List<Vector3>();foreach(float h in new[]{y+height*.5f,y-height*.5f})foreach(var loop in new[]{outer,inner})foreach(var v in loop)vertices.Add(new Vector3(v.x,h,v.y));var tris=new List<int>();
   for(int i=0;i<n;i++){int j=(i+1)%n;tris.AddRange(new[]{i,j,i+2*n,j,j+2*n,i+2*n,i+n,i+3*n,j+n,j+n,i+3*n,j+3*n,i,j+n,j,i,i+n,j+n,i+2*n,j+2*n,j+3*n,i+2*n,j+3*n,i+3*n});}PianoMesh(name,parent,vertices,tris,material);
  }
  private void PianoMesh(string name,Transform parent,List<Vector3> vertices,List<int> triangles,Material material){var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;}
 }
}
