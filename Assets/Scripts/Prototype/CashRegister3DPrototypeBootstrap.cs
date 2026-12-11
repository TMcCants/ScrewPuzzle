using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class CashRegister3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Drawer Latch","Key Panel","Drawer Front","Cash Drawer","Coin Tray","Receipt Hood","Receipt Mechanism","Rear Casing","Register Gears","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.CashRegister;
        protected override string BoardTitle=>"THE CASH REGISTER";
        protected override string WinTitle=>"REGISTER CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.55f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(22).Trays;
        private Font labelFont;
        private Material letterMaterial;
        private readonly List<MeshRenderer> letters=new List<MeshRenderer>();
        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Register Background");
            radio=new GameObject("Rotating Cash Register").transform;
            var teal=Finish(new Color(.08f,.43f,.43f),.15f,.55f);
            var coral=Finish(new Color(.85f,.24f,.20f),.12f,.56f);
            var cream=Finish(new Color(1f,.94f,.79f),.04f,.42f);
            var chrome=Finish(new Color(.78f,.84f,.87f),.38f,.60f);
            var gold=Finish(new Color(.93f,.68f,.26f),.55f,.60f);
            var dark=Finish(new Color(.025f,.07f,.085f),.06f,.32f);
            var steel=Finish(new Color(.43f,.53f,.55f),.50f,.48f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<10;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var latch=plates[0].transform;var keyboard=plates[1].transform;var front=plates[2].transform;var drawer=plates[3].transform;
            var coins=plates[4].transform;var hood=plates[5].transform;var receipt=plates[6].transform;var rear=plates[7].transform;var gears=plates[8].transform;
            RoundedBody("Register Base",radio,new Vector3(0,-1.05f,0),new Vector3(3.15f,.20f,2.05f),.095f,teal);
            foreach(float x in new[]{-1.16f,1.16f})foreach(float z in new[]{-.70f,.70f})RoundedBody("Register Rubber Foot",radio,new Vector3(x,-1.26f,z),new Vector3(.32f,.24f,.30f),.085f,dark);
            foreach(float x in new[]{-1.40f,1.40f})RoundedBody("Register Side Frame",radio,new Vector3(x,.20f,.25f),new Vector3(.12f,1.95f,1.55f),.055f,teal);
            RoundedBody("Register Upper Crossbar",radio,new Vector3(0,1.05f,.25f),new Vector3(2.75f,.12f,.55f),.055f,teal);
            RoundedBody("Drawer Top Frame",radio,new Vector3(0,-.30f,-.05f),new Vector3(2.85f,.14f,1.40f),.06f,chrome);
            RoundedBody("Cream Drawer Front",front,new Vector3(0,-.65f,-.95f),new Vector3(2.75f,.63f,.14f),.065f,cream);
            RoundedBody("Drawer Coral Inlay",front,new Vector3(0,-.82f,-1.028f),new Vector3(2.36f,.055f,.025f),.01f,coral);
            RoundedBody("Drawer Latch Rail",latch,new Vector3(0,-.40f,-1.22f),new Vector3(.86f,.18f,.14f),.055f,chrome);
            RoundedBody("Drawer Pull Handle",latch,new Vector3(0,-.65f,-1.16f),new Vector3(.64f,.20f,.14f),.06f,teal);
            foreach(float x in new[]{-.25f,.25f})RoundedBody("Drawer Handle Stem",latch,new Vector3(x,-.53f,-1.14f),new Vector3(.10f,.28f,.16f),.04f,chrome);
            RoundedBody("Inner Drawer Lip",drawer,new Vector3(0,-.65f,-.68f),new Vector3(2.50f,.52f,.14f),.06f,coral);
            RoundedBody("Cash Drawer Floor",drawer,new Vector3(0,-.90f,-.12f),new Vector3(2.50f,.10f,1.20f),.045f,teal);
            foreach(float x in new[]{-1.20f,1.20f})RoundedBody("Cash Drawer Side",drawer,new Vector3(x,-.65f,-.10f),new Vector3(.10f,.52f,1.15f),.045f,coral);
            RoundedBody("Coin Tray Front",coins,new Vector3(0,-.65f,-.35f),new Vector3(2.25f,.45f,.08f),.035f,steel);
            RoundedBody("Coin Tray Floor",coins,new Vector3(0,-.85f,.02f),new Vector3(2.25f,.06f,.74f),.025f,cream);
            foreach(float x in new[]{-.75f,-.25f,.25f,.75f})
            {
                RoundedBody("Coin Compartment Divider",coins,new Vector3(x,-.70f,.02f),new Vector3(.045f,.30f,.70f),.02f,chrome);
                Disk("Register Coin",coins,new Vector3(x+.13f,-.78f,.05f),.10f,.012f,gold,Vector3.up);
            }
            var keyFrame=new GameObject("Sloped Keyboard Frame").transform;keyFrame.SetParent(keyboard,false);keyFrame.localPosition=new Vector3(0,.35f,-.10f);keyFrame.localRotation=Quaternion.Euler(-30,0,0);
            RoundedBody("Teal Keyboard Plate",keyFrame,Vector3.zero,new Vector3(2.80f,.14f,1.45f),.065f,teal);
            string[] digits={"1","2","3","4","5","6","7","8","9","0","00","C"};
            for(int row=0;row<3;row++)for(int column=0;column<4;column++)
            {
                Vector3 p=new Vector3((column-1.5f)*.60f,.14f,(row-1)*.40f);
                Disk("Key Brass Socket",keyFrame,new Vector3(p.x,.09f,p.z),.145f,.03f,gold,Vector3.up);
                Disk("Cream Number Key",keyFrame,p,.125f,.05f,cream,Vector3.up);
                var text=Label(digits[row*4+column],keyFrame,new Vector3(p.x,.205f,p.z),.025f,dark.color);text.localRotation=Quaternion.Euler(90,0,0);
            }
            RoundedBody("Keyboard Back Return",keyboard,new Vector3(0,.70f,.52f),new Vector3(2.55f,.18f,.45f),.075f,teal);
            RoundedBody("Rolled Rear Keyboard Seam",keyboard,new Vector3(0,.55f,.73f),new Vector3(2.55f,.32f,.18f),.075f,chrome);
            RoundedBody("Rear Register Casing",rear,new Vector3(0,.55f,.42f),new Vector3(2.50f,.90f,.18f),.08f,cream);
            RoundedBody("Register Gear Mount",gears,new Vector3(0,.55f,.08f),new Vector3(2.10f,.60f,.14f),.06f,steel);
            foreach(float x in new[]{-.45f,.45f})
            {
                Disk("Register Clockwork Gear",gears,new Vector3(x,.75f,.18f),.22f,.025f,gold,Vector3.forward);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float a=tooth*Mathf.PI/6;
                    var cog=RoundedBody("Register Gear Tooth",gears,new Vector3(x+Mathf.Cos(a)*.22f,.75f+Mathf.Sin(a)*.22f,.18f),new Vector3(.075f,.055f,.045f),.012f,gold);cog.localRotation=Quaternion.Euler(0,0,tooth*30);
                }
            }
            RoundedBody("Coral Receipt Hood",hood,new Vector3(-.75f,1.20f,-.05f),new Vector3(.95f,.75f,.68f),.15f,coral);
            Disk("Receipt Paper Roll",hood,new Vector3(-.75f,1.56f,-.05f),.12f,.25f,cream,Vector3.right);
            RoundedBody("Printed Receipt",hood,new Vector3(-.75f,1.85f,-.05f),new Vector3(.48f,.48f,.025f),.01f,cream);
            for(int i=0;i<4;i++)RoundedBody("Receipt Print Line",hood,new Vector3(-.75f,1.73f+i*.075f,-.071f),new Vector3(i%2==0?.34f:.24f,.018f,.01f),.004f,dark);
            RoundedBody("Receipt Mechanism Mount",receipt,new Vector3(-.75f,1.17f,.08f),new Vector3(.75f,.55f,.12f),.05f,steel);
            Disk("Paper Feed Roller",receipt,new Vector3(-.75f,1.35f,0),.10f,.30f,dark,Vector3.right);
            Disk("Paper Feed Gear",receipt,new Vector3(-1.03f,1.25f,-.05f),.15f,.025f,gold,Vector3.back);
            foreach(float x in new[]{.32f,.98f})RoundedBody("Total Display Support",radio,new Vector3(x,1.02f,.20f),new Vector3(.09f,.35f,.12f),.035f,chrome);
            RoundedBody("Total Display Bezel",radio,new Vector3(.65f,1.35f,.18f),new Vector3(1.25f,.58f,.35f),.12f,cream);
            RoundedBody("Dark Total Window",radio,new Vector3(.65f,1.35f,-.010f),new Vector3(1.06f,.38f,.035f),.015f,dark);
            Label("12.50",radio,new Vector3(.65f,1.35f,-.045f),.10f,new Color(.95f,.87f,.60f));
            RoundedBody("Underside Service Plate",plates[9].transform,new Vector3(0,-1.20f,0),new Vector3(2.10f,.08f,1.55f),.035f,cream);
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(22);var palette=new[]{coral,teal,gold,Finish(new Color(.11f,.72f,.32f),.06f,.45f)};screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==1?keyFrame.up:group==7 || group==8?Vector3.forward:group==9?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.26f,-.40f,-1.34f);break;
                        case 1:p=keyFrame.TransformPoint(new Vector3((j-1)*1.10f,.18f,-.62f));break;
                        case 2:p=new Vector3((j-1)*.90f,-.65f,-1.12f);break;
                        case 3:p=new Vector3((j-1)*.75f,-.65f,-.84f);break;
                        case 4:p=new Vector3((j-1)*.65f,-.65f,-.48f);break;
                        case 5:p=new Vector3(-.75f+(j-1)*.28f,1.17f,-.47f);break;
                        case 6:p=new Vector3(-.75f+(j-1)*.23f,1.12f,-.21f);break;
                        case 7:p=new Vector3((j-1)*.80f,.55f,.64f);break;
                        case 8:p=new Vector3((j-1)*.65f,j==1?.40f:.55f,.28f);break;
                        default:p=new Vector3((j-1)*.65f,-1.31f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.82f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.82f;screw.transform.Find("Slot").localScale/=.82f;}
            radio.localRotation=Quaternion.Euler(-8,-16,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private Transform Label(string value,Transform parent,Vector3 p,float size,Color color)
        {
            var obj=new GameObject("Register Text "+value,typeof(TextMesh));obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
            var text=obj.GetComponent<TextMesh>();text.text=value;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=color;
            labelFont=text.font;
            if(letterMaterial==null)
            {
                letterMaterial=Material(Color.white);letterMaterial.shader=Resources.Load<Shader>("Art/Workshop/RegisterDepthText");
                letterMaterial.mainTexture=labelFont.material.mainTexture;
            }
            var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=letterMaterial;letters.Add(renderer);return obj.transform;
        }
        private void LateUpdate()
        {
            if(letterMaterial==null || labelFont==null)return;
            letterMaterial.mainTexture=labelFont.material.mainTexture;
            foreach(var renderer in letters)if(renderer!=null)renderer.sharedMaterial=letterMaterial;
        }
    }
}

