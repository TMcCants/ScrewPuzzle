using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] RocketCarouselTrays;
        private string[] RocketCarouselHints;
        private void ExpandRocketCarousel(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool rocket=BoardId==ThreeDBoardProgress.ToyRocket;var r=new WorkshopRocketCarouselRecipe(rocket);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            // Existing casing, stand and trim keep their appearance and leave with their native assembly.
            foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)
                {
                    int target=!rocket?9:child.name.StartsWith("Rocket Exhaust") || child.name=="Exhaust Dark Interior"?8:
                        child.name=="Rocket Rear Body" || child.name.StartsWith("Wind-up Key")?6:9;
                    child.SetParent(plates[target].transform,true);
                }
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=rocket?RocketSocket(f,n,out normal):CarouselSocket(toy,f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(n>=old.Length){s.transform.Find("Head").localScale/=rocket?.90f:.82f;s.transform.Find("Slot").localScale/=rocket?.90f:.82f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    // Advisory tutorial/save metadata; collider geometry alone decides availability.
                    int cover=rocket?f==1 || f==3 || f==5 || f==7?6:f==8?7:-1:
                        f==1 && n<6?0:f>=2 && f<=4 && n<3?1:f==5 && n<12?1:f==6?5:f==7?6:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            RocketCarouselTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);RocketCarouselHints=r.Solution;
            foreach(var part in plates)part.RefreshObstructions();
        }
        private static Vector3 RocketSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                if(n<3)return new Vector3((n-1)*.28f,1.48f,-.85f);
                float a=(n%6)*60*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));normal=(radial+Vector3.up*(.72f/1.05f)).normalized;return radial*(n<9?.58f:.28f)+Vector3.up*(n<9?1.5f:1.95f);
            }
            if(f==1){if(n<6)return new Vector3((n%3-1)*.32f,n<3?.38f:.72f,-.4f);normal=Vector3.forward;return new Vector3((n%3-1)*.32f,.55f,.1f);}
            if(f==2 || f==4)
            {
                float sign=f==2?-1:1;
                if(n<12){int j=n%6;normal=n<6?Vector3.back:Vector3.forward;return new Vector3(sign*new[]{.78f,.77f,1.0f,.78f,1.01f,1.25f}[j],new[]{-.45f,-.78f,-.78f,-1.12f,-1.12f,-1.12f}[j],n<6?-.9f:.4f);}
                float y=-.40f-((n-12)/2)*.37f;normal=new Vector3(sign,.567f,0).normalized;return new Vector3(sign*(.64f-y*.567f),y,n%2==0?-.42f:.08f);
            }
            if(f==3 || f==5){float x=f==3?-.42f:.42f;if(n<6)return new Vector3(x+(n%2==0?-.125f:.125f),-.69f+(n/2)*.29f,-.3f);normal=Vector3.forward;return new Vector3(x,-.70f+(n-6)*.30f,.2f);}
            if(f==6)
            {
                if(n<3)return new Vector3((n-1)*.24f,1.11f,-.65f);
                if(n<9)return new Vector3(n<6?-.60f:.60f,-.95f+(n%3)*.23f,-.65f);
                if(n<15)return new Vector3(n<12?-.48f:.48f,new[]{0f,.4f,.9f}[n%3],-.65f);
                normal=Vector3.forward;return new Vector3((n%3-1)*.45f,n==22?.05f:-.85f+((n-15)/3)*.55f,.8f);
            }
            if(f==7 || f==8)return new Vector3((n%3-1)*.34f,n<3?-1.13f:-.91f,f==7?-.25f:-.1f);
            if(n<15){normal=Vector3.down;return new Vector3((n%5-2)*.275f,-2.1f,(n/5-1)*.42f);}
            normal=n<18?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.9f,-1.76f,n<18?-.95f:.95f);
        }
        private static Vector3 CarouselSocket(Transform toy,int f,int n,out Vector3 normal)
        {
            normal=Vector3.up;
            if(f==0){float a=(n<6?n*60:30+(n-6)*120)*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));if(n>=6)normal=radial;return radial*(n<6?.34f:.6f)+Vector3.up*(n<6?1.92f:1.76f);}
            if(f==1)
            {
                float a=(n<6?n*60:n<24?(n-6)*20:(n-24)*30)*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                if(n>=24)normal=radial;else if(n>=6)normal=(Vector3.up+radial*(.77f/1.75f)).normalized;return radial*(n<6?.34f:n<24?1.25f:1.8f)+Vector3.up*(n>=24?.98f:1.9f);
            }
            if(f>=2 && f<=4)
            {
                var frame=toy.Find(WorkshopRocketCarouselRecipe.HorseGroups[f]+" Assembly/Carousel Horse Frame");Vector3 p;
                if(n<3)p=new Vector3(n==1?0:n==0?-.27f:.27f,.91f,n==1?.24f:0);
                else if(n<6){normal=frame.localRotation*(n==3?Vector3.forward:Vector3.back);p=new Vector3(new[]{-.20f,.02f,.25f}[n-3],n==5?.24f:.03f,n==3?.3f:-.3f);}
                else{normal=frame.localRotation*Vector3.back;p=new Vector3((n-7)*.27f,-.45f,-.4f);}
                return frame.localPosition+frame.localRotation*p;
            }
            if(f==5){float a=(-90+n%12*30)*Mathf.Deg2Rad;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));if(n>=12)normal=radial;return radial*(n<12?1.05f:1.6f)+Vector3.up*(n<12?-.5f:-.74f);}
            if(f==6 || f==7){float a=(n<9?n*40:30+(n-9)*120)*Mathf.Deg2Rad;return new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(n<9?(f==6?.60f:.57f):(f==6?.27f:.24f))+Vector3.up*(f==6?-.9f:-1.1f);}
            if(f==8){normal=Vector3.forward;return new Vector3((n%3-1)*.28f,n<3?-1.55f:-1.30f,1.98f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.26f,-1.9f,(n/6-1)*.48f);
        }
    }
    internal sealed class WorkshopRocketCarouselRecipe
    {
        internal static readonly string[] HorseGroups=Carousel3DPrototypeBootstrap.Groups;
        internal readonly string[] Names,Solution;internal readonly int[] Counts,Orders;internal readonly int[][] Colors;
        internal WorkshopRocketCarouselRecipe(bool rocket)
        {
            Names=rocket?ToyRocket3DPrototypeBootstrap.Groups:Carousel3DPrototypeBootstrap.Groups;
            Counts=rocket?new[]{15,9,18,9,18,9,27,6,6,21}:new[]{9,36,9,9,9,24,12,12,6,18};
            // Each starting color has eight exposed matches; native parts hide the ninth.
            // Four waiting screws open a path onward. All orders form complete triples.
            if(rocket)
            {
                Colors=new[]{new[]{0,2,1,0,0,0,0,4,1,2,1,0,3,1,1},new[]{1,0,1,1,0,0,0,0,1},new[]{4,3,3,3,2,2,1,4,4,2,4,4,4,2,0,2,4,3},new[]{1,1,0,0,1,0,0,0,0},new[]{3,2,4,4,3,3,3,3,4,2,1,4,2,3,4,3,2,4},new[]{1,1,1,1,0,0,0,0,1},new[]{3,0,0,3,1,4,4,0,1,3,4,2,2,2,4,2,2,4,2,3,4,2,3,3,4,3,2},new[]{1,1,1,0,0,1},new[]{1,4,0,0,1,0},new[]{3,3,4,3,2,4,3,2,2,4,3,2,3,2,3,3,2,4,2,4,2}};
                Orders=new[]{0,1,0,1,0,1,2,3,3,2,2,3,4,4,2,3,3,4,4,3,4,2,0,2,4,3,1,0,1,2,4,1,2,4,1,0,1,0,3,0,2,0,1,0,4,3};
                Solution=new[]{"Nose Cone 0","Nose Cone 2","Nose Cone 3","Nose Cone 4","Nose Cone 5","Nose Cone 6","Nose Cone 8","Nose Cone 10","Nose Cone 11","Nose Cone 13","Nose Cone 14","Left Fin 6","Left Fin 14","Right Fin 10","Front Shell 2","Front Shell 8","Nose Cone 1","Nose Cone 7","Nose Cone 9","Nose Cone 12","Front Shell 1","Left Fin 4","Left Fin 1","Left Fin 2","Left Fin 3","Left Fin 17","Right Fin 0","Left Fin 5","Left Fin 9","Left Fin 13","Left Fin 15","Right Fin 1","Right Fin 9","Right Fin 4","Right Fin 5","Right Fin 6","Left Fin 0","Left Fin 7","Left Fin 8","Left Fin 10","Left Fin 11","Right Fin 12","Right Fin 16","Front Shell 11","Right Fin 7","Right Fin 13","Right Fin 15","Front Shell 0","Front Shell 3","Front Shell 9","Left Fin 12","Left Fin 16","Right Fin 2","Right Fin 3","Right Fin 8","Right Fin 11","Front Shell 4","Right Fin 14","Right Fin 17","Front Shell 5","Front Shell 12","Front Shell 13","Front Shell 15","Front Shell 7","Front Shell 19","Front Shell 22","Front Shell 23","Front Shell 16","Front Shell 18","Front Shell 21","Front Shell 6","Front Shell 10","Front Shell 14","Front Shell 25","Service Base 0","Service Base 1","Front Shell 17","Front Shell 20","Front Shell 24","Front Shell 26","Cockpit 0","Cockpit 1","Cockpit 2","Cockpit 3","Cockpit 4","Cockpit 5","Cockpit 6","Cockpit 7","Cockpit 8","Left Fuel Cell 0","Left Fuel Cell 1","Left Fuel Cell 4","Right Fuel Cell 0","Right Fuel Cell 1","Service Base 4","Service Base 7","Service Base 8","Service Base 2","Service Base 5","Service Base 9","Right Fuel Cell 2","Right Fuel Cell 3","Right Fuel Cell 8","Left Fuel Cell 2","Left Fuel Cell 3","Left Fuel Cell 5","Engine Cover 0","Engine Cover 1","Engine Cover 2","Left Fuel Cell 6","Left Fuel Cell 7","Left Fuel Cell 8","Service Base 3","Service Base 6","Service Base 10","Right Fuel Cell 4","Right Fuel Cell 5","Right Fuel Cell 6","Service Base 11","Service Base 13","Service Base 16","Right Fuel Cell 7","Engine Cover 3","Engine Cover 4","Engine Cover 5","Engine Core 0","Engine Core 4","Engine Core 2","Engine Core 3","Engine Core 5","Engine Core 1","Service Base 17","Service Base 18","Service Base 19","Service Base 12","Service Base 14","Service Base 15","Service Base 20"};
            }
            else
            {
                Colors=new[]{new[]{3,1,1,0,0,1,2,4,2},new[]{0,1,2,3,4,2,4,2,4,2,4,3,3,2,4,3,1,3,4,4,4,3,1,2,2,2,0,3,0,3,4,3,0,4,3,3},new[]{0,4,1,4,1,2,4,1,2},new[]{1,2,1,2,0,1,2,0,2},new[]{0,0,0,2,1,3,4,0,2},new[]{0,0,0,4,1,0,3,3,0,3,1,1,2,3,4,3,0,2,4,2,3,2,2,2},new[]{0,1,1,0,1,1,1,0,1,0,1,0},new[]{1,1,2,4,0,0,1,0,1,2,1,0},new[]{3,4,4,2,2,3},new[]{0,4,3,4,3,0,3,4,4,2,3,4,2,4,3,1,1,3}};
                Orders=new[]{0,1,0,1,0,1,2,3,2,3,3,2,4,2,2,4,2,4,2,4,3,3,4,3,1,0,1,1,4,4,0,3,3,4,4,0,3,2,2,0,0,1,0,2,1,0,1,1};
                Solution=new[]{"Canopy Crown 1","Canopy Crown 2","Canopy Crown 3","Canopy Crown 4","Canopy Crown 5","Service Base 0","Service Base 5","Service Base 15","Service Base 16","Canopy Roof 16","Canopy Roof 26","Canopy Roof 28","Canopy Roof 32","Canopy Roof 22","Mint Horse 5","Turntable 16","Canopy Crown 0","Canopy Crown 6","Canopy Crown 7","Canopy Crown 8","Canopy Roof 0","Service Base 9","Service Base 2","Service Base 4","Service Base 12","Canopy Roof 1","Service Base 6","Service Base 10","Service Base 14","Service Base 17","Canopy Roof 2","Canopy Roof 3","Canopy Roof 5","Canopy Roof 7","Canopy Roof 9","Canopy Roof 11","Service Base 1","Service Base 3","Canopy Roof 13","Canopy Roof 23","Canopy Roof 24","Canopy Roof 25","Coral Horse 5","Coral Horse 8","Service Base 7","Service Base 8","Service Base 11","Mint Horse 3","Mint Horse 6","Mint Horse 8","Service Base 13","Canopy Roof 4","Canopy Roof 6","Golden Horse 3","Golden Horse 8","Turntable 12","Canopy Roof 8","Canopy Roof 10","Canopy Roof 14","Canopy Roof 12","Canopy Roof 15","Canopy Roof 17","Canopy Roof 21","Canopy Roof 27","Canopy Roof 29","Canopy Roof 18","Canopy Roof 19","Canopy Roof 20","Canopy Roof 31","Canopy Roof 34","Canopy Roof 35","Coral Horse 4","Coral Horse 7","Golden Horse 4","Mint Horse 4","Mint Horse 7","Golden Horse 7","Turntable 17","Canopy Roof 30","Canopy Roof 33","Coral Horse 2","Mint Horse 0","Mint Horse 2","Coral Horse 1","Coral Horse 3","Coral Horse 6","Golden Horse 6","Coral Horse 0","Golden Horse 0","Golden Horse 1","Golden Horse 5","Turntable 6","Turntable 7","Turntable 9","Turntable 10","Turntable 11","Turntable 13","Turntable 15","Turntable 3","Turntable 14","Turntable 18","Winding Key 1","Winding Key 2","Mint Horse 1","Turntable 4","Golden Horse 2","Turntable 0","Turntable 1","Turntable 20","Winding Key 0","Winding Key 5","Turntable 19","Turntable 21","Turntable 22","Turntable 23","Winding Key 3","Turntable 2","Turntable 5","Turntable 8","Music Cover 0","Music Cover 3","Music Cover 7","Music Cover 1","Music Cover 2","Music Cover 4","Music Cover 9","Music Cover 11","Music Cover 5","Music Cover 6","Music Cover 8","Music Cover 10","Clockwork Drum 3","Clockwork Drum 2","Clockwork Drum 4","Clockwork Drum 5","Clockwork Drum 7","Clockwork Drum 9","Clockwork Drum 11","Clockwork Drum 0","Clockwork Drum 1","Clockwork Drum 6","Clockwork Drum 8","Clockwork Drum 10","Winding Key 4"};
            }
        }
    }
}


