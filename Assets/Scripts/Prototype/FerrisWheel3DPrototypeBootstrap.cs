using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>A six-car toy wheel whose passenger mounts, rim and axle housing are the blockers.</summary>
    public sealed class FerrisWheel3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Sun Car","Mint Car","Rose Car","Sky Car","Violet Car","Peach Car","Front Wheel","Axle Cover","Wheel Motor","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.FerrisWheel;
        protected override string BoardTitle=>"THE TOY FERRIS WHEEL";
        protected override string WinTitle=>"FERRIS WHEEL CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.55f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(16).Trays;
        private const float Radius=1.35f,CenterY=.45f;
        private static Vector3 RimPoint(float angle,float z)
        {return new Vector3(Mathf.Cos(angle)*Radius,CenterY+Mathf.Sin(angle)*Radius,z);}

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Ferris Wheel Toy Shop Background");
            radio=new GameObject("Rotating Toy Ferris Wheel").transform;
            var teal=Finish(new Color(.05f,.49f,.48f),.16f,.48f);
            var coral=Finish(new Color(.91f,.23f,.19f),.08f,.50f);
            var cream=Finish(new Color(1f,.94f,.77f),.04f,.40f);
            var gold=Finish(new Color(.95f,.71f,.28f),.55f,.58f);
            var steel=Finish(new Color(.63f,.74f,.77f),.70f,.62f);
            var dark=Finish(new Color(.045f,.10f,.14f),.12f,.32f);
            var paint=new[]{Finish(new Color(1f,.78f,.30f),.05f,.43f),Finish(new Color(.42f,.80f,.65f),.05f,.43f),
                Finish(new Color(.94f,.49f,.59f),.05f,.43f),Finish(new Color(.37f,.67f,.87f),.05f,.43f),
                Finish(new Color(.69f,.53f,.85f),.05f,.43f),Finish(new Color(1f,.65f,.39f),.05f,.43f)};
            plates=new Radio3DPlate[10];
            for(int i=0;i<plates.Length;i++)
            {plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var wheel=plates[6].transform;var cover=plates[7].transform;var motor=plates[8].transform;var service=plates[9].transform;

            RoundedBody("Toy Fair Base",radio,new Vector3(0,-1.75f,0),new Vector3(2.85f,.18f,1.85f),.08f,coral);
            foreach(float x in new[]{-1.05f,1.05f})foreach(float z in new[]{-.58f,.58f})
                RoundedBody("Rubber Fair Foot",radio,new Vector3(x,-1.94f,z),new Vector3(.42f,.20f,.38f),.075f,dark);
            foreach(float z in new[]{-.65f,.65f})
            {
                foreach(float side in new[]{-1f,1f})
                    Link("Wheel Support",radio,new Vector3(side*1.03f,-1.65f,z),new Vector3(0,CenterY,z),.15f,teal);
                RoundedBody("Axle Support Seat",radio,new Vector3(0,CenterY,z),new Vector3(.40f,.20f,.20f),.075f,teal);
            }
            Disk("Fixed Axle",radio,new Vector3(0,CenterY,0),.12f,.77f,steel,Vector3.forward);
            Ring("Rear Wheel Rim",radio,Radius,.12f,.065f,.20f,teal);
            Ring("Front Wheel Rim",wheel,Radius,.23f,.10f,-.12f,cream);
            Ring("Front Painted Rim Stripe",wheel,Radius+.105f,.025f,.015f,-.185f,gold);
            for(int car=0;car<6;car++)
            {
                float a=(90+car*60)*Mathf.Deg2Rad;
                Vector3 pivot=RimPoint(a,0);
                Link("Rear Spoke",radio,new Vector3(0,CenterY,.20f),RimPoint(a,.20f),.075f,teal);
                Link("Front Spoke",wheel,new Vector3(0,CenterY,-.12f),RimPoint(a,-.12f),.095f,cream);
                var parent=plates[car].transform;bool frontMount=car%2==0;
                float roofY=pivot.y+(frontMount?.02f:car==3?-.25f:-.53f),seatY=roofY-.34f;
                // Alternate cars mount behind the front wheel's rim. Their rear hanger remains attached to the fixed rear wheel.
                RoundedBody("Passenger Canopy",parent,new Vector3(pivot.x,roofY,-.23f),new Vector3(.75f,.13f,.62f),.06f,paint[car]);
                RoundedBody("Passenger Seat",parent,new Vector3(pivot.x,seatY-.14f,-.11f),new Vector3(.70f,.12f,.55f),.055f,cream);
                RoundedBody("Passenger Front",parent,new Vector3(pivot.x,seatY,-.32f),new Vector3(.70f,.48f,.10f),.045f,paint[car]);
                RoundedBody("Passenger Back",parent,new Vector3(pivot.x,seatY,.12f),new Vector3(.70f,.44f,.09f),.04f,paint[car]);
                foreach(float side in new[]{-1f,1f})
                {
                    RoundedBody("Car Side Wall",parent,new Vector3(pivot.x+side*.30f,seatY,-.10f),new Vector3(.10f,.40f,.48f),.04f,paint[car]);
                    Link("Canopy Pillar",parent,new Vector3(pivot.x+side*.28f,roofY-.06f,-.10f),new Vector3(pivot.x+side*.28f,seatY+.10f,-.10f),.055f,cream);
                }
                Link("Passenger Hanger",parent,new Vector3(pivot.x,pivot.y,.13f),new Vector3(pivot.x,roofY,.13f),.085f,steel);
                if(frontMount)
                {
                    // The canopy fascia sits over one front-wheel axle fastener.
                    RoundedBody("Canopy Pivot Fascia",parent,new Vector3(pivot.x,pivot.y,-.34f),new Vector3(.53f,.18f,.13f),.045f,paint[car]);
                    Star("Passenger Star",parent,new Vector3(pivot.x,seatY,-.378f),.105f,cream);
                }
                else
                {
                    // The three mounting ears are behind the wheel rim, rather than covered by added guards.
                    for(int j=0;j<3;j++)
                    {
                        Vector3 point=RimPoint(a+(j-1)*.20f,.12f);
                        RoundedBody("Passenger Axle Mount",parent,point,new Vector3(.26f,.25f,.08f),.035f,paint[car]);
                        Link("Rear Hanger Arm",parent,point,new Vector3(pivot.x,pivot.y,.12f),.065f,steel);
                    }
                    Star("Passenger Star",parent,new Vector3(pivot.x,seatY,-.378f),.105f,cream);
                }
            }
            Disk("Front Wheel Hub",wheel,new Vector3(0,CenterY,-.20f),.39f,.055f,coral,Vector3.back);
            Star("Hub Fair Star",wheel,new Vector3(0,CenterY,-.263f),.22f,cream);
            Disk("Wheel Axle Sleeve",wheel,new Vector3(0,CenterY,.20f),.24f,.43f,gold,Vector3.forward);
            RoundedBody("Rear Axle Bearing",wheel,new Vector3(0,.62f,.43f),new Vector3(.58f,.56f,.23f),.10f,coral);
            Disk("Rear Axle Cap",wheel,new Vector3(0,.70f,.55f),.60f,.05f,coral,Vector3.forward);
            RoundedBody("Motor Gear Cover",cover,new Vector3(0,.70f,.30f),new Vector3(1.08f,1.0f,.12f),.10f,teal);
            RoundedBody("Motor Mount",motor,new Vector3(0,.70f,.01f),new Vector3(.96f,.86f,.10f),.07f,steel);
            for(int gear=0;gear<2;gear++)
            {
                Vector3 center=new Vector3(gear==0?-.23f:.23f,gear==0?.59f:.83f,.10f);
                Disk("Motor Gear",motor,center,.245f,.025f,gold,Vector3.forward);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float a=tooth*Mathf.PI/6;
                    var cog=RoundedBody("Motor Gear Tooth",motor,center+new Vector3(Mathf.Cos(a)*.245f,Mathf.Sin(a)*.245f,0),new Vector3(.085f,.075f,.04f),.015f,gold);
                    cog.localRotation=Quaternion.Euler(0,0,tooth*30);
                }
            }
            RoundedBody("Underside Service Hatch",service,new Vector3(0,-1.91f,0),new Vector3(2.45f,.14f,1.45f),.065f,cream);
            RoundedBody("Fair Name Plaque",radio,new Vector3(0,-1.72f,-.944f),new Vector3(1.28f,.22f,.035f),.04f,cream);
            Label3D("FUN FAIR",radio,new Vector3(0,-1.72f,-.970f),.028f,teal);

            foreach(var proxy in radio.GetComponentsInChildren<CapsuleCollider>())
            {proxy.enabled=false;proxy.gameObject.AddComponent<MeshCollider>().sharedMesh=proxy.GetComponent<MeshFilter>().sharedMesh;Destroy(proxy);}
            var profile=WorkshopChallengeLayout.ForLevel(16);var palette=new[]{coral,teal,gold};screws=new List<Radio3DScrew>();
            for(int group=0;group<plates.Length;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group<7?Vector3.back:group<9?Vector3.forward:Vector3.down;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    if(group<6)
                    {
                        float a=(90+group*60)*Mathf.Deg2Rad;var pivot=RimPoint(a,0);
                        if(group%2==0)p=new Vector3(pivot.x+(j-1)*.22f,pivot.y-.32f+(j==1?.17f:-.12f),-.46f);
                        else p=RimPoint(a+(j-1)*.20f,0);
                    }
                    else if(group==6)p=RimPoint((90+j*120)*Mathf.Deg2Rad,-.22f);
                    else if(group==7)p=new Vector3((j-1)*.24f,j==1?.91f:.65f,.43f);
                    else if(group==8)p=new Vector3(j==1?.10f:(j-1)*.24f,j==1?.91f:.65f,.18f);
                    else p=new Vector3((j-1)*.70f,-2.05f,0);
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.90f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.90f;screw.transform.Find("Slot").localScale/=.90f;}
            radio.localRotation=Quaternion.Euler(0,-12,0);
        }
        private Material Finish(Color color,float metallic,float smoothness)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",smoothness);return material;}
        private void Disk(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Link(string name,Transform parent,Vector3 a,Vector3 b,float width,Material material)
        {if((b-a).sqrMagnitude<.00001f)return;var t=RoundedBody(name,parent,(a+b)*.5f,new Vector3(width,width,(b-a).magnitude),width*.35f,material);t.localRotation=Quaternion.FromToRotation(Vector3.forward,b-a);}
        private void Ring(string name,Transform parent,float radius,float width,float depth,float z,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int steps=72;
            for(int i=0;i<=steps;i++)
            {
                float a=i*Mathf.PI*2/steps;var radial=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                var center=new Vector3(0,CenterY,z);float outer=radius+width*.5f,inner=radius-width*.5f;
                vertices.AddRange(new[]{center+radial*outer-Vector3.forward*depth*.5f,center+radial*inner-Vector3.forward*depth*.5f,center+radial*outer+Vector3.forward*depth*.5f,center+radial*inner+Vector3.forward*depth*.5f});
                if(i==steps)continue;int n=i*4;
                triangles.AddRange(new[]{n,n+1,n+4,n+1,n+5,n+4,n+2,n+6,n+3,n+3,n+6,n+7,n,n+4,n+2,n+2,n+4,n+6,n+1,n+3,n+5,n+3,n+7,n+5});
            }
            MeshShape(name,parent,vertices,triangles,material,true);
        }
        private void Star(string name,Transform parent,Vector3 p,float radius,Material material)
        {
            var vertices=new List<Vector3>{p};var triangles=new List<int>();
            for(int i=0;i<10;i++){float a=Mathf.PI*.5f+i*Mathf.PI/5,r=i%2==0?radius:radius*.43f;vertices.Add(p+new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0));}
            for(int i=0;i<10;i++)triangles.AddRange(new[]{0,(i+1)%10+1,i+1});MeshShape(name,parent,vertices,triangles,material,false);
        }
        private void Label3D(string value,Transform parent,Vector3 p,float size,Material material)
        {
            var obj=new GameObject("Fair Plaque Text",typeof(TextMesh));obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
            var text=obj.GetComponent<TextMesh>();text.text=value;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=material.color;
            obj.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
        }
        private void MeshShape(string name,Transform parent,List<Vector3> vertices,List<int> triangles,Material material,bool collider)
        {
            var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(parent,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;
            if(collider)obj.AddComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}


