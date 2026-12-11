using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Level 8: a rotary toy phone with separate receiver ends, dial and working-bell assemblies.</summary>
    public sealed class Telephone3DPrototypeBootstrap : Radio3DPrototypeBootstrap
    {
        public static readonly string[] Groups={"Handset Strap","Cradle Latch","Earpiece","Mouthpiece","Rotary Dial","Bell Cover","Bells","Gearbox","Phone Base"};
        public static readonly string[] Solution=new WorkshopJackPhoneRecipe(false).Solution;
        protected override string BoardInstructions=>"Explore the receiver, dial, casing and underside\nUncover the bells and return gears behind the case\nPlan five colors around the next tray orders";
        protected override string BoardId=>ThreeDBoardProgress.Telephone;
        protected override string BoardTitle=>"THE TOY TELEPHONE";
        protected override string WinTitle=>"TELEPHONE CLEARED!";
        protected override float ModelVerticalOffset=>-180f;
        protected override float MinimumViewHalfWidth=>2.55f;
        protected override ScrewColorId[] TraySequence=>WorkshopChallengeLayout.ForLevel(14).Trays;
        private Material dialLetterMaterial;
        private Font dialLetterFont;
        private Transform phoneRoot;
        private readonly List<MeshRenderer> dialLetters=new List<MeshRenderer>();
        private static readonly Vector3 DialNormal=new Vector3(0,.60f,-.80f);
        private static readonly Vector3 DialUp=new Vector3(0,.80f,.60f);

        protected override void BuildModel(out Transform radio,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Toy-Shop-Background","Telephone Toy Shop Background");
            radio=new GameObject("Rotating Toy Telephone").transform;phoneRoot=radio;
            var coral=Finish(new Color(.90f,.22f,.17f),.12f,.58f);
            var cream=Finish(new Color(1f,.93f,.76f),.04f,.42f);
            var teal=Finish(new Color(.035f,.41f,.45f),.15f,.55f);
            var brass=Finish(new Color(.96f,.70f,.24f),.6f,.6f);
            var silver=Finish(new Color(.64f,.75f,.78f),.7f,.65f);
            var dark=Finish(new Color(.055f,.095f,.12f),.08f,.28f);
            plates=new Radio3DPlate[9];
            for(int i=0;i<plates.Length;i++)
            {plates[i]=new GameObject(Groups[i]+" Assembly").AddComponent<Radio3DPlate>();plates[i].transform.SetParent(radio,false);}
            plates[0].DisplayNameOverride="Receiver Handle";plates[1].DisplayNameOverride="Receiver Cradle";
            var strap=plates[0].transform;var latch=plates[1].transform;
            var ear=plates[2].transform;var mouth=plates[3].transform;var dial=plates[4].transform;
            var shell=plates[5].transform;var bells=plates[6].transform;var gearbox=plates[7].transform;var floor=plates[8].transform;

            // A hollow casing lets the dial and bell cover reveal real internal parts.
            foreach(float side in new[]{-1f,1f})
            {
                RoundedBody("Coral Side Shell",shell,new Vector3(side*1.63f,-.53f,-.10f),new Vector3(.18f,.90f,2.28f),.075f,coral);
                RoundedBody("Cradle Pedestal",latch,new Vector3(side*1.28f,.35f,.26f),new Vector3(.30f,.63f,.62f),.12f,coral);
                RoundedBody("Receiver Cradle Seat",latch,new Vector3(side*1.52f,.52f,.25f),new Vector3(.70f,.14f,.86f),.065f,cream);
                RoundedBody("Receiver Cradle Lip",latch,new Vector3(side*1.80f,.64f,.25f),new Vector3(.14f,.32f,.86f),.06f,cream);
                RoundedBody("Cradle Switch",latch,new Vector3(side*.95f,.54f,.26f),new Vector3(.10f,.28f,.12f),.04f,cream);
            }
            RoundedBody("Front Shell Lip",shell,new Vector3(0,-.89f,-1.21f),new Vector3(3.30f,.25f,.17f),.07f,coral);
            RoundedBody("Rear Shell",shell,new Vector3(0,-.43f,1.01f),new Vector3(3.30f,.91f,.17f),.07f,coral);
            RoundedBody("Bell Shield",shell,new Vector3(0,.12f,.10f),new Vector3(2.90f,.13f,1.50f),.05f,coral);
            RoundedBody("Bell Service Strip",shell,new Vector3(0,-.61f,-.68f),new Vector3(2.50f,.18f,.12f),.04f,coral);
            // The receiver itself covers the cradle screws. There is no external framework.
            RoundedBody("Receiver Handle Spine",strap,new Vector3(0,1.40f,.25f),new Vector3(1.64f,.16f,.43f),.075f,cream);
            RoundedBody("Cradle Center",latch,new Vector3(0,.78f,.25f),new Vector3(1.68f,.18f,.52f),.08f,coral);
            RoundedBody("Dial Mount Deck",dial,new Vector3(0,.30f,.23f),new Vector3(2.90f,.20f,.90f),.085f,coral);
            RoundedBody("Right Case Shoulder",shell,new Vector3(1.28f,.01f,.25f),new Vector3(.55f,.16f,.86f),.065f,coral);
            // Each half of the receiver is fastened independently and joins at the center seam.
            for(int end=0;end<2;end++)
            {
                float sign=end==0?-1:1;var parent=end==0?ear:mouth;
                RoundedBody("Receiver Cup",parent,new Vector3(sign*1.34f,.84f,.25f),new Vector3(.68f,.56f,.88f),.23f,cream);
                RoundedBody("Receiver Cup Trim",parent,new Vector3(sign*1.34f,.61f,.25f),new Vector3(.68f,.13f,.87f),.06f,coral);
                var shoulder=RoundedBody("Receiver Shoulder",strap,new Vector3(sign*1.02f,1.13f,.25f),new Vector3(.65f,.28f,.43f),.13f,cream);
                shoulder.localRotation=Quaternion.Euler(0,0,sign*24);
                RoundedBody("Receiver Handle",strap,new Vector3(sign*.37f,1.27f,.25f),new Vector3(.77f,.27f,.43f),.125f,cream);
                var speaker=Shape("Speaker Grille",PrimitiveType.Cylinder,parent,new Vector3(sign*1.34f,.529f,.25f),new Vector3(.49f,.012f,.59f),dark);
                for(int hole=0;hole<9;hole++)
                {
                    float a=hole*Mathf.PI*2/9;
                    Shape("Speaker Perforation",PrimitiveType.Cylinder,parent,new Vector3(sign*1.34f+Mathf.Cos(a)*.15f,.514f,.25f+Mathf.Sin(a)*.19f),new Vector3(.054f,.008f,.054f),cream);
                }
            }

            Vector3 dialCenter=new Vector3(0,-.05f,-.66f);
            var face=RoundedBody("Telephone Face Housing",shell,dialCenter-DialNormal*.23f-DialUp*.15f,new Vector3(3.18f,1.40f,.16f),.075f,coral);
            face.localRotation=Quaternion.FromToRotation(Vector3.back,DialNormal);
            Disk("Dial Socket Backing",shell,dialCenter-DialNormal*.18f,.92f,.035f,coral,DialNormal);
            Disk("Rotary Dial Plate",dial,dialCenter,1.05f,.075f,coral,DialNormal);
            Disk("Dial Ivory Ring",dial,dialCenter+DialNormal*.085f,.89f,.025f,cream,DialNormal);
            Disk("Rotary Center",dial,dialCenter+DialNormal*.12f,.36f,.025f,teal,DialNormal);
            Mark("HELLO",dial,dialCenter+DialNormal*.151f,.032f,cream,DialNormal,DialUp);
            for(int i=0;i<10;i++)
            {
                float angle=(120-i*30)*Mathf.Deg2Rad;
                Vector3 radial=Vector3.right*Mathf.Cos(angle)+DialUp*Mathf.Sin(angle);
                Disk("Finger Hole Rim",dial,dialCenter+radial*.61f+DialNormal*.12f,.122f,.016f,brass,DialNormal);
                Disk("Finger Hole",dial,dialCenter+radial*.61f+DialNormal*.145f,.091f,.008f,dark,DialNormal);
                Mark(i==9?"0":(i+1).ToString(),dial,dialCenter+radial*.80f+DialNormal*.125f,.030f,dark,DialNormal,DialUp);
            }
            var stop=RoundedBody("Dial Finger Stop",dial,dialCenter+Vector3.right*.88f-DialUp*.28f+DialNormal*.19f,new Vector3(.16f,.26f,.13f),.045f,brass);
            stop.localRotation=Quaternion.FromToRotation(Vector3.back,DialNormal);
            // The curled cord belongs to the mouthpiece, so it falls away with that receiver end.
            Cord(mouth,dark);
            Link("Cord Upper Lead",mouth,new Vector3(1.55f,.72f,.74f),new Vector3(2.08f,.54f,.80f),.07f,dark);
            Link("Cord Lower Lead",mouth,new Vector3(2.08f,-.69f,.80f),new Vector3(1.65f,-.82f,.80f),.07f,dark);

            RoundedBody("Bell Mounting Plate",bells,new Vector3(0,-.79f,.23f),new Vector3(2.35f,.12f,1.15f),.05f,silver);
            foreach(float side in new[]{-1f,1f})
            {
                Dome("Telephone Bell",bells,new Vector3(side*.61f,-.53f,.28f),.43f,brass);
                Disk("Bell Bolt",bells,new Vector3(side*.61f,-.06f,.28f),.10f,.03f,coral,Vector3.up);
                RoundedBody("Bell Support",bells,new Vector3(side*.61f,-.66f,.28f),new Vector3(.13f,.30f,.13f),.045f,silver);
            }
            RoundedBody("Bell Striker",bells,new Vector3(0,-.42f,.28f),new Vector3(.12f,.45f,.12f),.04f,silver);
            RoundedBody("Striker Hammer",bells,new Vector3(0,-.21f,.28f),new Vector3(.48f,.10f,.12f),.04f,dark);
            RoundedBody("Gearbox Bottom Housing",gearbox,new Vector3(0,-1.36f,.30f),new Vector3(2.20f,.12f,1.20f),.055f,coral);
            for(int wheel=0;wheel<2;wheel++)
            {
                float x=wheel==0?-.37f:.37f;
                Disk("Rotary Return Gear",gearbox,new Vector3(x,-1.29f,.30f),.29f,.03f,silver,Vector3.up);
                for(int tooth=0;tooth<12;tooth++)
                {
                    float a=tooth*Mathf.PI/6;
                    var cog=RoundedBody("Return Gear Tooth",gearbox,new Vector3(x+Mathf.Cos(a)*.29f,-1.29f,.30f+Mathf.Sin(a)*.29f),new Vector3(.105f,.06f,.085f),.02f,silver);
                    cog.localRotation=Quaternion.Euler(0,tooth*30,0);
                }
            }            RoundedBody("Telephone Bottom Plate",floor,new Vector3(0,-1.10f,-.08f),new Vector3(3.60f,.17f,2.60f),.08f,coral);
            foreach(float x in new[]{-1.36f,1.36f})foreach(float z in new[]{-.85f,.85f})
                RoundedBody("Rubber Telephone Foot",floor,new Vector3(x,-1.25f,z),new Vector3(.40f,.15f,.38f),.06f,dark);
            // Replace cylinder capsule proxies with the exact rendered mesh.
            foreach(var capsule in radio.GetComponentsInChildren<CapsuleCollider>())
            {capsule.enabled=false;var collider=capsule.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=capsule.GetComponent<MeshFilter>().sharedMesh;Destroy(capsule);}
            var profile=WorkshopChallengeLayout.ForLevel(14);var palette=new[]{coral,teal,brass};
            screws=new List<Radio3DScrew>();
            for(int group=0;group<plates.Length;group++)
            {
                Vector3 normal=group==2?Vector3.left:group==3?Vector3.right:group==8?Vector3.down:Vector3.up;
                var fasteners=new Radio3DScrew[3];
                for(int j=0;j<3;j++)
                {
                    Vector3 p;
                    if(group==0)p=new Vector3((j-1)*.52f,1.55f,.25f);
                    else if(group==1)p=new Vector3((j-1)*.50f,.96f,.25f);
                    else if(group==2 || group==3)p=new Vector3(group==2?-1.76f:1.76f,.64f,-.01f+j*.26f);
                    else if(group==4)p=new Vector3(-1.28f+(j-1)*.08f,.48f,-.01f+j*.26f);
                    else if(group==5)p=new Vector3(1.28f+(j-1)*.08f,.23f,-.01f+j*.26f);
                    else if(group==6)p=new Vector3((j-1)*.61f,.01f,.28f);
                    else if(group==7)p=new Vector3((j-1)*.61f,-1.22f,.28f);
                    else p=new Vector3((j-1)*1.0f,-1.27f,-1.15f);
                    int color=profile.Colors[group*3+j];
                    fasteners[j]=Screw(Groups[group]+" "+j,radio,p,normal,palette[color],dark);
                    fasteners[j].Initialize((ScrewColorId)color);screws.Add(fasteners[j]);
                }
                plates[group].Configure(fasteners,normal);
            }
            radio.localRotation=Quaternion.Euler(0,-16,0);
        }
        private Material Finish(Color color,float metallic,float smoothness)
        {var material=Material(color);material.SetFloat("_Metallic",metallic);material.SetFloat("_Glossiness",smoothness);return material;}
        private void Disk(string name,Transform parent,Vector3 position,float radius,float thickness,Material material,Vector3 normal)
        {var disk=Shape(name,PrimitiveType.Cylinder,parent,position,new Vector3(radius*2,thickness,radius*2),material);disk.localRotation=Quaternion.FromToRotation(Vector3.up,normal);}
        private void Link(string name,Transform parent,Vector3 from,Vector3 to,float width,Material material)
        {var delta=to-from;var link=RoundedBody(name,parent,(from+to)*.5f,new Vector3(width,width,delta.magnitude),width*.35f,material);link.localRotation=Quaternion.FromToRotation(Vector3.forward,delta.normalized);}
        private void Mark(string label,Transform parent,Vector3 position,float size,Material material,Vector3 normal,Vector3 up)
        {
            var obj=new GameObject("Dial Label "+label,typeof(TextMesh));obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            obj.transform.localRotation=Quaternion.LookRotation(-normal,up);
            var text=obj.GetComponent<TextMesh>();text.text=label;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=material.color;
            dialLetterFont=text.font;
            if(dialLetterMaterial==null)
            {
                dialLetterMaterial=Material(Color.white);
                dialLetterMaterial.shader=Resources.Load<Shader>("Art/Workshop/RegisterDepthText");
            }
            dialLetterMaterial.mainTexture=dialLetterFont.material.mainTexture;
            var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=dialLetterMaterial;dialLetters.Add(renderer);
        }
        private void LateUpdate()
        {
            // The dynamic font can rebuild its atlas after other UI requests glyphs.
            if(dialLetterMaterial==null || dialLetterFont==null)return;
            dialLetterMaterial.mainTexture=dialLetterFont.material.mainTexture;
            var view=Camera.main;
            Physics.SyncTransforms();
            foreach(var renderer in dialLetters)if(renderer!=null)
            {
                renderer.sharedMaterial=dialLetterMaterial;
                // Visibility must not depend on the font material retaining its depth/cull state.
                renderer.enabled=WorkshopSurfaceTextVisibility.IsVisible(renderer.transform,view,phoneRoot);
            }
        }
        private void Cord(Transform parent,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int rings=120,sides=8;
            for(int i=0;i<=rings;i++)
            {
                float t=(float)i/rings,a=t*Mathf.PI*18;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var center=new Vector3(2.08f,.54f-t*1.23f,.80f)+radial*.13f;
                for(int j=0;j<sides;j++){float b=j*Mathf.PI*2/sides;vertices.Add(center+(radial*Mathf.Cos(b)+Vector3.up*Mathf.Sin(b))*.032f);}
                if(i==rings)continue;
                for(int j=0;j<sides;j++){int n=i*sides+j,k=i*sides+(j+1)%sides;triangles.AddRange(new[]{n,k,n+sides,k,k+sides,n+sides});}
            }
            MeshShape("Coiled Telephone Cord",parent,Vector3.zero,vertices,triangles,material);
        }
        private void Dome(string name,Transform parent,Vector3 position,float radius,Material material)
        {
            var vertices=new List<Vector3>();var triangles=new List<int>();const int rings=12,sides=32;
            for(int row=0;row<=rings;row++)for(int j=0;j<=sides;j++)
            {
                float a=j*Mathf.PI*2/sides,b=row*Mathf.PI*.5f/rings;
                vertices.Add(new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b))*radius);
                if(row==rings || j==sides)continue;int n=row*(sides+1)+j;
                triangles.AddRange(new[]{n,n+sides+1,n+1,n+1,n+sides+1,n+sides+2});
            }
            MeshShape(name,parent,position,vertices,triangles,material);
        }
        private void MeshShape(string name,Transform parent,Vector3 position,List<Vector3> vertices,List<int> triangles,Material material)
        {
            var mesh=new Mesh{name=name+" Mesh"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);
            var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        }
    }
}
