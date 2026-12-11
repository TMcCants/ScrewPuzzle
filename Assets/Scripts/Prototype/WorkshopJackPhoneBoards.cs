using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] JackPhoneTrays;
        private string[] JackPhoneHints;
        private void ExpandJackPhone(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool jack=BoardId==ThreeDBoardProgress.JackInTheBox;var recipe=new WorkshopJackPhoneRecipe(jack);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            if(jack)
                foreach(var item in toy.GetComponentsInChildren<Transform>())
                    if(item.name=="Box Corner" || item.name=="Upper Front Rim" || item.name=="Upper Rear Rim")item.SetParent(plates[7].transform,true);
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[recipe.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;Vector3 pos=jack?JackSocket(toy,f,n,out normal):PhoneSocket(f,n,out normal);
                    pos=SeatOnPart(toy,plates[f],pos,normal);int color=recipe.Colors[f][n];
                    var screw=n<old.Length?old[n]:Screw(recipe.Names[f]+" "+n,toy,pos,normal,colors[color],dark);
                    if(jack && n>=old.Length){screw.transform.Find("Head").localScale/=.85f;screw.transform.Find("Slot").localScale/=.85f;}
                    screw.transform.localPosition=pos;screw.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);screw.Recolor((ScrewColorId)color,colors[color]);
                    // Wide, thin tap faces stay forgiving without bulging into neighboring toy parts.
                    var head=screw.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    int cover=jack?f==2 && n<6?0:f==3 && n<6?1:f==4?2:f==5 && n<6?4:f==5 && n>=9?0:f==6?3:-1:
                        f==1 && n<6?0:f==2 || f==3?1:f==4 && n>=9?n<12?2:3:f==5 && n>=24?4:f==6?5:f==7?8:-1;
                    screw.Initialize((ScrewColorId)color,cover<0?null:plates[cover]);group[n]=screw;if(n>=old.Length)screws.Add(screw);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            JackPhoneTrays=System.Array.ConvertAll(recipe.Orders,c=>(ScrewColorId)c);JackPhoneHints=recipe.Solution;
            foreach(var part in plates)part.RefreshObstructions();
        }
        private static Vector3 JackSocket(Transform toy,int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                if(n<10)
                {
                    var lid=toy.Find("Front Brace Assembly/Open Star Lid");bool front=n<4;int i=front?n:n-4;
                    float y=front?i<2?.23f:.57f:(i/2-1)*.42f;normal=lid.localRotation*(front?Vector3.back:Vector3.forward);
                    return lid.localPosition+lid.localRotation*new Vector3(i%2==0?-.85f:.85f,y,front?-.12f:.12f);
                }
                return new Vector3((n-12.5f)*.34f,.55f,-1.40f);
            }
            if(f==1){normal=Vector3.right;return new Vector3(1.40f,-.83f+n*.27f,0);}
            if(f==2)return n<6?new Vector3((n-2.5f)*.34f,.55f,-1.22f):new Vector3((n%4-1.5f)*.55f,.20f-((n-6)/4)*.44f,-1.22f);
            if(f==3)
            {
                if(n<6){normal=Vector3.right;return new Vector3(1.22f,-.83f+n*.27f,0);}
                if(n<12){normal=Vector3.right;return new Vector3(1.22f,.34f-((n-6)/2)*.56f,n%2==0?-.65f:.65f);}
                if(n<24){normal=Vector3.left;return new Vector3(-1.22f,.40f-((n-12)/3)*.40f,((n-12)%3-1)*.68f);}
                normal=Vector3.forward;return new Vector3(((n-24)%4-1.5f)*.55f,.34f-((n-24)/4)*.56f,1.22f);
            }
            if(f==4)return n<4?new Vector3(n%2==0?-.74f:.74f,n<2?-.60f:.35f,-.78f):new Vector3(0,n==4?-.58f:.18f,-.78f);
            if(f==5)
            {
                if(n<6)return new Vector3((n%3-1)*.38f,n<3?-.63f:-.12f,-.60f);
                normal=n<9?Vector3.back:Vector3.forward;int j=n%3;return new Vector3((j-1)*.22f,j==1?.78f:.96f,n<9?-.38f:.38f);
            }
            if(f==6){normal=Vector3.forward;return new Vector3((n%4-1.5f)*.46f,.10f-(n/4)*.45f,.80f);}
            if(n<9){normal=Vector3.down;return new Vector3((n%3-1)*.85f,-1.60f,(n/3-1)*.75f);}
            if(n<15){normal=n<12?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.85f,-1.29f,n<12?-1.25f:1.25f);}
            normal=n==15?Vector3.left:Vector3.right;return new Vector3(n==15?-1.35f:1.35f,-1.29f,0);
        }
        private static Vector3 PhoneSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.up;
            if(f==0)
            {
                if(n<6)return new Vector3((n-2.5f)*.26f,1.55f,.25f);
                normal=n<9?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.52f,1.27f,n<9?-.05f:.55f);
            }
            if(f==1)
            {
                if(n<6)return new Vector3((n%3-1)*.50f,.96f,n<3?.08f:.42f);
                normal=Vector3.forward;return new Vector3((n-7)*.50f,.78f,.60f);
            }
            if(f==2 || f==3)
            {
                float sign=f==2?-1:1;
                if(n<3){normal=sign*Vector3.right;return new Vector3(sign*1.80f,n==1?.99f:.75f,-.05f+n*.30f);}
                normal=n<6?Vector3.back:Vector3.forward;int j=n%3;return new Vector3(sign*1.34f+(j-1)*.16f,j==1?1.00f:.72f,n<6?-.25f:.75f);
            }
            var dialNormal=new Vector3(0,.60f,-.80f);var dialUp=new Vector3(0,.80f,.60f);var center=new Vector3(0,-.05f,-.66f);
            if(f==4)
            {
                if(n<9){normal=dialNormal;float a=n*40*Mathf.Deg2Rad;return center+(Vector3.right*Mathf.Cos(a)+dialUp*Mathf.Sin(a))*.97f+normal*.20f;}
                return new Vector3(n<12?-1.23f:1.23f,.50f,-.08f+(n%3)*.34f);
            }
            if(f==5)
            {
                if(n<12){normal=Vector3.forward;return new Vector3((n%4-1.5f)*.80f,-.12f-(n/4)*.31f,1.15f);}
                if(n<24){normal=n<18?Vector3.left:Vector3.right;return new Vector3(n<18?-1.80f:1.80f,n%6<3?-.30f:-.74f,(n%3-1)*.80f);}
                normal=dialNormal;return center-dialNormal*.23f-dialUp*.15f+Vector3.right*((n%3-1)*1.36f)+dialUp*(n<27?.55f:-.55f);
            }
            if(f==6)
            {
                if(n<6){float a=(90+n%3*120)*Mathf.Deg2Rad;return new Vector3((n<3?-.61f:.61f)+Mathf.Cos(a)*.25f,-.02f,.28f+Mathf.Sin(a)*.25f);}
                normal=n<9?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.85f,-.79f,n<9?-.43f:.85f);
            }
            if(f==7)return new Vector3((n%4-1.5f)*.56f,-1.15f,-.08f+(n/4)*.38f);
            normal=Vector3.down;
            if(n<12)return new Vector3((n%6-2.5f)*.54f,-1.50f,n<6?-1.12f:1.10f);
            return new Vector3(n<15?-1.55f:1.55f,-1.50f,(n%3-1)*.70f);
        }
    }
    internal sealed class WorkshopJackPhoneRecipe
    {
        internal readonly string[] Names,Solution;
        internal readonly int[] Counts,Orders;
        internal readonly int[][] Colors;
        internal WorkshopJackPhoneRecipe(bool jack)
        {
            Names=jack?JackInTheBox3DPrototypeBootstrap.Groups:Telephone3DPrototypeBootstrap.Groups;
            Counts=jack?new[]{16,6,18,36,6,12,12,17}:new[]{12,9,9,9,15,30,12,12,18};
            if(jack)
            {
                Colors=new[]{new[]{2,0,0,0,1,0,0,1,3,1,1,2,1,4,0,1},new[]{4,4,2,2,4,2},new[]{0,1,2,3,4,2,2,2,2,2,2,3,4,3,3,3,2,3},new[]{0,0,1,0,1,1,0,2,4,3,2,1,3,3,4,2,3,4,4,3,2,3,4,4,2,4,3,4,2,4,4,2,3,4,2,3},new[]{0,1,0,0,1,1},new[]{0,1,0,0,1,0,3,2,3,0,0,0},new[]{0,1,1,0,1,1,1,0,1,1,0,0},new[]{0,4,2,3,4,3,4,4,4,3,2,3,4,4,3,3,1}};
                Orders=new[]{0,1,0,1,0,1,2,3,2,4,0,2,2,4,0,3,4,1,0,2,1,2,3,4,3,3,4,4,2,0,1,2,3,0,3,4,1,1,4,3,0};
                Solution=new[]{"Front Brace 1","Front Brace 2","Front Brace 3","Front Brace 4","Front Brace 5","Front Brace 6","Front Brace 7","Front Brace 9","Front Brace 10","Front Brace 12","Front Brace 14","Front Brace 15","Side Panel 6","Side Panel 11","Base 0","Base 16","Front Brace 0","Front Brace 8","Front Brace 11","Front Brace 13","Front Panel 0","Front Panel 1","Front Panel 2","Front Panel 3","Front Panel 5","Front Panel 6","Front Panel 7","Front Panel 4","Front Panel 11","Front Panel 12","Front Panel 8","Front Panel 9","Front Panel 10","Front Panel 16","Jack Spring 9","Jack Spring 11","Side Brace 2","Side Brace 3","Side Brace 0","Side Brace 1","Side Brace 4","Front Panel 13","Front Panel 14","Front Panel 15","Front Panel 17","Spring Cage 0","Spring Cage 2","Spring Cage 3","Jack Spring 0","Spring Cage 1","Spring Cage 4","Spring Cage 5","Jack Spring 2","Jack Spring 3","Jack Spring 5","Side Brace 5","Side Panel 7","Side Panel 8","Side Panel 10","Jack Spring 1","Jack Spring 4","Side Panel 2","Side Panel 14","Side Panel 15","Side Panel 17","Jack Spring 6","Jack Spring 8","Side Panel 18","Side Panel 20","Side Panel 22","Side Panel 23","Side Panel 9","Side Panel 12","Side Panel 13","Side Panel 16","Side Panel 19","Side Panel 21","Side Panel 24","Side Panel 25","Side Panel 27","Side Panel 29","Side Panel 28","Side Panel 30","Side Panel 31","Side Panel 33","Side Panel 34","Side Panel 0","Side Panel 1","Side Panel 3","Side Panel 4","Side Panel 5","Base 1","Base 2","Base 10","Side Panel 26","Side Panel 32","Side Panel 35","Gearbox 1","Gearbox 0","Gearbox 3","Gearbox 7","Base 3","Base 5","Base 9","Base 4","Base 6","Base 7","Gearbox 2","Gearbox 4","Gearbox 5","Gearbox 6","Gearbox 8","Gearbox 9","Base 8","Base 12","Base 13","Base 11","Base 14","Base 15","Jack Spring 7","Jack Spring 10","Gearbox 10","Gearbox 11"};
            }
            else
            {
                Colors=new[]{new[]{0,0,2,1,4,0,1,2,1,0,1,3},new[]{0,1,2,3,4,2,2,3,4},new[]{0,2,2,3,2,3,3,4,4},new[]{0,4,0,4,4,4,3,4,3},new[]{3,4,4,2,3,2,3,4,4,0,0,1,0,0,1},new[]{0,3,4,1,2,4,0,2,4,1,2,2,3,4,2,2,4,4,2,4,1,3,3,1,2,0,2,2,1,3},new[]{1,1,1,1,1,0,0,0,1,0,0,1},new[]{1,1,1,0,0,1,0,3,0,1,0,1},new[]{0,2,3,4,4,1,0,3,2,3,3,1,2,3,3,2,4,3}};
                Orders=new[]{0,1,0,1,0,1,2,3,3,3,3,4,0,3,4,2,1,2,2,4,4,4,2,2,2,1,4,3,0,0,2,4,0,1,3,0,4,3,1,0,1,1};
                Solution=new[]{"Handset Strap 0","Handset Strap 1","Handset Strap 3","Handset Strap 5","Handset Strap 6","Handset Strap 8","Handset Strap 9","Handset Strap 10","Bell Cover 0","Bell Cover 3","Bell Cover 6","Bell Cover 9","Phone Base 0","Phone Base 5","Phone Base 6","Phone Base 11","Handset Strap 2","Handset Strap 4","Handset Strap 7","Handset Strap 11","Cradle Latch 0","Cradle Latch 1","Cradle Latch 2","Cradle Latch 3","Cradle Latch 7","Earpiece 3","Earpiece 5","Earpiece 6","Mouthpiece 6","Mouthpiece 8","Rotary Dial 0","Rotary Dial 4","Cradle Latch 4","Cradle Latch 8","Rotary Dial 6","Bell Cover 1","Bell Cover 12","Bell Cover 21","Bell Cover 22","Earpiece 7","Earpiece 8","Mouthpiece 1","Cradle Latch 5","Cradle Latch 6","Earpiece 0","Earpiece 1","Mouthpiece 0","Mouthpiece 2","Earpiece 2","Earpiece 4","Rotary Dial 3","Rotary Dial 5","Rotary Dial 11","Bell Cover 4","Bell Cover 7","Mouthpiece 3","Mouthpiece 4","Mouthpiece 5","Mouthpiece 7","Rotary Dial 1","Rotary Dial 2","Rotary Dial 7","Rotary Dial 8","Rotary Dial 14","Bell Cover 2","Bell Cover 10","Bell Cover 11","Bell Cover 14","Bell Cover 15","Bell Cover 18","Bell Cover 20","Bell Cover 24","Bell Cover 23","Bell Cover 26","Bell Cover 27","Phone Base 1","Bell Cover 5","Bell Cover 8","Bell Cover 13","Bell Cover 29","Phone Base 2","Phone Base 7","Rotary Dial 9","Rotary Dial 10","Rotary Dial 12","Rotary Dial 13","Bell Cover 25","Bell Cover 28","Bell Cover 16","Bell Cover 17","Bell Cover 19","Bells 0","Bells 5","Bells 6","Bells 7","Bells 9","Bells 1","Bells 2","Bells 3","Phone Base 8","Phone Base 9","Phone Base 10","Phone Base 12","Phone Base 13","Bells 10","Phone Base 15","Phone Base 3","Phone Base 4","Phone Base 16","Phone Base 14","Phone Base 17","Bells 4","Bells 8","Bells 11","Gearbox 3","Gearbox 4","Gearbox 6","Gearbox 7","Gearbox 0","Gearbox 1","Gearbox 2","Gearbox 5","Gearbox 8","Gearbox 9","Gearbox 10","Gearbox 11"};
            }
        }
    }
}
