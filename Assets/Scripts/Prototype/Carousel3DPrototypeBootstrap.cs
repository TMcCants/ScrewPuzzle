using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>A music-box carousel with removable crown, canopy, horses and turntable.</summary>
    public sealed class Carousel3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Canopy Crown","Canopy Roof","Coral Horse","Mint Horse","Golden Horse","Turntable","Music Cover","Clockwork Drum","Winding Key","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.Carousel;
        protected override string BoardTitle=>"THE WIND-UP CAROUSEL";
        protected override string WinTitle=>"CAROUSEL CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.65f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(18).Trays;
        private static Vector3 Around(float radius,float angle,float y)
        {return new Vector3(Mathf.Cos(angle)*radius,y,Mathf.Sin(angle)*radius);}

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Carousel Toy Shop Background");
            radio=new GameObject("Rotating Wind-up Carousel").transform;
            var coral=Finish(new Color(.92f,.25f,.24f),.1f,.55f);
            var cream=Finish(new Color(1f,.94f,.79f),.06f,.5f);
            var teal=Finish(new Color(.06f,.48f,.49f),.18f,.58f);
            var gold=Finish(new Color(.97f,.72f,.26f),.6f,.65f);
            var mint=Finish(new Color(.42f,.79f,.66f),.05f,.5f);
            var dark=Finish(new Color(.045f,.12f,.16f),.05f,.3f);
            var steel=Finish(new Color(.63f,.73f,.77f),.65f,.6f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<plates.Length;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var crown=plates[0].transform;var roof=plates[1].transform;var table=plates[5].transform;
            Disk("Carousel Teal Base",radio,new Vector3(0,-1.48f,0),1.65f,.18f,teal,Vector3.up);
            Disk("Base Gold Trim",radio,new Vector3(0,-1.31f,0),1.66f,.025f,gold,Vector3.up);
            Disk("Fixed Center Mast",radio,new Vector3(0,.10f,0),.12f,1.40f,gold,Vector3.up);
            foreach(float x in new[]{-1.15f,1.15f})RoundedBody("Carousel Foot",radio,new Vector3(x,-1.75f,0),new Vector3(.35f,.24f,1.55f),.08f,dark);
            Disk("Crown Gold Cap",crown,new Vector3(0,1.76f,0),.55f,.08f,gold,Vector3.up);
            Shape("Crown Pearl",PrimitiveType.Sphere,crown,new Vector3(0,2.01f,0),Vector3.one*.30f,cream);
            Disk("Crown Finial Stem",crown,new Vector3(0,1.91f,0),.065f,.09f,gold,Vector3.up);
            BuildCanopy(roof,coral,cream);
            Disk("Canopy Gold Fascia",roof,new Vector3(0,.98f,0),1.77f,.055f,gold,Vector3.up);
            for(int i=0;i<18;i++)
            {
                float angle=i*Mathf.PI/9;
                Shape("Canopy Scallop",PrimitiveType.Sphere,roof,Around(1.69f,angle,.94f),new Vector3(.27f,.21f,.27f),i%2==0?coral:cream);
            }
            var horsePaint=new[]{coral,mint,gold};
            for(int horse=0;horse<3;horse++)
            {
                float angle=(-90+horse*120)*Mathf.Deg2Rad;
                var frame=new GameObject("Carousel Horse Frame").transform;frame.SetParent(plates[horse+2].transform,false);
                frame.localPosition=Around(1.05f,angle,0);frame.localRotation=Quaternion.Euler(0,90-angle*Mathf.Rad2Deg,0);
                var paint=horsePaint[horse];
                RoundedBody("Horse Hoof Mount",frame,new Vector3(0,-.45f,0),new Vector3(.78f,.14f,.54f),.06f,teal);
                Disk("Horse Brass Pole",frame,new Vector3(0,.20f,.04f),.045f,.64f,gold,Vector3.up);
                RoundedBody("Horse Canopy Mount",frame,new Vector3(0,.82f,0),new Vector3(.85f,.10f,.60f),.045f,teal);
                Shape("Horse Body",PrimitiveType.Sphere,frame,new Vector3(0,.03f,0),new Vector3(.67f,.36f,.30f),paint);
                var neck=RoundedBody("Horse Neck",frame,new Vector3(.23f,.24f,0),new Vector3(.19f,.46f,.23f),.085f,paint);neck.localRotation=Quaternion.Euler(0,0,-23);
                Shape("Horse Head",PrimitiveType.Sphere,frame,new Vector3(.37f,.43f,0),new Vector3(.32f,.24f,.23f),paint);
                Shape("Horse Muzzle",PrimitiveType.Sphere,frame,new Vector3(.50f,.37f,0),new Vector3(.25f,.17f,.21f),cream);
                foreach(float z in new[]{-.085f,.085f})
                {
                    var ear=RoundedBody("Horse Ear",frame,new Vector3(.31f,.58f,z),new Vector3(.07f,.16f,.07f),.03f,paint);ear.localRotation=Quaternion.Euler(0,0,15);
                    Shape("Horse Eye",PrimitiveType.Sphere,frame,new Vector3(.40f,.46f,z*1.35f),Vector3.one*.055f,dark);
                }
                foreach(float x in new[]{-.22f,.21f})foreach(float z in new[]{-.105f,.105f})
                {
                    RoundedBody("Horse Leg",frame,new Vector3(x,-.19f,z),new Vector3(.085f,.43f,.085f),.035f,paint);
                    RoundedBody("Horse Hoof",frame,new Vector3(x+.025f,-.38f,z),new Vector3(.14f,.10f,.12f),.035f,cream);
                }
                RoundedBody("Horse Saddle",frame,new Vector3(-.035f,.21f,0),new Vector3(.28f,.075f,.34f),.03f,cream);
                var tail=RoundedBody("Horse Tail",frame,new Vector3(-.40f,-.02f,0),new Vector3(.12f,.35f,.12f),.05f,cream);tail.localRotation=Quaternion.Euler(0,0,-35);
            }
            Disk("Cream Turntable",table,new Vector3(0,-.72f,0),1.52f,.12f,cream,Vector3.up);
            Disk("Turntable Coral Edge",table,new Vector3(0,-.77f,0),1.54f,.035f,coral,Vector3.up);
            var cover=plates[6].transform;var clockwork=plates[7].transform;var key=plates[8].transform;
            Disk("Music Box Cover",cover,new Vector3(0,-1.02f,0),.86f,.055f,teal,Vector3.up);
            Disk("Clockwork Mount",clockwork,new Vector3(0,-1.25f,0),.80f,.045f,steel,Vector3.up);
            foreach(float x in new[]{-.24f,.24f})
            {
                Disk("Music Box Gear",clockwork,new Vector3(x,-1.14f,0),.22f,.025f,gold,Vector3.up);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float angle=tooth*Mathf.PI/6;
                    var cog=RoundedBody("Music Gear Tooth",clockwork,new Vector3(x+Mathf.Cos(angle)*.22f,-1.14f,Mathf.Sin(angle)*.22f),new Vector3(.075f,.045f,.075f),.015f,gold);cog.localRotation=Quaternion.Euler(0,-tooth*30,0);
                }
            }
            RoundedBody("Winding Key Mount",key,new Vector3(0,-1.43f,1.67f),new Vector3(.86f,.46f,.08f),.035f,coral);
            Disk("Winding Key Shaft",key,new Vector3(0,-1.08f,1.70f),.07f,.18f,gold,Vector3.forward);
            foreach(float x in new[]{-.19f,.19f})Disk("Winding Key Wing",key,new Vector3(x,-1.08f,1.90f),.18f,.035f,gold,Vector3.forward);
            RoundedBody("Underside Service Plate",plates[9].transform,new Vector3(0,-1.70f,0),new Vector3(1.65f,.12f,1.35f),.055f,cream);
            // Thin cylindrical and rounded parts use their visible surfaces for obstruction checks.
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(18);var palette=new[]{coral,teal,gold};screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==8?Vector3.forward:group==9?Vector3.down:Vector3.up;
                for(int j=0;j<3;j++)
                {
                    float angle=(-90+j*120)*Mathf.Deg2Rad;Vector3 p;
                    if(group==0 || group==1)p=Around(.34f,angle,group==0?1.91f:1.64f);
                    else if(group>=2 && group<=4)
                    {
                        var frame=plates[group].transform.Find("Carousel Horse Frame");p=frame.TransformPoint(j==1?new Vector3(0,.91f,.24f):new Vector3(j==0?-.27f:.27f,.91f,0));
                    }
                    else if(group==5)p=Around(1.05f,angle,-.56f);
                    else if(group==6 || group==7)p=Around(.65f,angle,group==6?-.91f:-1.13f);
                    else if(group==8)p=new Vector3((j-1)*.30f,j==1?-1.55f:-1.40f,1.76f);
                    else p=new Vector3((j-1)*.58f,-1.84f,0);
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.82f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.82f;screw.transform.Find("Slot").localScale/=.82f;}
            radio.localRotation=Quaternion.Euler(-18,-18,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void BuildCanopy(Transform parent,Material coral,Material cream)
        {
            const int sectors=16,steps=4;const float radius=1.75f,bottom=.98f,top=1.75f;
            for(int sector=0;sector<sectors;sector++)
            {
                var vertices=new List<Vector3>();var triangles=new List<int>();
                for(int step=0;step<steps;step++)
                {
                    float a=(sector+(float)step/steps)*Mathf.PI*2/sectors,b=(sector+(float)(step+1)/steps)*Mathf.PI*2/sectors;int n=vertices.Count;
                    vertices.AddRange(new[]{new Vector3(0,top,0),Around(radius,a,bottom),Around(radius,b,bottom),new Vector3(0,bottom,0)});
                    triangles.AddRange(new[]{n,n+2,n+1,n+3,n+1,n+2});
                }
                var mesh=new Mesh{name="Striped Canopy Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
                var obj=new GameObject("Canopy Stripe",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);
                obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=sector%2==0?coral:cream;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
            }
        }
    }
}

