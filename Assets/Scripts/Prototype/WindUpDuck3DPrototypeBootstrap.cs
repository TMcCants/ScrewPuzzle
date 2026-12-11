using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>A wind-up duck whose native wings, tail, shell, key and clockwork form the puzzle.</summary>
    public sealed class WindUpDuck3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Left Wing","Right Wing","Duck Body","Tail","Winding Key","Gear Cover","Clockwork","Belly Panel","Duck Feet"};
        protected override string BoardId=>ThreeDBoardProgress.WindUpDuck;
        protected override string BoardTitle=>"THE WIND-UP DUCK";
        protected override string WinTitle=>"DUCK CLOCKWORK CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.8f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(15).Trays;

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Duck Toy Shop Background");
            radio=new GameObject("Rotating Wind-up Duck").transform;
            var yellow=Finish(new Color(1f,.78f,.12f),.08f,.48f);
            var wingColor=Finish(new Color(1f,.91f,.57f),.06f,.40f);
            var orange=Finish(new Color(.98f,.39f,.06f),.06f,.44f);
            var cream=Finish(new Color(1f,.98f,.87f),.02f,.4f);
            var dark=Finish(new Color(.035f,.075f,.10f),.08f,.35f);
            var brass=Finish(new Color(.88f,.63f,.20f),.7f,.6f);
            var steel=Finish(new Color(.64f,.74f,.77f),.75f,.65f);
            var blue=Finish(new Color(.08f,.35f,.48f),.18f,.45f);
            plates=new Radio3DPlate[9];
            for(int i=0;i<plates.Length;i++)
            {plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var body=plates[2].transform;var tail=plates[3].transform;var key=plates[4].transform;
            var gearCover=plates[5].transform;var clock=plates[6].transform;var belly=plates[7].transform;var feet=plates[8].transform;

            Shape("Yellow Duck Shell",PrimitiveType.Sphere,body,new Vector3(0,-.05f,.18f),new Vector3(2.25f,1.65f,2.65f),yellow);
            RoundedBody("Molded Duck Belly",body,new Vector3(0,-.65f,.18f),new Vector3(1.88f,.66f,2.0f),.29f,yellow);
            Shape("Duck Neck",PrimitiveType.Sphere,body,new Vector3(0,.60f,-.62f),new Vector3(.86f,1.0f,.95f),yellow);
            Shape("Round Duck Head",PrimitiveType.Sphere,body,new Vector3(0,1.03f,-.76f),new Vector3(1.16f,1.18f,1.16f),yellow);
            var tuft=Shape("Head Feather",PrimitiveType.Sphere,body,new Vector3(0,1.63f,-.61f),new Vector3(.27f,.30f,.42f),yellow);
            tuft.localRotation=Quaternion.Euler(-28,0,0);
            RoundedBody("Upper Orange Beak",body,new Vector3(0,.88f,-1.38f),new Vector3(.98f,.26f,.74f),.12f,orange);
            RoundedBody("Lower Orange Beak",body,new Vector3(0,.73f,-1.37f),new Vector3(.87f,.14f,.64f),.065f,orange);
            RoundedBody("Beak Smile",body,new Vector3(0,.782f,-1.719f),new Vector3(.68f,.025f,.025f),.01f,dark);
            foreach(float sign in new[]{-1f,1f})
            {
                Shape("Duck Eye White",PrimitiveType.Sphere,body,new Vector3(sign*.38f,1.17f,-1.17f),new Vector3(.27f,.33f,.18f),cream);
                Shape("Duck Pupil",PrimitiveType.Sphere,body,new Vector3(sign*.38f,1.16f,-1.255f),new Vector3(.14f,.20f,.075f),dark);
                Shape("Eye Sparkle",PrimitiveType.Sphere,body,new Vector3(sign*.38f-.026f,1.21f,-1.293f),Vector3.one*.055f,cream);
                Shape("Beak Nostril",PrimitiveType.Sphere,body,new Vector3(sign*.22f,.989f,-1.55f),new Vector3(.075f,.025f,.06f),dark);
            }

            for(int side=0;side<2;side++)
            {
                float sign=side==0?-1:1;var wing=plates[side].transform;
                Shape("Sculpted Duck Wing",PrimitiveType.Sphere,wing,new Vector3(sign*1.20f,.05f,.10f),new Vector3(.30f,1.16f,1.55f),wingColor);
                for(int feather=0;feather<3;feather++)
                {
                    var ridge=RoundedBody("Wing Feather Relief",wing,new Vector3(sign*1.365f,-.18f+feather*.16f,.22f+feather*.12f),new Vector3(.035f,.08f,.68f),.016f,yellow);
                    ridge.localRotation=Quaternion.Euler(-18+feather*4,0,0);
                }
            }
            Shape("Duck Tail Plume",PrimitiveType.Sphere,tail,new Vector3(0,.69f,1.20f),new Vector3(.78f,.56f,.70f),yellow);
            for(int feather=0;feather<3;feather++)
            {
                var ridge=RoundedBody("Tail Feather Relief",tail,new Vector3((feather-1)*.16f,.74f,1.54f),new Vector3(.085f,.20f,.035f),.016f,yellow);
                ridge.localRotation=Quaternion.Euler(0,0,(feather-1)*14);
            }

            // The key is visible outside the body; its bearing bolts are serviced from inside the shell.
            RoundedBody("Key Bearing Block",key,new Vector3(.58f,-.02f,.35f),new Vector3(.55f,.22f,.65f),.065f,blue);
            Disk("Key Bearing Collar",key,new Vector3(.90f,-.10f,.35f),.28f,.03f,brass,Vector3.right);
            var spindle=Shape("Winding Key Spindle",PrimitiveType.Cylinder,key,new Vector3(1.20f,-.10f,.35f),new Vector3(.14f,.62f,.14f),steel);
            spindle.localRotation=Quaternion.FromToRotation(Vector3.up,Vector3.right);
            RoundedBody("Butterfly Key Bridge",key,new Vector3(1.83f,-.10f,.35f),new Vector3(.10f,.55f,.10f),.035f,steel);
            Torus("Upper Winding Key Loop",key,new Vector3(1.83f,.15f,.35f),.20f,.055f,steel,Quaternion.FromToRotation(Vector3.up,Vector3.right));
            Torus("Lower Winding Key Loop",key,new Vector3(1.83f,-.35f,.35f),.20f,.055f,steel,Quaternion.FromToRotation(Vector3.up,Vector3.right));
            RoundedBody("Clockwork Cover",gearCover,new Vector3(.58f,-.29f,.35f),new Vector3(.62f,.12f,.72f),.055f,brass);

            RoundedBody("Clockwork Mounting Plate",clock,new Vector3(0,-.92f,.15f),new Vector3(1.65f,.12f,1.50f),.05f,steel);
            for(int wheel=0;wheel<3;wheel++)
            {
                float x=-.57f+wheel*.52f,z=wheel==1?.39f:-.05f;
                Disk("Clockwork Gear",clock,new Vector3(x,-.69f,z),wheel==1?.29f:.23f,.035f,brass,Vector3.up);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float a=tooth*Mathf.PI/6,r=wheel==1?.29f:.23f;
                    var cog=RoundedBody("Gear Tooth",clock,new Vector3(x+Mathf.Cos(a)*r,-.69f,z+Mathf.Sin(a)*r),new Vector3(.09f,.06f,.075f),.02f,brass);
                    cog.localRotation=Quaternion.Euler(0,tooth*30,0);
                }
                RoundedBody("Gear Axle",clock,new Vector3(x,-.79f,z),new Vector3(.09f,.22f,.09f),.03f,steel);
            }
            SpiralSpring(clock,steel);
            RoundedBody("Belly Service Panel",belly,new Vector3(0,-.64f,.15f),new Vector3(1.48f,.10f,1.46f),.09f,yellow);
            RoundedBody("Foot Mount",feet,new Vector3(0,-1.15f,.15f),new Vector3(1.72f,.15f,1.62f),.06f,orange);
            foreach(float sign in new[]{-1f,1f})
            {
                RoundedBody("Duck Ankle",feet,new Vector3(sign*.55f,-1.02f,-.10f),new Vector3(.20f,.25f,.25f),.085f,orange);
                RoundedBody("Orange Duck Foot",feet,new Vector3(sign*.55f,-1.25f,-.55f),new Vector3(.84f,.18f,1.22f),.085f,orange);
                for(int toe=0;toe<3;toe++)
                    RoundedBody("Duck Toe",feet,new Vector3(sign*.55f+(toe-1)*.23f,-1.245f,-1.13f),new Vector3(.22f,.17f,.28f),.075f,orange);
            }
            // Exact mesh colliders keep flattened feathers and eyes from creating oversized invisible blockers.
            foreach(var proxy in radio.GetComponentsInChildren<Collider>())
                if(proxy is SphereCollider || proxy is CapsuleCollider)
                {proxy.enabled=false;proxy.gameObject.AddComponent<MeshCollider>().sharedMesh=proxy.GetComponent<MeshFilter>().sharedMesh;Destroy(proxy);}
            var profile=WorkshopChallengeLayout.ForLevel(15);var palette=new[]{orange,blue,yellow};
            screws=new List<Radio3DScrew>();
            for(int group=0;group<plates.Length;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 firstNormal=Vector3.up;
                for(int j=0;j<3;j++)
                {
                    Vector3 p,normal;
                    if(group<2){normal=group==0?Vector3.left:Vector3.right;p=new Vector3(group==0?-1.41f:1.41f,j==0?-.30f:j==1?.20f:.46f,j==0?-.30f:j==1?.30f:-.20f);}
                    else if(group==2){normal=j==0?Vector3.left:j==1?Vector3.right:Vector3.up;p=j<2?new Vector3(j==0?-1.18f:1.18f,j==0?.10f:.30f,j==0?.15f:-.10f):new Vector3(0,.50f,1.25f);}
                    else if(group==3){normal=Vector3.up;p=new Vector3((j-1)*.22f,1.02f,j==1?1.34f:1.08f);}
                    else if(group<7){normal=Vector3.up;p=new Vector3(.58f+(j-1)*.18f,group==4?.20f:group==5?-.15f:-.43f,j==1?.45f:.20f);}
                    else if(group==7){normal=Vector3.down;p=new Vector3((j-1)*.50f,-.78f,j==1?.35f:-.20f);}
                    else{normal=Vector3.down;p=new Vector3((j-1)*.65f,-1.43f,-.85f);}
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);if(j==0)firstNormal=normal;
                }
                plates[group].Configure(fasteners,firstNormal);
            }
            radio.localRotation=Quaternion.Euler(0,18,0);
        }
        private Material Finish(Color color,float metallic,float smoothness)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",smoothness);return material;}
        private void Disk(string name,Transform parent,Vector3 position,float radius,float thickness,Material material,Vector3 normal)
        {var disk=Shape(name,PrimitiveType.Cylinder,parent,position,new Vector3(radius*2,thickness,radius*2),material);disk.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Torus(string name,Transform parent,Vector3 position,float radius,float tube,Material material,Quaternion rotation)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int rings=36,sides=10;
            for(int i=0;i<=rings;i++)
            {
                float a=i*Mathf.PI*2/rings;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                for(int j=0;j<sides;j++){float b=j*Mathf.PI*2/sides;vertices.Add(radial*(radius+Mathf.Cos(b)*tube)+Vector3.up*Mathf.Sin(b)*tube);}
                if(i==rings)continue;
                for(int j=0;j<sides;j++){int n=i*sides+j,k=i*sides+(j+1)%sides;triangles.AddRange(new[]{n,k,n+sides,k,k+sides,n+sides});}
            }
            MeshShape(name,parent,position,vertices,triangles,material).localRotation=rotation;
        }
        private void SpiralSpring(Transform parent,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int rings=100,sides=6;
            for(int i=0;i<=rings;i++)
            {
                float t=(float)i/rings,a=t*Mathf.PI*7,r=.05f+t*.27f;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var center=new Vector3(-.42f,-.56f,.49f)+radial*r;
                for(int j=0;j<sides;j++){float b=j*Mathf.PI*2/sides;vertices.Add(center+(radial*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b))*.018f);}
                if(i==rings)continue;
                for(int j=0;j<sides;j++){int n=i*sides+j,k=i*sides+(j+1)%sides;triangles.AddRange(new[]{n,k,n+sides,k,k+sides,n+sides});}
            }
            MeshShape("Coiled Clock Spring",parent,Vector3.zero,vertices,triangles,material);
        }
        private Transform MeshShape(string name,Transform parent,Vector3 position,List<Vector3> vertices,List<int> triangles,Material material)
        {
            var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;return obj.transform;
        }
    }
}

