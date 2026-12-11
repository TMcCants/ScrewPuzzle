using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class MilkshakeMixer3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Mixing Cup","Cup Cradle","Front Motor Shell","Rear Motor Cover","Motor Rotor","Speed Switch","Drive Shaft","Drip Tray","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.MilkshakeMixer;
        protected override string BoardTitle=>"THE MILKSHAKE MIXER";
        protected override string WinTitle=>"MIXER CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.35f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(20).Trays;
        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Mixer Background");
            radio=new GameObject("Rotating Milkshake Mixer").transform;
            var mint=Finish(new Color(.18f,.65f,.58f),.18f,.60f);
            var chrome=Finish(new Color(.79f,.84f,.87f),.72f,.65f);
            var cupFinish=Finish(new Color(.83f,.88f,.90f),.30f,.58f);
            var cream=Finish(new Color(1f,.94f,.78f),.04f,.45f);
            var coral=Finish(new Color(.89f,.24f,.21f),.12f,.55f);
            var dark=Finish(new Color(.035f,.09f,.12f),.08f,.35f);
            var steel=Finish(new Color(.46f,.55f,.57f),.6f,.52f);
            var gold=Finish(new Color(.95f,.69f,.25f),.6f,.60f);
            var pink=Finish(new Color(1f,.66f,.72f),0,.3f);
            plates=new Radio3DPlate[9];
            for(int i=0;i<plates.Length;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var cup=plates[0].transform;var cradle=plates[1].transform;var shell=plates[2].transform;
            var rear=plates[3].transform;var rotor=plates[4].transform;var speed=plates[5].transform;var shaft=plates[6].transform;
            RoundedBody("Mint Mixer Base",radio,new Vector3(0,-1.40f,0),new Vector3(1.95f,.20f,1.9f),.095f,mint);
            RoundedBody("Mixer Rear Column",radio,new Vector3(0,-.10f,.65f),new Vector3(.48f,2.20f,.45f),.16f,mint);
            foreach(float x in new[]{-.76f,.76f})foreach(float z in new[]{-.61f,.61f})RoundedBody("Rubber Mixer Foot",radio,new Vector3(x,-1.59f,z),new Vector3(.25f,.22f,.25f),.075f,dark);
            Cup(cup,cupFinish);
            Disk("Pink Milkshake",cup,new Vector3(0,.015f,-.60f),.42f,.018f,pink,Vector3.up);
            Disk("Cream Milkshake Surface",cup,new Vector3(0,.038f,-.60f),.39f,.008f,cream,Vector3.up);
            RoundedBody("Cup Fastener Band",cup,new Vector3(0,-.77f,-1.05f),new Vector3(.79f,.22f,.09f),.04f,chrome);
            foreach(float x in new[]{-.27f,.27f})RoundedBody("Cup Band Standoff",cup,new Vector3(x,-.77f,-.94f),new Vector3(.10f,.16f,.20f),.035f,chrome);
            RoundedBody("Cradle Back Mount",cradle,new Vector3(0,-.44f,-.40f),new Vector3(.80f,1.03f,.14f),.06f,coral);
            RoundedBody("Cradle Cup Platform",cradle,new Vector3(0,-1.0f,-.55f),new Vector3(1.02f,.14f,.70f),.065f,chrome);
            RoundedBody("Cradle Stand Arm",cradle,new Vector3(0,-1.01f,.19f),new Vector3(.40f,.18f,1.25f),.07f,coral);
            foreach(float x in new[]{-.49f,.49f})RoundedBody("Cup Cradle Finger",cradle,new Vector3(x,-.56f,-.56f),new Vector3(.09f,.75f,.34f),.04f,coral);
            RoundedBody("Mint Motor Housing",shell,new Vector3(0,1.20f,-.20f),new Vector3(1.35f,.95f,.65f),.22f,mint);
            RoundedBody("Motor Shell Top Return",shell,new Vector3(0,1.63f,.10f),new Vector3(1.35f,.16f,1.16f),.075f,mint);
            RoundedBody("Rolled Rear Shell Seam",shell,new Vector3(0,1.40f,.65f),new Vector3(1.28f,.26f,.14f),.06f,chrome);
            RoundedBody("Motor Coupling Lip",shell,new Vector3(0,.62f,-.30f),new Vector3(.95f,.12f,.55f),.055f,mint);
            RoundedBody("Motor Coupling Face",shell,new Vector3(0,.65f,-.80f),new Vector3(.95f,.24f,.14f),.06f,mint);
            foreach(float x in new[]{-.42f,.42f})RoundedBody("Coupling Housing Return",shell,new Vector3(x,.65f,-.64f),new Vector3(.10f,.24f,.36f),.045f,mint);
            RoundedBody("Cream Rear Motor Cover",rear,new Vector3(0,1.20f,.35f),new Vector3(1.26f,.90f,.40f),.18f,cream);
            for(int i=0;i<5;i++)RoundedBody("Motor Vent",rear,new Vector3((i-2)*.17f,1.02f,.558f),new Vector3(.07f,.20f,.02f),.009f,dark);
            RoundedBody("Motor Rotor Mount",rotor,new Vector3(0,1.20f,.02f),new Vector3(1.08f,.77f,.14f),.065f,steel);
            foreach(float x in new[]{-.23f,.23f})
            {
                Disk("Mixer Drive Gear",rotor,new Vector3(x,1.40f,-.105f),.19f,.025f,gold,Vector3.back);
                for(int tooth=0;tooth<10;tooth++)
                {
                    float angle=tooth*Mathf.PI/5;
                    var cog=RoundedBody("Mixer Gear Tooth",rotor,new Vector3(x+Mathf.Cos(angle)*.19f,1.40f+Mathf.Sin(angle)*.19f,-.13f),new Vector3(.07f,.055f,.04f),.012f,gold);
                    cog.localRotation=Quaternion.Euler(0,0,tooth*36);
                }
            }
            RoundedBody("Speed Switch Fastener Rail",speed,new Vector3(0,1.58f,-.73f),new Vector3(.86f,.17f,.34f),.055f,chrome);
            RoundedBody("Speed Selector Stem",speed,new Vector3(.30f,1.42f,-.67f),new Vector3(.12f,.34f,.13f),.045f,chrome);
            RoundedBody("Speed Selector Bezel",speed,new Vector3(.42f,1.25f,-.68f),new Vector3(.32f,.32f,.14f),.07f,coral);
            Disk("Cream Speed Dial",speed,new Vector3(.42f,1.25f,-.78f),.12f,.025f,cream,Vector3.back);
            Disk("Drive Coupling",shaft,new Vector3(0,.78f,-.30f),.35f,.05f,chrome,Vector3.up);
            RoundedBody("Drive Coupling Fastener Face",shaft,new Vector3(0,.65f,-.54f),new Vector3(.80f,.20f,.12f),.05f,chrome);
            Disk("Mixing Spindle",shaft,new Vector3(0,.20f,-.60f),.045f,.55f,steel,Vector3.up);
            Disk("Milkshake Beater",shaft,new Vector3(0,-.32f,-.60f),.28f,.025f,chrome,Vector3.up);
            RoundedBody("Removable Drip Pan",plates[7].transform,new Vector3(0,-1.17f,-.65f),new Vector3(1.14f,.10f,.94f),.045f,cream);
            foreach(float x in new[]{-.40f,.40f})RoundedBody("Drip Pan Rim",plates[7].transform,new Vector3(x,-1.10f,-.65f),new Vector3(.045f,.09f,.88f),.02f,chrome);
            RoundedBody("Underside Service Plate",plates[8].transform,new Vector3(0,-1.56f,0),new Vector3(1.4f,.10f,1.4f),.045f,cream);
            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(20);var palette=new[]{coral,mint,gold};screws=new List<Radio3DScrew>();
            for(int group=0;group<9;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==3?Vector3.forward:group==8?Vector3.down:group==7?Vector3.up:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.27f,-.77f,-1.16f);break;
                        case 1:p=new Vector3((j-1)*.28f,j==1?-.65f:-.35f,-.60f);break;
                        case 2:p=new Vector3((j-1)*.42f,j==1?.96f:1.25f,-.62f);break;
                        case 3:p=new Vector3((j-1)*.42f,1.40f,.68f);break;
                        case 4:p=new Vector3((j-1)*.35f,j==1?1.03f:1.28f,-.30f);break;
                        case 5:p=new Vector3((j-1)*.24f,1.58f,-1.0f);break;
                        case 6:p=new Vector3((j-1)*.22f,.65f,-.76f);break;
                        case 7:p=new Vector3((j-1)*.30f,-1.07f,-.84f);break;
                        default:p=new Vector3((j-1)*.50f,-1.68f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.92f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.92f;screw.transform.Find("Slot").localScale/=.92f;}
            radio.localRotation=Quaternion.Euler(-8,-20,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Cup(Transform parent,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int steps=64;
            for(int i=0;i<steps;i++)
            {
                float a=i*Mathf.PI*2/steps,b=(i+1)*Mathf.PI*2/steps;int n=vertices.Count;
                Vector3 radialA=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),radialB=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
                Vector3 top=new Vector3(0,.05f,-.60f),bottom=new Vector3(0,-.98f,-.60f);
                vertices.AddRange(new[]{top+radialA*.46f,top+radialB*.46f,bottom+radialA*.37f,bottom+radialB*.37f,
                    top+radialA*.415f,top+radialB*.415f,bottom+Vector3.up*.05f+radialA*.325f,bottom+Vector3.up*.05f+radialB*.325f,bottom});
                triangles.AddRange(new[]{n,n+2,n+1,n+1,n+2,n+3,n+4,n+5,n+6,n+5,n+7,n+6,n,n+1,n+4,n+1,n+5,n+4,n+8,n+3,n+2,n+6,n+7,n+8});
            }
            for(int i=0;i<triangles.Count;i+=3){int swap=triangles[i+1];triangles[i+1]=triangles[i+2];triangles[i+2]=swap;}
            var mesh=new Mesh{name="Tapered Mixing Cup Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject("Chrome Mixing Cup",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}

