using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class ChallengeLab3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Front Speaker Panel","Left Access Panel","Right Access Panel","Rear Service Panel","Top Control Panel","Front Relay","Left Relay","Right Relay","Rear Relay","Top Relay","Front Core","Left Core","Right Core","Rear Core","Top Core"};
        public static Vector3 FaceNormal(int group)=>new[]{Vector3.back,Vector3.left,Vector3.right,Vector3.forward,Vector3.up}[group%5];
        protected override string BoardId=>WorkshopExperiments.Challenge.BoardId;
        protected override string BoardTitle=>"CHALLENGE LAB";
        protected override string WinTitle=>"CHALLENGE CLEARED!";
        protected override float MinimumViewHalfWidth=>2.9f;
        protected override float ModelVerticalOffset=>-180f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(26).Trays;
        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background","Challenge Lab Arcade Background");
            radio=new GameObject("Rotating Challenge Cabinet").transform;
            var cobalt=Finish(new Color(.055f,.20f,.52f),.22f,.55f);var gold=Finish(new Color(.92f,.62f,.16f),.42f,.55f);
            var ivory=Finish(new Color(1f,.95f,.81f),.04f,.43f);var dark=Finish(new Color(.025f,.04f,.07f),.10f,.35f);
            var steel=Finish(new Color(.40f,.50f,.53f),.42f,.48f);var circuit=Finish(new Color(.12f,.34f,.28f),.08f,.38f);
            RoundedBody("Cabinet Plinth",radio,new Vector3(0,-1.42f,0),new Vector3(3.76f,.25f,1.85f),.10f,cobalt);
            foreach(float x in new[]{-1.70f,1.70f})foreach(float z in new[]{-.77f,.73f})
                RoundedBody("Gold Corner Post",radio,new Vector3(x,0,z),new Vector3(.095f,2.65f,.095f),.035f,gold);
            foreach(float x in new[]{-1.38f,1.38f})RoundedBody("Rubber Cabinet Foot",radio,new Vector3(x,-1.62f,0),new Vector3(.40f,.17f,1.25f),.07f,dark);
            RoundedBody("Gold Marquee Frame",radio,new Vector3(0,1.49f,-.91f),new Vector3(3.70f,.30f,.18f),.07f,gold);
            RoundedBody("Ivory Marquee",radio,new Vector3(0,1.49f,-1.015f),new Vector3(3.28f,.18f,.04f),.05f,ivory);
            for(int i=0;i<9;i++)RoundedBody("Marquee Light Bar",radio,new Vector3((i-4)*.27f,1.49f,-1.05f),new Vector3(.16f,.08f,.025f),.015f,i%2==0?cobalt:gold);
            plates=new Radio3DPlate[15];screws=new List<Radio3DScrew>();var profile=WorkshopChallengeLayout.ForLevel(26);
            var centers=new[]{new Vector3(0,0,-.94f),new Vector3(-1.78f,0,-.02f),new Vector3(1.78f,0,-.02f),new Vector3(0,0,.82f),new Vector3(0,1.32f,-.02f)};
            for(int g=0;g<15;g++)
            {
                int face=g%5,layer=g/5;var normal=FaceNormal(g);var rotation=Quaternion.FromToRotation(Vector3.back,normal);
                var center=centers[face]-normal*(layer*.28f);
                float width=(face==1||face==2)?1.40f-layer*.30f:3.25f-layer*.64f;
                float height=face==4?1.40f-layer*.18f:2.30f-layer*.30f;
                var plate=new GameObject(Groups[g]+" Assembly").AddComponent<Radio3DPlate>();plates[g]=plate;plate.transform.SetParent(radio,false);
                var surface=new GameObject("Panel Surface").transform;surface.SetParent(plate.transform,false);surface.localPosition=center;surface.localRotation=rotation;
                Material paint=layer==0?(face==4?gold:face==1?ivory:cobalt):layer==1?steel:circuit;
                RoundedBody("Removable Panel",surface,Vector3.zero,new Vector3(width,height,.10f),.045f,paint);
                // Center details leave the three edge fasteners and their removal paths clear.
                if(layer==0 && face==0)
                {
                    RoundedBody("Arcade Display",surface,new Vector3(0,.30f,-.075f),new Vector3(1.18f,.54f,.04f),.05f,dark);
                    for(int k=0;k<5;k++)RoundedBody("Ivory Display Pixel",surface,new Vector3((k-2)*.17f,.30f,-.11f),new Vector3(.10f,k%2==0?.18f:.32f,.025f),.012f,ivory);
                    foreach(float x in new[]{-.42f,.42f})RoundedBody("Speaker Grille",surface,new Vector3(x,-.12f,-.075f),new Vector3(.50f,.13f,.03f),.025f,gold);
                }
                else
                {
                    for(int k=0;k<3;k++)RoundedBody(layer==0?"Panel Vent":"Circuit Trace",surface,new Vector3((k-1)*.13f,0,-.075f),new Vector3(.045f,.32f,.025f),.012f,layer==0?gold:ivory);
                }
                var group=new Radio3DScrew[3];
                for(int j=0;j<3;j++)
                {
                    var local=new Vector3((j-1)*width*.31f,j==1?-height*.31f:height*.31f,-.12f);
                    Disc("Ivory Fastener Mount "+j,surface,local+Vector3.forward*.055f,.16f,.016f,ivory);
                    Disc("Dark Fastener Seat "+j,surface,local+Vector3.forward*.026f,.14f,.006f,dark);
                    group[j]=Screw(Groups[g]+" "+j,radio,center+rotation*local,normal,gold,dark);
                    group[j].Initialize((ScrewColorId)profile.Colors[g*3+j]);screws.Add(group[j]);
                }
                plate.Configure(group,normal);
            }
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            // The opening angle exposes the left edge fasteners as an invitation to turn the cabinet.
            radio.localRotation=Quaternion.Euler(-12,-28,0);
        }
        private Material Finish(Color color,float metallic,float gloss){var m=Material(color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",gloss);return m;}
        private void Disc(string name,Transform parent,Vector3 p,float radius,float height,Material material)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,height,radius*2),material);t.localRotation=Quaternion.Euler(90,0,0);}
    }
}
