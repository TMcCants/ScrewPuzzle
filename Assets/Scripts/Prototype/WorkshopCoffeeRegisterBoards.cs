using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] CoffeeRegisterTrays;
        private string[] CoffeeRegisterHints;
        private void ExpandCoffeeRegister(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool coffee=BoardId==ThreeDBoardProgress.CoffeeMachine;var r=new WorkshopCoffeeRegisterRecipe(coffee);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            // Existing chassis, feet and trim keep their appearance and leave with the native base.
            foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)child.SetParent(plates[coffee?8:9].transform,true);
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=coffee?CoffeeSocket(f,n,out normal):RegisterSocket(toy,f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(n>=old.Length){s.transform.Find("Head").localScale/=coffee?.88f:.82f;s.transform.Find("Slot").localScale/=coffee?.88f:.82f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    // Advisory tutorial/save metadata only; actual part geometry controls access.
                    int cover=coffee?f==2 && n>=12 && n<18?0:f==3 && n<6?1:f==4 && n<6?3:f==5 && n>=12?2:f==6?5:f==7?2:-1:
                        f==2?0:f==3 && n<12?2:f==4 && n<10?3:f==6?5:f==7?1:f==8?7:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            CoffeeRegisterTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);CoffeeRegisterHints=r.Solution;
            foreach(var part in plates)part.RefreshObstructions();
        }
        private static Vector3 CoffeeSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                if(n<6)return new Vector3(n==0?-.84f:new[]{-.72f,-.05f,.65f}[n%3],n<3?n==0?1.46f:1.44f:1.78f,-.4f);
                if(n<12){normal=Vector3.forward;return new Vector3((n%3-1)*.65f,n<9?1.40f:1.75f,.9f);}
                if(n<18){normal=n<15?Vector3.left:Vector3.right;return new Vector3(n<15?-1.1f:1.1f,1.15f+(n%3)*.325f,.24f);}
                normal=Vector3.up;return new Vector3((n%3-1)*.65f,2.1f,n<21?0:.48f);
            }
            if(f==1)
            {
                if(n<3)return new Vector3((n-1)*.25f,.55f,-1.2f);
                if(n<6){normal=Vector3.up;return new Vector3(new[]{-.28f,0,.28f}[n-3],.95f,n==4?-.94f:-.82f);}
                if(n<8){normal=n==6?Vector3.left:Vector3.right;return new Vector3(n==6?-.6f:.6f,.70f,-.62f);}
                if(n==8){normal=Vector3.left;return new Vector3(-.6f,.37f,-.62f);}
                float a=(210+(n-9)*60)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));return new Vector3(0,.32f,-.62f)+normal*.50f;
            }
            if(f==2)
            {
                if(n<9)return new Vector3((n%3-1)*.55f,.55f+(n/3)*.30f,-.6f);
                if(n<12)return new Vector3(n==10?.275f:-.275f,n==11?1.0f:.70f,-.6f);
                if(n<18){normal=Vector3.up;return new Vector3((n%3-1)*.55f,1.35f,n<15?-.05f:.45f);}
                if(n<24){normal=Vector3.forward;return new Vector3((n%3-1)*.55f,n<21?.80f:1.10f,.9f);}
                normal=n<27?Vector3.left:Vector3.right;return new Vector3(n<27?-.95f:.95f,.55f+(n%3)*.30f,-.10f);
            }
            if(f==3)
            {
                if(n<6){normal=Vector3.up;float a=(30+n*60)*Mathf.Deg2Rad;return new Vector3(Mathf.Cos(a)*.30f,.2f,-.60f+Mathf.Sin(a)*.30f);}
                if(n<9)return new Vector3((n-7)*.26f,-.70f,-1.3f);
                if(n<12){normal=Vector3.left;return new Vector3(-1f,new[]{-.17f,-.43f,-.70f}[n-9],n==10?-.30f:-.52f);}
                float angle=(n-12)*60*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));return new Vector3(0,-.45f,-.60f)+normal*.65f;
            }
            if(f==4){if(n<6){normal=Vector3.up;return new Vector3((n%3-1)*.40f,-.9f,n<3?-.90f:-.35f);}normal=n<9?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.40f,-1.03f,n<9?-1.2f:.1f);}
            if(f==5){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.26f,.32f+(n/6)*.31f,.6f);}
            if(f==6){normal=Vector3.forward;return new Vector3((n%4-1.5f)*.32f,.39f+(n/4)*.21f,.35f);}
            if(f==7){if(n<6)return new Vector3(n%2==0?.35f:.61f,.40f+(n/2)*.25f,-.3f);normal=Vector3.forward;return new Vector3(.48f,.40f+(n-6)*.25f,.1f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.24f,-1.55f,(n/6-1)*.50f);
        }
        private static Vector3 RegisterSocket(Transform toy,int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0){if(n<3)return new Vector3((n-1)*.26f,-.40f,-1.4f);if(n<6)return new Vector3((n-4)*.21f,-.65f,-1.4f);normal=Vector3.up;return new Vector3((n-7)*.26f,-.2f,-1.22f);}
            if(f==1)
            {
                if(n>=18){normal=Vector3.forward;return new Vector3((n-20.5f)*.4f,.55f,.95f);}
                if(n>=6 && n<12){normal=Vector3.up;return new Vector3((n%6-2.5f)*.46f,.95f,.60f);}
                if(n==14){normal=Vector3.up;return new Vector3(-.92f,.95f,.60f);}
                var frame=toy.Find("Key Panel Assembly/Sloped Keyboard Frame");normal=frame.localRotation*Vector3.up;Vector3 p;
                if(n<12)p=new Vector3((n%6-2.5f)*.46f,.20f,n<6?-.66f:.66f);
                else p=new Vector3(n<15?-1.28f:1.28f,.20f,(n%3-1)*.40f);
                return frame.localPosition+frame.localRotation*p;
            }
            if(f==2)return new Vector3((n%6-2.5f)*.44f,-.88f+(n/6)*.23f,-1.2f);
            if(f==3){if(n<12)return new Vector3((n%6-2.5f)*.40f,n<6?-.78f:-.53f,-.90f);normal=n<15?Vector3.left:Vector3.right;return new Vector3(n<15?-1.45f:1.45f,-.65f,-.55f+(n%3)*.40f);}
            if(f==4){if(n<10)return new Vector3((n%5-2)*.40f,n<5?-.78f:-.52f,-.5f);normal=Vector3.up;return new Vector3((n-12)*.50f,-.5f,.27f);}
            if(f==5){if(n<6)return new Vector3(-.75f+(n%3-1)*.28f,n<3?1.0f:1.27f,-.55f);normal=Vector3.left;return new Vector3(-1.4f,n<9?1.0f:1.27f,-.28f+(n%3)*.23f);}
            if(f==6){if(n<6)return new Vector3(-.75f+(n%3-1)*.23f,n<3?1.02f:1.27f,-.3f);normal=Vector3.forward;return new Vector3(-.75f+(n%3-1)*.23f,1.17f,.4f);}
            if(f==7){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.40f,.23f+(n/6)*.21f,.75f);}
            if(f==8){normal=Vector3.forward;return new Vector3(n==10?-.95f:(n%5-2)*.40f,n==10?.78f:.34f+(n/5)*.21f,.4f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.36f,-1.5f,(n/6-1)*.50f);
        }
    }
    internal sealed class WorkshopCoffeeRegisterRecipe
    {
        internal readonly string[] Names,Solution;internal readonly int[] Counts,Orders;internal readonly int[][] Colors;
        internal WorkshopCoffeeRegisterRecipe(bool coffee)
        {
            Names=coffee?CoffeeMachine3DPrototypeBootstrap.Groups:CashRegister3DPrototypeBootstrap.Groups;
            Counts=coffee?new[]{24,12,30,18,12,18,12,9,18}:new[]{9,24,18,18,15,12,9,24,15,18};
            // Native parts hide the starting colors' ninth matches. Four waiting screws
            // open the basket/latch branch, and every order balances with complete triples.
            if(coffee)
            {
                Colors=new[]{new[]{4,3,0,4,2,2,4,2,3,3,4,3,3,4,3,2,2,3,0,4,1,3,3,3},new[]{1,0,4,0,1,1,1,0,2,3,0,2},new[]{2,0,3,4,3,4,1,2,3,1,1,4,0,1,0,0,0,1,1,3,3,2,3,4,1,0,1,0,2,1},new[]{3,1,0,4,1,0,3,2,2,1,4,1,4,0,1,4,2,4},new[]{0,0,0,0,2,0,4,3,4,2,2,3},new[]{2,2,3,2,1,4,3,4,2,3,3,4,1,0,3,4,0,0},new[]{0,1,4,3,0,0,2,4,1,1,1,1},new[]{0,4,1,1,1,0,1,0,0},new[]{2,3,4,2,4,2,0,2,4,4,2,4,2,3,2,0,2,3}};
                Orders=new[]{0,1,0,1,0,1,2,3,2,4,4,4,2,2,3,4,3,4,4,1,3,0,1,1,3,4,3,0,2,2,0,3,1,3,2,4,2,4,3,0,2,0,0,3,0,4,1,1,2,0,1};
                Solution=new[]{"Coffee Basket 0","Coffee Basket 1","Coffee Basket 3","Coffee Basket 4","Coffee Basket 5","Coffee Basket 7","Coffee Basket 6","Coffee Basket 10","Water Tank 2","Water Tank 18","Water Tank 20","Brew Housing 6","Brew Housing 18","Service Base 6","Service Base 15","Pump Cover 4","Coffee Basket 2","Coffee Basket 8","Coffee Basket 9","Coffee Basket 11","Brew Housing 1","Water Tank 4","Water Tank 1","Water Tank 8","Water Tank 5","Water Tank 7","Water Tank 15","Water Tank 0","Water Tank 3","Water Tank 6","Water Tank 10","Water Tank 13","Water Tank 19","Brew Housing 3","Brew Housing 5","Water Tank 16","Brew Housing 0","Brew Housing 7","Brew Housing 9","Water Tank 9","Water Tank 11","Water Tank 12","Brew Housing 11","Brew Housing 21","Brew Housing 23","Service Base 0","Service Base 2","Water Tank 14","Water Tank 17","Water Tank 21","Service Base 3","Service Base 4","Service Base 8","Service Base 9","Brew Housing 10","Service Base 11","Coffee Carafe 3","Coffee Carafe 4","Coffee Carafe 12","Water Tank 22","Water Tank 23","Brew Housing 2","Brew Housing 12","Brew Housing 13","Brew Housing 14","Brew Housing 15","Brew Housing 17","Brew Housing 26","Brew Housing 29","Brew Housing 4","Brew Housing 8","Brew Housing 19","Coffee Carafe 17","Warming Plate 6","Warming Plate 8","Brew Housing 20","Brew Housing 22","Service Base 1","Brew Housing 16","Coffee Carafe 2","Coffee Carafe 5","Service Base 5","Service Base 7","Service Base 10","Service Base 12","Service Base 14","Service Base 16","Control Circuit 0","Service Base 13","Service Base 17","Brew Housing 24","Brew Housing 25","Brew Housing 27","Coffee Carafe 0","Coffee Carafe 9","Coffee Carafe 11","Coffee Carafe 14","Coffee Carafe 6","Warming Plate 7","Warming Plate 11","Brew Housing 28","Coffee Carafe 1","Coffee Carafe 7","Coffee Carafe 8","Coffee Carafe 10","Coffee Carafe 15","Pump Cover 5","Coffee Carafe 16","Warming Plate 9","Warming Plate 10","Pump Cover 7","Pump Cover 11","Pump Cover 12","Pump Cover 2","Pump Cover 6","Pump Cover 9","Coffee Carafe 13","Warming Plate 0","Warming Plate 1","Warming Plate 4","Pump Cover 0","Pump Cover 1","Warming Plate 2","Warming Plate 3","Warming Plate 5","Pump Cover 13","Pump Cover 15","Pump Cover 10","Pump Cover 14","Pump Cover 16","Pump Cover 17","Control Circuit 5","Pump Cover 3","Pump Cover 8","Water Pump 0","Water Pump 3","Water Pump 2","Water Pump 4","Water Pump 1","Water Pump 7","Water Pump 8","Water Pump 9","Water Pump 10","Water Pump 11","Control Circuit 1","Water Pump 6","Water Pump 5","Control Circuit 2","Control Circuit 3","Control Circuit 4","Control Circuit 6","Control Circuit 7","Control Circuit 8"};
            }
            else
            {
                Colors=new[]{new[]{0,2,4,2,0,1,1,1,3},new[]{4,3,2,2,2,4,3,1,2,3,3,0,3,2,1,3,4,0,0,2,2,3,4,1},new[]{3,4,0,4,2,3,3,3,0,1,4,4,4,3,0,0,2,2},new[]{1,1,1,1,0,1,0,1,0,0,1,0,4,3,0,4,4,0},new[]{2,1,0,1,2,2,1,2,2,4,1,4,0,1,0},new[]{0,2,3,4,2,3,3,0,4,3,2,2},new[]{1,0,2,1,1,3,3,4,1},new[]{4,3,4,4,4,3,0,0,0,0,3,0,1,4,1,1,1,4,2,2,2,3,4,4},new[]{0,3,1,0,1,0,0,4,4,2,2,0,1,1,3},new[]{3,3,3,0,1,2,4,3,2,1,3,3,2,3,2,4,2,2}};
                Orders=new[]{0,1,0,1,0,1,2,3,4,3,2,4,3,0,0,2,0,2,1,2,3,4,1,2,3,4,2,4,3,2,0,3,2,1,3,4,4,3,4,3,4,0,2,2,1,1,1,0,0,4,3,0,1,1};
                Solution=new[]{"Drawer Latch 0","Drawer Latch 4","Drawer Latch 5","Drawer Latch 6","Drawer Latch 7","Drawer Front 2","Key Panel 7","Key Panel 11","Key Panel 14","Key Panel 17","Key Panel 18","Key Panel 23","Receipt Hood 0","Service Base 3","Service Base 4","Service Base 9","Drawer Latch 1","Drawer Latch 2","Drawer Latch 3","Drawer Latch 8","Drawer Front 8","Drawer Front 4","Drawer Front 0","Drawer Front 5","Drawer Front 1","Drawer Front 3","Drawer Front 6","Drawer Front 7","Drawer Front 9","Drawer Front 13","Drawer Front 10","Drawer Front 11","Drawer Front 12","Drawer Front 16","Drawer Front 17","Key Panel 1","Key Panel 2","Drawer Front 14","Drawer Front 15","Cash Drawer 4","Cash Drawer 6","Cash Drawer 8","Cash Drawer 9","Key Panel 3","Key Panel 4","Key Panel 6","Key Panel 8","Cash Drawer 11","Key Panel 9","Key Panel 13","Key Panel 19","Key Panel 20","Cash Drawer 0","Cash Drawer 1","Cash Drawer 2","Receipt Hood 1","Receipt Hood 4","Receipt Hood 10","Key Panel 10","Key Panel 12","Key Panel 15","Cash Drawer 12","Cash Drawer 15","Key Panel 0","Cash Drawer 3","Cash Drawer 5","Cash Drawer 7","Receipt Hood 11","Rear Casing 18","Rear Casing 19","Key Panel 21","Receipt Hood 2","Receipt Hood 5","Key Panel 5","Key Panel 16","Key Panel 22","Rear Casing 6","Rear Casing 7","Receipt Hood 3","Rear Casing 0","Rear Casing 2","Receipt Hood 9","Rear Casing 1","Rear Casing 5","Rear Casing 20","Service Base 5","Service Base 8","Rear Casing 8","Rear Casing 9","Rear Casing 11","Rear Casing 10","Rear Casing 21","Service Base 0","Service Base 12","Service Base 14","Service Base 16","Cash Drawer 10","Rear Casing 12","Rear Casing 14","Service Base 1","Service Base 2","Service Base 7","Rear Casing 3","Rear Casing 4","Rear Casing 13","Rear Casing 17","Rear Casing 22","Rear Casing 23","Service Base 10","Service Base 11","Service Base 13","Service Base 6","Service Base 15","Service Base 17","Cash Drawer 16","Cash Drawer 13","Receipt Hood 6","Cash Drawer 14","Cash Drawer 17","Coin Tray 0","Coin Tray 4","Receipt Hood 8","Coin Tray 9","Receipt Hood 7","Coin Tray 11","Coin Tray 5","Coin Tray 7","Coin Tray 8","Receipt Mechanism 2","Receipt Mechanism 5","Rear Casing 15","Rear Casing 16","Coin Tray 1","Coin Tray 3","Coin Tray 6","Coin Tray 10","Coin Tray 13","Receipt Mechanism 0","Receipt Mechanism 3","Coin Tray 2","Coin Tray 12","Coin Tray 14","Receipt Mechanism 1","Register Gears 0","Register Gears 3","Receipt Mechanism 7","Register Gears 7","Register Gears 8","Receipt Mechanism 6","Register Gears 1","Register Gears 9","Register Gears 10","Register Gears 5","Register Gears 6","Register Gears 11","Receipt Mechanism 4","Receipt Mechanism 8","Register Gears 2","Register Gears 4","Register Gears 12","Register Gears 13","Register Gears 14"};
            }
        }
    }
}



