using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class SodaFountain3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Tap Handles","Cherry Hood","Ivory Fascia","Syrup Manifold","Cooling Coil","Drip Grate","Drain Basin","Rear Service Cover","Carbonator Pump","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.SodaFountain;
        protected override string BoardTitle=>"THE SODA FOUNTAIN";
        protected override string WinTitle=>"FOUNTAIN CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.55f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(24).Trays;

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Fountain Background");
            radio=new GameObject("Rotating Soda Fountain").transform;
            var cherry=Finish(new Color(.66f,.025f,.065f),.16f,.65f);
            var ivory=Finish(new Color(1f,.94f,.79f),.04f,.43f);
            var chrome=Finish(new Color(.78f,.85f,.88f),.65f,.70f);
            var steel=Finish(new Color(.36f,.44f,.47f),.45f,.48f);
            var dark=Finish(new Color(.035f,.045f,.055f),.10f,.38f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<10;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var taps=plates[0].transform;var hood=plates[1].transform;var fascia=plates[2].transform;var syrup=plates[3].transform;
            var coil=plates[4].transform;var grate=plates[5].transform;var basin=plates[6].transform;var rear=plates[7].transform;var pump=plates[8].transform;

            RoundedBody("Cherry Pedestal",radio,new Vector3(0,-1.35f,0),new Vector3(3.30f,.32f,1.85f),.14f,cherry);
            RoundedBody("Chrome Pedestal Lip",radio,new Vector3(0,-1.15f,-.05f),new Vector3(3.23f,.11f,1.85f),.05f,chrome);
            foreach(float x in new[]{-1.22f,1.22f})RoundedBody("Fountain Rubber Foot",radio,new Vector3(x,-1.60f,0),new Vector3(.40f,.23f,1.15f),.09f,dark);
            foreach(float x in new[]{-1.44f,1.44f})
            {
                RoundedBody("Cherry Cabinet Side",radio,new Vector3(x,.05f,.12f),new Vector3(.18f,2.15f,1.30f),.08f,cherry);
                RoundedBody("Side Chrome Trim",radio,new Vector3(x,.05f,-.57f),new Vector3(.13f,2.10f,.10f),.04f,chrome);
            }
            RoundedBody("Rounded Cherry Hood",hood,new Vector3(0,1.29f,.03f),new Vector3(3.10f,.65f,1.50f),.25f,cherry);
            RoundedBody("Hood Ivory Inlay",hood,new Vector3(0,1.28f,-.75f),new Vector3(2.48f,.36f,.06f),.13f,ivory);
            RoundedBody("Hood Chrome Pinstripe",hood,new Vector3(0,1.02f,-.73f),new Vector3(2.80f,.055f,.04f),.02f,chrome);
            RoundedBody("Hood Rear Return",hood,new Vector3(0,.55f,.73f),new Vector3(2.48f,.38f,.16f),.07f,cherry);
            RoundedBody("Ivory Fountain Fascia",fascia,new Vector3(0,.48f,-.57f),new Vector3(2.72f,1.08f,.16f),.12f,ivory);
            RoundedBody("Chrome Fascia Border",fascia,new Vector3(0,.02f,-.67f),new Vector3(2.48f,.065f,.035f),.02f,chrome);
            RoundedBody("Chrome Tap Mounting Rail",taps,new Vector3(0,.91f,-.82f),new Vector3(2.72f,.27f,.13f),.09f,chrome);
            foreach(float x in new[]{-.78f,0f,.78f})
            {
                Disc("Chrome Valve Socket",taps,new Vector3(x,.72f,-.79f),.19f,.08f,chrome,Vector3.back);
                RoundedBody("Chrome Tap Body",taps,new Vector3(x,.65f,-.96f),new Vector3(.22f,.35f,.33f),.09f,chrome);
                RoundedBody("Tap Lever Stem",taps,new Vector3(x,.91f,-1.03f),new Vector3(.07f,.30f,.07f),.025f,chrome);
                RoundedBody("Ivory Tap Handle",taps,new Vector3(x,1.09f,-1.03f),new Vector3(.19f,.25f,.15f),.07f,ivory);
                RoundedBody("Cherry Handle Inset",taps,new Vector3(x,1.10f,-1.114f),new Vector3(.095f,.14f,.018f),.035f,cherry);
                Disc("Downward Chrome Spout",taps,new Vector3(x,.46f,-1.08f),.075f,.11f,chrome,Vector3.down);
                Disc("Dark Nozzle Opening",taps,new Vector3(x,.345f,-1.08f),.050f,.006f,dark,Vector3.down);
            }
            RoundedBody("Center Tap Badge",taps,new Vector3(0,.33f,-.84f),new Vector3(.40f,.40f,.12f),.10f,chrome);
            RoundedBody("Ivory Center Badge",taps,new Vector3(0,.33f,-.911f),new Vector3(.27f,.25f,.035f),.07f,ivory);
            RoundedBody("Syrup Manifold Plate",syrup,new Vector3(0,.47f,-.23f),new Vector3(2.50f,1.04f,.12f),.08f,steel);
            foreach(float x in new[]{-.76f,0f,.76f})
            {
                Disc("Syrup Valve",syrup,new Vector3(x,.64f,-.34f),.14f,.05f,chrome,Vector3.back);
                RoundedBody("Ivory Syrup Feed",syrup,new Vector3(x,.42f,-.36f),new Vector3(.12f,.37f,.10f),.045f,ivory);
            }
            RoundedBody("Cooling Coil Mount",coil,new Vector3(0,.47f,.09f),new Vector3(2.30f,1.00f,.12f),.07f,ivory);
            for(int row=0;row<3;row++)
            {
                RoundedBody("Horizontal Cooling Tube",coil,new Vector3(0,.43f+row*.17f,-.02f),new Vector3(1.30f,.07f,.07f),.03f,chrome);
                Disc("Coil End Coupling",coil,new Vector3((row%2==0?1:-1)*.64f,.52f+row*.17f,-.02f),.075f,.025f,chrome,Vector3.back);
            }
            RoundedBody("Chrome Drip Grate Frame",grate,new Vector3(0,-.69f,-.83f),new Vector3(2.74f,.69f,.14f),.10f,chrome);
            RoundedBody("Dark Drain Grille",grate,new Vector3(0,-.73f,-.916f),new Vector3(2.35f,.40f,.035f),.065f,dark);
            for(int i=0;i<13;i++)RoundedBody("Vertical Grate Slat",grate,new Vector3((i-6)*.17f,-.73f,-.944f),new Vector3(.045f,.35f,.025f),.012f,chrome);
            RoundedBody("Projecting Cup Shelf",grate,new Vector3(0,-1.00f,-.94f),new Vector3(2.75f,.08f,.65f),.035f,chrome);
            RoundedBody("Ivory Drain Basin",basin,new Vector3(0,-.68f,-.45f),new Vector3(2.48f,.65f,.14f),.10f,ivory);
            Disc("Basin Drain Outlet",basin,new Vector3(0,-.78f,-.54f),.13f,.018f,chrome,Vector3.back);
            Disc("Basin Drain Hole",basin,new Vector3(0,-.78f,-.564f),.075f,.01f,dark,Vector3.back);
            RoundedBody("Drain Basin Floor",basin,new Vector3(0,-.97f,-.13f),new Vector3(2.45f,.08f,.70f),.035f,steel);
            RoundedBody("Cherry Rear Service Panel",rear,new Vector3(0,.50f,.45f),new Vector3(2.62f,1.14f,.14f),.10f,cherry);
            for(int i=0;i<8;i++)RoundedBody("Rear Vent Slot",rear,new Vector3((i-3.5f)*.23f,.25f,.534f),new Vector3(.10f,.22f,.018f),.025f,dark);
            RoundedBody("Carbonator Pump Mount",pump,new Vector3(0,.50f,.15f),new Vector3(2.32f,1.07f,.12f),.07f,ivory);
            Disc("Carbonator Cylinder",pump,new Vector3(-.38f,.61f,.28f),.22f,.27f,steel,Vector3.up);
            Disc("Carbonator Cap",pump,new Vector3(-.38f,.89f,.28f),.18f,.035f,chrome,Vector3.up);
            RoundedBody("Pump Motor",pump,new Vector3(.43f,.42f,.29f),new Vector3(.55f,.38f,.17f),.10f,chrome);
            RoundedBody("Pump Pressure Pipe",pump,new Vector3(0,.68f,.30f),new Vector3(.62f,.065f,.065f),.025f,chrome);
            RoundedBody("Ivory Underside Service Panel",plates[9].transform,new Vector3(0,-1.55f,0),new Vector3(2.30f,.08f,1.13f),.035f,ivory);

            var profile=WorkshopChallengeLayout.ForLevel(24);var palette=new[]{cherry,chrome,ivory,cherry};screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==7 || group==8?Vector3.forward:group==9?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3(j==1?.39f:(j-1)*.96f,.91f,-.99f);break;
                        case 1:p=new Vector3((j-1)*.95f,1.31f,-.84f);break;
                        case 2:p=new Vector3((j-1)*.94f,.21f,-.75f);break;
                        case 3:p=new Vector3((j-1)*.88f,.21f,-.40f);break;
                        case 4:p=new Vector3((j-1)*.84f,.21f,-.08f);break;
                        case 5:p=new Vector3((j-1)*.95f,-.51f,-1.00f);break;
                        case 6:p=new Vector3((j-1)*.90f,-.51f,-.62f);break;
                        case 7:p=new Vector3((j-1)*.88f,.55f,.60f);break;
                        case 8:p=new Vector3((j-1)*.84f,.55f,.42f);break;
                        default:p=new Vector3((j-1)*.70f,-1.67f,0);break;
                    }
                    // Every screw has an ivory mount and dark edge, including those on cherry paint.
                    // Both sit behind the rendered head and cannot create an invisible removal lock.
                    Disc("Ivory Fastener Mount "+group+" "+j,plates[group].transform,p-normal*.055f,.19f,.016f,ivory,normal);
                    Disc("Dark Fastener Seat "+group+" "+j,plates[group].transform,p-normal*.026f,.145f,.006f,dark,normal);
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            radio.localScale=Vector3.one*.80f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.80f;screw.transform.Find("Slot").localScale/=.80f;}
            radio.localRotation=Quaternion.Euler(-7,-16,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disc(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
    }
}

