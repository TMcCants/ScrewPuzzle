using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class Toaster3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Lever Handle","Front Shell","Front Heater","Rear Shell","Rear Heater","Chrome Top","Spring Carriage","Crumb Tray"};
        protected override string BoardId=>ThreeDBoardProgress.Toaster;
        protected override string BoardTitle=>"THE RETRO TOASTER";
        protected override string WinTitle=>"TOASTER CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.65f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(19).Trays;
        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Toaster Background");
            radio=new GameObject("Rotating Retro Toaster").transform;
            var coral=Finish(new Color(.83f,.20f,.16f),.16f,.6f);
            var chrome=Finish(new Color(.80f,.85f,.88f),.8f,.72f);
            var cream=Finish(new Color(1f,.93f,.75f),.03f,.4f);
            var dark=Finish(new Color(.045f,.075f,.085f),.12f,.35f);
            var steel=Finish(new Color(.42f,.47f,.48f),.6f,.4f);
            var copper=Finish(new Color(.67f,.35f,.17f),.6f,.45f);
            var bread=Finish(new Color(.88f,.65f,.32f),0,.2f);
            var toast=Finish(new Color(.73f,.43f,.18f),0,.15f);
            plates=new Radio3DPlate[8];
            for(int i=0;i<8;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var lever=plates[0].transform;var front=plates[1].transform;var top=plates[5].transform;var spring=plates[6].transform;
            RoundedBody("Toaster Chassis Base",radio,new Vector3(0,-.95f,0),new Vector3(3.08f,.14f,1.62f),.065f,chrome);
            foreach(float x in new[]{-1.10f,1.10f})foreach(float z in new[]{-.55f,.55f})RoundedBody("Rubber Toaster Foot",radio,new Vector3(x,-1.12f,z),new Vector3(.32f,.20f,.28f),.075f,dark);
            foreach(float x in new[]{-1.45f,1.45f})RoundedBody("Fixed End Frame",radio,new Vector3(x,.02f,0),new Vector3(.12f,1.86f,1.48f),.055f,steel);
            RoundedBody("Coral Front Shell",front,new Vector3(0,.03f,-.66f),new Vector3(2.80f,1.82f,.19f),.09f,coral);
            RoundedBody("Coral Rear Shell",plates[3].transform,new Vector3(0,.03f,.66f),new Vector3(2.80f,1.82f,.19f),.09f,coral);
            Disk("Browning Dial Bezel",front,new Vector3(-.65f,.10f,-.80f),.30f,.025f,chrome,Vector3.back);
            Disk("Browning Dial Grip",front,new Vector3(-.65f,.10f,-.85f),.23f,.035f,cream,Vector3.back);
            RoundedBody("Dial Pointer",front,new Vector3(-.65f,.22f,-.895f),new Vector3(.04f,.13f,.025f),.01f,dark);
            RoundedBody("Lever Travel Slot",front,new Vector3(.95f,.23f,-.767f),new Vector3(.13f,1.0f,.025f),.01f,dark);
            RoundedBody("Lever Fastener Rail",lever,new Vector3(1.02f,.64f,-.87f),new Vector3(.77f,.20f,.18f),.06f,chrome);
            RoundedBody("Lever Stem",lever,new Vector3(.95f,.46f,-.86f),new Vector3(.16f,.38f,.14f),.05f,chrome);
            RoundedBody("Cream Lever Handle",lever,new Vector3(.95f,.35f,-.90f),new Vector3(.62f,.22f,.22f),.08f,cream);
            foreach(int group in new[]{2,4})
            {
                float side=group==2?-1:1;var heater=plates[group].transform;
                RoundedBody("Mica Heater Panel",heater,new Vector3(0,.03f,side*.28f),new Vector3(2.40f,1.25f,.12f),.05f,steel);
                for(int row=0;row<7;row++)
                {
                    float y=-.42f+row*.15f;
                    RoundedBody("Heating Element",heater,new Vector3(0,y,side*.37f),new Vector3(2.10f,.025f,.025f),.01f,copper);
                    if(row<6)RoundedBody("Element Return",heater,new Vector3(row%2==0?1.04f:-1.04f,y+.075f,side*.37f),new Vector3(.025f,.17f,.025f),.01f,copper);
                }
            }
            foreach(float z in new[]{-.70f,0,.70f})RoundedBody("Chrome Slot Rail",top,new Vector3(0,.99f,z),new Vector3(2.96f,.12f,.16f),.055f,chrome);
            foreach(float x in new[]{-1.45f,1.45f})RoundedBody("Chrome Slot End",top,new Vector3(x,.99f,0),new Vector3(.16f,.12f,1.56f),.055f,chrome);
            foreach(float x in new[]{-.95f,0,.95f})RoundedBody("Chrome Front Mount",top,new Vector3(x,.70f,-.49f),new Vector3(.26f,.32f,.12f),.045f,chrome);
            // The top cap's folded rear lip physically covers the rear casing fasteners.
            RoundedBody("Folded Rear Cap Lip",top,new Vector3(0,.75f,.81f),new Vector3(2.76f,.43f,.14f),.06f,chrome);
            RoundedBody("Spring Carriage Rail",spring,new Vector3(0,.61f,0),new Vector3(1.45f,.10f,.25f),.045f,steel);
            RoundedBody("Bread Carriage",spring,new Vector3(0,-.48f,0),new Vector3(2.20f,.12f,1.0f),.05f,chrome);
            foreach(float x in new[]{-.94f,.94f})RoundedBody("Carriage Guide",spring,new Vector3(x,.07f,0),new Vector3(.07f,1.18f,.08f),.025f,steel);
            for(int step=0;step<96;step++)
            {
                float a=step*Mathf.PI/8;
                Shape("Carriage Spring Coil",PrimitiveType.Sphere,spring,new Vector3(Mathf.Cos(a)*.14f,-.42f+step*.008f,Mathf.Sin(a)*.14f),Vector3.one*.065f,chrome);
            }
            foreach(float z in new[]{-.34f,.34f})
            {
                RoundedBody("Toast Slice",spring,new Vector3(0,1.25f,z),new Vector3(2.08f,.84f,.18f),.075f,bread);
                Shape("Bread Rounded Crown",PrimitiveType.Sphere,spring,new Vector3(0,1.65f,z),new Vector3(2.04f,.30f,.18f),bread);
                foreach(float side in new[]{-1f,1f})RoundedBody("Toasted Center",spring,new Vector3(0,1.27f,z+side*.095f),new Vector3(1.78f,.56f,.02f),.009f,toast);
            }
            RoundedBody("Removable Crumb Tray",plates[7].transform,new Vector3(0,-1.08f,0),new Vector3(2.20f,.08f,1.15f),.035f,cream);
            RoundedBody("Crumb Tray Pull",plates[7].transform,new Vector3(0,-1.07f,-.79f),new Vector3(.78f,.13f,.20f),.06f,cream);
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(19);var palette=new[]{coral,steel,bread};screws=new List<Radio3DScrew>();
            for(int group=0;group<8;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==3 || group==4?Vector3.forward:group==6?Vector3.up:group==7?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3(.78f+j*.24f,.64f,-1.02f);break;
                        case 1:p=j==1?new Vector3(.95f,.35f,-.81f):new Vector3(j==0?-1.10f:.70f,-.65f,-.81f);break;
                        case 2:p=new Vector3((j-1)*.80f,j==1?.40f:.10f,-.49f);break;
                        case 3:p=new Vector3((j-1)*.95f,.75f,.81f);break;
                        case 4:p=new Vector3((j-1)*.80f,j==1?.40f:.10f,.49f);break;
                        case 5:p=new Vector3((j-1)*.95f,.70f,-.62f);break;
                        case 6:p=new Vector3((j-1)*.50f,.72f,0);break;
                        default:p=new Vector3((j-1)*.62f,-1.19f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localRotation=Quaternion.Euler(-10,-17,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
    }
}

