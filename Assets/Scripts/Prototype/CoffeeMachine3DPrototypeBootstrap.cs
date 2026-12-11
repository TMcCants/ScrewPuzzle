using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class CoffeeMachine3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Water Tank","Coffee Basket","Brew Housing","Coffee Carafe","Warming Plate","Pump Cover","Water Pump","Control Circuit","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.CoffeeMachine;
        protected override string BoardTitle=>"THE COFFEE MACHINE";
        protected override string WinTitle=>"COFFEE MACHINE CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.45f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(21).Trays;
        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Coffee Background");
            radio=new GameObject("Rotating Coffee Machine").transform;
            var coral=Finish(new Color(.84f,.23f,.19f),.13f,.58f);
            var cream=Finish(new Color(1f,.94f,.78f),.04f,.45f);
            var chrome=Finish(new Color(.79f,.85f,.88f),.35f,.62f);
            var teal=Finish(new Color(.08f,.46f,.49f),.14f,.48f);
            var dark=Finish(new Color(.035f,.075f,.09f),.05f,.32f);
            var coffee=Finish(new Color(.24f,.09f,.035f),0,.45f);
            var gold=Finish(new Color(.92f,.65f,.22f),.55f,.58f);
            var glass=Finish(new Color(.76f,.90f,.95f,.28f),.05f,.70f);
            glass.SetFloat("_Mode",3);glass.SetInt("_SrcBlend",5);glass.SetInt("_DstBlend",10);glass.SetInt("_ZWrite",0);
            glass.EnableKeyword("_ALPHABLEND_ON");glass.renderQueue=3000;
            plates=new Radio3DPlate[9];
            for(int i=0;i<9;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var tank=plates[0].transform;var basket=plates[1].transform;var brew=plates[2].transform;var carafe=plates[3].transform;
            var warmer=plates[4].transform;var cover=plates[5].transform;var pump=plates[6].transform;var circuit=plates[7].transform;
            RoundedBody("Coffee Machine Base",radio,new Vector3(0,-1.18f,0),new Vector3(2.25f,.16f,1.95f),.075f,coral);
            RoundedBody("Fixed Rear Frame",radio,new Vector3(0,.10f,.10f),new Vector3(1.85f,1.80f,.15f),.07f,teal);
            foreach(float x in new[]{-.90f,.90f})RoundedBody("Coffee Side Post",radio,new Vector3(x,.05f,.10f),new Vector3(.10f,1.95f,1.35f),.045f,chrome);
            foreach(float x in new[]{-.90f,.90f})foreach(float z in new[]{-.65f,.65f})RoundedBody("Coffee Machine Foot",radio,new Vector3(x,-1.37f,z),new Vector3(.27f,.22f,.27f),.075f,dark);
            RoundedBody("Cream Water Reservoir",tank,new Vector3(0,1.48f,.24f),new Vector3(1.85f,.95f,.92f),.17f,cream);
            RoundedBody("Water Level Window",tank,new Vector3(-.55f,1.40f,-.245f),new Vector3(.34f,.40f,.035f),.015f,teal);
            for(int i=0;i<3;i++)RoundedBody("Water Level Mark",tank,new Vector3(-.55f,1.28f+i*.11f,-.269f),new Vector3(.23f,.018f,.012f),.005f,cream);
            RoundedBody("Reservoir Accent",tank,new Vector3(.35f,1.16f,-.24f),new Vector3(.85f,.065f,.035f),.015f,coral);
            RoundedBody("Reservoir Rear Mount",tank,new Vector3(0,.88f,.57f),new Vector3(1.65f,.35f,.20f),.07f,cream);
            Disk("Coffee Filter Basket",basket,new Vector3(0,.55f,-.62f),.42f,.24f,chrome,Vector3.up);
            Disk("Basket Cream Rim",basket,new Vector3(0,.79f,-.62f),.44f,.025f,cream,Vector3.up);
            Disk("Coffee Drip Spout",basket,new Vector3(0,.23f,-.62f),.075f,.08f,dark,Vector3.up);
            RoundedBody("Green Basket Fastener Band",basket,new Vector3(0,.55f,-1.07f),new Vector3(.78f,.22f,.09f),.04f,cream);
            foreach(float x in new[]{-.25f,.25f})RoundedBody("Basket Band Standoff",basket,new Vector3(x,.55f,-.98f),new Vector3(.09f,.15f,.20f),.035f,chrome);
            RoundedBody("Coral Brewing Casing",brew,new Vector3(0,.86f,-.10f),new Vector3(1.50f,.85f,.55f),.17f,coral);
            RoundedBody("Brew Casing Top Return",brew,new Vector3(0,1.10f,.20f),new Vector3(1.68f,.12f,1.0f),.055f,coral);
            RoundedBody("Brew Casing Rear Seam",brew,new Vector3(0,.80f,.62f),new Vector3(1.60f,.32f,.16f),.07f,chrome);
            Shape("Glass Coffee Pot",PrimitiveType.Sphere,carafe,new Vector3(0,-.45f,-.60f),new Vector3(1.12f,.90f,1.05f),glass);
            Shape("Coffee In Carafe",PrimitiveType.Sphere,carafe,new Vector3(0,-.58f,-.60f),new Vector3(1.02f,.54f,.95f),coffee);
            Disk("Coffee Pot Lid",carafe,new Vector3(0,.02f,-.60f),.43f,.05f,dark,Vector3.up);
            RoundedBody("Coffee Pot Lid Grip",carafe,new Vector3(0,.095f,-.60f),new Vector3(.25f,.09f,.20f),.04f,cream);
            Shape("Coffee Pot Spout",PrimitiveType.Sphere,carafe,new Vector3(.48f,-.10f,-.78f),new Vector3(.26f,.16f,.29f),glass);
            RoundedBody("Coffee Pot Handle Top",carafe,new Vector3(-.59f,-.17f,-.52f),new Vector3(.42f,.13f,.16f),.055f,dark);
            RoundedBody("Coffee Pot Handle Back",carafe,new Vector3(-.77f,-.43f,-.52f),new Vector3(.13f,.62f,.16f),.055f,dark);
            RoundedBody("Coffee Pot Handle Bottom",carafe,new Vector3(-.59f,-.70f,-.52f),new Vector3(.42f,.13f,.16f),.055f,dark);
            RoundedBody("Carafe Mounting Band",carafe,new Vector3(0,-.70f,-1.14f),new Vector3(.78f,.21f,.08f),.035f,chrome);
            foreach(float x in new[]{-.26f,.26f})RoundedBody("Carafe Band Mount",carafe,new Vector3(x,-.70f,-1.05f),new Vector3(.09f,.14f,.20f),.035f,chrome);
            RoundedBody("Removable Warming Plate",warmer,new Vector3(0,-1.03f,-.60f),new Vector3(1.25f,.10f,.95f),.045f,chrome);
            Disk("Dark Warming Ring",warmer,new Vector3(0,-1.01f,-.60f),.59f,.02f,dark,Vector3.up);
            RoundedBody("Rear Pump Cover",cover,new Vector3(0,.65f,.36f),new Vector3(1.55f,.94f,.16f),.07f,cream);
            RoundedBody("Pump Mount",pump,new Vector3(0,.60f,.08f),new Vector3(1.30f,.60f,.14f),.06f,chrome);
            foreach(float x in new[]{-.23f,.23f})
            {
                Disk("Coffee Pump Gear",pump,new Vector3(x,.80f,.18f),.16f,.022f,gold,Vector3.forward);
                for(int tooth=0;tooth<10;tooth++)
                {
                    float a=tooth*Mathf.PI/5;
                    var cog=RoundedBody("Pump Gear Tooth",pump,new Vector3(x+Mathf.Cos(a)*.16f,.80f+Mathf.Sin(a)*.16f,.18f),new Vector3(.06f,.05f,.04f),.01f,gold);cog.localRotation=Quaternion.Euler(0,0,tooth*36);
                }
            }
            RoundedBody("Internal Control Board",circuit,new Vector3(.48f,.65f,-.10f),new Vector3(.48f,.75f,.12f),.05f,teal);
            foreach(float y in new[]{.43f,.66f,.88f})RoundedBody("Circuit Component",circuit,new Vector3(.37f,y,-.18f),new Vector3(.10f,.10f,.05f),.02f,gold);
            RoundedBody("Underside Service Plate",plates[8].transform,new Vector3(0,-1.33f,0),new Vector3(1.55f,.10f,1.45f),.045f,cream);
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(21);var palette=new[]{coral,teal,gold,Finish(new Color(.11f,.72f,.32f),.06f,.45f)};screws=new List<Radio3DScrew>();
            for(int group=0;group<9;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==5 || group==6?Vector3.forward:group==4?Vector3.up:group==8?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.65f,1.70f,-.33f);break;
                        case 1:p=new Vector3((j-1)*.25f,.55f,-1.18f);break;
                        case 2:p=j==1?new Vector3(0,.55f,-.46f):new Vector3((j-1)*.55f,1.03f,-.46f);break;
                        case 3:p=new Vector3((j-1)*.26f,-.70f,-1.24f);break;
                        case 4:p=new Vector3((j-1)*.30f,-.94f,-.60f);break;
                        case 5:p=new Vector3((j-1)*.50f,.80f,.56f);break;
                        case 6:p=new Vector3((j-1)*.35f,.60f,.26f);break;
                        case 7:p=new Vector3(.55f,.40f+j*.25f,-.28f);break;
                        default:p=new Vector3((j-1)*.55f,-1.45f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.88f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.88f;screw.transform.Find("Slot").localScale/=.88f;}
            radio.localRotation=Quaternion.Euler(-7,-17,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
    }
}

