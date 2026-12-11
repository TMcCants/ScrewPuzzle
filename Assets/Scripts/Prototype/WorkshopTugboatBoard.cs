using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildTugboat(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Seaside-Workshop-Background","Seaside Workshop Background");
   toy=new GameObject("Rotating Tugboat").transform;var recipe=new WorkshopTugboatRecipe();plates=new Radio3DPlate[recipe.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var red=ArcadeFinish(new Color(.69f,.045f,.035f),.10f,.55f);var ivory=ArcadeFinish(new Color(.96f,.94f,.83f),.04f,.48f);
   var navy=ArcadeFinish(new Color(.025f,.13f,.22f),.13f,.55f);var brass=ArcadeFinish(new Color(.85f,.60f,.23f),.38f,.62f);
   var chrome=ArcadeFinish(new Color(.75f,.81f,.82f),.42f,.63f);var glass=ArcadeFinish(new Color(.12f,.52f,.67f),.25f,.82f);
   var teak=Material(new Color(.52f,.29f,.13f));var dark=Material(new Color(.025f,.033f,.037f));var circuit=Material(new Color(.035f,.27f,.20f));
   RoundedBody("Navy Wheelhouse Roof",plates[0].transform,new Vector3(0,1.79f,-1.10f),new Vector3(1.85f,.16f,1.65f),.12f,navy);
   foreach(float x in new[]{-.76f,.76f})RoundedBody("Roof Brass Rail",plates[0].transform,new Vector3(x,1.90f,-1.10f),new Vector3(.055f,.06f,1.15f),.025f,brass);
   RoundedBody("Ivory Engine Hatch",plates[1].transform,new Vector3(0,.32f,1.25f),new Vector3(1.22f,.15f,1.28f),.09f,ivory);
   foreach(float x in new[]{-.53f,.53f})RoundedBody("Engine Hatch Hinge",plates[1].transform,new Vector3(x,.41f,1.25f),new Vector3(.055f,.035f,.92f),.018f,brass);
   RoundedBody("Wheelhouse Interior",plates[2].transform,new Vector3(0,.50f,-1.10f),new Vector3(1.40f,.12f,1.25f),.045f,teak);
   RoundedBody("Engine Room Bed",plates[3].transform,new Vector3(0,-.02f,1.25f),new Vector3(1.12f,.12f,1.14f),.045f,chrome);
   foreach(float x in new[]{-.79f,.79f}){
    RoundedBody("Ivory Cabin Side",plates[4].transform,new Vector3(x,1.15f,-1.10f),new Vector3(.14f,1.10f,1.45f),.055f,ivory);
    RoundedBody("Blue Side Window",plates[4].transform,new Vector3(x*1.105f,1.36f,-1.10f),new Vector3(.025f,.24f,.70f),.045f,glass);
   }
   foreach(float z in new[]{-1.82f,-.38f}){
    RoundedBody("Ivory Cabin End",plates[4].transform,new Vector3(0,1.15f,z),new Vector3(1.70f,1.10f,.14f),.055f,ivory);
    foreach(float x in new[]{-.40f,.40f})RoundedBody("Blue Wheelhouse Window",plates[4].transform,new Vector3(x,1.36f,z+(z< -1?-.08f:.08f)),new Vector3(.58f,.30f,.025f),.04f,glass);
   }
   KitTube("Cherry Funnel",plates[5].transform,new Vector3(0,1.32f,.20f),Vector3.up,.34f,.25f,1.95f,red);
   foreach(float y in new[]{.45f,2.25f})KitTube("Navy Funnel Collar",plates[5].transform,new Vector3(0,y,.20f),Vector3.up,.40f,.25f,.12f,navy);
   KitTube("Funnel Brass Band",plates[5].transform,new Vector3(0,1.70f,.20f),Vector3.up,.35f,.33f,.10f,brass);
   TugHull(plates[6].transform,red,ivory);
   TugDeck(plates[7].transform,teak);
   RoundedBody("Tow Winch Bed",plates[8].transform,new Vector3(0,.40f,-2.28f),new Vector3(1.16f,.20f,.82f),.055f,navy);
   KitTube("Brass Tow Drum",plates[8].transform,new Vector3(0,.73f,-2.28f),Vector3.right,.22f,0,.70f,brass);
   foreach(float x in new[]{-.38f,.38f})KitTube("Tow Drum Cheek",plates[8].transform,new Vector3(x,.73f,-2.28f),Vector3.right,.27f,.12f,.065f,chrome);
   foreach(float side in new[]{-1f,1f})foreach(float z in new[]{-1.85f,-.55f,.90f}){
    KitTube("Rubber Tire Fender",plates[9].transform,new Vector3(side*(TugWidth(z)+.10f),-.18f,z),Vector3.right,.28f,.14f,.14f,dark);
   }
   RoundedBody("Rubber Bow Bumper",plates[9].transform,new Vector3(0,-.05f,-2.80f),new Vector3(1.28f,.36f,.22f),.10f,dark);
   BoatFin("Navy Tug Rudder",plates[10].transform,new[]{new Vector2(.18f,3.02f),new Vector2(-.15f,3.40f),new Vector2(-1.35f,3.38f),new Vector2(-1.35f,2.99f)},.075f,navy);
   KitRod("Rudder Stock",plates[10].transform,new Vector3(0,-.22f,3.02f),new Vector3(0,.42f,3.02f),.15f,chrome);
   KitRod("Brass Tiller",plates[10].transform,new Vector3(0,.42f,3.02f),new Vector3(0,.42f,1.95f),.16f,brass);
   RoundedBody("Cabin Wiring Bed",plates[11].transform,new Vector3(0,.19f,-1.10f),new Vector3(1.04f,.10f,.96f),.035f,circuit);
   RoundedBody("Engine Wiring Bed",plates[12].transform,new Vector3(0,-.33f,1.25f),new Vector3(.94f,.10f,.92f),.035f,circuit);
   foreach(int f in new[]{11,12})foreach(float x in new[]{-.18f,.18f})RoundedBody("Brass Terminal",plates[f].transform,new Vector3(x,f==11?.28f:-.24f,f==11?-1.10f:1.25f),new Vector3(.07f,.08f,.18f),.018f,brass);
   KitRod("Propeller Shaft",plates[13].transform,new Vector3(0,-.82f,2.25f),new Vector3(0,-.82f,2.90f),.19f,chrome);
   for(int k=0;k<3;k++){float a=k*120;var d=SubmarineRadial(a);var blade=RoundedBody("Brass Tug Propeller Blade",plates[13].transform,new Vector3(0,-.82f,2.80f)+d*.53f,new Vector3(.36f,.86f,.11f),.15f,brass);blade.localRotation=Quaternion.Euler(0,0,-a);}
   foreach(float x in new[]{-1.13f,1.13f}){
    RoundedBody("Side Cleat Pad",plates[14].transform,new Vector3(x,.25f,-.05f),new Vector3(.48f,.12f,.36f),.045f,navy);
    KitRod("Cleat Stem",plates[14].transform,new Vector3(x,.31f,-.05f),new Vector3(x,.51f,-.05f),.075f,brass);
    KitRod("Brass Cleat",plates[14].transform,new Vector3(x,.51f,-.23f),new Vector3(x,.51f,.13f),.08f,brass);
   }
   RoundedBody("Stern Bollard Pad",plates[14].transform,new Vector3(0,.25f,2.17f),new Vector3(.74f,.12f,.38f),.045f,navy);
   KitRod("Stern Bollard",plates[14].transform,new Vector3(0,.31f,2.17f),new Vector3(0,.68f,2.17f),.16f,brass);
   KitRod("Bollard Crossbar",plates[14].transform,new Vector3(0,.68f,1.98f),new Vector3(0,.68f,2.36f),.10f,brass);
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled||collider is MeshCollider)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){
    Vector3 normal;var pos=TugSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=recipe.Colors[f][n];var screw=Screw(recipe.Names[f]+" "+n,toy,pos,normal,palette[c],dark);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);
   }plates[f].Configure(heads,f==6?Vector3.down:f==10||f==13?Vector3.back:Vector3.up);}
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.90f;toy.localRotation=Quaternion.Euler(-14,-48,0);
  }
  private static readonly float[] TugZ={-2.90f,-2.65f,-2.10f,-1f,.50f,1.70f,2.60f};
  private static readonly float[] TugWidths={.25f,.85f,1.20f,1.35f,1.35f,1.25f,1.0f};
  private static readonly float[] TugDepths={.35f,.68f,.90f,1.05f,1.05f,.90f,.65f};
  private static float TugProfile(float z,float[] values){for(int i=1;i<TugZ.Length;i++)if(z<=TugZ[i])return Mathf.Lerp(values[i-1],values[i],Mathf.InverseLerp(TugZ[i-1],TugZ[i],z));return values[values.Length-1];}
  private static float TugWidth(float z)=>TugProfile(z,TugWidths);
  private void TugHull(Transform parent,Material red,Material ivory){
   const int slices=96;var cross=new[]{new Vector2(-1,0),new Vector2(-1,-.18f),new Vector2(-.87f,-.62f),new Vector2(-.50f,-.93f),new Vector2(0,-1),new Vector2(.50f,-.93f),new Vector2(.87f,-.62f),new Vector2(1,-.18f),new Vector2(1,0)};int stride=cross.Length,offset=(slices+1)*stride;
   var vertices=new List<Vector3>();var tris=new List<int>();
   for(int side=0;side<2;side++)for(int i=0;i<=slices;i++){float z=Mathf.Lerp(-2.9f,2.6f,i/(float)slices),w=TugWidth(z),d=TugProfile(z,TugDepths);foreach(var p in cross)vertices.Add(new Vector3(p.x*(w-(side==1?.075f:0)),.15f+p.y*(d-(side==1?.075f:0)),z));}
   for(int side=0;side<2;side++)for(int i=0;i<slices;i++)for(int j=0;j<stride-1;j++){int a=side*offset+i*stride+j,b=a+stride;tris.AddRange(side==0?new[]{a,a+1,b,a+1,b+1,b}:new[]{a,b,a+1,a+1,b,b+1});}
   for(int i=0;i<slices;i++)foreach(int j in new[]{0,stride-1}){int a=i*stride+j,b=a+stride;tris.AddRange(j==0?new[]{a,a+offset,b,b,a+offset,b+offset}:new[]{a,b,a+offset,b,b+offset,a+offset});}
   foreach(int i in new[]{0,slices})for(int j=0;j<stride-1;j++){int a=i*stride+j,b=a+offset;tris.AddRange(i==0?new[]{a,a+1,b,a+1,b+1,b}:new[]{a,b,a+1,a+1,b,b+1});}
   PianoMesh("Cherry Hollow Tug Hull",parent,vertices,tris,red);
   foreach(float end in new[]{-2.90f,2.62f}){vertices=new List<Vector3>{new Vector3(0,-.08f,end)};tris=new List<int>();foreach(var p in cross)vertices.Add(new Vector3(p.x*TugWidth(end),.15f+p.y*TugProfile(end,TugDepths),end));for(int j=0;j<cross.Length;j++){int a=j+1,b=(j+1)%cross.Length+1;tris.AddRange(end>0?new[]{0,a,b}:new[]{0,b,a});}PianoMesh("Solid Tug Transom",parent,vertices,tris,red);}
   foreach(float side in new[]{-1f,1f}){vertices=new List<Vector3>();tris=new List<int>();for(int i=0;i<=slices;i++){float z=Mathf.Lerp(-2.88f,2.59f,i/(float)slices),d=TugProfile(z,TugDepths);foreach(float t in new[]{.045f,.14f})vertices.Add(new Vector3(side*(TugWidth(z)+.005f),.15f-d*t,z));if(i<slices){int k=i*2;tris.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3,k,k+1,k+2,k+1,k+3,k+2});}}PianoMesh("Ivory Tug Waterline",parent,vertices,tris,ivory);}
  }
  private void TugDeck(Transform parent,Material teak){
   var xs=new[]{-1.30f,-1.18f,-1.04f,-.90f,-.73f,-.59f,-.40f,-.20f,0,.20f,.40f,.59f,.73f,.90f,1.04f,1.18f,1.30f};var zs=new[]{-2.8f,-2.6f,-2.35f,-2.1f,-1.85f,-1.6f,-1.3f,-1.0f,-.7f,-.35f,-.1f,.2f,.4f,.61f,.9f,1.2f,1.5f,1.91f,2.1f,2.3f,2.55f};var v=new List<Vector3>();var t=new List<int>();
   for(int i=0;i<xs.Length-1;i++)for(int j=0;j<zs.Length-1;j++){float x=(xs[i]+xs[i+1])*.5f,z=(zs[j]+zs[j+1])*.5f;if(Mathf.Abs(x)<.73f&&z> -1.85f&&z<-.35f||Mathf.Abs(x)<.59f&&z>.61f&&z<1.91f)continue;if(Mathf.Max(Mathf.Abs(xs[i]),Mathf.Abs(xs[i+1]))>Mathf.Min(TugWidth(zs[j]),TugWidth(zs[j+1]))-.025f)continue;int k=v.Count;v.AddRange(new[]{new Vector3(xs[i],.15f,zs[j]),new Vector3(xs[i+1],.15f,zs[j]),new Vector3(xs[i],.15f,zs[j+1]),new Vector3(xs[i+1],.15f,zs[j+1])});t.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});}PianoMesh("Working Deck With Open Wells",parent,v,t,teak);
  }
  private static Vector3 TugSocket(int f,int n,out Vector3 normal){
   normal=Vector3.up;
   if(f==0)return new Vector3(-.65f+(n%4)*.4333333f,1.95f,-1.70f+(n/4)*.60f);
   if(f==1)return new Vector3(-.45f+(n%4)*.30f,.46f,.83f+(n/4)*.42f);
   if(f==2)return new Vector3(-.51f+(n%4)*.34f,.64f,-1.55f+(n/4)*.45f);
   if(f==3)return new Vector3(-.42f+(n%4)*.28f,.12f,.86f+(n/4)*.39f);
   if(f==4){if(n<3){normal=Vector3.back;return new Vector3(-.60f+n*.60f,.82f,-1.98f);}normal=n<6?Vector3.left:Vector3.right;return new Vector3(n<6?-.98f:.98f,new[]{.80f,1.12f,1.56f}[n%3],-1.10f);}
   if(f==5){float a=(n%3)*120+20;normal=new Vector3(Mathf.Sin(a*Mathf.Deg2Rad),0,Mathf.Cos(a*Mathf.Deg2Rad));return new Vector3(0,1.10f+(n/3)*.45f,.20f)+normal*.45f;}
   if(f==6){if(n<6){float z=new[]{-2.10f,-.30f,1.65f}[n%3];normal=n<3?Vector3.left:Vector3.right;return new Vector3((n<3?-1:1)*(TugWidth(z)+.08f),-.40f,z);}normal=Vector3.forward;return new Vector3(-.60f+(n-6)*.60f,-.20f,2.78f);}
   if(f==7){if(n==8)return new Vector3(0,.28f,-2.30f);float z=new[]{-1.65f,-.60f,.65f,2.16f}[n/2],x=n/2==0?1.07f:n/2==3?.94f:1.14f;return new Vector3((n%2==0?-1:1)*x,.28f,z);}
   if(f==8)return new Vector3(-.40f+(n%3)*.40f,1.10f,-2.58f+(n/3)*.30f);
   if(f==9){if(n<6){float z=new[]{-1.85f,-.55f,.90f}[n%3];normal=n<3?Vector3.left:Vector3.right;return new Vector3((n<3?-1:1)*(TugWidth(z)+.25f),.03f,z);}normal=Vector3.back;return new Vector3(-.42f+(n-6)*.42f,-.05f,-3.04f);}
   if(f==10){if(n<6){normal=n<3?Vector3.left:Vector3.right;return new Vector3(n<3?-.16f:.16f,new[]{-.35f,-.70f,-1.05f}[n%3],3.16f);}return new Vector3(0,.60f,2.12f+(n-6)*.30f);}
   if(f==11||f==12)return new Vector3(-.36f+(n%3)*.36f,f==11?.32f:-.20f,(f==11?-1.10f:1.25f)+(n<3?-.32f:.32f));
   if(f==13){normal=Vector3.forward;return new Vector3(0,-.82f,2.96f)+SubmarineRadial((n/2)*120)*(n%2==0?.37f:.70f);}
   if(n<4)return new Vector3((n<2?-1.13f:1.13f)+(n%2==0?-.15f:.15f),.40f,-.05f);return new Vector3(n==4?-.25f:.25f,.40f,2.17f);
  }
 }
}
