using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] PinballTrays;
        private string[] PinballHints;
        private void ExpandPinball(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            var r=new WorkshopPinballRecipe();var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            foreach(var item in toy.GetComponentsInChildren<Transform>())
                if(item.name.StartsWith("Ivory Fastener Mount ") || item.name.StartsWith("Dark Fastener Seat "))DestroyImmediate(item.gameObject);
            foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)child.SetParent(plates[9].transform,true);
            var rimMesh=CreateSodaContrastRim();rimMesh.name="Pinball Screw Contrast Edge";var rimMaterial=Material(new Color(1f,.95f,.81f));Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=PinballSocket(toy,f,n,out normal);
                    if(f<=4)pos.z+=f==1?1.2f:-1.2f;
                    else if(f==7 || f==8)pos.z+=1.2f;
                    pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(n>=old.Length){s.transform.Find("Head").localScale/=.76f;s.transform.Find("Slot").localScale/=.76f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    var rim=new GameObject("Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(s.transform,false);rim.transform.localPosition=-Vector3.up*.013f;
                    rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=rimMaterial;
                    int cover=f==2 && n>=12?0:f==3 && n<12?2:f==3?5:f==4?3:f==6?5:f==7 && n>=12?1:f==8?7:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            PinballTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);PinballHints=r.Solution;foreach(var p in plates)p.RefreshObstructions();
        }
        private static Vector3 PinballSocket(Transform toy,int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0){if(n<6)return new Vector3((n%6-2.5f)*.46f,.08f,-1.5f);normal=Vector3.up;return new Vector3((n%6-2.5f)*.46f,.35f,-1.22f);}
            if(f==1)
            {
                if(n<6)return new Vector3((n%6-2.5f)*.42f,1.85f,.4f);
                if(n<12){normal=Vector3.up;return new Vector3((n%6-2.5f)*.42f,2.2f,1f);}
                if(n<18){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.4f,1.75f,1.85f);}
                if(n>=22)return new Vector3(n==22?-1.20f:1.20f,1.12f,.4f);
                normal=n<20?Vector3.left:Vector3.right;return new Vector3(n<20?-1.7f:1.7f,1.85f,.80f+(n%2)*.40f);
            }
            if(f==2)
            {
                float x=n>=12?new[]{-1f,-.66f,-.12f,.12f,.66f,1f}[n%6]:new[]{-1.12f,-.82f,-.52f,.52f,.82f,1.12f}[n%6];
                return new Vector3(x,new[]{-.67f,-.42f,-.20f}[n/6],-1.4f);
            }
            if(f==3){if(n<12)return new Vector3((n%6-2.5f)*.4f,n<6?-.69f:-.18f,-1.1f);normal=Vector3.up;return new Vector3((n%6-2.5f)*.4f,.05f,-.75f);}
            if(f==4){if(n>=12){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.36f,-.45f,0f);}return new Vector3((n%6-2.5f)*.36f,n<6?-.63f:-.19f,-.8f);}
            if(f==5 || f==6)
            {
                var frame=toy.Find(f==5?"Playfield Assembly/Sloped Playfield Frame":"Bumper Bank Assembly/Bumper Bank Frame");normal=frame.localRotation*Vector3.up;Vector3 p;
                if(f==6)p=new Vector3((n%6-2.5f)*.38f,.10f,(n/6-1.5f)*.50f);
                else if(n<12)p=new Vector3((n%6-2.5f)*.36f,.40f,n<6?-.70f:.92f);
                else if(n<22)p=new Vector3(n<17?-1.14f:1.14f,.40f,-.80f+((n-12)%5)*.40f);
                else p=new Vector3(n==22?-.30f:.30f,.40f,-.18f);
                p.z*=2f;return frame.localPosition+frame.localRotation*p;
            }
            if(f==7){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.4f,new[]{.78f,1.10f,1.40f,1.66f}[n/6],1.5f);}
            if(f==8){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.36f,new[]{.78f,1.25f,1.58f}[n/6],1.3f);}
            if(n>=18){normal=n<21?Vector3.left:Vector3.right;return new Vector3(n<21?-1.7f:1.7f,-.60f,((n-18)%3-1)*1.5f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.38f,-1.1f,(n/6-1)*1.1f);
        }
    }
    internal sealed class WorkshopPinballRecipe
    {
        internal readonly string[] Names=Pinball3DPrototypeBootstrap.Groups;
        internal readonly string[] Solution;internal readonly int[] Counts={12,24,18,18,18,24,24,24,18,24};internal readonly int[] Orders;internal readonly int[][] Colors;
        internal WorkshopPinballRecipe()
        {
            // Authored five-color mixtures and tray sequence, verified against real geometry.
            Colors=new[]{
                new[]{3,1,0,1,1,2,0,4,3,3,2,1},
                new[]{0,4,1,4,3,4,2,3,1,0,0,1,4,4,4,1,3,1,0,3,3,4,1,4},
                new[]{0,3,3,4,3,2,2,0,1,3,3,2,1,0,4,2,0,0},
                new[]{2,1,1,2,0,1,1,1,3,4,1,4,2,0,4,3,4,3},
                new[]{3,1,2,3,2,0,0,1,2,0,4,3,1,1,3,3,4,1},
                new[]{2,1,1,3,0,4,1,2,2,3,2,0,2,3,2,0,4,4,1,1,1,2,0,3},
                new[]{0,3,4,3,0,0,3,0,4,3,1,2,4,0,3,1,2,2,0,0,4,0,1,2},
                new[]{4,2,3,0,1,3,2,2,3,0,0,4,2,3,4,2,1,4,1,1,2,1,0,1},
                new[]{2,4,4,4,2,1,0,2,4,3,4,0,2,2,0,1,2,1},
                new[]{4,4,0,2,4,3,0,3,3,0,0,0,0,4,2,2,3,2,4,2,1,0,2,4}
            };
            Orders=new[]{2,4,1,0,2,1,1,3,2,3,4,0,1,0,2,0,3,4,3,0,0,4,1,0,3,4,1,4,2,4,1,3,1,3,4,0,0,3,3,2,1,3,0,2,1,4,4,0,2,2,3,4,1,2,3,0,3,1,4,1,2,1,0,0,2,2,4,2};
            Solution=new[]{
                "Front Lockbar 5",
                "Front Lockbar 7",
                "Front Lockbar 10",
                "Coin Door 3",
                "Coin Door 5",
                "Front Lockbar 1",
                "Front Lockbar 3",
                "Front Lockbar 4",
                "Front Lockbar 2",
                "Front Lockbar 6",
                "Coin Door 0",
                "Coin Door 6",
                "Coin Door 11",
                "Ball Return 12",
                "Front Lockbar 11",
                "Coin Door 8",
                "Coin Door 12",
                "Ball Return 14",
                "Front Lockbar 0",
                "Front Lockbar 8",
                "Front Lockbar 9",
                "Coin Door 15",
                "Playfield 0",
                "Playfield 1",
                "Playfield 2",
                "Playfield 6",
                "Coin Door 1",
                "Coin Door 2",
                "Coin Door 4",
                "Coin Door 14",
                "Ball Return 16",
                "Playfield 5",
                "Coin Door 7",
                "Coin Door 13",
                "Coin Door 16",
                "Playfield 7",
                "Coin Door 17",
                "Ball Return 13",
                "Playfield 4",
                "Playfield 8",
                "Playfield 10",
                "Playfield 12",
                "Playfield 11",
                "Playfield 15",
                "Playfield 18",
                "Playfield 19",
                "Playfield 20",
                "Coin Door 9",
                "Coin Door 10",
                "Ball Return 4",
                "Ball Return 8",
                "Ball Return 9",
                "Ball Return 11",
                "Ball Return 15",
                "Ball Return 17",
                "Playfield 3",
                "Playfield 16",
                "Playfield 22",
                "Score Hood 0",
                "Score Hood 9",
                "Playfield 17",
                "Score Hood 1",
                "Score Hood 3",
                "Ball Return 1",
                "Ball Return 2",
                "Ball Return 5",
                "Score Hood 10",
                "Score Hood 18",
                "Score Rear Cover 3",
                "Playfield 9",
                "Playfield 13",
                "Playfield 23",
                "Score Hood 5",
                "Score Hood 12",
                "Score Hood 13",
                "Ball Return 6",
                "Ball Return 7",
                "Ball Return 10",
                "Score Hood 14",
                "Score Hood 21",
                "Score Hood 23",
                "Ball Return 0",
                "Ball Return 3",
                "Playfield 14",
                "Flipper Drive 5",
                "Score Rear Cover 0",
                "Score Rear Cover 9",
                "Score Rear Cover 10",
                "Flipper Drive 1",
                "Score Hood 2",
                "Score Hood 8",
                "Flipper Drive 0",
                "Flipper Drive 3",
                "Score Hood 4",
                "Score Hood 11",
                "Score Hood 15",
                "Score Hood 17",
                "Score Hood 7",
                "Score Hood 16",
                "Score Hood 19",
                "Score Rear Cover 11",
                "Service Base 0",
                "Service Base 1",
                "Service Base 2",
                "Service Base 4",
                "Service Base 6",
                "Service Base 9",
                "Service Base 10",
                "Service Base 11",
                "Service Base 12",
                "Score Hood 20",
                "Score Rear Cover 2",
                "Score Rear Cover 5",
                "Score Rear Cover 8",
                "Service Base 5",
                "Service Base 7",
                "Playfield 21",
                "Bumper Bank 2",
                "Bumper Bank 10",
                "Bumper Bank 11",
                "Bumper Bank 15",
                "Bumper Bank 16",
                "Bumper Bank 1",
                "Bumper Bank 3",
                "Bumper Bank 6",
                "Bumper Bank 0",
                "Bumper Bank 4",
                "Bumper Bank 5",
                "Bumper Bank 17",
                "Bumper Bank 22",
                "Bumper Bank 23",
                "Flipper Drive 2",
                "Bumper Bank 8",
                "Bumper Bank 12",
                "Bumper Bank 20",
                "Flipper Drive 7",
                "Flipper Drive 10",
                "Score Hood 22",
                "Score Rear Cover 4",
                "Bumper Bank 7",
                "Bumper Bank 13",
                "Bumper Bank 18",
                "Flipper Drive 4",
                "Flipper Drive 8",
                "Score Hood 6",
                "Score Rear Cover 1",
                "Score Rear Cover 6",
                "Score Rear Cover 7",
                "Bumper Bank 9",
                "Bumper Bank 14",
                "Flipper Drive 11",
                "Score Rear Cover 14",
                "Score Rear Cover 17",
                "Score Rear Cover 16",
                "Score Rear Cover 18",
                "Score Rear Cover 19",
                "Score Rear Cover 12",
                "Score Rear Cover 15",
                "Score Rear Cover 20",
                "Score Rear Cover 13",
                "Service Base 8",
                "Service Base 13",
                "Service Base 16",
                "Bumper Bank 19",
                "Bumper Bank 21",
                "Flipper Drive 6",
                "Flipper Drive 14",
                "Flipper Drive 15",
                "Flipper Drive 16",
                "Service Base 18",
                "Flipper Drive 12",
                "Flipper Drive 13",
                "Flipper Drive 17",
                "Service Base 23",
                "Flipper Drive 9",
                "Score Rear Cover 21",
                "Score Rear Cover 22",
                "Score Rear Cover 23",
                "Score Circuit 1",
                "Score Circuit 2",
                "Score Circuit 5",
                "Score Circuit 0",
                "Score Circuit 4",
                "Score Circuit 7",
                "Score Circuit 9",
                "Score Circuit 6",
                "Score Circuit 11",
                "Score Circuit 14",
                "Score Circuit 15",
                "Score Circuit 17",
                "Service Base 20",
                "Score Circuit 12",
                "Score Circuit 13",
                "Score Circuit 16",
                "Service Base 3",
                "Service Base 14",
                "Service Base 15",
                "Score Circuit 3",
                "Score Circuit 8",
                "Score Circuit 10",
                "Service Base 17",
                "Service Base 19",
                "Service Base 21",
                "Service Base 22"
            };
        }
    }
}

