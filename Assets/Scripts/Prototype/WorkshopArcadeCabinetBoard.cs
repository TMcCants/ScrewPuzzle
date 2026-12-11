using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        protected void BuildArcadeCabinet(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background","Vintage Arcade Background");
            toy=new GameObject("Rotating Upright Arcade Cabinet").transform;var r=new WorkshopArcadeCabinetRecipe();plates=new Radio3DPlate[r.Names.Length];
            for(int f=0;f<plates.Length;f++){plates[f]=new GameObject(r.Names[f]+" Assembly").AddComponent<Radio3DPlate>();plates[f].transform.SetParent(toy,false);}
            var plum=ArcadeFinish(new Color(.27f,.055f,.23f),.12f,.5f);var teal=ArcadeFinish(new Color(.045f,.65f,.61f),.25f,.62f);var cream=ArcadeFinish(new Color(1f,.94f,.77f),.04f,.4f);var chrome=ArcadeFinish(new Color(.73f,.84f,.87f),.65f,.65f);var dark=ArcadeFinish(new Color(.025f,.035f,.06f),.08f,.32f);var circuit=Material(new Color(.055f,.28f,.25f));var brass=ArcadeFinish(new Color(.82f,.57f,.20f),.35f,.5f);
            var shell=plates[10].transform;
            foreach(float side in new[]{-1f,1f})
            {
                ArcadeSide(shell,side*1.15f,plum);
                var outline=ArcadeProfile;for(int k=0;k<outline.Length;k++){var a=outline[k];var b=outline[(k+1)%outline.Length];var p=(a+b)*.5f;var edge=RoundedBody("Turquoise Cabinet Edge",shell,new Vector3(side*1.23f,p.x,p.y),new Vector3(.025f,(b-a).magnitude,.035f),.01f,teal);edge.localRotation=Quaternion.FromToRotation(Vector3.up,new Vector3(0,b.x-a.x,b.y-a.y));}
                var badge=Shape("Side Planet Badge",PrimitiveType.Cylinder,shell,new Vector3(side*1.24f,.35f,.10f),new Vector3(.62f,.015f,.62f),teal);badge.localRotation=Quaternion.FromToRotation(Vector3.up,side*Vector3.right);
                var star=RoundedBody("Side Comet Stripe",shell,new Vector3(side*1.255f,.35f,.10f),new Vector3(.025f,.10f,.96f),.01f,cream);star.localRotation=Quaternion.Euler(25,0,0);
            }
            RoundedBody("Cabinet Base Frame",shell,new Vector3(0,-2.24f,0),new Vector3(2.42f,.12f,1.85f),.04f,dark);
            RoundedBody("Cabinet Roof",shell,new Vector3(0,2.33f,.10f),new Vector3(2.30f,.12f,1.50f),.045f,plum);
            foreach(float x in new[]{-.96f,.96f})foreach(float z in new[]{-.62f,.62f})RoundedBody("Chrome Cabinet Foot",shell,new Vector3(x,-2.36f,z),new Vector3(.23f,.18f,.23f),.05f,chrome);
            var control=ArcadeFrame(plates[0].transform,"Control Frame",new Vector3(0,-.25f,-.84f),Quaternion.Euler(-12,0,0));
            RoundedBody("Turquoise Control Deck",control,Vector3.zero,new Vector3(2.30f,.16f,.88f),.045f,teal);
            RoundedBody("Control Deck Apron",control,new Vector3(0,-.20f,-.47f),new Vector3(2.32f,.38f,.12f),.04f,plum);
            RoundedBody("Chrome Control Lip",control,new Vector3(0,.025f,-.50f),new Vector3(2.34f,.075f,.06f),.025f,chrome);
            Shape("Joystick Stem",PrimitiveType.Cylinder,control,new Vector3(-.58f,.23f,-.02f),new Vector3(.065f,.17f,.065f),chrome);
            Shape("Joystick Ball",PrimitiveType.Sphere,control,new Vector3(-.58f,.43f,-.02f),Vector3.one*.27f,ArcadeFinish(new Color(.80f,.045f,.12f),.1f,.65f));
            foreach(float x in new[]{.25f,.57f,.89f}){Shape("Arcade Button Collar",PrimitiveType.Cylinder,control,new Vector3(x,.12f,-.01f),new Vector3(.23f,.045f,.23f),chrome);Shape("Ivory Arcade Button",PrimitiveType.Cylinder,control,new Vector3(x,.18f,-.01f),new Vector3(.18f,.045f,.18f),cream);}
            var marquee=plates[1].transform;RoundedBody("Plum Marquee Housing",marquee,new Vector3(0,2.03f,-.48f),new Vector3(2.28f,.62f,.55f),.07f,plum);RoundedBody("Ivory Marquee Face",marquee,new Vector3(0,2.03f,-.77f),new Vector3(2.06f,.24f,.035f),.035f,cream);ArcadeText("ARCADE",marquee,new Vector3(0,2.03f,-.795f),Quaternion.identity,.065f,new Color(.12f,.36f,.34f));
            var bezel=ArcadeFrame(plates[2].transform,"Screen Frame",new Vector3(0,.80f,-.48f),Quaternion.Euler(20,0,0));
            foreach(float sign in new[]{-1f,1f}){RoundedBody("Turquoise Bezel Rail",bezel,new Vector3(0,sign*.77f,0),new Vector3(2.30f,.24f,.14f),.045f,teal);RoundedBody("Plum Bezel Stile",bezel,new Vector3(sign*1.04f,0,0),new Vector3(.22f,1.38f,.14f),.04f,plum);}
            var door=plates[3].transform;RoundedBody("Plum Coin Door",door,new Vector3(0,-1.08f,-.91f),new Vector3(2.20f,1.10f,.12f),.055f,plum);RoundedBody("Chrome Coin Mechanism",door,new Vector3(0,-1.08f,-.995f),new Vector3(.22f,.35f,.045f),.025f,chrome);RoundedBody("Coin Entry Slot",door,new Vector3(0,-1.08f,-1.025f),new Vector3(.04f,.17f,.015f),.004f,dark);Shape("Coin Return Button",PrimitiveType.Sphere,door,new Vector3(0,-1.34f,-1.025f),new Vector3(.12f,.12f,.045f),chrome);
            var speaker=plates[4].transform;RoundedBody("Speaker Housing",speaker,new Vector3(0,1.78f,-.05f),new Vector3(2.16f,.36f,.35f),.04f,dark);for(int k=0;k<9;k++)RoundedBody("Speaker Grille Slot",speaker,new Vector3((k-4)*.18f,1.78f,-.239f),new Vector3(.055f,.17f,.025f),.01f,chrome);
            var monitor=ArcadeFrame(plates[5].transform,"Monitor Frame",new Vector3(0,.80f,-.48f),Quaternion.Euler(20,0,0));RoundedBody("CRT Mounting Flange",monitor,new Vector3(0,0,.14f),new Vector3(2.20f,1.72f,.10f),.04f,chrome);RoundedBody("CRT Glass",monitor,new Vector3(0,0,.065f),new Vector3(1.82f,1.32f,.07f),.10f,dark);RoundedBody("CRT Rear Housing",monitor,new Vector3(0,0,.37f),new Vector3(1.70f,1.30f,.40f),.10f,dark);
            ArcadeText("PIXEL QUEST",monitor,new Vector3(0,.41f,.015f),Quaternion.identity,.043f,new Color(.25f,1f,.76f));ArcadeText("PRESS START",monitor,new Vector3(0,-.44f,.015f),Quaternion.identity,.030f,new Color(1f,.85f,.40f));
            for(int k=0;k<13;k++){float x=((k*37)%17-8)*.085f;float y=((k*7)%9-4)*.055f;RoundedBody("Screen Star",monitor,new Vector3(x,y,.015f),new Vector3(.018f,.018f,.01f),.004f,cream);}RoundedBody("Pixel Ship Hull",monitor,new Vector3(0,-.12f,.004f),new Vector3(.14f,.18f,.015f),.006f,teal);RoundedBody("Pixel Ship Wings",monitor,new Vector3(0,-.18f,.004f),new Vector3(.35f,.06f,.015f),.006f,teal);
            var electronics=ArcadeFrame(plates[6].transform,"Electronics Frame",new Vector3(0,-.25f,-.84f),Quaternion.Euler(-12,0,0));RoundedBody("Controller Circuit Board",electronics,new Vector3(0,-.23f,0),new Vector3(2.14f,.08f,.80f),.025f,circuit);foreach(float x in new[]{-.72f,0,.72f})foreach(float z in new[]{-.15f,.15f})RoundedBody("Control Interface Chip",electronics,new Vector3(x,-.17f,z),new Vector3(.18f,.05f,.14f),.012f,dark);
            var rear=plates[7].transform;RoundedBody("Rear Access Door",rear,new Vector3(0,.10f,.80f),new Vector3(2.17f,4.45f,.12f),.05f,plum);foreach(float y in new[]{-1.15f,.05f,1.25f})for(int k=0;k<7;k++)RoundedBody("Rear Vent",rear,new Vector3((k-3)*.22f,y,.873f),new Vector3(.09f,.28f,.022f),.02f,dark);
            var power=plates[8].transform;RoundedBody("Power Supply Chassis",power,new Vector3(0,-1.30f,.45f),new Vector3(1.95f,1.15f,.25f),.04f,chrome);RoundedBody("Transformer Core",power,new Vector3(-.42f,-1.30f,.25f),new Vector3(.5f,.5f,.2f),.04f,dark);foreach(float x in new[]{.30f,.50f,.70f})Shape("Power Capacitor",PrimitiveType.Cylinder,power,new Vector3(x,-1.30f,.22f),new Vector3(.11f,.25f,.11f),brass);
            var game=plates[9].transform;RoundedBody("Game Logic Board",game,new Vector3(0,-.45f,.20f),new Vector3(1.95f,1.35f,.10f),.035f,circuit);foreach(float x in new[]{-.45f,.45f})foreach(float y in new[]{-.70f,-.20f})RoundedBody("Game Logic Chip",game,new Vector3(x,y,.12f),new Vector3(.32f,.19f,.06f),.02f,dark);for(int k=0;k<4;k++)RoundedBody("Logic Board Trace",game,new Vector3(0,-.8f+k*.25f,.137f),new Vector3(.10f,.025f,.02f),.004f,brass);
            var service=plates[11].transform;RoundedBody("Lower Service Face",service,new Vector3(0,-1.90f,-.90f),new Vector3(2.18f,.56f,.12f),.035f,teal);RoundedBody("Lower Service Floor",service,new Vector3(0,-2.14f,-.05f),new Vector3(2.15f,.10f,1.40f),.025f,dark);
            foreach(var c in toy.GetComponentsInChildren<Collider>()){if(c is MeshCollider)continue;c.enabled=false;c.gameObject.AddComponent<MeshCollider>().sharedMesh=c.GetComponent<MeshFilter>().sharedMesh;DestroyImmediate(c);}
            var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));var rimMesh=CreateSodaContrastRim();rimMesh.name="Arcade Cabinet Screw Edge";modelMeshes.Add(rimMesh);screws=new List<Radio3DScrew>();Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var p=ArcadeSocket(toy,f,n,out normal);p=SeatOnPart(toy,plates[f],p,normal);int color=r.Colors[f][n];var screw=Screw(r.Names[f]+" "+n,toy,p,normal,palette[color],dark);var head=screw.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    var edge=new GameObject("Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));edge.transform.SetParent(screw.transform,false);edge.transform.localPosition=-Vector3.up*.013f;edge.GetComponent<MeshFilter>().sharedMesh=rimMesh;edge.GetComponent<MeshRenderer>().sharedMaterial=cream;
                    int cover=f==3 && n<6?0:f==5?2:f==6?0:f==8?7:f==9?3:f==11 && n>=12?10:-1;screw.Initialize((ScrewColorId)color,cover<0?null:plates[cover]);group[n]=screw;screws.Add(screw);
                }
                plates[f].Configure(group,group[0].transform.up);
            }
            foreach(var p in plates)p.RefreshObstructions();toy.localRotation=Quaternion.Euler(-9,-27,0);
        }
        private Material ArcadeFinish(Color c,float metal,float gloss){var m=Material(c);m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",gloss);return m;}
        private static Transform ArcadeFrame(Transform owner,string name,Vector3 p,Quaternion rotation){var t=new GameObject(name).transform;t.SetParent(owner,false);t.localPosition=p;t.localRotation=rotation;return t;}
        private void ArcadeText(string value,Transform parent,Vector3 p,Quaternion rotation,float size,Color color)
        {
            var obj=new GameObject("Arcade Text "+value,typeof(TextMesh));obj.transform.SetParent(parent,false);obj.transform.localPosition=p;obj.transform.localRotation=rotation;var text=obj.GetComponent<TextMesh>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.text=value;text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.color=color;var m=Material(Color.white);m.shader=Resources.Load<Shader>("Art/Workshop/RegisterDepthText");m.mainTexture=text.font.material.mainTexture;obj.GetComponent<Renderer>().sharedMaterial=m;
        }
        private static Vector2[] ArcadeProfile=>new[]{new Vector2(-2.1f,-.9f),new Vector2(-2.1f,.85f),new Vector2(2.3f,.85f),new Vector2(2.3f,-.65f),new Vector2(1.65f,-.65f),new Vector2(1.5f,-.22f),new Vector2(.05f,-.78f),new Vector2(-.1f,-.65f),new Vector2(-.4f,-1.20f),new Vector2(-.65f,-.9f)};
        private void ArcadeSide(Transform owner,float x,Material material)
        {
            var profile=ArcadeProfile;var vertices=new List<Vector3>();foreach(float sign in new[]{-1f,1f})foreach(var p in profile)vertices.Add(new Vector3(x+sign*.07f,p.x,p.y));var triangles=new List<int>();var polygon=new List<int>();float area=0;for(int i=0;i<profile.Length;i++){polygon.Add(i);area+=profile[i].x*profile[(i+1)%profile.Length].y-profile[(i+1)%profile.Length].x*profile[i].y;}if(area<0)polygon.Reverse();
            while(polygon.Count>2)
            {
                bool clipped=false;for(int j=0;j<polygon.Count;j++){int a=polygon[(j+polygon.Count-1)%polygon.Count],b=polygon[j],c=polygon[(j+1)%polygon.Count];if(ArcadeCross(profile[b]-profile[a],profile[c]-profile[b])<=0)continue;bool inside=false;foreach(int k in polygon)if(k!=a && k!=b && k!=c && ArcadeCross(profile[b]-profile[a],profile[k]-profile[a])>=0 && ArcadeCross(profile[c]-profile[b],profile[k]-profile[b])>=0 && ArcadeCross(profile[a]-profile[c],profile[k]-profile[c])>=0){inside=true;break;}if(inside)continue;triangles.AddRange(new[]{a,c,b,a+profile.Length,b+profile.Length,c+profile.Length});polygon.RemoveAt(j);clipped=true;break;}if(!clipped)throw new System.InvalidOperationException("Invalid arcade side profile");
            }
            for(int i=0;i<profile.Length;i++){int j=(i+1)%profile.Length;triangles.AddRange(new[]{i,j+profile.Length,j,i,i+profile.Length,j+profile.Length});}var mesh=new Mesh{name="Classic Arcade Side Profile"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);var obj=new GameObject("Plum Cabinet Side",typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider));obj.transform.SetParent(owner,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;obj.GetComponent<MeshRenderer>().sharedMaterial=material;obj.GetComponent<MeshCollider>().sharedMesh=mesh;
        }
        private static float ArcadeCross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        private static Vector3 ArcadeSocket(Transform toy,int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;float x=(n%6-2.5f)*.36f;
            if(f==0 || f==6){var frame=toy.Find(f==0?"Control Deck Assembly/Control Frame":"Control Electronics Assembly/Electronics Frame");Vector3 p;if(f==6){p=new Vector3(x,0,(n/6-1)*.30f);normal=Vector3.up;}else if(n<12){p=new Vector3(x,.4f,n<6?-.31f:.31f);normal=Vector3.up;}else{p=new Vector3(x,-.20f,-.8f);normal=Vector3.back;}normal=frame.localRotation*normal;return frame.localPosition+frame.localRotation*p;}
            if(f==1){if(n<12)return new Vector3(x,n<6?1.82f:2.24f,-1.1f);normal=Vector3.up;return new Vector3(x,2.6f,-.40f);}
            if(f==2 || f==5){var frame=toy.Find(f==2?"Screen Bezel Assembly/Screen Frame":"Monitor Assembly/Monitor Frame");Vector3 p;if(f==2){if(n<16)p=new Vector3((n%8-3.5f)*.29f,n<8?.77f:-.77f,-.4f);else p=new Vector3(n<20?-1.04f:1.04f,((n-16)%4-1.5f)*.30f,-.4f);}else{if(n<10)p=new Vector3((n%5-2)*.4f,n<5?.76f:-.76f,-.2f);else p=new Vector3(n<14?-1.02f:1.02f,((n-10)%4-1.5f)*.30f,-.2f);}normal=frame.localRotation*Vector3.back;return frame.localPosition+frame.localRotation*p;}
            if(f==3)return new Vector3(n/6==1 && n%6==2?-.25f:n/6==1 && n%6==3?.25f:x,new[]{-.68f,-1.10f,-1.46f}[n/6],-1.3f);
            if(f==4){if(n<6)return new Vector3(x,1.78f,-.5f);if(n<12){normal=Vector3.up;return new Vector3(x,2.10f,-.05f);}normal=Vector3.forward;return new Vector3(x,1.78f,.35f);}
            if(f==7){normal=Vector3.forward;return new Vector3(x,new[]{-1.75f,-.55f,.65f,1.85f}[n/6],1.1f);}
            if(f==8){if(n<12){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.34f,n<6?-1.75f:-.95f,.9f);}normal=Vector3.down;return new Vector3((n%6-2.5f)*.34f,-2.0f,.45f);}
            if(f==9)return new Vector3((n%6-2.5f)*.34f,new[]{-.95f,-.45f,.05f}[n/6],-.1f);
            if(f==10){if(n<16){int row=(n%8)/2;normal=n<8?Vector3.left:Vector3.right;return new Vector3(n<8?-1.5f:1.5f,new[]{-1.65f,-.75f,.35f,1.45f}[row],n%2==1?.55f:new[]{-.55f,-.55f,-.4f,0f}[row]);}normal=Vector3.down;return new Vector3((n%4-1.5f)*.5f,-2.6f,n<20?-.38f:.38f);}
            if(n<12)return new Vector3(x,n<6?-1.74f:-2.04f,-1.2f);normal=Vector3.down;return new Vector3(x,-2.4f,.05f);
        }
    }
    internal sealed class WorkshopArcadeCabinetRecipe
    {
        internal readonly string[] Names={"Control Deck","Marquee","Screen Bezel","Coin Door","Speaker Panel","Monitor","Control Electronics","Rear Cover","Power Supply","Game Board","Cabinet Shell","Lower Service Panel"};
        internal readonly int[] Counts={18,18,24,18,18,18,18,24,18,18,24,18};internal readonly int[][] Colors;internal readonly int[] Orders;internal readonly string[] Solution;
        internal WorkshopArcadeCabinetRecipe()
        {
            // Mixed-color assemblies and a free two-tray route authored from real colliders.
            Colors=new[]{
                new[]{4,4,0,3,1,3,1,2,3,2,2,2,4,0,0,1,3,0},
                new[]{3,3,0,1,2,0,2,0,1,2,1,1,0,4,3,0,0,4},
                new[]{1,4,2,0,1,3,2,1,0,4,2,0,0,1,0,2,2,4,4,4,2,3,2,0},
                new[]{1,4,3,2,1,4,1,3,1,2,2,3,0,2,3,4,4,0},
                new[]{3,1,2,1,2,4,3,2,3,2,0,4,1,2,4,1,4,2},
                new[]{2,3,1,3,1,4,4,4,1,0,3,3,0,4,0,1,0,0},
                new[]{2,2,0,2,0,3,3,0,4,3,3,2,3,4,0,1,1,0},
                new[]{1,4,2,3,0,1,0,0,0,4,3,4,4,0,2,4,0,2,4,2,2,3,4,0},
                new[]{3,2,0,3,3,0,1,2,3,2,0,1,1,4,4,3,0,2},
                new[]{2,4,1,1,4,4,1,0,1,2,3,0,3,1,1,0,2,3},
                new[]{3,4,4,3,3,1,2,4,3,4,1,0,0,2,4,4,1,1,4,2,1,2,1,1},
                new[]{3,4,2,1,1,0,3,0,2,0,4,2,1,3,3,1,1,3}
            };
            Orders=new[]{0,3,2,2,1,0,1,4,3,2,0,2,1,2,0,1,4,0,1,1,2,4,3,4,2,0,3,0,0,4,1,1,4,4,1,4,3,0,2,1,3,0,0,3,1,4,2,3,4,2,1,1,3,3,1,2,3,2,2,4,1,3,0,0,4,3,0,2,2,3,0,4,4,3,1,0,4,2};
            Solution=new[]{
                "Screen Bezel 5",
                "Screen Bezel 8",
                "Screen Bezel 11",
                "Screen Bezel 12",
                "Screen Bezel 2",
                "Screen Bezel 6",
                "Screen Bezel 10",
                "Screen Bezel 15",
                "Screen Bezel 16",
                "Screen Bezel 20",
                "Screen Bezel 0",
                "Screen Bezel 7",
                "Screen Bezel 13",
                "Screen Bezel 14",
                "Screen Bezel 21",
                "Screen Bezel 23",
                "Control Deck 2",
                "Control Deck 3",
                "Screen Bezel 1",
                "Screen Bezel 9",
                "Screen Bezel 17",
                "Control Deck 4",
                "Control Deck 5",
                "Control Deck 15",
                "Control Deck 16",
                "Coin Door 6",
                "Screen Bezel 22",
                "Coin Door 7",
                "Control Deck 13",
                "Control Deck 14",
                "Control Deck 17",
                "Coin Door 9",
                "Coin Door 10",
                "Coin Door 8",
                "Coin Door 13",
                "Cabinet Shell 5",
                "Cabinet Shell 6",
                "Cabinet Shell 10",
                "Cabinet Shell 13",
                "Cabinet Shell 19",
                "Cabinet Shell 21",
                "Coin Door 12",
                "Coin Door 17",
                "Cabinet Shell 11",
                "Cabinet Shell 16",
                "Cabinet Shell 17",
                "Cabinet Shell 20",
                "Screen Bezel 18",
                "Screen Bezel 19",
                "Control Deck 0",
                "Cabinet Shell 12",
                "Marquee 2",
                "Screen Bezel 3",
                "Cabinet Shell 22",
                "Cabinet Shell 23",
                "Marquee 3",
                "Screen Bezel 4",
                "Monitor 0",
                "Monitor 2",
                "Monitor 4",
                "Monitor 5",
                "Monitor 6",
                "Monitor 7",
                "Monitor 1",
                "Monitor 3",
                "Monitor 10",
                "Monitor 13",
                "Control Deck 1",
                "Control Deck 12",
                "Marquee 4",
                "Marquee 6",
                "Marquee 9",
                "Monitor 9",
                "Monitor 12",
                "Monitor 14",
                "Monitor 11",
                "Coin Door 11",
                "Coin Door 14",
                "Monitor 16",
                "Monitor 17",
                "Marquee 5",
                "Marquee 7",
                "Rear Cover 2",
                "Rear Cover 4",
                "Rear Cover 6",
                "Coin Door 15",
                "Coin Door 16",
                "Cabinet Shell 1",
                "Monitor 8",
                "Monitor 15",
                "Control Deck 6",
                "Control Deck 7",
                "Control Deck 9",
                "Game Board 13",
                "Game Board 14",
                "Cabinet Shell 2",
                "Cabinet Shell 7",
                "Cabinet Shell 9",
                "Cabinet Shell 14",
                "Cabinet Shell 15",
                "Cabinet Shell 18",
                "Marquee 8",
                "Marquee 10",
                "Marquee 11",
                "Rear Cover 0",
                "Control Deck 8",
                "Game Board 12",
                "Game Board 17",
                "Game Board 15",
                "Rear Cover 1",
                "Rear Cover 7",
                "Rear Cover 8",
                "Control Deck 10",
                "Control Deck 11",
                "Coin Door 1",
                "Coin Door 3",
                "Coin Door 0",
                "Coin Door 4",
                "Coin Door 5",
                "Coin Door 2",
                "Control Electronics 5",
                "Control Electronics 6",
                "Control Electronics 2",
                "Control Electronics 4",
                "Control Electronics 7",
                "Control Electronics 14",
                "Control Electronics 15",
                "Control Electronics 9",
                "Control Electronics 10",
                "Control Electronics 12",
                "Control Electronics 16",
                "Control Electronics 17",
                "Game Board 2",
                "Game Board 3",
                "Control Electronics 8",
                "Control Electronics 13",
                "Game Board 1",
                "Control Electronics 0",
                "Control Electronics 1",
                "Control Electronics 3",
                "Cabinet Shell 0",
                "Cabinet Shell 3",
                "Cabinet Shell 4",
                "Game Board 4",
                "Game Board 5",
                "Rear Cover 9",
                "Control Electronics 11",
                "Game Board 0",
                "Game Board 7",
                "Game Board 6",
                "Game Board 8",
                "Game Board 9",
                "Rear Cover 5",
                "Game Board 10",
                "Cabinet Shell 8",
                "Marquee 0",
                "Marquee 1",
                "Marquee 14",
                "Rear Cover 3",
                "Lower Service Panel 3",
                "Lower Service Panel 4",
                "Lower Service Panel 12",
                "Game Board 16",
                "Rear Cover 14",
                "Rear Cover 17",
                "Rear Cover 10",
                "Rear Cover 21",
                "Speaker Panel 6",
                "Rear Cover 19",
                "Rear Cover 20",
                "Speaker Panel 7",
                "Speaker Panel 9",
                "Lower Service Panel 2",
                "Lower Service Panel 8",
                "Marquee 13",
                "Marquee 17",
                "Rear Cover 11",
                "Lower Service Panel 15",
                "Lower Service Panel 16",
                "Game Board 11",
                "Marquee 12",
                "Marquee 15",
                "Marquee 16",
                "Speaker Panel 1",
                "Speaker Panel 0",
                "Speaker Panel 3",
                "Speaker Panel 8",
                "Lower Service Panel 0",
                "Rear Cover 13",
                "Rear Cover 16",
                "Rear Cover 12",
                "Rear Cover 15",
                "Rear Cover 18",
                "Lower Service Panel 6",
                "Lower Service Panel 13",
                "Lower Service Panel 14",
                "Rear Cover 23",
                "Speaker Panel 10",
                "Lower Service Panel 5",
                "Speaker Panel 2",
                "Speaker Panel 4",
                "Lower Service Panel 11",
                "Rear Cover 22",
                "Speaker Panel 12",
                "Speaker Panel 13",
                "Speaker Panel 15",
                "Speaker Panel 17",
                "Lower Service Panel 17",
                "Power Supply 0",
                "Power Supply 1",
                "Lower Service Panel 7",
                "Lower Service Panel 9",
                "Power Supply 2",
                "Speaker Panel 5",
                "Speaker Panel 11",
                "Speaker Panel 14",
                "Speaker Panel 16",
                "Lower Service Panel 1",
                "Power Supply 3",
                "Power Supply 4",
                "Power Supply 8",
                "Power Supply 6",
                "Power Supply 11",
                "Lower Service Panel 10",
                "Power Supply 12",
                "Power Supply 5",
                "Power Supply 10",
                "Power Supply 15",
                "Power Supply 13",
                "Power Supply 14",
                "Power Supply 7",
                "Power Supply 9",
                "Power Supply 16",
                "Power Supply 17"
            };
        }
    }
}
