using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle { public partial class Radio3DPrototypeBootstrap {
 static readonly Quaternion WaffleLidRotation=Quaternion.Euler(75,0,0);
 static Vector3 WaffleLidPoint(Vector3 p)=>new Vector3(0,2.05f,1.01f)+WaffleLidRotation*p;
 protected void BuildWaffleIron(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
 Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Background");
 toy=new GameObject("Rotating Waffle Iron").transform;var recipe=new WorkshopWaffleIronRecipe();plates=new Radio3DPlate[10];
 for(int f=0;f<10;f++){plates[f]=new GameObject(recipe.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
 var enamel=ArcadeFinish(new Color(.91f,.70f,.24f),.22f,.68f);var cream=Material(new Color(.97f,.91f,.70f));var chrome=ArcadeFinish(new Color(.68f,.74f,.76f),.76f,.85f);var dark=ArcadeFinish(new Color(.055f,.065f,.075f),.16f,.42f);var rubber=Material(new Color(.025f,.029f,.032f));var copper=ArcadeFinish(new Color(.61f,.29f,.13f),.5f,.6f);var red=Material(new Color(.82f,.08f,.025f));
 WaffleBox("Butter Yellow Upper Shell",plates[0].transform,new Vector3(0,.16f,0),new Vector3(3.65f,.32f,2.85f),.15f,enamel,true);
 WaffleBox("Chrome Upper Lip",plates[0].transform,new Vector3(0,.005f,0),new Vector3(3.70f,.06f,2.88f),.09f,chrome,true);
 WaffleBox("Art Deco Lid Badge",plates[0].transform,new Vector3(0,.335f,0),new Vector3(.85f,.035f,.32f),.10f,chrome,true);
 foreach(float x in new[]{-1.25f,1.25f})WaffleBox("Enamel Lid Accent",plates[0].transform,new Vector3(x,.333f,0),new Vector3(.065f,.025f,1.9f),.02f,cream,true);
 WaffleBox("Ivory Control Fascia",plates[1].transform,new Vector3(0,-.015f,-1.49f),new Vector3(3.2f,.70f,.17f),.10f,cream,false);
 var dial=Shape("Chrome Heat Dial",PrimitiveType.Cylinder,plates[1].transform,new Vector3(0,0,-1.65f),new Vector3(.47f,.08f,.47f),chrome);dial.localRotation=Quaternion.Euler(90,0,0);
 WaffleBox("Dial Pointer",plates[1].transform,new Vector3(0,.11f,-1.74f),new Vector3(.035f,.14f,.025f),.01f,dark,false);
 foreach(float x in new[]{-.62f,.62f}){var light=Shape("Ready Indicator",PrimitiveType.Sphere,plates[1].transform,new Vector3(x,.04f,-1.61f),Vector3.one*.13f,x<0?red:enamel);light.GetComponent<Collider>().enabled=false;}
 WaffleGrid(plates[2].transform,true,dark,chrome);WaffleGrid(plates[3].transform,false,dark,chrome);
 WaffleBox("Upper Copper Heating Bed",plates[4].transform,new Vector3(0,-.07f,0),new Vector3(3.22f,.14f,2.42f),.10f,copper,true);
 WaffleBox("Lower Copper Heating Bed",plates[5].transform,new Vector3(0,-.035f,0),new Vector3(3.18f,.16f,2.40f),.10f,copper,false);
 WaffleBox("Yellow Lower Base",plates[6].transform,new Vector3(0,-.44f,0),new Vector3(3.65f,.19f,2.86f),.13f,enamel,false);
 foreach(float x in new[]{-1.72f,1.72f})WaffleBox("Yellow Side Wall",plates[6].transform,new Vector3(x,-.16f,0),new Vector3(.21f,.50f,2.78f),.095f,enamel,false);
 WaffleBox("Rear Enamel Rail",plates[6].transform,new Vector3(0,-.16f,1.32f),new Vector3(3.44f,.50f,.20f),.06f,enamel,false);
 foreach(float x in new[]{-1.74f,1.74f})for(int k=0;k<5;k++){var vent=Shape("Side Vent",PrimitiveType.Cube,plates[6].transform,new Vector3(x*1.052f,-.29f,-.7f+k*.32f),new Vector3(.02f,.10f,.17f),dark);vent.GetComponent<Collider>().enabled=false;}
 foreach(float x in new[]{-1.20f,1.20f}){WaffleBox("Chrome Hinge Mount",plates[7].transform,new Vector3(x,.20f,1.36f),new Vector3(.48f,.80f,.32f),.09f,chrome,false);KitTube("Hinge Barrel",plates[7].transform,new Vector3(x,.53f,1.38f),Vector3.right,.19f,0,.65f,chrome);}
 WaffleBox("Hinge Cross Bar",plates[7].transform,new Vector3(0,.20f,1.45f),new Vector3(2.8f,.25f,.25f),.08f,chrome,false);
 foreach(float x in new[]{-1.18f,1.18f}){WaffleBox("Handle Chrome Bracket",plates[8].transform,new Vector3(x,.13f,-1.50f),new Vector3(.38f,.35f,.43f),.08f,chrome,true);}
 WaffleBox("Black Stay Cool Handle",plates[8].transform,new Vector3(0,.13f,-1.80f),new Vector3(2.85f,.36f,.30f),.14f,rubber,true);
 foreach(float x in new[]{-1.25f,1.25f})foreach(float z in new[]{-.91f,.91f})WaffleBox("Rubber Foot",plates[9].transform,new Vector3(x,-.68f,z),new Vector3(.63f,.42f,.59f),.12f,rubber,false);
 foreach(float x in new[]{-1.25f,1.25f})WaffleBox("Rubber Foot Bridge",plates[9].transform,new Vector3(x,-.66f,0),new Vector3(.40f,.20f,1.9f),.07f,rubber,false);
 foreach(var part in plates)foreach(Transform child in part.transform)child.localPosition-=Vector3.up*1.45f;
 foreach(var col in toy.GetComponentsInChildren<Collider>()){if(!col.enabled || col is MeshCollider)continue;var mesh=col.GetComponent<MeshFilter>();if(mesh==null)continue;col.enabled=false;col.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;}
 screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
 for(int f=0;f<10;f++){var heads=new Radio3DScrew[recipe.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var p=WaffleSocket(f,n,out normal)-Vector3.up*1.45f;p=SeatOnPart(toy,plates[f],p,normal);int c=recipe.Colors[f][n];var head=Screw(recipe.Names[f]+" "+n,toy,p,normal,palette[c],dark);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(head.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?rubber:cream;}head.Initialize((ScrewColorId)c);heads[n]=head;screws.Add(head);}plates[f].Configure(heads,f==1?Vector3.back:f==9?Vector3.down:Vector3.up);}
 foreach(var part in plates)part.RefreshObstructions();toy.localRotation=Quaternion.Euler(-10,-24,0);
 }
 void WaffleBox(string name,Transform parent,Vector3 p,Vector3 size,float radius,Material mat,bool lid){var item=RoundedBody(name,parent,lid?WaffleLidPoint(p):p,size,radius,mat);if(lid)item.localRotation=WaffleLidRotation;}
 void WaffleGrid(Transform parent,bool lid,Material dark,Material chrome){float y=lid?-.245f:.285f;WaffleBox("Cast Iron Cooking Plate",parent,new Vector3(0,y,0),new Vector3(3.28f,.18f,2.46f),.09f,dark,lid);float face=y+(lid?-.11f:.11f);for(int i=0;i<7;i++)WaffleBox("Waffle Grid Rib",parent,new Vector3(-1.35f+i*.45f,face,0),new Vector3(.065f,.065f,2.20f),.015f,dark,lid);for(int i=0;i<5;i++)WaffleBox("Cross Waffle Rib",parent,new Vector3(0,face,-.90f+i*.45f),new Vector3(3.0f,.065f,.065f),.015f,dark,lid);}
 static Vector3 WaffleSocket(int f,int n,out Vector3 normal){normal=Vector3.up;Vector3 p;
 if(f==0 || f==2 || f==4){bool upper=f!=4 || n>=6;normal=f==0 || upper&&f==4?Vector3.up:Vector3.down;float y=f==0?.55f:f==2?-.55f:upper?.08f:-.20f;int k=f==4?n%6:n;p=new Vector3(-1.25f+(k%4)*.83f+(k/4==1?.06f:0),y,-.85f+(k/4)*.82f);if(f==4)p=new Vector3(-1.15f+(k%3)*1.15f,y,k<3?-.55f:.55f);normal=WaffleLidRotation*normal;return WaffleLidPoint(p);}
 if(f==1){normal=Vector3.back;return new Vector3(-1.35f+(n%3)*1.35f+(n/3==1?.055f:n/3==2?-.045f:0),-.25f+(n/3)*.25f,-1.85f);}
 if(f==3)return new Vector3(-1.20f+(n%3)*1.20f+(n/3==1?.07f:0),.58f,-.85f+(n/3)*.85f);
 if(f==5){if(n<6)return new Vector3(-1.15f+(n%3)*1.15f,.10f,n<3?-.65f:.65f);normal=Vector3.back;return new Vector3(-1.10f+(n-6)*1.10f,-.035f,-1.40f);}
 if(f==6){if(n<6){normal=n<3?Vector3.left:Vector3.right;return new Vector3(n<3?-2f:2f,-.15f,-.90f+(n%3)*.90f);}normal=Vector3.down;return new Vector3(-1.1f+(n-6)*1.1f,-.70f,0);}
 if(f==7){normal=Vector3.forward;return n<6?new Vector3(n<3?-1.2f:1.2f,-.04f+(n%3)*.25f,1.85f):new Vector3(-.65f+(n-6)*.65f,.2f,1.85f);}
 if(f==8){normal=WaffleLidRotation*Vector3.back;return WaffleLidPoint(new Vector3(-1.15f+n*.46f,.13f+(n%2==0?.03f:-.03f),-2.10f));}
 normal=Vector3.down;return new Vector3(n<3?-1.25f:1.25f,-1.03f,n%3==0?-.91f:n%3==1?.91f:0);}
} }




