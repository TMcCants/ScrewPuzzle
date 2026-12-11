using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  private static readonly Vector3 GuitarCentering=new Vector3(0,-.65f,0);
  private static readonly Vector2[] GuitarOutline={new Vector2(.55f,-.25f),new Vector2(.92f,.16f),new Vector2(1.20f,.90f),new Vector2(1.43f,.84f),new Vector2(1.52f,.22f),new Vector2(1.15f,-.80f),new Vector2(1.48f,-1.39f),new Vector2(1.70f,-2.05f),new Vector2(1.54f,-2.79f),new Vector2(.98f,-3.24f),new Vector2(.28f,-3.43f),new Vector2(-.55f,-3.35f),new Vector2(-1.22f,-3.05f),new Vector2(-1.67f,-2.52f),new Vector2(-1.69f,-1.90f),new Vector2(-1.31f,-1.35f),new Vector2(-1.04f,-.84f),new Vector2(-1.23f,-.25f),new Vector2(-1.25f,.35f),new Vector2(-1.03f,.78f),new Vector2(-.86f,.41f),new Vector2(-.80f,.04f),new Vector2(-.55f,-.25f)};
  private static readonly Vector2[] GuitarGuard={new Vector2(-.47f,-.28f),new Vector2(.46f,-.28f),new Vector2(.55f,-.79f),new Vector2(.98f,-1.24f),new Vector2(1.04f,-1.88f),new Vector2(.53f,-2.29f),new Vector2(-.34f,-2.30f),new Vector2(-.96f,-1.83f),new Vector2(-.93f,-1.29f),new Vector2(-.65f,-.91f)};
  protected void BuildGuitar(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Electric Guitar").transform;var r=new WorkshopGuitarRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);plates[f].transform.localPosition=GuitarCentering;}
   var burst=ArcadeFinish(Color.white,.04f,.66f);burst.mainTexture=Resources.Load<Texture2D>("Art/Workshop/Guitar-Sunburst");
   var cream=ArcadeFinish(new Color(.98f,.92f,.75f),.03f,.48f);var black=ArcadeFinish(new Color(.022f,.016f,.015f),.03f,.42f);
   var chrome=ArcadeFinish(new Color(.78f,.84f,.86f),.45f,.72f);var maple=ArcadeFinish(new Color(.79f,.53f,.24f),.02f,.43f);
   var rosewood=ArcadeFinish(new Color(.12f,.043f,.021f),.02f,.38f);var copper=ArcadeFinish(new Color(.74f,.37f,.105f),.50f,.56f);var circuit=Material(new Color(.045f,.27f,.18f));
   GuitarExtrude("Carved Sunburst Body",plates[10].transform,GuitarSmooth(GuitarOutline),-.30f,.26f,burst);
   foreach(float y in new[]{-3.32f,.38f}){
    var button=Shape("Strap Button",PrimitiveType.Cylinder,plates[10].transform,new Vector3(y<0?-.10f:1.24f,y,0),new Vector3(.13f,.07f,.13f),chrome);
    if(y>0)button.localRotation=Quaternion.Euler(0,0,-35);
   }
   var guard=plates[0].transform;GuitarExtrude("Cream Contoured Pickguard",guard,GuitarSmooth(GuitarGuard),-.49f,-.425f,cream);
   foreach(float y in new[]{-.67f,-1.12f,-1.57f}){
    RoundedBody("Ivory Pickup Bobbin",guard,new Vector3(-.10f,y,-.555f),new Vector3(1.08f,.20f,.13f),.045f,cream);
    for(int i=0;i<6;i++){var pole=Shape("Pickup Pole",PrimitiveType.Cylinder,guard,new Vector3(-.43f+i*.132f,y,-.635f),new Vector3(.048f,.015f,.048f),chrome);pole.localRotation=Quaternion.Euler(90,0,0);}
   }
   foreach(var p in new[]{new Vector3(.62f,-1.29f,-.55f),new Vector3(.71f,-1.72f,-.55f)}){
    var knob=Shape("Tone Control Knob",PrimitiveType.Cylinder,guard,p,new Vector3(.23f,.075f,.23f),cream);knob.localRotation=Quaternion.Euler(90,0,0);
    GuitarPaint("Control Pointer",guard,p+new Vector3(0,.065f,-.085f),new Vector3(.018f,.045f,.008f),black);
   }
   var bridge=plates[1].transform;RoundedBody("Chrome Bridge Plate",bridge,new Vector3(-.12f,-2.13f,-.49f),new Vector3(1.06f,.86f,.16f),.065f,chrome);
   for(int i=0;i<6;i++)RoundedBody("Bridge Saddle",bridge,new Vector3(-.43f+i*.125f,-2.06f,-.61f),new Vector3(.075f,.25f,.06f),.018f,chrome);
   GuitarRod("Tremolo Arm",bridge,new Vector3(.30f,-2.29f,-.62f),new Vector3(.78f,-1.55f,-.86f),.052f,chrome);
   RoundedBody("Tremolo Grip",bridge,new Vector3(.79f,-1.48f,-.86f),new Vector3(.11f,.28f,.11f),.045f,cream).localRotation=Quaternion.Euler(0,0,-28);
   // Strings and small pole/inlay details are decorative, not screw targets or blockers.
   for(int i=0;i<6;i++){GuitarRod("Steel String",bridge,new Vector3(-.23f+i*.055f,-2.10f,-.69f),new Vector3(-.23f+i*.055f,3.56f,-.36f),.009f,chrome,true);GuitarRod("Tuning String",bridge,new Vector3(-.23f+i*.055f,3.56f,-.36f),new Vector3(i%2==0?-.245f:.245f,3.78f+(i/2)*.40f,-.33f),.009f,chrome,true);}
   var neck=plates[2].transform;RoundedBody("Maple Neck",neck,new Vector3(0,1.58f,.015f),new Vector3(.61f,4.08f,.40f),.055f,maple);
   RoundedBody("Rosewood Fretboard",neck,new Vector3(0,1.61f,-.235f),new Vector3(.63f,3.98f,.105f),.028f,rosewood);
   for(int f=0;f<18;f++){float y=-.23f+f*.211f;GuitarPaint("Chrome Fret",neck,new Vector3(0,y,-.294f),new Vector3(.60f,.018f,.010f),chrome);if(f==2||f==4||f==6||f==8||f==11||f==14){var mark=GuitarPaint("Fret Inlay",neck,new Vector3(0,y+.105f,-.296f),new Vector3(.052f,.052f,.008f),cream);mark.localRotation=Quaternion.Euler(0,0,45);}}
   RoundedBody("Neck Heel Plate",neck,new Vector3(0,.17f,.28f),new Vector3(.68f,1.09f,.12f),.055f,chrome);
   RoundedBody("Ivory String Nut",neck,new Vector3(0,3.56f,-.21f),new Vector3(.66f,.10f,.33f),.025f,cream);
   var head=plates[3].transform;
   GuitarExtrude("Maple Headstock",head,GuitarSmooth(new[]{new Vector2(-.29f,3.52f),new Vector2(.28f,3.52f),new Vector2(.44f,3.86f),new Vector2(.49f,4.70f),new Vector2(.22f,4.94f),new Vector2(-.30f,4.88f),new Vector2(-.45f,4.62f),new Vector2(-.43f,3.91f)}),-.17f,.20f,maple);
   ArcadeText("LUNYX",head,new Vector3(0,4.32f,-.187f),Quaternion.identity,.044f,rosewood.color);
   for(int i=0;i<6;i++){float x=i%2==0?-.35f:.35f,y=3.78f+(i/2)*.40f;RoundedBody("Tuning Gear Housing",head,new Vector3(x,y,.25f),new Vector3(.23f,.23f,.14f),.045f,chrome);GuitarRod("Tuning Machine Stem",head,new Vector3(x,y,.18f),new Vector3(x*1.66f,y,.18f),.065f,chrome);Shape("Tuning Key",PrimitiveType.Sphere,head,new Vector3(x*1.82f,y,.18f),new Vector3(.20f,.14f,.10f),cream);var peg=Shape("String Peg",PrimitiveType.Cylinder,head,new Vector3(x*.70f,y,-.23f),new Vector3(.085f,.09f,.085f),chrome);peg.localRotation=Quaternion.Euler(90,0,0);}
   var rear=plates[4].transform;RoundedBody("Rear Controls Cover",rear,new Vector3(.69f,-1.18f,.40f),new Vector3(1.14f,1.59f,.13f),.055f,black);
   var springCover=plates[5].transform;RoundedBody("Rear Spring Cover",springCover,new Vector3(-.28f,-2.48f,.40f),new Vector3(1.53f,1.39f,.13f),.055f,black);
   for(int i=0;i<5;i++)GuitarPaint("Spring Cover Vent",springCover,new Vector3(-.61f+i*.16f,-2.49f,.47f),new Vector3(.055f,.58f,.008f),chrome);
   var pickups=plates[6].transform;GuitarExtrude("Pickup Routing Recess",pickups,GuitarSmooth(GuitarGuard),-.338f,-.31f,black);RoundedBody("Pickup Wiring Board",pickups,new Vector3(-.06f,-1.21f,-.37f),new Vector3(1.02f,1.67f,.045f),.018f,circuit);
   for(int i=0;i<3;i++){RoundedBody("Pickup Coil",pickups,new Vector3(-.1f,-.64f-i*.46f,-.412f),new Vector3(.78f,.17f,.04f),.015f,copper);GuitarPaint("Signal Lead",pickups,new Vector3(.12f,-.9f-i*.34f,-.414f),new Vector3(.036f,.25f,.006f),cream);}
   var controls=plates[7].transform;RoundedBody("Rear Control Circuit Board",controls,new Vector3(.69f,-1.18f,.31f),new Vector3(.96f,1.41f,.055f),.022f,circuit);
   foreach(float y in new[]{-.82f,-1.49f}){var pot=Shape("Tone Potentiometer",PrimitiveType.Cylinder,controls,new Vector3(.69f,y,.367f),new Vector3(.22f,.05f,.22f),copper);pot.localRotation=Quaternion.Euler(90,0,0);}
   var drive=plates[8].transform;RoundedBody("Front Tremolo Block",drive,new Vector3(-.12f,-2.14f,-.355f),new Vector3(.91f,.75f,.07f),.028f,chrome);RoundedBody("Rear Tremolo Bed",drive,new Vector3(-.28f,-2.48f,.315f),new Vector3(1.33f,1.18f,.06f),.024f,chrome);
   foreach(float x in new[]{-.62f,-.28f,.06f}){GuitarRod("Tremolo Spring Core",drive,new Vector3(x,-2.85f,.37f),new Vector3(x,-2.15f,.37f),.047f,black);for(int i=0;i<11;i++)GuitarPaint("Spring Winding",drive,new Vector3(x,-2.82f+i*.06f,.392f),new Vector3(.10f,.022f,.01f),copper);}
   var jack=plates[9].transform;RoundedBody("Chrome Output Jack Plate",jack,new Vector3(.96f,-2.56f,-.43f),new Vector3(.70f,1.13f,.12f),.05f,chrome);
   var socket=Shape("Output Socket",PrimitiveType.Cylinder,jack,new Vector3(.96f,-2.53f,-.52f),new Vector3(.21f,.065f,.21f),black);socket.localRotation=Quaternion.Euler(90,0,0);
   var jackBoard=plates[11].transform;RoundedBody("Jack Signal Board",jackBoard,new Vector3(.96f,-2.56f,-.34f),new Vector3(.60f,1.04f,.045f),.018f,circuit);
   // All physical obstruction tests use the rendered meshes, not oversized tap proxies.
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var pos=GuitarSocket(f,n,out normal)+GuitarCentering;pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:cream;}screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);}
    plates[f].Configure(heads,f==4||f==5||f==7?Vector3.forward:f==2||f==3?Vector3.up:f==10?Vector3.down:Vector3.back);
   }
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.86f;toy.localRotation=Quaternion.Euler(-8,-22,-20);
  }
  private static Vector3 GuitarSocket(int f,int n,out Vector3 normal){normal=Vector3.back;
   if(f==0){var p=new[]{new Vector2(-.46f,-.43f),new Vector2(.40f,-.44f),new Vector2(-.64f,-.97f),new Vector2(.58f,-.95f),new Vector2(-.85f,-1.40f),new Vector2(.93f,-1.47f),new Vector2(-.84f,-1.78f),new Vector2(.83f,-1.96f),new Vector2(-.61f,-.71f)}[n];return new Vector3(p.x,p.y,-.5f);}
   if(f==1){return new Vector3(n%2==0?-.54f:.29f,new[]{-1.82f,-2.13f,-2.45f}[n/2],-.58f);}
   if(f==2){if(n<6){normal=Vector3.forward;return new Vector3(n%2==0?-.21f:.21f,new[]{-.20f,.17f,.53f}[n/2],.35f);}if(n==11){normal=Vector3.up;return new Vector3(0,3.61f,-.04f);}normal=n%2==0?Vector3.left:Vector3.right;return new Vector3(n%2==0?-.32f:.32f,new[]{1.05f,1.43f,2.02f,2.47f,3.02f}[n-6],.04f);}
   if(f==3){normal=Vector3.forward;return new Vector3(n%2==0?-.35f:.35f,3.78f+(n/2)*.40f,.33f);}
   if(f==4){normal=Vector3.forward;return new Vector3(new[]{.25f,1.12f,.24f,1.13f,.25f,1.11f,.69f,.69f,.69f}[n],new[]{-.61f,-.60f,-1.18f,-1.20f,-1.75f,-1.75f,-.48f,-1.88f,-1.12f}[n],.48f);}
   if(f==5){normal=Vector3.forward;return new Vector3(new[]{-.90f,.34f,-.91f,.34f,-.91f,.35f,-.57f,-.03f,-.28f}[n],new[]{-1.98f,-1.98f,-2.48f,-2.50f,-2.98f,-2.98f,-1.91f,-3.06f,-2.48f}[n],.48f);}
   if(f==6){return new Vector3(n%2==0?-.46f:.34f,-.48f+(n/2)*-.267f+(n%2==0?.018f:-.018f),-.41f);}
   if(f==7){normal=Vector3.forward;return new Vector3(new[]{.34f,.69f,1.04f}[n%3],new[]{-.65f,-1.17f,-1.70f}[n/3],.35f);}
   if(f==8){if(n<6)return new Vector3(n%2==0?-.47f:.23f,new[]{-1.85f,-2.14f,-2.43f}[n/2],-.40f);normal=Vector3.forward;return new Vector3(n%2==0?-.80f:.24f,new[]{-2.03f,-2.47f,-2.93f}[(n-6)/2],.36f);}
   if(f==9)return new Vector3(n%2==0?.72f:1.20f,new[]{-2.15f,-2.55f,-2.95f}[n/2],-.51f);
   if(f==10){if(n>=27){normal=Vector3.back;return new Vector3(new[]{1.02f,-1.06f,-.24f}[n-27],new[]{-.55f,-.42f,-3.17f}[n-27],-.32f);}if(n>=24){normal=Vector3.forward;return new Vector3(new[]{-.85f,-.20f,.63f}[n-24],new[]{-.83f,-.58f,-.52f}[n-24],.28f);}var front=new[]{new Vector2(-.97f,.30f),new Vector2(-1.40f,-1.65f),new Vector2(-1.45f,-2.38f),new Vector2(-.82f,-3.12f),new Vector2(.22f,-3.26f),new Vector2(1.03f,-2.96f),new Vector2(1.46f,-2.28f),new Vector2(1.34f,-1.57f)};if(n<16){normal=n<8?Vector3.back:Vector3.forward;var p=front[n%8];if(n>=8)p+=new Vector2(n%2==0?.035f:-.035f,.045f);return new Vector3(p.x,p.y,n<8?-.32f:.28f);}normal=n<20?Vector3.left:Vector3.right;return new Vector3(n<20?-1.7f:1.7f,new[]{-.55f,-1.65f,-2.31f,-2.90f}[n%4],n%2==0?-.04f:.06f);}
   return new Vector3(n%2==0?.77f:1.15f,new[]{-2.19f,-2.56f,-2.92f}[n/2],-.38f);
  }
  private Transform GuitarPaint(string name,Transform parent,Vector3 p,Vector3 size,Material material){var t=RoundedBody(name,parent,p,size,Mathf.Min(size.x,size.y,size.z)*.25f,material);foreach(var c in t.GetComponents<Collider>())c.enabled=false;return t;}
  private void GuitarRod(string name,Transform parent,Vector3 a,Vector3 b,float width,Material material,bool decorative=false){var t=RoundedBody(name,parent,(a+b)*.5f,new Vector3(width,(b-a).magnitude,width),width*.3f,material);t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);if(decorative)foreach(var c in t.GetComponents<Collider>())c.enabled=false;}
  private static Vector2[] GuitarSmooth(Vector2[] points){var result=new List<Vector2>();for(int i=0;i<points.Length;i++)for(int k=0;k<4;k++){float t=k/4f;var a=points[(i+points.Length-1)%points.Length];var b=points[i];var c=points[(i+1)%points.Length];var d=points[(i+2)%points.Length];result.Add(.5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t));}return result.ToArray();}
  private void GuitarExtrude(string name,Transform parent,Vector2[] points,float front,float back,Material material){
   var polygon=new List<Vector2>(points);float area=0;for(int i=0;i<polygon.Count;i++){var a=polygon[i];var b=polygon[(i+1)%polygon.Count];area+=a.x*b.y-b.x*a.y;}if(area<0)polygon.Reverse();
   var indices=new List<int>();for(int i=0;i<polygon.Count;i++)indices.Add(i);var faces=new List<int>();int safety=polygon.Count*polygon.Count;
   while(indices.Count>2&&safety-->0){bool cut=false;for(int i=0;i<indices.Count;i++){int a=indices[(i+indices.Count-1)%indices.Count],b=indices[i],c=indices[(i+1)%indices.Count];var ab=polygon[b]-polygon[a];var ac=polygon[c]-polygon[a];if(ab.x*ac.y-ab.y*ac.x<=.000001f)continue;bool inside=false;foreach(int v in indices){if(v==a||v==b||v==c)continue;var p=polygon[v];var u=polygon[a]-p;var w=polygon[b]-p;var z=polygon[c]-p;if(u.x*w.y-u.y*w.x>=-.000001f&&w.x*z.y-w.y*z.x>=-.000001f&&z.x*u.y-z.y*u.x>=-.000001f){inside=true;break;}}if(inside)continue;faces.AddRange(new[]{a,b,c});indices.RemoveAt(i);cut=true;break;}if(!cut)break;}
   if(indices.Count>2)Debug.LogError("Unable to triangulate guitar surface: "+name);
   var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();int n=polygon.Count;
   foreach(float z in new[]{front,back})foreach(var p in polygon){vertices.Add(new Vector3(p.x,p.y,z));uv.Add(new Vector2((p.x+1.85f)/3.70f,(p.y+3.55f)/4.65f));}
   for(int i=0;i<faces.Count;i+=3){triangles.AddRange(new[]{faces[i+2],faces[i+1],faces[i]});triangles.AddRange(new[]{faces[i]+n,faces[i+1]+n,faces[i+2]+n});}
   for(int i=0;i<n;i++){int j=(i+1)%n,k=vertices.Count;var a=polygon[i];var b=polygon[j];vertices.AddRange(new[]{new Vector3(a.x,a.y,front),new Vector3(b.x,b.y,front),new Vector3(b.x,b.y,back),new Vector3(a.x,a.y,back)});uv.AddRange(new[]{new Vector2((a.x+1.85f)/3.7f,(a.y+3.55f)/4.65f),new Vector2((b.x+1.85f)/3.7f,(b.y+3.55f)/4.65f),new Vector2((b.x+1.85f)/3.7f,(b.y+3.55f)/4.65f),new Vector2((a.x+1.85f)/3.7f,(a.y+3.55f)/4.65f)});triangles.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});}
   var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
  }
 }
}
