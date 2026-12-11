using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ScrewPuzzle
{
    public sealed class Gumball3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Solution = new WorkshopFinalToyRecipe(false).Solution;
        protected override string BoardTitle => "THE GUMBALL WORKSHOP";
        protected override string BoardInstructions => "RACK CHALLENGE • Plan which part to uncover next\nKeep rack space to uncover the mechanism and candy\nTurn the machine to inspect the rear and underside";
        protected override string BoardId => ThreeDBoardProgress.Gumball;
        protected override ScrewColorId[] TraySequence => GumballScrewLayout.Trays;
        protected override string WinTitle => "SWEET SUCCESS!";
        protected override float ModelVerticalOffset => -180f;
        protected override float MinimumViewHalfWidth => 2.15f;

        protected override void BuildModel(out Transform radio, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background", "Gumball Toy Shop Background");
            radio = new GameObject("Rotating Gumball Machine").transform;
            var cherry = Finish(new Color(.88f,.10f,.18f),.22f,.55f);
            var cream = Finish(new Color(1f,.92f,.72f),.08f,.45f);
            var gold = Finish(new Color(.95f,.65f,.22f),.65f,.5f);
            var dark = Finish(new Color(.08f,.15f,.20f),.2f,.4f);
            var teal = Finish(new Color(.05f,.62f,.57f),.25f,.5f);
            string[] names = { "Coin Door", "Crank", "Globe", "Red Gumball", "Blue Gumball", "Yellow Gumball", "Body", "Dispenser", "Base" };
            plates = new Radio3DPlate[9];
            for(int i=0;i<plates.Length;i++)
            {
                plates[i]=new GameObject(names[i]+" Assembly").AddComponent<Radio3DPlate>();
                plates[i].transform.SetParent(radio,false);
            }
            var door=plates[0].transform; var crank=plates[1].transform; var globe=plates[2].transform;
            plates[3].DisplayNameOverride="Pink Gumball";
            plates[4].DisplayNameOverride="Mint Gumball";
            plates[5].DisplayNameOverride="Lavender Gumball";
            var body=plates[6].transform; var dispenser=plates[7].transform; var pedestal=plates[8].transform;

            // Hollow casing: taking away the door genuinely exposes the mechanism behind it.
            RoundedBody("Rear Shell",body,new Vector3(0,-.88f,.67f),new Vector3(1.75f,1.35f,.16f),.07f,cherry);
            foreach(float side in new[]{-1f,1f})
                RoundedBody("Side Shell",body,new Vector3(side*.84f,-.88f,0),new Vector3(.20f,1.35f,1.4f),.09f,cherry);
            RoundedBody("Body Upper Rim",body,new Vector3(0,-.23f,0),new Vector3(1.85f,.18f,1.55f),.08f,gold);
            RoundedBody("Coin Door",door,new Vector3(0,-.88f,-.84f),new Vector3(1.42f,1.28f,.14f),.16f,cherry);
            RoundedBody("Coin Slot Bezel",door,new Vector3(0,-.72f,-.93f),new Vector3(.56f,.25f,.06f),.07f,gold);
            RoundedBody("Coin Slot",door,new Vector3(0,-.72f,-.97f),new Vector3(.35f,.045f,.02f),.015f,dark);
            RoundedBody("Delivery Door",door,new Vector3(0,-1.05f,-.93f),new Vector3(.63f,.32f,.05f),.12f,cream);
            RoundedBody("Delivery Opening",door,new Vector3(0,-1.05f,-.965f),new Vector3(.43f,.15f,.02f),.06f,dark);

            RoundedBody("Crank Mount",crank,new Vector3(0,-.88f,-.65f),new Vector3(1.25f,1.15f,.10f),.12f,teal);
            var dial=Shape("Turning Dial",PrimitiveType.Cylinder,crank,new Vector3(0,-.92f,-.74f),new Vector3(.6f,.07f,.6f),gold);
            dial.localRotation=Quaternion.Euler(90,0,0);
            RoundedBody("Turning Handle",crank,new Vector3(0,-.92f,-.84f),new Vector3(.46f,.12f,.12f),.05f,cream);

            // The glass assembly comes away first, exposing three separately fastened gumballs.
            Shape("Globe Collar",PrimitiveType.Cylinder,globe,new Vector3(0,.04f,0),new Vector3(2.08f,.11f,2.08f),gold);
            Shape("Globe Lid",PrimitiveType.Cylinder,globe,new Vector3(0,2.02f,0),new Vector3(1.40f,.08f,1.40f),cherry);
            Shape("Lid Trim",PrimitiveType.Cylinder,globe,new Vector3(0,1.96f,0),new Vector3(1.49f,.035f,1.49f),gold);
            var glass=Material(Color.white);
            glass.shader=Resources.Load<Shader>("Art/Workshop/GumballGlass");
            glass.color=new Color(.38f,.76f,.90f,1f);
            var shell=Shape("Clear Globe",PrimitiveType.Sphere,globe,new Vector3(0,1.02f,0),new Vector3(2.13f,2.05f,2.13f),glass);
            shell.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
            var ballCenters=new[]{new Vector3(-.43f,.67f,0),new Vector3(.43f,.67f,0),new Vector3(0,1.43f,0)};
            // Keep candy colors distinct from every red/blue/yellow replay screw palette.
            var ballColors=new[]{Finish(new Color(.94f,.52f,.74f),.02f,.35f),
                Finish(new Color(.52f,.86f,.65f),.02f,.35f),Finish(new Color(.76f,.62f,.88f),.02f,.35f)};
            for(int b=0;b<3;b++)
                Shape(names[b+3],PrimitiveType.Sphere,plates[b+3].transform,ballCenters[b],Vector3.one*.76f,ballColors[b]);
            RoundedBody("Dispenser Plate",dispenser,new Vector3(0,-.88f,.02f),new Vector3(1.25f,1.12f,.12f),.1f,cream);
            var gear=Shape("Dispenser Gear",PrimitiveType.Cylinder,dispenser,new Vector3(0,-.89f,-.08f),new Vector3(.62f,.06f,.62f),gold);
            gear.localRotation=Quaternion.Euler(90,0,0);
            for(int i=0;i<10;i++)
            {
                float a=i*36*Mathf.Deg2Rad;
                var cog=RoundedBody("Gear Tooth",dispenser,new Vector3(Mathf.Cos(a)*.32f,-.89f+Mathf.Sin(a)*.32f,-.09f),new Vector3(.12f,.12f,.12f),.025f,teal);
                cog.localRotation=Quaternion.Euler(0,0,i*36);
            }
            RoundedBody("Pedestal",pedestal,new Vector3(0,-1.67f,0),new Vector3(2.35f,.32f,1.95f),.15f,cherry);
            RoundedBody("Base Trim",pedestal,new Vector3(0,-1.81f,0),new Vector3(2.25f,.10f,1.85f),.045f,gold);
            foreach(float side in new[]{-1f,1f})
                RoundedBody("Rubber Foot",pedestal,new Vector3(side*.80f,-1.90f,.45f),new Vector3(.38f,.12f,.40f),.05f,dark);

            var colors=new[]{Finish(new Color(.95f,.16f,.13f),.1f,.5f),Finish(new Color(.08f,.44f,1f),.1f,.5f),Finish(new Color(1f,.77f,.08f),.1f,.5f)};
            // Flattened Unity cylinders retain bulbous capsule colliders. Match their
            // actual mesh so the lid and collar cannot invisibly cover nearby screws.
            foreach (var capsule in radio.GetComponentsInChildren<CapsuleCollider>())
            {
                capsule.enabled = false;
                var collider = capsule.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = capsule.GetComponent<MeshFilter>().sharedMesh;
                Destroy(capsule);
            }
            screws=new List<Radio3DScrew>();
            for(int f=0;f<plates.Length;f++)
            {
                var fasteners=new Radio3DScrew[3];
                for(int i=0;i<3;i++)
                {
                    Vector3 normal=f==6?Vector3.forward:f==8?Vector3.down:Vector3.back;
                    float z=f==0?-.96f:f==1?-.77f:f==6?.81f:-.12f;
                    Vector3 p=new Vector3(i==2?0:(i==0?-.47f:.47f),i==2?-1.30f:-.48f,z);
                    if(f==2)
                    {
                        p=i==2?new Vector3(0,2.17f,0):new Vector3(i==0?-1.12f:1.12f,.04f,0);
                        normal=i==2?Vector3.up:i==0?Vector3.left:Vector3.right;
                    }
                    if(f>=3 && f<=5)
                    {
                        normal=i==0?Vector3.back:i==1?Vector3.forward:
                            f==3?Vector3.left:f==4?Vector3.right:Vector3.up;
                        p=ballCenters[f-3]+normal*.43f;
                    }
                    if(f==8) p=new Vector3((i-1)*.7f,-1.94f,-.25f);
                    int color=GumballScrewLayout.Colors[f*3+i];
                    fasteners[i]=Screw(names[f]+" "+i,radio,p,normal,colors[color],dark);
                    fasteners[i].Initialize((ScrewColorId)color,f==0?null:plates[f-1]);
                    screws.Add(fasteners[i]);
                }
                plates[f].Configure(fasteners,f==2?Vector3.up:f==6?Vector3.forward:f==8?Vector3.down:Vector3.back);
            }
            radio.localScale=Vector3.one*.9f;
            foreach(var screw in screws)
            {
                screw.transform.Find("Head").localScale/=.9f;
                screw.transform.Find("Slot").localScale/=.9f;
            }
            radio.localRotation=Quaternion.Euler(0,-16,0);
        }
        private Material Finish(Color color,float metallic,float smoothness)
        {
            var material=Material(color); material.SetFloat("_Metallic",metallic); material.SetFloat("_Glossiness",smoothness);
            return material;
        }
    }
}
