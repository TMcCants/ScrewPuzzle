using System.Collections.Generic;using UnityEngine;
namespace ScrewPuzzle {public partial class Radio3DPrototypeBootstrap {
 private static float MusicBoxTopY(int f)=>f==0?1.65f:f==16?-1.15f:f==17?-1.45f:1.55f-f*.15f;
 private static float MusicBoxFrontZ(int f)=>-2.10f+(f-1)*.15f;
 protected void BuildMusicBox(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
 Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");toy=new GameObject("Rotating Clockwork Music Box").transform;var r=new WorkshopMusicBoxRecipe();plates=new Radio3DPlate[r.Names.Length];for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
 var wood=ArcadeFinish(new Color(.42f,.12f,.035f),.04f,.57f);var edge=ArcadeFinish(new Color(.21f,.065f,.018f),.03f,.54f);var gold=ArcadeFinish(new Color(.91f,.65f,.23f),.42f,.65f);var brass=ArcadeFinish(new Color(.48f,.29f,.08f),.32f,.52f);var silver=ArcadeFinish(new Color(.77f,.82f,.86f),.56f,.67f);var dark=ArcadeFinish(new Color(.13f,.16f,.18f),.22f,.44f);var ivory=Material(new Color(.97f,.93f,.81f));var black=Material(new Color(.018f,.014f,.011f));
 RoundedBody("Carved Walnut Lid",plates[0].transform,new Vector3(0,1.65f,0),new Vector3(6f,.22f,4.20f),.14f,wood);
 foreach(float x in new[]{-2.68f,2.68f})KitRod("Lid Gold Border",plates[0].transform,new Vector3(x,1.78f,-1.78f),new Vector3(x,1.78f,1.78f),.035f,gold,true);
 foreach(float z in new[]{-1.78f,1.78f})KitRod("Lid Gold Border",plates[0].transform,new Vector3(-2.68f,1.78f,z),new Vector3(2.68f,1.78f,z),.035f,gold,true);
 foreach(var center in new[]{new Vector3(.90f,1.78f,.55f),new Vector3(1.45f,1.78f,.85f)}){KitTube("Inlaid Music Note",plates[0].transform,center,Vector3.up,.17f,0,.025f,gold);KitRod("Music Note Stem",plates[0].transform,center,center+Vector3.back*.72f,.045f,gold,true);}KitRod("Music Note Beam",plates[0].transform,new Vector3(.90f,1.78f,-.17f),new Vector3(1.45f,1.78f,.13f),.065f,gold,true);
 RoundedBody("Front Walnut Cabinet",plates[1].transform,new Vector3(0,0,-2.10f),new Vector3(5.80f,2.72f,.18f),.12f,wood);
 RoundedBody("Front Brass Latch",plates[1].transform,new Vector3(0,1.13f,-2.22f),new Vector3(.74f,.30f,.08f),.07f,gold);
 for(int f=2;f<16;f++){var mat=f%4==0?dark:f%4==1?brass:f%4==2?gold:silver;if(f%2==0)MusicBoxTopFrame(r.Names[f],plates[f].transform,MusicBoxTopY(f),mat);else MusicBoxFrontFrame(r.Names[f],plates[f].transform,MusicBoxFrontZ(f),mat);}
 KitTube("Pinned Music Cylinder",plates[6].transform,new Vector3(0,.55f,.85f),Vector3.right,.29f,.18f,4.15f,gold);
 foreach(float x in new[]{-2.20f,2.20f}){KitTube("Cylinder Bearing",plates[4].transform,new Vector3(x,.55f,.85f),Vector3.right,.35f,.20f,.20f,silver);}
 for(int i=0;i<24;i++){float x=-1.90f+i*.16f;foreach(float degrees in new[]{45f,100f,145f,220f,280f,320f}){float a=degrees*Mathf.Deg2Rad;var radial=new Vector3(0,Mathf.Cos(a),Mathf.Sin(a));KitRod("Cylinder Melody Pin",plates[6].transform,new Vector3(x,.55f,-.60f)+radial*.29f,new Vector3(x,.55f,-.60f)+radial*.34f,.022f,silver,true);}}
 for(int i=0;i<21;i++){float x=-1.90f+i*.19f;RoundedBody("Tuned Steel Comb Tooth",plates[8].transform,new Vector3(x,.39f,.50f),new Vector3(.12f,.06f,.32f+(i%7)*.025f),.015f,silver);}
 RoundedBody("Comb Tension Rail",plates[8].transform,new Vector3(0,.36f,.45f),new Vector3(4.15f,.12f,.12f),.03f,brass);
 foreach(float x in new[]{-1.05f,1.05f}){KitTube("Clockwork Gear",plates[12].transform,new Vector3(x,-.21f,-.60f),Vector3.up,.39f,.13f,.08f,gold);KitTube("Governor Flywheel",plates[10].transform,new Vector3(x,.13f,.61f),Vector3.up,.31f,.12f,.07f,silver);}
 KitTube("Mainspring Barrel",plates[9].transform,new Vector3(.95f,.32f,-.78f),Vector3.back,.27f,.17f,.22f,brass);
 foreach(float x in new[]{-1.10f,1.10f})KitTube("Ratchet Wheel",plates[11].transform,new Vector3(x,.32f,-.55f),Vector3.back,.25f,.10f,.09f,gold);
 KitRod("Winding Pawl",plates[13].transform,new Vector3(-1.45f,-.30f,-.34f),new Vector3(-.60f,.30f,-.34f),.075f,silver);
 MusicBoxTopFrame("Shared Stop Interlock",plates[15].transform,-.95f,dark);
 RoundedBody("Clockwork Bed",plates[16].transform,new Vector3(0,-1.15f,0),new Vector3(5.25f,.16f,3.30f),.08f,brass);
 RoundedBody("Cabinet Bottom",plates[17].transform,new Vector3(0,-1.45f,0),new Vector3(5.95f,.18f,4.15f),.12f,wood);
 foreach(float x in new[]{-2.95f,2.95f})RoundedBody("Walnut Cabinet Side",plates[17].transform,new Vector3(x,.03f,0),new Vector3(.20f,2.92f,4.10f),.09f,wood);
 RoundedBody("Walnut Cabinet Rear",plates[17].transform,new Vector3(0,.03f,2.02f),new Vector3(5.80f,2.92f,.18f),.09f,wood);
 foreach(float x in new[]{-2.45f,2.45f})foreach(float z in new[]{-1.55f,1.55f})RoundedBody("Music Box Foot",plates[17].transform,new Vector3(x,-1.63f,z),new Vector3(.65f,.28f,.65f),.13f,edge);
 KitRod("Winding Key Shaft",plates[5].transform,new Vector3(2.55f,.15f,-.35f),new Vector3(3.58f,.15f,-.35f),.15f,silver);foreach(float y in new[]{-.12f,.42f})KitTube("Butterfly Winding Key",plates[5].transform,new Vector3(3.62f,y,-.35f),Vector3.right,.30f,.20f,.10f,silver);
 foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
 screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
 for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var pos=MusicBoxSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:ivory;}screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);}plates[f].Configure(heads,f%2==0||f==17?Vector3.up:Vector3.back);}
 foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.92f;toy.localRotation=Quaternion.Euler(-45,22,0);
 }
 private void MusicBoxTopFrame(string name,Transform parent,float y,Material material){foreach(float z in new[]{.20f,.85f,1.50f})RoundedBody(name+" Rail",parent,new Vector3(0,y,z),new Vector3(5.15f,.10f,.30f),.04f,material);foreach(float x in new[]{-2.55f,2.55f})RoundedBody(name+" Side",parent,new Vector3(x,y,0),new Vector3(.20f,.10f,2.85f),.035f,material);}
 private void MusicBoxFrontFrame(string name,Transform parent,float z,Material material){foreach(float y in new[]{-.65f,0,.65f})RoundedBody(name+" Rail",parent,new Vector3(0,y,z),new Vector3(5.15f,.30f,.10f),.04f,material);foreach(float x in new[]{-2.55f,2.55f})RoundedBody(name+" Side",parent,new Vector3(x,0,z),new Vector3(.20f,1.75f,.10f),.035f,material);}
 private static Vector3 MusicBoxSocket(int f,int n,out Vector3 normal){normal=f%2==0||f==17?Vector3.up:Vector3.back;float x=-2f+(n%3)*2f;if(normal==Vector3.up)return new Vector3(x,MusicBoxTopY(f)+.20f,f==0?-1.25f+(n/3)*1.25f:.20f+(n/3)*.65f);return new Vector3(x,-.65f+(n/3)*.65f,MusicBoxFrontZ(f)-.20f);}
}}
