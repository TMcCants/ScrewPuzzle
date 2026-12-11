using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {
 public partial class Radio3DPrototypeBootstrap {
  protected void BuildRecordPlayer(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
   Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Music-Shop-Background","Music Room Background");
   toy=new GameObject("Rotating Record Player").transform;var r=new WorkshopRecordPlayerRecipe();plates=new Radio3DPlate[r.Names.Length];
   for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
   var walnut=ArcadeFinish(new Color(.31f,.135f,.052f),.02f,.43f);var grain=Material(new Color(.18f,.065f,.025f));
   var teal=ArcadeFinish(new Color(.035f,.32f,.30f),.22f,.57f);var cream=Material(new Color(.98f,.92f,.76f));
   var black=ArcadeFinish(new Color(.018f,.023f,.028f),.12f,.5f);var chrome=ArcadeFinish(new Color(.76f,.82f,.83f),.75f,.75f);
   var brass=ArcadeFinish(new Color(.87f,.64f,.27f),.60f,.63f);var circuit=Material(new Color(.035f,.27f,.17f));
   var glass=Material(new Color(.82f,.70f,.46f));glass.shader=Resources.Load<Shader>("Art/Workshop/ClawGlass");
   var shell=plates[10].transform;
   RoundedBody("Walnut Cabinet Floor",shell,new Vector3(0,-.93f,0),new Vector3(6.05f,.20f,4.55f),.12f,walnut);
   foreach(float x in new[]{-2.94f,2.94f}){
    RoundedBody("Solid Walnut Side",shell,new Vector3(x,-.36f,0),new Vector3(.22f,1.02f,4.50f),.08f,walnut);
    for(int k=0;k<6;k++)RecordPaint("Walnut Grain",shell,new Vector3(x+(x<0?-.112f:.112f),-.70f+k*.145f,.02f),new Vector3(.006f,.010f,3.96f),grain);
    foreach(float z in new[]{-1.68f,1.68f})RoundedBody("Isolation Foot",shell,new Vector3(x*.82f,-1.13f,z),new Vector3(.44f,.28f,.51f),.09f,black);
   }
   var fascia=plates[0].transform;RoundedBody("Brushed Teal Control Face",fascia,new Vector3(0,-.33f,-2.26f),new Vector3(2.13f,.94f,.16f),.075f,teal);
   RoundedBody("Control Face Gold Edge",fascia,new Vector3(0,.17f,-2.28f),new Vector3(2.20f,.07f,.20f),.025f,brass);
   foreach(float x in new[]{-.52f,.52f}){
    var knob=Shape("Knurled Control Knob",PrimitiveType.Cylinder,fascia,new Vector3(x,-.24f,-2.43f),new Vector3(.33f,.11f,.33f),chrome);knob.localRotation=Quaternion.Euler(90,0,0);
    RecordPaint("Knob Marker",fascia,new Vector3(x,-.15f,-2.55f),new Vector3(.023f,.085f,.008f),black);
   }
   ArcadeText("L U N Y X",fascia,new Vector3(0,-.52f,-2.36f),Quaternion.identity,.045f,cream.color);
   foreach(int f in new[]{4,5}){float x=f==4?-1.95f:1.95f;var speaker=plates[f].transform;
    RoundedBody("Ivory Speaker Surround",speaker,new Vector3(x,-.33f,-2.25f),new Vector3(1.63f,.96f,.17f),.10f,cream);
    RoundedBody("Woven Speaker Grille",speaker,new Vector3(x,-.32f,-2.35f),new Vector3(1.25f,.67f,.035f),.055f,black);
    for(int i=0;i<11;i++)RecordPaint("Speaker Woven Vertical",speaker,new Vector3(x-.55f+i*.11f,-.32f,-2.372f),new Vector3(.017f,.58f,.005f),brass);
    for(int i=0;i<5;i++)RecordPaint("Speaker Woven Horizontal",speaker,new Vector3(x,-.57f+i*.125f,-2.373f),new Vector3(1.15f,.014f,.005f),grain);
   }
   var platter=plates[1].transform;
   RecordDisc("Aluminum Platter",platter,new Vector3(-.73f,.24f,-.05f),1.68f,.16f,chrome);
   RecordDisc("Black Vinyl Record",platter,new Vector3(-.73f,.347f,-.05f),1.40f,.035f,black);
   for(int i=0;i<22;i++)RecordRing(platter,new Vector3(-.73f,.369f,-.05f),.53f+i*.038f,.0035f,i%3==0?chrome:black);
   RecordDisc("Ivory Record Label",platter,new Vector3(-.73f,.375f,-.05f),.43f,.012f,cream);
   RecordDisc("Center Spindle",platter,new Vector3(-.73f,.425f,-.05f),.045f,.13f,chrome);
   ArcadeText("SIDE A\nLUNYX",platter,new Vector3(-.73f,.389f,-.17f),Quaternion.Euler(90,0,0),.038f,teal.color);
   // The dust cover is raised and stays with its real hinges and perimeter frame.
   var lid=plates[3].transform;
   RoundedBody("Raised Clear Dust Lid",lid,new Vector3(0,1.66f,2.15f),new Vector3(5.94f,2.83f,.055f),.055f,glass);
   foreach(float x in new[]{-2.87f,2.87f})RoundedBody("Dust Lid Vertical Frame",lid,new Vector3(x,1.66f,2.14f),new Vector3(.16f,2.86f,.13f),.035f,brass);
   foreach(float y in new[]{.28f,3.04f})RoundedBody("Dust Lid Horizontal Frame",lid,new Vector3(0,y,2.14f),new Vector3(5.84f,.17f,.13f),.035f,brass);
   foreach(float x in new[]{-2.35f,2.35f})RoundedBody("Dust Cover Hinge",lid,new Vector3(x,.23f,2.17f),new Vector3(.46f,.23f,.30f),.04f,chrome);
   var arm=plates[2].transform;
   RecordDisc("Tonearm Bearing Base",arm,new Vector3(1.94f,.31f,.94f),.60f,.17f,chrome);
   RecordDisc("Tonearm Pivot",arm,new Vector3(1.94f,.56f,.94f),.17f,.39f,brass);
   RecordRod(arm,"Chrome Tonearm",new Vector3(1.94f,.74f,.94f),new Vector3(1.18f,.58f,-.43f),.11f,chrome);
   RecordRod(arm,"Bent Tonearm Elbow",new Vector3(1.18f,.58f,-.43f),new Vector3(.70f,.55f,-.74f),.11f,chrome);
   RoundedBody("Cartridge Headshell",arm,new Vector3(.57f,.51f,-.84f),new Vector3(.39f,.12f,.23f),.035f,black).localRotation=Quaternion.Euler(0,-30,0);
   RecordRod(arm,"Tonearm Counterweight Stem",new Vector3(1.94f,.74f,.94f),new Vector3(2.19f,.77f,1.37f),.10f,chrome);
   RecordDisc("Tonearm Counterweight",arm,new Vector3(2.19f,.77f,1.37f),.22f,.25f,black).localRotation=Quaternion.Euler(65,0,0);
   var deck=plates[11].transform;
   RoundedBody("Teal Speed Deck",deck,new Vector3(1.91f,.13f,-.04f),new Vector3(1.91f,.15f,4.08f),.08f,teal);
   RoundedBody("Speed Selector Slider",deck,new Vector3(1.89f,.24f,-1.30f),new Vector3(.68f,.08f,.14f),.035f,chrome);
   ArcadeText("33   45",deck,new Vector3(1.9f,.22f,-1.05f),Quaternion.Euler(90,0,0),.04f,cream.color);
   var motor=plates[6].transform;
   RecordDisc("Motor Mounting Bed",motor,new Vector3(-.73f,-.12f,-.05f),1.36f,.15f,chrome);
   RecordDisc("Belt Drive Motor",motor,new Vector3(-1.20f,.03f,.32f),.31f,.20f,black);
   RecordDisc("Brass Motor Pulley",motor,new Vector3(-1.20f,.17f,.32f),.15f,.10f,brass);
   RecordRing(motor,new Vector3(-.67f,.12f,-.02f),.65f,.022f,black);
   var amp=plates[7].transform;
   RoundedBody("Amplifier Circuit Board",amp,new Vector3(0,-.34f,-1.90f),new Vector3(1.91f,.76f,.10f),.035f,circuit);
   foreach(float x in new[]{-.47f,.47f})RoundedBody("Amplifier Heat Sink",amp,new Vector3(x,-.28f,-1.97f),new Vector3(.30f,.22f,.06f),.02f,black);
   var wiring=plates[8].transform;
   RoundedBody("Tonearm Circuit Board",wiring,new Vector3(1.91f,-.17f,.76f),new Vector3(1.40f,.13f,1.76f),.035f,circuit);
   RoundedBody("Tonearm Signal Chip",wiring,new Vector3(1.91f,-.07f,.89f),new Vector3(.44f,.06f,.45f),.02f,black);
   var rear=plates[9].transform;
   RoundedBody("Rear Connection Panel",rear,new Vector3(0,-.31f,2.23f),new Vector3(5.67f,.93f,.15f),.05f,walnut);
   foreach(float x in new[]{-.42f,.42f}){var socket=Shape("Audio Output",PrimitiveType.Cylinder,rear,new Vector3(x,-.30f,2.35f),new Vector3(.19f,.10f,.19f),brass);socket.localRotation=Quaternion.Euler(90,0,0);}
   ArcadeText("STEREO",rear,new Vector3(1.72f,-.29f,2.32f),Quaternion.Euler(0,180,0),.045f,cream.color);
   // Replace primitive tap volumes with the visible meshes for physical blocking.
   foreach(var collider in toy.GetComponentsInChildren<Collider>()){if(!collider.enabled)continue;var filter=collider.GetComponent<MeshFilter>();if(filter==null)continue;collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;}
   screws=new List<Radio3DScrew>();var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);
   for(int f=0;f<plates.Length;f++){var heads=new Radio3DScrew[r.Counts[f]];for(int n=0;n<heads.Length;n++){Vector3 normal;var pos=RecordSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,pos,normal,palette[c],black);
    foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(screw.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1f);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?black:cream;}
    screw.Initialize((ScrewColorId)c);heads[n]=screw;screws.Add(screw);}
    plates[f].Configure(heads,f==0||f==4||f==5||f==7?Vector3.back:f==3||f==9?Vector3.forward:f==10?Vector3.down:Vector3.up);
   }
   foreach(var part in plates)part.RefreshObstructions();toy.localScale=Vector3.one*.78f;toy.localRotation=Quaternion.Euler(-27,-27,0);
  }
  private static Vector3 RecordSocket(int f,int n,out Vector3 normal){normal=Vector3.up;
   if(f==0){normal=Vector3.back;return new Vector3(new[]{-.85f,-.04f,.84f,-.88f,.86f,-.87f,-.36f,.37f,.88f}[n],new[]{.03f,.10f,.02f,-.34f,-.27f,-.67f,-.68f,-.65f,-.66f}[n],-2.36f);}
   if(f==1){float a=(n*30+7)*Mathf.Deg2Rad;return new Vector3(-.73f+Mathf.Sin(a)*1.53f,.33f,-.05f+Mathf.Cos(a)*1.53f);}
   if(f==2){float a=(n*60+15)*Mathf.Deg2Rad;return new Vector3(1.94f+Mathf.Sin(a)*.43f,.40f,.94f+Mathf.Cos(a)*.43f);}
   if(f==3){normal=Vector3.back;if(n<6)return new Vector3(n%2==0?-2.87f:2.87f,new[]{.72f,1.68f,2.63f}[n/2]+(n%2==0?.02f:-.02f),2.04f);return new Vector3(new[]{-2.18f,.03f,2.18f}[n%3],n<9?3.04f:.28f,2.04f);}
   if(f==4||f==5){normal=Vector3.back;float x=f==4?-1.95f:1.95f;if(n<6)return new Vector3(x+(n%2==0?-.67f:.67f),new[]{-.68f,-.32f,.04f}[n/2],-2.36f);return new Vector3(x+new[]{-.37f,.02f,.38f}[n-6],n%2==0?.09f:-.76f,-2.36f);}
   if(f==6){float a=(n*30+13)*Mathf.Deg2Rad;return new Vector3(-.73f+Mathf.Sin(a)*1.16f,-.02f,-.05f+Mathf.Cos(a)*1.16f);}
   if(f==7){normal=Vector3.back;return new Vector3(new[]{-.78f,.03f,.78f}[n%3],new[]{-.65f,-.33f,-.01f}[n/3],-1.98f);}
   if(f==8)return new Vector3(1.91f+(n%2==0?-.51f:.51f),-.08f,new[]{.06f,.75f,1.45f}[n/2]+(n%2==0?.015f:-.015f));
   if(f==9){normal=Vector3.forward;return new Vector3(new[]{-2.47f,-1.75f,-1.02f,.04f,1.04f,1.78f,2.48f,-1.38f,1.38f}[n],n<7?(n%2==0?-.63f:-.70f):.03f,2.32f);}
   if(f==10){if(n<12){normal=Vector3.down;return new Vector3(new[]{-2.45f,-.81f,.83f,2.45f}[n%4],-1.04f,new[]{-1.61f,.02f,1.64f}[n/4]+(n%2==0?.025f:-.025f));}normal=n<15?Vector3.left:Vector3.right;return new Vector3(n<15?-3.06f:3.06f,-.36f,new[]{-1.42f,.02f,1.43f}[n%3]);}
   return new Vector3(new[]{1.17f,1.91f,2.66f}[n%3],.23f,new[]{-1.79f,-.30f,1.72f}[n/3]+(n%3==1?.02f:0));
  }
  private Transform RecordDisc(string name,Transform parent,Vector3 pos,float radius,float height,Material material){var t=Shape(name,PrimitiveType.Cylinder,parent,pos,new Vector3(radius*2,height*.5f,radius*2),material);return t;}
  private void RecordRod(Transform parent,string name,Vector3 a,Vector3 b,float width,Material material){var t=RoundedBody(name,parent,(a+b)*.5f,new Vector3(width,(b-a).magnitude,width),width*.35f,material);t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);}
  private void RecordPaint(string name,Transform parent,Vector3 pos,Vector3 size,Material material){var t=RoundedBody(name,parent,pos,size,Mathf.Min(size.x,size.y,size.z)*.3f,material);foreach(var c in t.GetComponents<Collider>())c.enabled=false;}
  private void RecordRing(Transform parent,Vector3 pos,float radius,float tube,Material material){int before=parent.childCount;BasketballRing(parent,pos,radius,tube,material);var ring=parent.GetChild(before);ring.name="Record Groove";foreach(var c in ring.GetComponents<Collider>())c.enabled=false;}
 }
}
