using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] DuckFerrisTrays;
        private string[] DuckFerrisHints;
        private void ExpandDuckFerris(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool duck=BoardId==ThreeDBoardProgress.WindUpDuck;var r=new WorkshopDuckFerrisRecipe(duck);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            if(!duck)foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)child.SetParent(plates[9].transform,true);
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=duck?DuckSocket(f,n,out normal):FerrisSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(!duck && n>=old.Length){s.transform.Find("Head").localScale/=.90f;s.transform.Find("Slot").localScale/=.90f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    // This reference supports tutorial/save descriptions only; collider geometry controls access.
                    int cover=duck?f==2 && n<6?0:f==4?2:f==5?4:f==6?8:f==7?6:-1:
                        f<6 && f%2==1 && n>=9?6:f==7?6:f==8?7:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            DuckFerrisTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);DuckFerrisHints=r.Solution;
            foreach(var p in plates)p.RefreshObstructions();
        }
        private static IEnumerable<Transform> Children(Transform root){foreach(Transform t in root)yield return t;}
        private static Vector3 DuckSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.up;
            if(f==1 && (n==3 || n==6 || n==10)){normal=Vector3.right;return new Vector3(1.5f,n==3?-.46f:n==6?.48f:.45f,n==10?.34f:.10f);}
            if(f<2){normal=f==0?Vector3.left:Vector3.right;return new Vector3(f==0?-1.5f:1.5f,(n/4-1)*.31f,(n%4-1.5f)*.33f+.10f);}
            if(f==2)
            {
                if(n==8 || n==11){normal=Vector3.right;return new Vector3(1.2f,n==8?-.28f:.25f,.82f);}
                if(n<12){normal=n<6?Vector3.left:Vector3.right;int j=n%6;return new Vector3(n<6?-1.2f:1.2f,j<3?-.28f:.25f,(j%3-1)*.40f+.1f);}
                if(n<24){normal=n<18?Vector3.back:Vector3.forward;int j=n%6;return new Vector3((j%3-1)*.53f,j<3?-.25f:.24f,n<18?-1.2f:1.5f);}
                return new Vector3((n%3-1)*.30f,1.75f,n<27?-.85f:-.42f);
            }
            if(f==3)return new Vector3((n%3-1)*.24f,1.05f,1.2f+(n/3-1)*.23f);
            if(f==4)return new Vector3(.58f+(n%3-1)*.21f,.20f,.35f+(n/3==0?-.17f:.17f));
            if(f==5)return new Vector3(.58f+(n%3-1)*.22f,-.15f,.35f+(n/3-1)*.23f);
            if(f==6){normal=Vector3.down;return new Vector3((n%4-1.5f)*.38f,-1.02f,.15f+(n/4-1)*.48f);}
            if(f==7){normal=Vector3.down;return new Vector3((n%4-1.5f)*.35f,-.78f,.15f+(n/4-1)*.44f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.30f,-1.5f,-.85f+(n/6)*.55f);
        }
        private static Vector3 FerrisSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;float a=(90+f*60)*Mathf.Deg2Rad;
            var pivot=new Vector3(Mathf.Cos(a)*1.35f,.45f+Mathf.Sin(a)*1.35f,0);
            if(f<6)
            {
                float roof=pivot.y+(f%2==0?.02f:f==3?-.25f:-.53f),seat=roof-.34f;
                if(n<6){normal=n<3?Vector3.back:Vector3.forward;return new Vector3(pivot.x+(n%3-1)*.23f,seat,n<3?-.44f:.24f);}
                if(n<9)return new Vector3(pivot.x+(n%3-1)*.23f,roof,-.56f);
                if(f%2==1){float angle=a+(n-10)*.20f;return new Vector3(Mathf.Cos(angle)*1.35f,.45f+Mathf.Sin(angle)*1.35f,0);}
                normal=Vector3.forward;return new Vector3(pivot.x+(n%3-1)*.23f,roof,.20f);
            }
            if(f==6)
            {
                if(n==13)return new Vector3(.31f,.45f,-.30f);
                if(n<18){float angle=(90+n*20+(n==5 || n==13?10:0))*Mathf.Deg2Rad;return new Vector3(Mathf.Cos(angle)*1.35f,.45f+Mathf.Sin(angle)*1.35f,-.30f);}
                float angle2=(n-18)*60*Mathf.Deg2Rad;normal=Vector3.forward;return new Vector3(Mathf.Cos(angle2)*.42f,.70f+Mathf.Sin(angle2)*.42f,.65f);
            }
            if(f==7 || f==8){normal=Vector3.forward;return new Vector3((n%3-1)*.31f,.70f+(n/3-1)*.29f,f==7?.4f:.2f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.40f,-2.1f,(n/6-1)*.50f);
        }
    }
    internal sealed class WorkshopDuckFerrisRecipe
    {
        internal readonly string[] Names,Solution;internal readonly int[] Counts,Orders;internal readonly int[][] Colors;
        internal WorkshopDuckFerrisRecipe(bool duck)
        {
            Names=duck?WindUpDuck3DPrototypeBootstrap.Groups:FerrisWheel3DPrototypeBootstrap.Groups;
            Counts=duck?new[]{12,12,30,9,6,9,12,12,18}:new[]{12,12,12,12,12,12,24,9,9,18};
            // The two starting colors each have eight exposed screws. Their ninth matches
            // sit under native parts, requiring four carefully chosen overflow placements.
            if(duck)
            {
                Colors=new[]{new[]{3,4,0,2,1,2,1,0,1,0,0,1},new[]{3,4,3,1,1,3,3,2,4,4,2,3},new[]{1,1,2,3,1,0,4,3,2,0,0,1,3,0,2,4,4,3,4,2,2,3,1,4,3,4,3,1,2,4},new[]{2,2,0,2,2,4,0,3,3},new[]{0,0,0,1,1,1},new[]{1,1,3,2,0,2,0,0,1},new[]{1,3,4,0,1,1,4,3,0,0,1,0},new[]{2,4,0,4,0,1,2,2,0,3,1,4},new[]{4,4,4,2,4,3,2,3,0,4,2,4,3,3,3,2,4,2}};
                Orders=new[]{0,1,0,1,0,1,2,3,3,2,4,3,4,4,4,1,2,2,3,2,0,2,1,3,3,2,1,3,0,0,4,1,0,4,0,4,2,4,1,3};
                Solution=new[]{"Left Wing 2","Left Wing 4","Left Wing 6","Left Wing 7","Left Wing 8","Left Wing 9","Left Wing 10","Left Wing 11","Right Wing 3","Right Wing 4","Duck Body 13","Tail 2","Tail 6","Duck Body 22","Duck Body 27","Duck Feet 8","Left Wing 0","Left Wing 1","Left Wing 3","Left Wing 5","Duck Body 0","Right Wing 7","Right Wing 0","Right Wing 2","Right Wing 5","Right Wing 6","Right Wing 11","Right Wing 10","Duck Body 2","Duck Body 5","Right Wing 1","Right Wing 8","Duck Body 3","Duck Body 8","Right Wing 9","Duck Body 6","Duck Body 7","Duck Body 12","Duck Body 15","Duck Body 16","Duck Body 18","Duck Body 23","Duck Body 1","Duck Body 4","Duck Body 11","Duck Body 14","Duck Body 19","Duck Body 20","Duck Body 25","Duck Body 28","Duck Body 29","Tail 0","Tail 1","Duck Body 17","Duck Body 21","Duck Body 24","Tail 3","Tail 4","Tail 5","Duck Body 9","Duck Body 10","Duck Feet 3","Duck Feet 6","Duck Feet 10","Duck Feet 15","Duck Body 26","Winding Key 0","Tail 7","Tail 8","Winding Key 3","Winding Key 4","Winding Key 5","Duck Feet 5","Duck Feet 7","Duck Feet 12","Duck Feet 17","Winding Key 1","Winding Key 2","Gear Cover 0","Gear Cover 1","Gear Cover 3","Gear Cover 5","Gear Cover 2","Gear Cover 8","Gear Cover 4","Gear Cover 6","Gear Cover 7","Duck Feet 13","Duck Feet 14","Duck Feet 0","Duck Feet 1","Duck Feet 2","Duck Feet 4","Duck Feet 9","Duck Feet 11","Duck Feet 16","Clockwork 0","Clockwork 3","Clockwork 4","Clockwork 5","Clockwork 8","Clockwork 9","Clockwork 11","Clockwork 2","Clockwork 6","Clockwork 1","Clockwork 7","Clockwork 10","Belly Panel 0","Belly Panel 2","Belly Panel 4","Belly Panel 6","Belly Panel 7","Belly Panel 1","Belly Panel 3","Belly Panel 8","Belly Panel 5","Belly Panel 10","Belly Panel 9","Belly Panel 11"};
            }
            if(!duck)
            {
                Colors=new[]{new[]{4,4,2,3,0,2,4,4,3,4,1,1},new[]{0,4,4,3,3,2,2,2,4,1,1,0},new[]{3,4,2,2,2,0,2,2,3,4,1,3},new[]{2,4,4,4,2,3,3,2,4,1,1,0},new[]{4,3,4,0,3,4,3,2,3,4,0,3},new[]{3,3,2,3,3,2,4,2,3,1,1,0},new[]{0,2,4,3,3,2,1,0,2,2,1,0,1,3,2,2,2,3,4,2,3,4,3,4},new[]{1,1,0,3,1,1,1,0,0},new[]{0,1,1,1,0,0,0,0,0},new[]{0,0,0,1,1,0,1,0,1,4,2,1,0,2,0,3,1,1}};
                Orders=new[]{0,1,0,1,0,1,2,3,3,4,3,3,2,2,4,4,4,1,3,3,4,2,3,2,0,2,0,1,0,2,4,4,2,1,1,2,3,4,0,1,1,3,0,0};
                Solution=new[]{"Service Base 0","Service Base 1","Service Base 2","Service Base 3","Service Base 4","Service Base 5","Service Base 6","Service Base 7","Service Base 8","Service Base 11","Service Base 12","Service Base 14","Service Base 16","Service Base 17","Front Wheel 10","Mint Car 0","Service Base 9","Service Base 10","Service Base 13","Service Base 15","Sun Car 4","Sun Car 2","Sun Car 3","Sun Car 8","Sun Car 10","Sun Car 0","Sun Car 1","Rose Car 0","Rose Car 8","Rose Car 11","Violet Car 1","Violet Car 4","Violet Car 6","Sun Car 5","Rose Car 2","Rose Car 3","Rose Car 4","Rose Car 6","Rose Car 7","Sun Car 6","Sun Car 7","Sun Car 9","Rose Car 1","Rose Car 9","Violet Car 0","Violet Car 2","Violet Car 5","Violet Car 8","Violet Car 9","Sun Car 11","Rose Car 10","Violet Car 11","Front Wheel 3","Front Wheel 4","Front Wheel 13","Front Wheel 17","Front Wheel 20","Front Wheel 22","Mint Car 3","Front Wheel 2","Front Wheel 18","Front Wheel 21","Violet Car 7","Front Wheel 1","Front Wheel 5","Mint Car 4","Sky Car 5","Sky Car 6","Front Wheel 8","Front Wheel 9","Front Wheel 14","Rose Car 5","Violet Car 3","Violet Car 10","Front Wheel 6","Front Wheel 0","Front Wheel 7","Front Wheel 11","Front Wheel 12","Front Wheel 15","Front Wheel 16","Front Wheel 19","Front Wheel 23","Mint Car 9","Mint Car 10","Mint Car 5","Mint Car 6","Mint Car 7","Mint Car 1","Mint Car 2","Mint Car 8","Mint Car 11","Sky Car 1","Sky Car 2","Sky Car 0","Sky Car 4","Sky Car 7","Sky Car 9","Sky Car 10","Sky Car 11","Peach Car 9","Peach Car 10","Peach Car 11","Peach Car 2","Peach Car 5","Peach Car 7","Peach Car 0","Peach Car 1","Peach Car 3","Sky Car 3","Sky Car 8","Peach Car 6","Axle Cover 0","Axle Cover 1","Axle Cover 2","Axle Cover 4","Axle Cover 5","Axle Cover 6","Axle Cover 7","Axle Cover 8","Peach Car 4","Peach Car 8","Axle Cover 3","Wheel Motor 0","Wheel Motor 1","Wheel Motor 2","Wheel Motor 3","Wheel Motor 4","Wheel Motor 5","Wheel Motor 6","Wheel Motor 7","Wheel Motor 8"};
            }
        }
    }
}





