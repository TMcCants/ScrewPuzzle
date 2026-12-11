using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class Pinball3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Front Lockbar","Score Hood","Coin Door","Ball Return","Flipper Drive","Playfield","Bumper Bank","Score Rear Cover","Score Circuit","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.Pinball;
        protected override string BoardTitle=>"THE PINBALL MACHINE";
        protected override string WinTitle=>"PINBALL CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>Mathf.Max(3.05f,4.7f*Screen.width/Mathf.Max(1,Screen.height));
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(25).Trays;
        private Font labelFont;
        private Material lettering;
        private readonly List<MeshRenderer> labels=new List<MeshRenderer>();

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background","Vintage Arcade Background");
            radio=new GameObject("Rotating Pinball Machine").transform;
            var cobalt=Finish(new Color(.055f,.22f,.63f),.18f,.57f);
            var gold=Finish(new Color(.97f,.65f,.13f),.42f,.58f);
            var ivory=Finish(new Color(1f,.95f,.81f),.04f,.45f);
            var chrome=Finish(new Color(.76f,.83f,.87f),.65f,.65f);
            var dark=Finish(new Color(.025f,.035f,.065f),.08f,.35f);
            var steel=Finish(new Color(.35f,.44f,.48f),.45f,.45f);
            var violet=Finish(new Color(.48f,.18f,.60f),.10f,.48f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<10;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var bar=plates[0].transform;var hood=plates[1].transform;var door=plates[2].transform;var ballReturn=plates[3].transform;
            var drive=plates[4].transform;var rear=plates[7].transform;var circuit=plates[8].transform;
            foreach(float x in new[]{-1.34f,1.34f})
            {
                RoundedBody("Cobalt Cabinet Side",radio,new Vector3(x,-.45f,0),new Vector3(.17f,.75f,2.40f),.075f,cobalt);
                RoundedBody("Gold Cabinet Stripe",radio,new Vector3(x*1.07f,-.40f,0),new Vector3(.035f,.10f,2.10f),.015f,gold);
                RoundedBody("Chrome Playfield Rail",radio,new Vector3(x,.02f,0),new Vector3(.13f,.12f,2.35f),.05f,chrome);
                RoundedBody("Backbox Side Upright",radio,new Vector3(x,1.02f,1.04f),new Vector3(.15f,1.80f,.48f),.065f,cobalt);
            }
            RoundedBody("Cabinet Bottom Frame",radio,new Vector3(0,-.82f,0),new Vector3(2.82f,.16f,2.40f),.07f,cobalt);
            foreach(float x in new[]{-1.10f,1.10f})foreach(float z in new[]{-.88f,.88f})
            {
                RoundedBody("Chrome Pinball Leg",radio,new Vector3(x,-1.28f,z),new Vector3(.14f,.88f,.15f),.05f,chrome);
                RoundedBody("Rubber Leg Foot",radio,new Vector3(x,-1.76f,z),new Vector3(.28f,.14f,.29f),.06f,dark);
            }
            RoundedBody("Chrome Front Lockbar",bar,new Vector3(0,.08f,-1.22f),new Vector3(2.85f,.25f,.18f),.09f,chrome);
            RoundedBody("Lockbar Center Badge",bar,new Vector3(0,-.18f,-1.21f),new Vector3(.41f,.55f,.14f),.10f,gold);
            RoundedBody("Badge Ivory Inset",bar,new Vector3(0,-.19f,-1.29f),new Vector3(.27f,.29f,.025f),.07f,ivory);
            RoundedBody("Cobalt Coin Door Fascia",door,new Vector3(0,-.45f,-1.06f),new Vector3(2.65f,.68f,.13f),.09f,cobalt);
            RoundedBody("Ivory Coin Door",door,new Vector3(0,-.51f,-1.14f),new Vector3(1.12f,.40f,.045f),.065f,ivory);
            foreach(float x in new[]{-.27f,.27f})
            {
                RoundedBody("Chrome Coin Slot Plate",door,new Vector3(x,-.50f,-1.173f),new Vector3(.25f,.25f,.025f),.04f,chrome);
                RoundedBody("Coin Entry",door,new Vector3(x,-.50f,-1.19f),new Vector3(.035f,.15f,.01f),.004f,dark);
            }
            RoundedBody("Ball Return Mount",ballReturn,new Vector3(0,-.45f,-.75f),new Vector3(2.42f,.65f,.12f),.08f,steel);
            RoundedBody("Ball Return Channel",ballReturn,new Vector3(0,-.57f,-.85f),new Vector3(1.55f,.12f,.10f),.045f,chrome);
            Shape("Returned Chrome Ball",PrimitiveType.Sphere,ballReturn,new Vector3(-.55f,-.45f,-.86f),Vector3.one*.19f,chrome);
            Disc("Plunger Barrel",ballReturn,new Vector3(1.48f,-.47f,-.85f),.085f,.27f,chrome,Vector3.right);
            Shape("Gold Plunger Knob",PrimitiveType.Sphere,ballReturn,new Vector3(1.77f,-.47f,-.85f),new Vector3(.24f,.23f,.23f),gold);
            RoundedBody("Flipper Drive Mount",drive,new Vector3(0,-.45f,-.42f),new Vector3(2.30f,.62f,.11f),.07f,ivory);
            foreach(float x in new[]{-.55f,.55f})
            {
                Disc("Flipper Solenoid",drive,new Vector3(x,-.52f,-.53f),.14f,.08f,steel,Vector3.back);
                RoundedBody("Flipper Drive Link",drive,new Vector3(x,-.35f,-.55f),new Vector3(.08f,.25f,.06f),.025f,chrome);
            }
            var field=new GameObject("Sloped Playfield Frame").transform;field.SetParent(plates[5].transform,false);field.localPosition=new Vector3(0,.04f,0);field.localRotation=Quaternion.Euler(-12,0,0);
            RoundedBody("Ivory Playfield",field,Vector3.zero,new Vector3(2.48f,.10f,2.05f),.055f,ivory);
            RoundedBody("Violet Playfield Inlay",field,new Vector3(0,.062f,.15f),new Vector3(1.72f,.025f,1.20f),.10f,violet);
            foreach(var p in new[]{new Vector3(-.50f,.16f,.28f),new Vector3(.50f,.16f,.28f),new Vector3(0,.16f,.62f)})
            {
                Disc("Gold Mushroom Bumper",field,p,.24f,.075f,gold,Vector3.up);
                Disc("Ivory Bumper Cap",field,p+Vector3.up*.085f,.18f,.018f,ivory,Vector3.up);
                Disc("Bumper Center",field,p+Vector3.up*.11f,.065f,.01f,cobalt,Vector3.up);
            }
            foreach(float side in new[]{-1f,1f})
            {
                var flipper=RoundedBody("Ivory Pinball Flipper",field,new Vector3(side*.48f,.13f,-.52f),new Vector3(.64f,.12f,.17f),.055f,ivory);flipper.localRotation=Quaternion.Euler(0,side*20,0);
                for(int i=0;i<4;i++)Disc("Chrome Lane Post",field,new Vector3(side*.98f,.14f,-.40f+i*.24f),.045f,.08f,chrome,Vector3.up);
            }
            Shape("Playfield Chrome Ball",PrimitiveType.Sphere,field,new Vector3(-.66f,.18f,-.20f),Vector3.one*.19f,chrome);
            var bank=new GameObject("Bumper Bank Frame").transform;bank.SetParent(plates[6].transform,false);bank.localPosition=field.localPosition;bank.localRotation=field.localRotation;
            RoundedBody("Bumper Solenoid Deck",bank,new Vector3(0,-.26f,0),new Vector3(2.35f,.10f,1.95f),.05f,steel);
            foreach(float x in new[]{-.50f,0f,.50f})
            {
                Disc("Bumper Solenoid Coil",bank,new Vector3(x,-.11f,.25f),.15f,.10f,cobalt,Vector3.up);
                Disc("Solenoid Brass Cap",bank,new Vector3(x,.0f,.25f),.12f,.015f,gold,Vector3.up);
            }
            RoundedBody("Rounded Score Hood",hood,new Vector3(0,1.85f,1.00f),new Vector3(2.90f,.36f,.67f),.14f,cobalt);
            RoundedBody("Hood Rear Flange",hood,new Vector3(0,1.58f,1.54f),new Vector3(2.63f,.82f,.15f),.07f,cobalt);
            RoundedBody("Score Display Chrome Frame",hood,new Vector3(0,1.22f,.86f),new Vector3(2.62f,1.15f,.16f),.11f,chrome);
            RoundedBody("Dark Score Display",hood,new Vector3(0,1.22f,.758f),new Vector3(2.38f,.94f,.05f),.07f,dark);
            Label("PINBALL",hood,new Vector3(0,1.49f,.718f),.052f,gold.color);
            Label("19,000",hood,new Vector3(0,1.10f,.718f),.070f,ivory.color);
            foreach(float x in new[]{-.89f,.89f})Disc("Backbox Gold Lamp",hood,new Vector3(x,.88f,.718f),.06f,.01f,gold,Vector3.back);
            RoundedBody("Backbox Rear Cover",rear,new Vector3(0,1.20f,1.25f),new Vector3(2.54f,1.08f,.14f),.08f,cobalt);
            for(int i=0;i<7;i++)RoundedBody("Backbox Vent",rear,new Vector3((i-3)*.25f,.95f,1.333f),new Vector3(.11f,.22f,.018f),.025f,dark);
            RoundedBody("Score Circuit Board",circuit,new Vector3(0,1.20f,1.01f),new Vector3(2.30f,.99f,.10f),.06f,ivory);
            foreach(float x in new[]{-.60f,.60f})RoundedBody("Score Controller Chip",circuit,new Vector3(x,1.01f,1.095f),new Vector3(.43f,.25f,.07f),.035f,dark);
            for(int i=0;i<3;i++)RoundedBody("Gold Score Trace",circuit,new Vector3(0,.89f+i*.12f,1.079f),new Vector3(.52f,.035f,.025f),.01f,gold);
            RoundedBody("Underside Service Panel",plates[9].transform,new Vector3(0,-.94f,0),new Vector3(2.27f,.08f,1.55f),.035f,ivory);

            var profile=WorkshopChallengeLayout.ForLevel(25);screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==5 || group==6?field.up:group==7 || group==8?Vector3.forward:group==9?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.95f,.08f,-1.37f);break;
                        case 1:p=new Vector3((j-1)*.95f,1.86f,.57f);break;
                        case 2:p=new Vector3((j-1)*.94f,-.29f,-1.24f);break;
                        case 3:p=new Vector3((j-1)*.87f,-.29f,-.91f);break;
                        case 4:p=new Vector3((j-1)*.82f,j==1?-.64f:-.29f,-.57f);break;
                        case 5:p=field.TransformPoint(new Vector3((j-1)*1.0f,.15f,j==1?-.80f:.55f));break;
                        case 6:p=bank.TransformPoint(new Vector3((j-1)*1.0f,-.14f,j==1?-.80f:.55f));break;
                        case 7:p=new Vector3((j-1)*.88f,1.30f,1.41f);break;
                        case 8:p=new Vector3((j-1)*.82f,1.30f,1.18f);break;
                        default:p=new Vector3((j-1)*.70f,-1.07f,0);break;
                    }
                    Disc("Ivory Fastener Mount "+group+" "+j,plates[group].transform,p-normal*.055f,.19f,.016f,ivory,normal);
                    Disc("Dark Fastener Seat "+group+" "+j,plates[group].transform,p-normal*.026f,.145f,.006f,dark,normal);
                    fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,gold,dark);
                    fasteners[j].Initialize((ScrewColorId)profile.Colors[group*3+j]);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            LengthenCabinet(radio,plates,field,bank);
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            radio.localScale=Vector3.one*.76f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.76f;screw.transform.Find("Slot").localScale/=.76f;}
            radio.localRotation=Quaternion.Euler(-25,-35,0);
        }
        private static void LengthenCabinet(Transform toy,Radio3DPlate[] plates,Transform field,Transform bank)
        {
            // Extend the cabinet and redistribute its hardware without stretching
            // circular bumpers, balls, legs, text, or the upright score display.
            var longSurfaces=new HashSet<string>{"Cobalt Cabinet Side","Gold Cabinet Stripe","Chrome Playfield Rail","Cabinet Bottom Frame","Ivory Playfield","Violet Playfield Inlay","Bumper Solenoid Deck","Underside Service Panel"};
            foreach(var t in toy.GetComponentsInChildren<Transform>())
            {
                if(t.GetComponent<MeshFilter>()==null && t.GetComponent<TextMesh>()==null)continue;
                if(t.GetComponentInParent<Radio3DScrew>()!=null || t.name.StartsWith("Ivory Fastener Mount ") || t.name.StartsWith("Dark Fastener Seat "))continue;
                var position=t.localPosition;
                if(t.IsChildOf(field) || t.IsChildOf(bank))position.z*=2f;
                else if(t.IsChildOf(plates[0].transform) || t.IsChildOf(plates[2].transform) || t.IsChildOf(plates[3].transform) || t.IsChildOf(plates[4].transform))position.z-=1.2f;
                else if(t.IsChildOf(plates[1].transform) || t.IsChildOf(plates[7].transform) || t.IsChildOf(plates[8].transform) || t.name=="Backbox Side Upright")position.z+=1.2f;
                else position.z*=2f;
                t.localPosition=position;
                if(longSurfaces.Contains(t.name)){var scale=t.localScale;scale.z*=2f;t.localScale=scale;}
            }
            field.localRotation=bank.localRotation=Quaternion.Euler(-7,0,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disc(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Label(string value,Transform parent,Vector3 p,float size,Color color)
        {
            var obj=new GameObject("Pinball Text "+value,typeof(TextMesh));obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
            var text=obj.GetComponent<TextMesh>();text.text=value;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.color=color;labelFont=text.font;
            if(lettering==null){lettering=Material(Color.white);lettering.shader=Resources.Load<Shader>("Art/Workshop/RegisterDepthText");}
            lettering.mainTexture=labelFont.material.mainTexture;var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=lettering;labels.Add(renderer);
        }
        private void LateUpdate()
        {
            if(lettering==null || labelFont==null)return;
            lettering.mainTexture=labelFont.material.mainTexture;foreach(var label in labels)if(label!=null)label.sharedMaterial=lettering;
        }
    }
}

