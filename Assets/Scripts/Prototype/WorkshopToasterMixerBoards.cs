using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] ToasterMixerTrays;
        private string[] ToasterMixerHints;
        private void ExpandToasterMixer(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool toaster=BoardId==ThreeDBoardProgress.Toaster;var r=new WorkshopToasterMixerRecipe(toaster);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            // Preserve the existing casing and trim; its native base assembly removes it at completion.
            foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)child.SetParent(plates[toaster?7:8].transform,true);
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=toaster?ToasterSocket(f,n,out normal):MixerSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(!toaster && n>=old.Length){s.transform.Find("Head").localScale/=.92f;s.transform.Find("Slot").localScale/=.92f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    // Tutorial/save descriptions only. Actual colliders determine whether a screw can move.
                    int cover=toaster?f==2?1:f==4?3:f==3 && n>=24?5:f==5 && n<3?1:f==6?5:-1:
                        f==1 && n<6?0:f==3 && n>=8?2:f==4?2:f==5 && n>=6?0:f==6?2:f==7 && n<9?1:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            ToasterMixerTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);ToasterMixerHints=r.Solution;
            foreach(var part in plates)part.RefreshObstructions();
        }
        private static Vector3 ToasterSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0){if(n<3)return new Vector3(.78f+n*.24f,.64f,-1.05f);if(n<6)return new Vector3(.73f+(n-3)*.22f,.35f,-1.08f);normal=Vector3.up;return new Vector3(.78f+(n-6)*.24f,.85f,-.87f);}
            if(f==1 || f==3)
            {
                normal=f==1?Vector3.back:Vector3.forward;
                if(n>=24)return new Vector3((n-25)*.9f,f==1?-.83f:.82f,f==1?-.9f:.9f);
                float x=(n%6-2.5f)*.44f,y=-.66f+(n/6)*.43f;
                if(f==1 && n==7)x=-.88f;if(f==1 && n==13){x=-.88f;y=.43f;}
                return new Vector3(x,y,f==1?-.9f:.9f);
            }
            if(f==2 || f==4){normal=f==2?Vector3.back:Vector3.forward;return new Vector3((n%6-2.5f)*.4f,new[]{-.35f,.075f,.40f}[n/6],f==2?-.5f:.5f);}
            if(f==5)
            {
                if(n<3)return new Vector3((n-1)*.95f,.70f,-.65f);
                if(n<12){normal=Vector3.up;return new Vector3((n%3-1),1.2f,((n-3)/3-1)*.70f);}
                if(n<15){normal=Vector3.forward;return new Vector3((n%3-1),.75f,1.05f);}
                normal=Vector3.left;return new Vector3(-1.7f,.99f,(n-16)*.50f);
            }
            if(f==6){if(n<6){normal=Vector3.up;return new Vector3((n-2.5f)*.24f,.75f,0);}normal=Vector3.down;return new Vector3((n%3-1)*.80f,-.65f,((n-6)/3-1)*.35f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.36f,-1.3f,(n/6-1)*.4f);
        }
        private static Vector3 MixerSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                float a=new[]{45f,75f,105f,135f,225f,255f,285f,315f}[n%8]*Mathf.Deg2Rad;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));normal=(radial-Vector3.up*(.09f/1.03f)).normalized;
                return new Vector3(0,-.75f+(n/8)*.31f,-.60f)+radial*.50f;
            }
            if(f==1){if(n<6)return new Vector3((n%3-1)*.28f,n<3?-.70f:-.28f,-.65f);normal=n<9?Vector3.left:Vector3.right;return new Vector3(n<9?-.65f:.65f,-.80f+(n%3)*.30f,-.56f);}
            if(f==2)
            {
                if(n<12)return new Vector3((n%4-1.5f)*.32f,.90f+(n/4)*.30f,-.65f);
                if(n<18){normal=Vector3.up;return new Vector3((n%3-1)*.45f,1.85f,n<15?-.20f:.40f);}
                if(n<24){normal=Vector3.forward;return new Vector3((n%3-1)*.45f,n<21?1.39f:1.64f,.85f);}
                normal=n<27?Vector3.left:Vector3.right;return new Vector3(n<27?-.85f:.85f,.95f+(n%3)*.30f,-.20f);
            }
            if(f==3 || f==4){normal=f==3?Vector3.forward:Vector3.back;return new Vector3((n%4-1.5f)*(f==3?.30f:.266f),(f==3?.90f:.95f)+(n/4)*.30f,f==3?.75f:-.3f);}
            if(f==5){if(n<3)return new Vector3((n-1)*.24f,1.58f,-1.05f);normal=Vector3.up;return new Vector3((n%3-1)*.24f,1.8f,-.73f);}
            if(f==6){if(n<3)return new Vector3((n-1)*.22f,.65f,-.76f);normal=Vector3.up;float a=(n-3)*120*Mathf.Deg2Rad;return new Vector3(Mathf.Cos(a)*.24f,.95f,-.30f+Mathf.Sin(a)*.24f);}
            if(f==7){if(n<9){normal=Vector3.up;return new Vector3((n%3-1)*.42f,-1.0f,-.95f+(n/3)*.30f);}normal=n<12?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.40f,-1.17f,n<12?-1.3f:.05f);}
            if(n<16){normal=Vector3.down;return new Vector3((n%4-1.5f)*.34f,-1.85f,(n/4-1.5f)*.34f);}
            if(n>=24)return new Vector3((n-25)*.60f,-1.40f,-1.1f);
            normal=Vector3.forward;return new Vector3(n%2==0?-.13f:.13f,-.80f+((n-16)/2)*.50f,1.05f);
        }
    }
    internal sealed class WorkshopToasterMixerRecipe
    {
        internal readonly string[] Names,Solution;internal readonly int[] Counts,Orders;internal readonly int[][] Colors;
        internal WorkshopToasterMixerRecipe(bool toaster)
        {
            Names=toaster?Toaster3DPrototypeBootstrap.Groups:MilkshakeMixer3DPrototypeBootstrap.Groups;
            Counts=toaster?new[]{9,27,18,27,18,18,15,18}:new[]{24,12,30,12,12,6,6,15,27};
            // Real parts hide each starting color's ninth match. Four waiting screws open
            // the lever or speed-switch branch; every color balances with complete trays.
            if(toaster)
            {
                Colors=new[]{new[]{0,0,1,1,2,1,4,3,2},new[]{2,2,2,4,4,1,4,4,3,2,2,3,4,3,4,0,1,4,4,4,2,3,0,1,0,2,4},new[]{1,2,0,0,1,3,0,4,1,2,1,0,3,1,3,3,4,1},new[]{2,3,2,3,0,3,3,0,3,3,2,3,2,4,4,4,1,3,1,0,0,1,1,2,0,1,0},new[]{0,2,0,1,1,2,2,1,1,0,3,0,0,0,1,0,3,4},new[]{0,3,0,2,3,1,1,2,4,4,4,2,4,2,4,3,2,2},new[]{1,1,1,3,1,3,3,0,0,2,1,1,0,0,3},new[]{3,2,2,2,4,4,4,3,4,0,4,0,4,3,3,4,2,4}};
                Orders=new[]{0,1,0,1,0,1,2,3,4,2,4,2,4,4,2,2,3,3,0,3,0,2,4,1,0,2,2,2,3,1,3,4,4,4,4,2,3,3,1,4,0,3,0,1,3,0,1,1,0,1};
                Solution=new[]{"Lever Handle 0","Lever Handle 1","Lever Handle 2","Lever Handle 3","Lever Handle 5","Front Shell 15","Front Shell 5","Front Shell 16","Front Shell 24","Chrome Top 5","Rear Shell 4","Rear Shell 7","Crumb Tray 9","Chrome Top 6","Rear Shell 16","Crumb Tray 11","Lever Handle 4","Lever Handle 6","Lever Handle 7","Lever Handle 8","Front Shell 22","Front Shell 0","Front Shell 8","Front Shell 11","Front Shell 3","Front Shell 4","Front Shell 1","Front Shell 2","Front Shell 9","Front Shell 6","Front Shell 7","Front Shell 12","Front Shell 10","Front Shell 20","Front Shell 23","Front Shell 14","Front Shell 17","Front Shell 18","Front Shell 19","Front Shell 25","Front Shell 26","Chrome Top 3","Chrome Top 7","Chrome Top 8","Chrome Top 11","Chrome Top 13","Chrome Top 16","Front Shell 13","Front Shell 21","Chrome Top 1","Chrome Top 4","Chrome Top 15","Chrome Top 17","Chrome Top 0","Chrome Top 2","Rear Shell 1","Rear Shell 3","Rear Shell 5","Rear Shell 6","Front Heater 2","Front Heater 3","Front Heater 6","Rear Shell 0","Rear Shell 2","Rear Shell 10","Chrome Top 9","Chrome Top 10","Chrome Top 12","Front Heater 0","Front Heater 4","Front Heater 8","Front Heater 11","Chrome Top 14","Rear Shell 19","Rear Shell 20","Rear Shell 12","Rear Shell 23","Rear Shell 24","Front Heater 1","Front Heater 9","Crumb Tray 1","Crumb Tray 2","Rear Shell 8","Rear Shell 9","Rear Shell 11","Rear Shell 18","Rear Shell 21","Rear Shell 22","Rear Shell 17","Front Heater 5","Front Heater 12","Rear Shell 13","Rear Shell 14","Rear Shell 15","Front Heater 7","Front Heater 16","Crumb Tray 3","Crumb Tray 4","Crumb Tray 5","Crumb Tray 6","Crumb Tray 8","Crumb Tray 10","Crumb Tray 12","Crumb Tray 16","Rear Shell 25","Rear Shell 26","Rear Heater 1","Rear Heater 5","Front Heater 14","Front Heater 15","Rear Heater 6","Rear Heater 10","Rear Heater 16","Crumb Tray 0","Crumb Tray 7","Front Heater 10","Front Heater 13","Rear Heater 17","Crumb Tray 15","Crumb Tray 17","Rear Heater 0","Rear Heater 2","Crumb Tray 13","Crumb Tray 14","Spring Carriage 3","Rear Heater 9","Rear Heater 11","Rear Heater 12","Front Heater 17","Rear Heater 3","Rear Heater 4","Spring Carriage 5","Spring Carriage 6","Spring Carriage 9","Rear Heater 13","Rear Heater 15","Spring Carriage 7","Rear Heater 7","Rear Heater 8","Rear Heater 14","Spring Carriage 0","Spring Carriage 1","Spring Carriage 2","Spring Carriage 8","Spring Carriage 12","Spring Carriage 13","Spring Carriage 4","Spring Carriage 10","Spring Carriage 11","Spring Carriage 14"};
            }
            else
            {
                Colors=new[]{new[]{4,2,4,4,1,3,2,2,3,1,4,1,2,1,2,3,4,4,3,3,2,3,3,3},new[]{1,1,0,1,0,0,0,3,3,3,3,3},new[]{3,4,2,2,4,3,2,0,4,1,0,4,2,0,2,3,3,2,4,2,1,2,4,4,4,2,2,4,3,0},new[]{4,0,1,2,3,4,2,3,1,4,2,0},new[]{0,0,0,1,1,1,1,0,0,0,1,0},new[]{2,1,2,4,0,3},new[]{1,0,0,1,0,2},new[]{3,0,4,0,1,1,1,1,1,0,4,4,4,1,4},new[]{2,4,3,1,3,2,4,1,2,2,0,2,4,4,3,0,3,4,3,0,2,4,3,3,2,2,3}};
                Orders=new[]{0,1,0,1,0,1,2,3,4,4,2,3,3,2,3,2,0,3,0,4,4,2,2,4,0,4,0,1,3,1,4,2,2,0,2,4,3,4,3,3,3,4,2,1,1,1,1,0};
                Solution=new[]{"Speed Switch 1","Speed Switch 4","Front Motor Shell 13","Front Motor Shell 20","Front Motor Shell 29","Mixing Cup 4","Mixing Cup 9","Mixing Cup 11","Mixing Cup 13","Service Base 10","Service Base 15","Service Base 19","Service Base 3","Service Base 7","Cup Cradle 6","Drip Tray 9","Speed Switch 0","Speed Switch 2","Speed Switch 3","Speed Switch 5","Front Motor Shell 7","Front Motor Shell 2","Front Motor Shell 0","Front Motor Shell 5","Front Motor Shell 1","Front Motor Shell 4","Front Motor Shell 8","Front Motor Shell 9","Front Motor Shell 3","Front Motor Shell 6","Front Motor Shell 11","Front Motor Shell 12","Front Motor Shell 15","Front Motor Shell 16","Front Motor Shell 18","Front Motor Shell 28","Front Motor Shell 14","Front Motor Shell 17","Front Motor Shell 19","Mixing Cup 5","Mixing Cup 8","Mixing Cup 15","Front Motor Shell 21","Front Motor Shell 25","Front Motor Shell 26","Front Motor Shell 10","Mixing Cup 18","Mixing Cup 19","Mixing Cup 21","Mixing Cup 22","Mixing Cup 23","Service Base 2","Front Motor Shell 22","Front Motor Shell 23","Front Motor Shell 24","Front Motor Shell 27","Rear Motor Cover 11","Motor Rotor 0","Mixing Cup 0","Mixing Cup 2","Mixing Cup 1","Mixing Cup 6","Mixing Cup 7","Mixing Cup 12","Mixing Cup 14","Mixing Cup 20","Mixing Cup 3","Mixing Cup 10","Mixing Cup 16","Motor Rotor 1","Motor Rotor 2","Motor Rotor 7","Mixing Cup 17","Service Base 1","Service Base 6","Motor Rotor 8","Motor Rotor 9","Motor Rotor 11","Rear Motor Cover 8","Motor Rotor 3","Motor Rotor 4","Service Base 4","Service Base 14","Service Base 16","Motor Rotor 5","Motor Rotor 6","Motor Rotor 10","Service Base 12","Service Base 13","Service Base 17","Service Base 0","Service Base 5","Service Base 8","Service Base 9","Service Base 11","Service Base 20","Drive Shaft 1","Drive Shaft 2","Drive Shaft 4","Service Base 24","Service Base 25","Rear Motor Cover 3","Service Base 21","Rear Motor Cover 0","Rear Motor Cover 5","Service Base 18","Service Base 22","Service Base 23","Rear Motor Cover 9","Cup Cradle 2","Cup Cradle 5","Drip Tray 1","Service Base 26","Rear Motor Cover 4","Rear Motor Cover 7","Cup Cradle 7","Cup Cradle 8","Cup Cradle 9","Cup Cradle 10","Cup Cradle 11","Drip Tray 0","Drip Tray 2","Drip Tray 10","Rear Motor Cover 6","Rear Motor Cover 10","Drive Shaft 5","Rear Motor Cover 2","Drive Shaft 0","Drive Shaft 3","Cup Cradle 0","Cup Cradle 1","Cup Cradle 3","Drip Tray 11","Drip Tray 12","Drip Tray 13","Drip Tray 14","Rear Motor Cover 1","Cup Cradle 4","Drip Tray 4","Drip Tray 5","Drip Tray 3","Drip Tray 6","Drip Tray 7","Drip Tray 8"};
            }
        }
    }
}


