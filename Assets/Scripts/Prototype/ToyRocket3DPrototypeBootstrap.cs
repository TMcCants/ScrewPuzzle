using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>The nose and fins cover shell bolts; the shell conceals the cockpit and engine.</summary>
    public sealed class ToyRocket3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Nose Cone","Cockpit","Left Fin","Left Fuel Cell","Right Fin","Right Fuel Cell","Front Shell","Engine Cover","Engine Core","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.ToyRocket;
        protected override string BoardTitle=>"THE WIND-UP ROCKET";
        protected override string WinTitle=>"ROCKET CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.55f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(17).Trays;

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Rocket Toy Shop Background");
            radio=new GameObject("Rotating Wind-up Rocket").transform;
            var cream=Finish(new Color(.97f,.92f,.77f),.08f,.55f);
            var coral=Finish(new Color(.91f,.22f,.19f),.12f,.58f);
            var teal=Finish(new Color(.07f,.52f,.56f),.22f,.55f);
            var gold=Finish(new Color(.96f,.72f,.27f),.65f,.65f);
            var steel=Finish(new Color(.59f,.72f,.76f),.7f,.65f);
            var dark=Finish(new Color(.035f,.10f,.16f),.05f,.40f);
            var blue=Finish(new Color(.13f,.55f,.76f),.25f,.75f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<plates.Length;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var nose=plates[0].transform;var cockpit=plates[1].transform;var shell=plates[6].transform;
            var cover=plates[7].transform;var engine=plates[8].transform;var service=plates[9].transform;
            RoundedBody("Rocket Rear Body",radio,new Vector3(0,.05f,.35f),new Vector3(1.4f,2.4f,.48f),.20f,teal);
            RoundedBody("Cream Front Fuselage",shell,new Vector3(0,.05f,-.38f),new Vector3(1.4f,2.4f,.32f),.14f,cream);
            Disk("Porthole Brass Rim",shell,new Vector3(0,.53f,-.57f),.39f,.035f,gold,Vector3.back);
            Disk("Porthole Glass",shell,new Vector3(0,.53f,-.612f),.32f,.018f,blue,Vector3.back);
            Disk("Porthole Highlight",shell,new Vector3(-.10f,.63f,-.633f),.075f,.006f,cream,Vector3.back);
            RoundedBody("Rocket Racing Stripe",shell,new Vector3(0,-.35f,-.553f),new Vector3(.18f,.75f,.025f),.01f,coral);
            Cone(nose,coral);
            Disk("Nose Gold Collar",nose,new Vector3(0,1.28f,0),.73f,.065f,gold,Vector3.up);
            RoundedBody("Nose Mounting Tongue",nose,new Vector3(0,1.13f,-.68f),new Vector3(.42f,.42f,.18f),.055f,coral);
            RoundedBody("Nose Fastener Rail",nose,new Vector3(0,1.48f,-.66f),new Vector3(.85f,.20f,.20f),.05f,coral);
            foreach(int group in new[]{2,4})
            {
                float side=group==2?-1:1;var fin=plates[group].transform;
                Fin(fin,side,coral);
                RoundedBody("Fin Shell Mount",fin,new Vector3(side*.60f,-.72f,-.69f),new Vector3(.37f,.32f,.20f),.055f,coral);
                RoundedBody("Fin Gold Trim",fin,new Vector3(side*1.04f,-1.29f,-.64f),new Vector3(.68f,.08f,.08f),.025f,gold);
            }
            RoundedBody("Cockpit Instrument Panel",cockpit,new Vector3(0,.55f,-.20f),new Vector3(1.02f,.70f,.16f),.07f,teal);
            for(int i=0;i<3;i++)Disk("Flight Gauge",cockpit,new Vector3((i-1)*.29f,.77f,-.30f),.095f,.014f,gold,Vector3.back);
            foreach(int group in new[]{3,5})
            {
                float side=group==3?-1:1;var cell=plates[group].transform;
                RoundedBody("Rocket Fuel Cell",cell,new Vector3(side*.42f,-.40f,-.05f),new Vector3(.49f,.94f,.30f),.12f,steel);
                RoundedBody("Fuel Cell Label",cell,new Vector3(side*.42f,-.33f,-.211f),new Vector3(.25f,.43f,.035f),.015f,teal);
            }
            RoundedBody("Engine Access Cover",cover,new Vector3(0,-1.02f,-.10f),new Vector3(1.10f,.40f,.12f),.05f,coral);
            RoundedBody("Rocket Engine Mount",engine,new Vector3(0,-1.02f,.12f),new Vector3(1.02f,.40f,.15f),.05f,steel);
            foreach(float x in new[]{-.25f,.25f})
            {
                Disk("Clockwork Drive Gear",engine,new Vector3(x,-.88f,.015f),.14f,.022f,gold,Vector3.back);
                for(int tooth=0;tooth<10;tooth++)
                {
                    float angle=tooth*Mathf.PI/5;
                    var cog=RoundedBody("Clockwork Gear Tooth",engine,new Vector3(x+Mathf.Cos(angle)*.14f,-.88f+Mathf.Sin(angle)*.14f,-.005f),new Vector3(.06f,.05f,.035f),.01f,gold);
                    cog.localRotation=Quaternion.Euler(0,0,tooth*36);
                }
            }
            Disk("Rocket Exhaust Bell",radio,new Vector3(0,-1.38f,.12f),.47f,.18f,steel,Vector3.up);
            Disk("Exhaust Dark Interior",radio,new Vector3(0,-1.57f,.12f),.35f,.02f,dark,Vector3.up);
            // The wind-up key belongs to the fixed rear casing, away from the removable parts.
            Disk("Wind-up Key Shaft",radio,new Vector3(0,.25f,.72f),.075f,.18f,gold,Vector3.forward);
            foreach(float x in new[]{-.20f,.20f})Disk("Wind-up Key Wing",radio,new Vector3(x,.25f,.91f),.18f,.035f,gold,Vector3.forward);
            RoundedBody("Launch Stand",radio,new Vector3(0,-1.76f,0),new Vector3(2.7f,.18f,1.65f),.08f,teal);
            foreach(float x in new[]{-1f,1f})RoundedBody("Launch Stand Foot",radio,new Vector3(x,-1.94f,0),new Vector3(.40f,.22f,1.25f),.08f,dark);
            RoundedBody("Underside Service Plate",service,new Vector3(0,-1.94f,0),new Vector3(1.4f,.12f,1.25f),.055f,cream);
            // Match rounded part silhouettes, rather than blocking their empty bounding-box corners.
            foreach(var box in radio.GetComponentsInChildren<BoxCollider>())
            {box.enabled=false;box.gameObject.AddComponent<MeshCollider>().sharedMesh=box.GetComponent<MeshFilter>().sharedMesh;Destroy(box);}
            foreach(var capsule in radio.GetComponentsInChildren<CapsuleCollider>())
            {capsule.enabled=false;capsule.gameObject.AddComponent<MeshCollider>().sharedMesh=capsule.GetComponent<MeshFilter>().sharedMesh;Destroy(capsule);}
            var profile=WorkshopChallengeLayout.ForLevel(17);var palette=new[]{coral,teal,gold};screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==9?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.28f,1.48f,-.81f);break;
                        case 1:p=new Vector3((j-1)*.30f,.52f,-.35f);break;
                        case 2:case 4:float side=group==2?-1:1;p=new Vector3(side*(j==1?.96f:j==0?1.20f:.72f),j==1?-.61f:-1.06f,-.83f);break;
                        case 3:case 5:p=new Vector3(group==3?-.42f:.42f,-.40f+(j-1)*.27f,-.27f);break;
                        case 6:p=j==0?new Vector3(0,1.04f,-.59f):new Vector3(j==1?-.60f:.60f,-.72f,-.59f);break;
                        case 7:p=new Vector3((j-1)*.32f,-1.02f,-.22f);break;
                        case 8:p=new Vector3((j-1)*.32f,-1.10f,-.07f);break;
                        default:p=new Vector3((j-1)*.46f,-2.06f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.90f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.90f;screw.transform.Find("Slot").localScale/=.90f;}
            radio.localRotation=Quaternion.Euler(0,-14,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Cone(Transform parent,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int steps=64;
            for(int i=0;i<steps;i++)
            {
                float a=i*Mathf.PI*2/steps,b=(i+1)*Mathf.PI*2/steps;int n=vertices.Count;
                vertices.AddRange(new[]{new Vector3(0,2.35f,0),new Vector3(Mathf.Cos(a)*.72f,1.30f,Mathf.Sin(a)*.72f),new Vector3(Mathf.Cos(b)*.72f,1.30f,Mathf.Sin(b)*.72f),new Vector3(0,1.30f,0)});
                triangles.AddRange(new[]{n,n+2,n+1,n+3,n+1,n+2});
            }
            MeshPart("Coral Rocket Nose",parent,vertices,triangles,material);
        }
        private void Fin(Transform parent,float side,Material material)
        {
            var vertices=new List<Vector3>();foreach(float z in new[]{-.75f,.30f})vertices.AddRange(new[]{new Vector3(side*.64f,.02f,z),new Vector3(side*1.40f,-1.32f,z),new Vector3(side*.64f,-1.32f,z)});
            int[] indices={0,1,2,3,5,4,0,3,1,1,3,4,1,4,2,2,4,5,2,5,0,0,5,3};
            if(side<0)for(int i=0;i<indices.Length;i+=3){int swap=indices[i+1];indices[i+1]=indices[i+2];indices[i+2]=swap;}
            MeshPart("Coral Swept Fin",parent,vertices,new List<int>(indices),material);
        }
        private void MeshPart(string name,Transform parent,List<Vector3> vertices,List<int> triangles,Material material)
        {
            var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}

