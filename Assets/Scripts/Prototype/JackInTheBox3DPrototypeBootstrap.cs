using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Level 7: a hollow toy box whose braces, panels and cage reveal a spring jack.</summary>
    public sealed class JackInTheBox3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Front Brace","Side Brace","Front Panel","Side Panel","Spring Cage","Jack Spring","Gearbox","Base"};
        public static readonly string[] Solution=new WorkshopJackPhoneRecipe(true).Solution;
        protected override string BoardInstructions=>"Inspect the lid, box walls and winding mechanism\nSave rack space before opening the spring\nTurn to check the rear and underside";
        protected override string BoardId=>ThreeDBoardProgress.JackInTheBox;
        protected override string BoardTitle=>"JACK-IN-THE-BOX";
        protected override string WinTitle=>"JACK RELEASED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.25f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(13).Trays;

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Jack Toy Shop Background");
            radio=new GameObject("Rotating Jack-in-the-Box").transform;
            var red=Finish(new Color(.88f,.13f,.15f),.12f,.5f);
            var blue=Finish(new Color(.07f,.39f,.67f),.18f,.5f);
            var gold=Finish(new Color(1f,.76f,.20f),.3f,.5f);
            var cream=Finish(new Color(1f,.93f,.74f),.05f,.4f);
            var metal=Finish(new Color(.64f,.76f,.81f),.7f,.65f);
            var dark=Finish(new Color(.06f,.12f,.17f),.1f,.35f);
            plates=new Radio3DPlate[8];
            for(int i=0;i<plates.Length;i++)
            {plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var frontBrace=plates[0].transform;var sideBrace=plates[1].transform;
            var front=plates[2].transform;var side=plates[3].transform;var cage=plates[4].transform;
            var jack=plates[5].transform;var gear=plates[6].transform;var floor=plates[7].transform;

            // Corner rails leave an actual empty cavity when the colored panels fall away.
            foreach(float x in new[]{-1.15f,1.15f})foreach(float z in new[]{-1.04f,1.04f})
                RoundedBody("Box Corner",radio,new Vector3(x,-.22f,z),new Vector3(.10f,1.90f,.10f),.035f,gold);
            RoundedBody("Upper Front Rim",radio,new Vector3(0,.74f,-1.04f),new Vector3(2.4f,.12f,.10f),.04f,gold);
            RoundedBody("Upper Rear Rim",radio,new Vector3(0,.74f,1.04f),new Vector3(2.4f,.12f,.10f),.04f,gold);
            RoundedBody("Left Toy Wall",side,new Vector3(-1.10f,-.22f,0),new Vector3(.13f,1.78f,2.02f),.045f,red);
            RoundedBody("Right Toy Wall",side,new Vector3(1.10f,-.22f,0),new Vector3(.13f,1.78f,2.02f),.045f,red);
            RoundedBody("Rear Toy Wall",side,new Vector3(0,-.22f,1.04f),new Vector3(2.2f,1.78f,.13f),.045f,blue);
            RoundedBody("Star Face Panel",front,new Vector3(0,-.22f,-1.07f),new Vector3(2.2f,1.78f,.13f),.045f,blue);
            Star("Front Gold Star",front,new Vector3(0,-.27f,-1.144f),.47f,gold,Quaternion.identity);
            Star("Side Gold Star",side,new Vector3(1.174f,-.24f,.15f),.46f,gold,Quaternion.Euler(0,-90,0));
            RoundedBody("Front Brace Rail",frontBrace,new Vector3(0,.55f,-1.28f),new Vector3(2.20f,.19f,.15f),.055f,cream);
            RoundedBody("Side Brace Rail",sideBrace,new Vector3(1.29f,-.20f,0),new Vector3(.15f,1.70f,.20f),.05f,cream);
            var lid=RoundedBody("Open Star Lid",frontBrace,new Vector3(0,1.39f,1.04f),new Vector3(2.40f,1.42f,.14f),.065f,red);
            lid.localRotation=Quaternion.Euler(-20,0,0);
            Star("Lid Star",lid,Vector3.back*.08f,.46f,gold,Quaternion.identity);
            foreach(float x in new[]{-.75f,.75f})
                RoundedBody("Lid Hinge",frontBrace,new Vector3(x,.77f,1.01f),new Vector3(.32f,.12f,.22f),.04f,metal);
            // The crank is attached to the side assembly and disappears with it.
            RoundedBody("Winding Axle",side,new Vector3(1.30f,-.25f,.63f),new Vector3(.45f,.10f,.10f),.04f,metal);
            RoundedBody("Winding Handle",side,new Vector3(1.52f,-.08f,.63f),new Vector3(.10f,.42f,.10f),.04f,gold);
            RoundedBody("Crank Knob",side,new Vector3(1.67f,.10f,.63f),new Vector3(.29f,.14f,.14f),.06f,blue);

            foreach(float x in new[]{-.74f,.74f})
                RoundedBody("Spring Cage Upright",cage,new Vector3(x,-.13f,-.66f),new Vector3(.10f,1.50f,.10f),.035f,metal);
            foreach(float y in new[]{-.83f,.55f})
                RoundedBody("Spring Cage Crossbar",cage,new Vector3(0,y,-.66f),new Vector3(1.58f,.11f,.10f),.035f,metal);
            RoundedBody("Cage Service Strip",cage,new Vector3(0,-.20f,-.66f),new Vector3(.12f,1.2f,.10f),.035f,metal);
            Helix(jack,metal);
            RoundedBody("Spring Foot",jack,new Vector3(0,-.92f,0),new Vector3(1.1f,.12f,.9f),.05f,metal);
            RoundedBody("Spring Mount",jack,new Vector3(0,-.34f,-.48f),new Vector3(1.16f,.95f,.10f),.04f,blue);
            RoundedBody("Jack Jacket",jack,new Vector3(0,.93f,0),new Vector3(.76f,.51f,.62f),.19f,blue);
            foreach(float x in new[]{-.51f,.51f})
            {
                var arm=RoundedBody("Jack Arm",jack,new Vector3(x,1.0f,0),new Vector3(.40f,.19f,.22f),.08f,red);
                arm.localRotation=Quaternion.Euler(0,0,x<0?-25:25);
                Shape("Jack Mitten",PrimitiveType.Sphere,jack,new Vector3(x*1.35f,1.08f,0),Vector3.one*.23f,cream);
            }
            Shape("Ruff Collar",PrimitiveType.Cylinder,jack,new Vector3(0,1.22f,0),new Vector3(.97f,.055f,.77f),gold);
            Shape("Jack Face",PrimitiveType.Sphere,jack,new Vector3(0,1.58f,0),Vector3.one*.70f,cream);
            foreach(float x in new[]{-.125f,.125f})
            {
                Shape("Jack Eye",PrimitiveType.Sphere,jack,new Vector3(x,1.63f,-.314f),Vector3.one*.067f,dark);
                Shape("Eye Glint",PrimitiveType.Sphere,jack,new Vector3(x-.01f,1.65f,-.342f),Vector3.one*.02f,cream);
                Shape("Rosy Cheek",PrimitiveType.Sphere,jack,new Vector3(x*1.70f,1.49f,-.274f),Vector3.one*.09f,red);
            }
            Shape("Round Nose",PrimitiveType.Sphere,jack,new Vector3(0,1.53f,-.35f),Vector3.one*.14f,red);
            for(int i=0;i<7;i++)
            {
                float x=(i-3)*.033f;
                Shape("Jack Smile",PrimitiveType.Sphere,jack,new Vector3(x,1.40f+Mathf.Abs(x)*.38f,-.292f),Vector3.one*.032f,dark);
            }
            Cone("Jester Hat",jack,new Vector3(0,1.83f,0),.40f,.60f,blue);
            Shape("Hat Pompom",PrimitiveType.Sphere,jack,new Vector3(0,2.43f,0),Vector3.one*.20f,gold);
            foreach(float x in new[]{-.23f,.23f})
            {
                var horn=Cone("Jester Bell Hat",jack,new Vector3(x,1.87f,0),.20f,.41f,x<0?red:gold);
                horn.localRotation=Quaternion.Euler(0,0,x<0?28:-28);
                Shape("Hat Bell",PrimitiveType.Sphere,jack,horn.localPosition+horn.localRotation*Vector3.up*.41f,Vector3.one*.13f,cream);
            }
            RoundedBody("Gearbox Backing",gear,new Vector3(0,-.35f,.55f),new Vector3(1.85f,1.35f,.12f),.06f,gold);
            for(int wheel=0;wheel<2;wheel++)
            {
                float x=wheel==0?-.39f:.39f;
                var disk=Shape("Winding Gear",PrimitiveType.Cylinder,gear,new Vector3(x,-.35f,.66f),new Vector3(.65f,.035f,.65f),metal);
                disk.localRotation=Quaternion.Euler(90,0,0);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float a=tooth*Mathf.PI/6;
                    var cog=RoundedBody("Gear Tooth",gear,new Vector3(x+Mathf.Cos(a)*.32f,-.35f+Mathf.Sin(a)*.32f,.66f),new Vector3(.12f,.10f,.065f),.02f,metal);
                    cog.localRotation=Quaternion.Euler(0,0,tooth*30);
                }
            }
            RoundedBody("Toy Box Base",floor,new Vector3(0,-1.29f,0),new Vector3(2.55f,.20f,2.35f),.075f,red);
            foreach(float x in new[]{-.94f,.94f})foreach(float z in new[]{-.85f,.85f})
                RoundedBody("Toy Foot",floor,new Vector3(x,-1.44f,z),new Vector3(.32f,.14f,.32f),.055f,dark);

            // Thin cylinder decorations use their actual mesh, not bulbous capsule proxies.
            foreach(var capsule in radio.GetComponentsInChildren<CapsuleCollider>())
            {capsule.enabled=false;var collider=capsule.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=capsule.GetComponent<MeshFilter>().sharedMesh;Destroy(capsule);}
            var palette=new[]{red,blue,gold};var profile=WorkshopChallengeLayout.ForLevel(13);
            screws=new List<Radio3DScrew>();
            for(int group=0;group<plates.Length;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==1 || group==3?Vector3.right:group==6?Vector3.forward:group==7?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    if(group==0)p=new Vector3((j-1)*.8f,.55f,-1.40f);
                    else if(group==1)p=new Vector3(1.40f,-.90f+j*.70f,0);
                    else if(group==3)p=new Vector3(1.22f,-.68f+j*.55f,j==1?.48f:-.55f);
                    else if(group==7)p=new Vector3((j-1)*.72f,-1.50f,(j-1)*.34f);
                    else p=new Vector3((j-1)*(group==5?.44f:.70f),j==1?.10f:-.64f,group==2?-1.22f:group==4?-.78f:group==5?-.58f:.76f);
                    int color=profile.Colors[group*3+j];
                    fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.85f;
            foreach(var screw in screws)
            {
                screw.transform.Find("Head").localScale/=.85f;
                screw.transform.Find("Slot").localScale/=.85f;
            }
            radio.localRotation=Quaternion.Euler(0,-18,0);
        }

        private Material Finish(Color color,float metallic,float smoothness)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",smoothness);return material;}
        private Transform Cone(string name,Transform parent,Vector3 position,float radius,float height,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();
            const int sides=32;
            for(int i=0;i<sides;i++)
            {
                float a=i*Mathf.PI*2/sides,b=(i+1)*Mathf.PI*2/sides;int n=vertices.Count;
                vertices.AddRange(new[]{new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius),Vector3.up*height,new Vector3(Mathf.Cos(b)*radius,0,Mathf.Sin(b)*radius),Vector3.zero});
                triangles.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
            }
            return MeshShape(name,parent,position,vertices,triangles,material,true);
        }
        private void Helix(Transform parent,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();
            const int rings=100,sides=8;
            for(int i=0;i<=rings;i++)
            {
                float t=(float)i/rings,a=t*Mathf.PI*8;
                var center=new Vector3(Mathf.Cos(a)*.30f,-.84f+t*1.63f,Mathf.Sin(a)*.30f);
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                for(int j=0;j<sides;j++)
                {float b=j*Mathf.PI*2/sides;vertices.Add(center+(radial*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b))*.045f);}
                if(i==rings)continue;
                for(int j=0;j<sides;j++){int n=i*sides+j,k=i*sides+(j+1)%sides;triangles.AddRange(new[]{n,k,n+sides,k,k+sides,n+sides});}
            }
            MeshShape("Coiled Jack Spring",parent,Vector3.zero,vertices,triangles,material,true);
        }
        private void Star(string name,Transform parent,Vector3 position,float radius,Material material,Quaternion rotation)
        {
            var vertices=new List<Vector3>{Vector3.zero};var triangles=new List<int>();
            for(int i=0;i<10;i++){float a=Mathf.PI*.5f+i*Mathf.PI/5;float r=i%2==0?radius:radius*.43f;vertices.Add(new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0));}
            for(int i=0;i<10;i++)triangles.AddRange(new[]{0,(i+1)%10+1,i+1});
            MeshShape(name,parent,position,vertices,triangles,material,false).localRotation=rotation;
        }
        private Transform MeshShape(string name,Transform parent,Vector3 position,List<Vector3> vertices,List<int> triangles,Material material,bool collider)
        {
            var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;
            if(collider)obj.AddComponent<MeshCollider>().sharedMesh=mesh;return obj.transform;
        }
    }
}
