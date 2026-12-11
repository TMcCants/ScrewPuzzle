using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public sealed class Jukebox3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Selection Console","Crown Hood","Speaker Grille","Speaker Driver","Amplifier","Record Window","Record Mechanism","Rear Cover","Record Motor","Service Base"};
        protected override string BoardId=>ThreeDBoardProgress.Jukebox;
        protected override string BoardTitle=>"THE RETRO JUKEBOX";
        protected override string WinTitle=>"JUKEBOX CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.25f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(23).Trays;

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Retro-Diner-Background","Retro Diner Jukebox Background");
            radio=new GameObject("Rotating Retro Jukebox").transform;
            var plum=Finish(new Color(.36f,.12f,.32f),.18f,.55f);
            var navy=Finish(new Color(.09f,.12f,.24f),.20f,.55f);
            var cream=Finish(new Color(1f,.92f,.72f),.06f,.45f);
            var chrome=Finish(new Color(.78f,.85f,.87f),.65f,.68f);
            var gold=Finish(new Color(.94f,.65f,.24f),.50f,.60f);
            var dark=Finish(new Color(.035f,.055f,.065f),.08f,.35f);
            var steel=Finish(new Color(.35f,.45f,.46f),.40f,.50f);
            var crownLight=Finish(new Color(1f,.79f,.35f),.10f,.50f);
            var amber=Finish(new Color(1f,.64f,.23f),.08f,.50f);
            plates=new Radio3DPlate[10];
            for(int i=0;i<10;i++){plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            var console=plates[0].transform;var crown=plates[1].transform;var grille=plates[2].transform;var driver=plates[3].transform;
            var amp=plates[4].transform;var window=plates[5].transform;var record=plates[6].transform;var rear=plates[7].transform;var motor=plates[8].transform;

            RoundedBody("Plum Jukebox Plinth",radio,new Vector3(0,-1.70f,0),new Vector3(3.20f,.28f,1.65f),.12f,plum);
            RoundedBody("Chrome Plinth Lip",radio,new Vector3(0,-1.51f,-.03f),new Vector3(3.12f,.10f,1.62f),.045f,chrome);
            foreach(float x in new[]{-1.18f,1.18f})RoundedBody("Jukebox Rubber Foot",radio,new Vector3(x,-1.91f,0),new Vector3(.42f,.20f,1.05f),.08f,dark);
            foreach(float x in new[]{-1.38f,1.38f})
            {
                RoundedBody("Plum Cabinet Side",radio,new Vector3(x,-.22f,.12f),new Vector3(.20f,2.55f,1.20f),.09f,plum);
                RoundedBody("Chrome Light Surround",radio,new Vector3(x,-.22f,-.55f),new Vector3(.24f,2.55f,.20f),.09f,chrome);
                RoundedBody("Amber Side Light",radio,new Vector3(x,-.22f,-.68f),new Vector3(.13f,2.38f,.08f),.035f,amber);
                for(int i=0;i<5;i++)RoundedBody("Side Light Chrome Band",radio,new Vector3(x,-1.15f+i*.47f,-.73f),new Vector3(.25f,.055f,.045f),.015f,chrome);
            }
            Arch("Plum Crown",crown,1.34f,.90f,.08f,.32f,.95f,plum);
            Arch("Chrome Crown Rim",crown,1.38f,.90f,-.47f,.22f,.15f,chrome);
            Arch("Gold Crown Light",crown,1.15f,.90f,-.58f,.13f,.08f,crownLight);
            Arch("Inner Gold Crown Bead",crown,.99f,.90f,-.55f,.07f,.08f,gold);
            RoundedBody("Crown Rear Return",crown,new Vector3(0,1.00f,.73f),new Vector3(2.45f,.37f,.16f),.07f,plum);
            // The thin arch follows the cabinet silhouette; it does not enclose the model.
            RoundedBody("Selection Console Face",console,new Vector3(0,.32f,-.87f),new Vector3(2.45f,.28f,.14f),.09f,chrome);
            RoundedBody("Navy Selection Inlay",console,new Vector3(0,.32f,-.958f),new Vector3(1.20f,.15f,.04f),.04f,navy);
            for(int i=0;i<6;i++)RoundedBody("Cream Song Selector",console,new Vector3((i-2.5f)*.16f,.32f,-.992f),new Vector3(.11f,.09f,.025f),.022f,cream);
            RoundedBody("Coin Slot Escutcheon",console,new Vector3(0,-.03f,-.87f),new Vector3(.38f,.64f,.12f),.08f,gold);
            RoundedBody("Dark Coin Slot",console,new Vector3(0,-.08f,-.944f),new Vector3(.045f,.19f,.012f),.005f,dark);

            RoundedBody("Speaker Grille Backing",grille,new Vector3(0,-.65f,-.69f),new Vector3(2.44f,1.63f,.10f),.08f,navy);
            for(int i=0;i<12;i++)
            {
                var slat=RoundedBody("Gold Speaker Grille Rib",grille,new Vector3((i-5.5f)*.185f,-.76f,-.766f),new Vector3(.045f,1.25f,.04f),.018f,gold);
                slat.localRotation=Quaternion.Euler(0,0,i<6?22:-22);
            }
            RoundedBody("Chrome Speaker Emblem",grille,new Vector3(0,-.92f,-.81f),new Vector3(.36f,.15f,.04f),.06f,chrome);
            RoundedBody("Speaker Driver Mount",driver,new Vector3(0,-.65f,-.39f),new Vector3(2.25f,1.60f,.10f),.06f,cream);
            Disc("Speaker Chrome Ring",driver,new Vector3(0,-.78f,-.47f),.58f,.025f,chrome,Vector3.back);
            Disc("Speaker Cone",driver,new Vector3(0,-.78f,-.51f),.50f,.025f,dark,Vector3.back);
            Shape("Speaker Dust Dome",PrimitiveType.Sphere,driver,new Vector3(0,-.78f,-.56f),new Vector3(.33f,.33f,.12f),steel);
            RoundedBody("Amplifier Chassis",amp,new Vector3(0,-.65f,-.08f),new Vector3(2.20f,1.55f,.10f),.06f,steel);
            for(int i=0;i<3;i++)
            {
                Disc("Amplifier Valve Socket",amp,new Vector3((i-1)*.50f,-.90f,-.18f),.16f,.025f,gold,Vector3.back);
                RoundedBody("Warm Amplifier Valve",amp,new Vector3((i-1)*.50f,-.90f,-.24f),new Vector3(.19f,.42f,.14f),.065f,amber);
            }
            RoundedBody("Amplifier Transformer",amp,new Vector3(.73f,-.65f,-.19f),new Vector3(.27f,.43f,.15f),.035f,dark);

            RoundedBody("Record Window Chrome Frame",window,new Vector3(0,1.03f,-.49f),new Vector3(2.42f,1.24f,.13f),.16f,chrome);
            RoundedBody("Dark Record Window",window,new Vector3(0,1.03f,-.57f),new Vector3(2.22f,1.05f,.045f),.13f,navy);
            Disc("Display Vinyl Record",window,new Vector3(0,1.03f,-.61f),.43f,.015f,dark,Vector3.back);
            Disc("Plum Record Label",window,new Vector3(0,1.03f,-.638f),.17f,.012f,plum,Vector3.back);
            Disc("Display Spindle",window,new Vector3(0,1.03f,-.66f),.035f,.015f,chrome,Vector3.back);
            for(int side=-1;side<=1;side+=2)for(int row=0;row<3;row++)
            {
                RoundedBody("Cream Song Card",window,new Vector3(side*.77f,.76f+row*.19f,-.61f),new Vector3(.38f,.13f,.025f),.025f,cream);
                RoundedBody("Song Card Print",window,new Vector3(side*.77f,.76f+row*.19f,-.628f),new Vector3(.25f,.018f,.008f),.003f,dark);
            }
            RoundedBody("Record Mechanism Deck",record,new Vector3(0,1.03f,-.12f),new Vector3(2.25f,1.20f,.10f),.07f,steel);
            Disc("Inner Vinyl Record",record,new Vector3(0,.98f,-.21f),.44f,.025f,dark,Vector3.back);
            Disc("Inner Record Label",record,new Vector3(0,.98f,-.25f),.14f,.015f,cream,Vector3.back);
            var arm=RoundedBody("Chrome Tonearm",record,new Vector3(.35f,.99f,-.29f),new Vector3(.08f,.72f,.07f),.03f,chrome);arm.localRotation=Quaternion.Euler(0,0,-30);
            RoundedBody("Tonearm Cartridge",record,new Vector3(.52f,.68f,-.30f),new Vector3(.20f,.13f,.10f),.035f,plum);
            RoundedBody("Rear Access Cover",rear,new Vector3(0,.87f,.46f),new Vector3(2.40f,1.40f,.14f),.08f,plum);
            for(int i=0;i<7;i++)RoundedBody("Rear Vent",rear,new Vector3((i-3)*.23f,.58f,.54f),new Vector3(.11f,.28f,.025f),.025f,dark);
            RoundedBody("Record Motor Mount",motor,new Vector3(0,.87f,.12f),new Vector3(2.20f,1.33f,.12f),.06f,steel);
            foreach(float x in new[]{-.43f,.43f})
            {
                Disc("Record Drive Gear",motor,new Vector3(x,.58f,.23f),.25f,.03f,gold,Vector3.forward);
                for(int i=0;i<12;i++)
                {float a=i*Mathf.PI/6;var tooth=RoundedBody("Record Gear Tooth",motor,new Vector3(x+Mathf.Cos(a)*.25f,.58f+Mathf.Sin(a)*.25f,.23f),new Vector3(.08f,.06f,.06f),.015f,gold);tooth.localRotation=Quaternion.Euler(0,0,i*30);}
                Disc("Drive Spindle",motor,new Vector3(x,.58f,.28f),.065f,.025f,chrome,Vector3.forward);
            }
            RoundedBody("Underside Service Panel",plates[9].transform,new Vector3(0,-1.86f,0),new Vector3(2.25f,.08f,1.12f),.035f,cream);

            foreach(var collider in radio.GetComponentsInChildren<Collider>())
            {
                if(collider is MeshCollider)continue;
                collider.enabled=false;collider.gameObject.AddComponent<MeshCollider>().sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;Destroy(collider);
            }
            var profile=WorkshopChallengeLayout.ForLevel(23);var palette=new[]{plum,navy,gold,Finish(new Color(.11f,.72f,.32f),.06f,.45f)};screws=new List<Radio3DScrew>();
            for(int group=0;group<10;group++)
            {
                var fasteners=new Radio3DScrew[3];Vector3 normal=group==7 || group==8?Vector3.forward:group==9?Vector3.down:Vector3.back;
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    switch(group)
                    {
                        case 0:p=new Vector3((j-1)*.85f,.48f,-1.02f);break;
                        case 1:p=new Vector3((j-1)*.68f,j==1?2.23f:2.04f,-.66f);break;
                        case 2:p=new Vector3((j-1)*.85f,-.22f,-.81f);break;
                        case 3:p=new Vector3((j-1)*.82f,0f,-.51f);break;
                        case 4:p=new Vector3((j-1)*.80f,-.22f,-.20f);break;
                        case 5:p=new Vector3((j-1)*.85f,j==1?1.48f:1.35f,-.68f);break;
                        case 6:p=new Vector3((j-1)*.82f,j==1?1.48f:1.35f,-.27f);break;
                        case 7:p=new Vector3((j-1)*.80f,1.00f,.59f);break;
                        case 8:p=new Vector3((j-1)*.75f,1.00f,.25f);break;
                        default:p=new Vector3((j-1)*.70f,-1.98f,0);break;
                    }
                    int color=profile.Colors[group*3+j];fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localScale=Vector3.one*.70f;
            foreach(var screw in screws){screw.transform.Find("Head").localScale/=.70f;screw.transform.Find("Slot").localScale/=.70f;}
            radio.localRotation=Quaternion.Euler(-5,-16,0);
        }
        private Material Finish(Color color,float metallic,float gloss)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",gloss);return material;}
        private void Disc(string name,Transform parent,Vector3 p,float radius,float halfHeight,Material material,Vector3 normal)
        {var t=Shape(name,PrimitiveType.Cylinder,parent,p,new Vector3(radius*2,halfHeight,radius*2),material);t.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Arch(string name,Transform parent,float radius,float centerY,float z,float thickness,float depth,Material material)
        {
            const int segments=64,sides=16;
            var vertices=new List<Vector3>();var normals=new List<Vector3>();var triangles=new List<int>();
            for(int i=0;i<=segments;i++)
            {
                float a=Mathf.PI*i/segments;Vector3 radial=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                for(int j=0;j<=sides;j++)
                {
                    float b=2*Mathf.PI*j/sides;
                    vertices.Add(radial*(radius+Mathf.Cos(b)*thickness*.5f)+new Vector3(0,centerY,z+Mathf.Sin(b)*depth*.5f));
                    normals.Add((radial*Mathf.Cos(b)/thickness+Vector3.forward*Mathf.Sin(b)/depth).normalized);
                    if(i<segments && j<sides)
                    {
                        int v=i*(sides+1)+j,w=v+sides+1;
                        triangles.AddRange(new[]{v,w,v+1,v+1,w,w+1});
                    }
                }
            }
            for(int end=0;end<2;end++)
            {
                int center=vertices.Count;float sign=end==0?1:-1;
                vertices.Add(new Vector3(sign*radius,centerY,z));normals.Add(Vector3.down);
                for(int j=0;j<sides;j++)
                {
                    int v=end*segments*(sides+1)+j;
                    if(end==0)triangles.AddRange(new[]{center,v+1,v});else triangles.AddRange(new[]{center,v,v+1});
                }
            }
            var mesh=new Mesh{name=name+" Continuous Arch"};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}

