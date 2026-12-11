using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle { public partial class Radio3DPrototypeBootstrap {
protected void BuildPieDisplayCase(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates) {
Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Background");
toy=new GameObject("Rotating Pie Display Case").transform;var r=new WorkshopPieDisplayCaseRecipe();plates=new Radio3DPlate[12];for(int f=0;f<12;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
var berry=ArcadeFinish(new Color(.39f,.10f,.18f),.22f,.65f);var ivory=ArcadeFinish(new Color(.96f,.89f,.72f),.12f,.5f);var chrome=ArcadeFinish(new Color(.74f,.81f,.86f),.4f,.75f);var brass=ArcadeFinish(new Color(.76f,.53f,.20f),.4f,.6f);var crust=Material(new Color(.80f,.48f,.18f));var filling=Material(new Color(.47f,.045f,.065f));var dark=Material(new Color(.025f,.03f,.035f));var glass=Material(new Color(.72f,.94f,.96f));glass.shader=Resources.Load<Shader>("Art/Workshop/ClawGlass");
// Glass doors are real surfaces, so inner shelf screws stay physically covered.
RoundedBody("Clear Sliding Doors",plates[0].transform,new Vector3(0,.40f,-1.22f),new Vector3(4.36f,2.70f,.035f),.01f,glass);
foreach(float y in new[]{-.96f,1.76f})RoundedBody("Door Chrome Rail",plates[0].transform,new Vector3(0,y,-1.24f),new Vector3(4.48f,.16f,.16f),.035f,chrome);
foreach(float x in new[]{-2.18f,0,2.18f})RoundedBody("Door Upright",plates[0].transform,new Vector3(x,.40f,-1.25f),new Vector3(.14f,2.72f,.16f),.035f,chrome);
foreach(float x in new[]{-.22f,.22f})RoundedBody("Brass Sliding Handle",plates[0].transform,new Vector3(x,.40f,-1.40f),new Vector3(.10f,.60f,.12f),.035f,brass);
RoundedBody("Berry Rear Service Panel",plates[1].transform,new Vector3(0,.40f,1.16f),new Vector3(4.36f,2.72f,.14f),.08f,berry);
for(int i=0;i<7;i++)RoundedBody("Rear Vent Inlay",plates[1].transform,new Vector3(-.72f+i*.24f,.45f,1.238f),new Vector3(.10f,.72f,.008f),.025f,dark);
RoundedBody("Rounded Berry Crown",plates[2].transform,new Vector3(0,1.98f,0),new Vector3(4.92f,.40f,2.66f),.17f,berry);RoundedBody("Ivory Crown Stripe",plates[2].transform,new Vector3(0,1.97f,-1.345f),new Vector3(4.45f,.15f,.025f),.045f,ivory);
foreach(int f in new[]{3,4}){float y=f==3?.92f:-.04f;RoundedBody("Chrome Display Shelf",plates[f].transform,new Vector3(0,y,0),new Vector3(4.25f,.14f,2.14f),.04f,chrome);RoundedBody("Ivory Shelf Lip",plates[f].transform,new Vector3(0,y,-1.10f),new Vector3(4.25f,.16f,.12f),.035f,ivory);}
foreach(int f in new[]{5,6}){float y=f==5?1.08f:.12f;RoundedBody("Pie Serving Tray",plates[f].transform,new Vector3(0,y,0),new Vector3(4.04f,.10f,1.96f),.06f,ivory);foreach(float x in new[]{-1.18f,0,1.18f}){KitTube("Fluted Pie Dish",plates[f].transform,new Vector3(x,y+.08f,0),Vector3.up,.49f,0,.12f,chrome);KitTube("Golden Pie Crust",plates[f].transform,new Vector3(x,y+.17f,0),Vector3.up,.46f,0,.14f,crust);KitTube("Berry Pie Filling",plates[f].transform,new Vector3(x,y+.25f,0),Vector3.up,.39f,0,.04f,f==5?filling:crust);for(int k=-2;k<=2;k++){float z=k*.12f;float half=Mathf.Sqrt(.37f*.37f-z*z);KitRod("Lattice Pastry",plates[f].transform,new Vector3(x-half,y+.28f,z),new Vector3(x+half,y+.28f,z),.025f,ivory);KitRod("Crossed Pastry",plates[f].transform,new Vector3(x+z,y+.29f,-half),new Vector3(x+z,y+.29f,half),.025f,crust);}}}
foreach(float x in new[]{-2.28f,2.28f}){RoundedBody("Side Glass",plates[7].transform,new Vector3(x,.40f,0),new Vector3(.035f,2.70f,2.16f),.01f,glass);foreach(float z in new[]{-1.10f,1.10f})RoundedBody("Berry Corner Post",plates[7].transform,new Vector3(x,.40f,z),new Vector3(.22f,2.80f,.22f),.055f,berry);}
RoundedBody("Berry Menu Fascia",plates[8].transform,new Vector3(0,-1.20f,-1.25f),new Vector3(4.65f,.48f,.18f),.08f,berry);RoundedBody("Ivory Menu Plaque",plates[8].transform,new Vector3(0,-1.20f,-1.352f),new Vector3(1.45f,.30f,.025f),.05f,ivory);
RoundedBody("Brass Drawer Face",plates[9].transform,new Vector3(0,-1.20f,-.93f),new Vector3(3.9f,.37f,.13f),.04f,brass);RoundedBody("Drawer Bottom",plates[9].transform,new Vector3(0,-1.37f,0),new Vector3(3.90f,.07f,1.95f),.02f,ivory);
foreach(float x in new[]{-1.80f,0,1.80f})RoundedBody("Rubber Counter Feet",plates[10].transform,new Vector3(x,-1.80f,0),new Vector3(.64f,.35f,1.85f),.10f,dark);
RoundedBody("Weighted Berry Base",plates[11].transform,new Vector3(0,-1.52f,0),new Vector3(4.85f,.25f,2.58f),.11f,berry);RoundedBody("Chrome Base Lip",plates[11].transform,new Vector3(0,-1.40f,0),new Vector3(4.92f,.06f,2.62f),.025f,chrome);
foreach(var c in toy.GetComponentsInChildren<Collider>()){if(!c.enabled || c is MeshCollider)continue;var m=c.GetComponent<MeshFilter>();if(m==null)continue;c.enabled=false;c.gameObject.AddComponent<MeshCollider>().sharedMesh=m.sharedMesh;}
screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
for(int f=0;f<12;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var p=PieCaseSocket(f,n,out normal);p=SeatOnPart(toy,plates[f],p,normal);int c=r.Colors[f][n];var h=Screw(r.Names[f]+" "+n,toy,p,normal,palette[c],dark);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(h.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}h.Initialize((ScrewColorId)c);heads[n]=h;screws.Add(h);}plates[f].Configure(heads,f==0||f==8||f==9?Vector3.back:f==1?Vector3.forward:f==10||f==11?Vector3.down:Vector3.up);}foreach(var part in plates)part.RefreshObstructions();toy.localRotation=Quaternion.Euler(-12,-26,0);
}
static Vector3 PieCaseSocket(int f,int n,out Vector3 normal){normal=Vector3.back;
if(f==0){if(n<8)return new Vector3(-1.80f+(n%4)*1.20f,n<4?-.96f:1.76f,-1.55f);return new Vector3(n<10?-2.18f:2.18f,-.45f+(n%2)*1.65f,-1.55f);}
if(f==1){normal=Vector3.forward;return new Vector3(-1.80f+(n%4)*1.20f+(n%2==0?.06f:-.06f),-.65f+(n/4)*1.05f+(n%2==0?.05f:-.05f),1.50f);}
if(f==2){normal=Vector3.up;return new Vector3(-2.0f+(n%4)*1.33f,2.40f,-.98f+(n/4)*.98f);}
if(f==3||f==4){float y=f==3?.92f:-.04f;return new Vector3(-1.80f+(n%9)*.45f,y+(n%2==0?.035f:-.035f),-1.40f);}
if(f==5||f==6){normal=Vector3.up;float y=f==5?1.08f:.12f;return new Vector3(-1.72f+(n%5)*.86f,y+.40f,n<5?-.85f:.85f);}
if(f==7){normal=n<6?Vector3.left:Vector3.right;return new Vector3(n<6?-2.60f:2.60f,-.60f+(n%3)*.98f,(n%6)<3?-.0f:.62f);}
if(f==8||f==9)return new Vector3(-1.72f+n*.43f,-1.20f+(n%2==0?.055f:-.055f),f==8?-1.60f:-1.10f);
normal=Vector3.down;if(f==10)return new Vector3(-1.80f+(n%3)*1.80f,-2.20f,-.65f+(n/3)*.65f);
return new Vector3(-1.20f+(n%3)*1.20f,-1.80f,-.93f+(n/3)*.93f);
}
}}
