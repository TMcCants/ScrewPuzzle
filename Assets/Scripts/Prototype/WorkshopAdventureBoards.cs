using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private string[] AdventureHintNames;
        private ScrewColorId[] AdventureTrays;
        private void ExpandAdventure(Transform toy,List<Radio3DScrew> screws,ref Radio3DPlate[] plates)
        {
            bool train=BoardId==ThreeDBoardProgress.ToyTrain;
            var recipe=new WorkshopAdventureRecipe(train);
            var dark=Material(new Color(.07f,.11f,.15f));
            foreach(var item in toy.GetComponentsInChildren<Transform>())
                if(item.name.Contains("Retaining Frame") || item.name.Contains("Safety Frame"))DestroyImmediate(item.gameObject);
            if(!train)
            {
                System.Array.Resize(ref plates,8);
                for(int n=6;n<8;n++)
                {
                    plates[n]=new GameObject(n==6?"Head Service Assembly":"Sole Service Assembly").AddComponent<Radio3DPlate>();
                    plates[n].transform.SetParent(toy,false);
                }
                toy.Find("Back Assembly/Head Details").SetParent(plates[6].transform,true);
                foreach(var item in toy.GetComponentsInChildren<Transform>())if(item.name=="Boot Sole")item.SetParent(plates[7].transform,true);
                RoundedBody("Battery Service Floor",plates[7].transform,new Vector3(0,-.94f,0),new Vector3(1.80f,.06f,1.60f),.025f,Material(new Color(.53f,.39f,.75f)));
            }
            // Thin cylinder details use visible mesh geometry instead of inflated capsule colliders.
            foreach(var capsule in toy.GetComponentsInChildren<CapsuleCollider>())
                if(capsule.GetComponentInParent<Radio3DScrew>()==null && capsule.GetComponent<MeshFilter>() is MeshFilter mesh && mesh.sharedMesh!=null)
                {capsule.enabled=false;capsule.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;}
            var palette=train?new[]{GetComponent<ToyTrain3DPrototypeBootstrap>().Layout.Trays[0],GetComponent<ToyTrain3DPrototypeBootstrap>().Layout.Trays[1],GetComponent<ToyTrain3DPrototypeBootstrap>().Layout.Trays[2],ScrewColorId.Green,ScrewColorId.Purple}:
                new[]{ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Green,ScrewColorId.Purple};
            var colors=new Material[5];for(int n=0;n<5;n++)colors[n]=Material(TrayColor(palette[n]));
            var normals=train?new[]{Vector3.back,Vector3.forward,Vector3.left,Vector3.right,Vector3.back,Vector3.back,Vector3.up,Vector3.down,Vector3.back}:
                new[]{Vector3.back,Vector3.forward,Vector3.left,Vector3.right,Vector3.back,Vector3.back,Vector3.up,Vector3.down};
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners ?? new Radio3DScrew[0];var group=new Radio3DScrew[recipe.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal=normals[f];Vector3 pos=train?TrainSocket(f,n,ref normal):RobotSocket(f,n,ref normal);int color=recipe.Colors[f][n];
                    var screw=n<old.Length?old[n]:Screw(recipe.Names[f]+" "+n,toy,pos,normal,colors[color],dark);
                    if(n>=old.Length && !train){screw.transform.Find("Head").localScale/=toy.localScale.x;screw.transform.Find("Slot").localScale/=toy.localScale.x;}
                    screw.transform.localPosition=pos;screw.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);screw.Recolor(palette[color],colors[color]);
                    int cover=f==4?0:f==5?4:train && f==8 && n<6?5:-1;
                    screw.Initialize(palette[color],cover<0?null:plates[cover]);group[n]=screw;if(n>=old.Length)screws.Add(screw);
                }
                plates[f].Configure(group,normals[f]);
            }
            AdventureTrays=System.Array.ConvertAll(recipe.Orders,c=>palette[c]);AdventureHintNames=recipe.Solution;
            foreach(var plate in plates)plate.RefreshObstructions();
        }
        private static Vector3 RobotSocket(int f,int n,ref Vector3 normal)
        {
            if(f<2)return new Vector3((n%4-1.5f)*.56f,.65f-(n/4)*.64f,f==0?-.88f:.88f);
            if(f<4)return new Vector3((f==2?-1:1)*(n==5||n==6?1.98f:1.40f),n==5||n==6?.12f:.80f-(n/4)*.725f,(n%4-1.5f)*.32f);
            if(f<6)return new Vector3((n%4-1.5f)*.56f,.64f-(n/4)*.64f,f==4?-.74f:-.60f);
            if(f==6)
            {
                if(n<6)return new Vector3(n<3?-.65f:.65f,2.07f,(n%3-1)*.36f);
                normal=Vector3.forward;return new Vector3((n-7)*.60f,1.47f,.71f);
            }
            if(n<6)return new Vector3((n<3?-.62f:.62f)+(n%3==0?-.23f:n%3==1?.23f:0),-1.51f,n%3==2?.12f:-.34f);
            return new Vector3((n-7)*.60f,-1.01f,.60f);
        }
        private static Vector3 TrainSocket(int f,int n,ref Vector3 normal)
        {
            if(f<2)return new Vector3(-.45f+(n%5)*.525f,.35f-(n/5)*.31f,f==0?-.84f:.84f);
            if(f<4)return new Vector3(f==2?-2.30f:2.10f,.31f-(n/3)*.28f,(n%3-1)*.46f);
            if(f<6)return new Vector3(-.30f+(n%4)*.60f,.35f-(n/4)*.31f,f==4?-.65f:-.43f);
            if(f==6)
            {
                if(n<6)return new Vector3(n<3?-.70f:0,1.62f,(n%3-1)*.48f);
                normal=Vector3.left;return new Vector3(-.89f,n<9?.75f:1.15f,(n%3-1)*.43f);
            }
            if(f==7)
            {
                normal=n<6?Vector3.back:Vector3.forward;float axle=new[]{-1.65f,.20f,1.35f}[(n%6)/2];
                return new Vector3(axle+(n%2==0?-.15f:.15f),-.76f,n<6?-.94f:.94f);
            }
            if(n<6)return new Vector3(-.25f+(n%3)*.80f,n<3?.25f:-.25f,-.02f);
            normal=Vector3.down;return new Vector3(-.35f+(n%3)*.85f,-.60f,n<9?-.44f:.44f);
        }
    }
    // A deterministic safe route uses three waiting spaces on Robot and four on Train.
    internal sealed class WorkshopAdventureRecipe
    {
        internal readonly string[] Names,Solution;
        internal readonly int[] Counts,Orders;
        internal readonly int[][] Colors;
        internal WorkshopAdventureRecipe(bool train)
        {
            Names=train?new[]{"Engine","Far","Tender","Nose","Boiler","Drive","Cab","Wheels","Chassis"}:new[]{"Chest","Back","Left","Right","Inner","Core","Head","Soles"};
            Counts=train?new[]{15,15,9,9,12,12,12,12,12}:new[]{12,12,12,12,12,12,9,9};
            if(train)
            {
                // The shell's final four heads wait while the last red/blue matches are underneath.
                // All other exposed matches total only eight of each starting color: opening
                // the shell really requires four rack spaces, even when taking matches first.
                Colors=new[]{new[]{0,1,0,1,0,1,0,1,0,1,0,2,3,2,3},new[]{0,3,4,3,4,3,4,3,4,3,2,2,2,3,4},new[]{2,4,2,4,2,4,2,4,2},new[]{3,2,3,1,3,1,3,1,3},new[]{0,1,0,1,0,1,0,1,0,1,0,0},new[]{0,1,0,1,0,1,0,1,0,0,3,1},new[]{4,2,4,2,4,2,4,2,4,4,3,3},new[]{2,3,2,3,2,3,2,3,2,0,4,4},new[]{0,1,0,1,0,1,4,2,3,4,4,4}};
                Orders=new[]{0,1,0,1,0,1,2,4,4,3,4,3,3,4,3,2,0,0,2,0,4,1,3,2,0,1,4,2,0,3,2,1,2,1,4,3};
                Solution=new[]{"Engine 0","Engine 1","Engine 2","Engine 3","Engine 4","Engine 5","Engine 6","Engine 7","Engine 8","Engine 9","Engine 10","Far 0","Nose 3","Nose 5","Nose 7","Wheels 9","Engine 11","Engine 12","Engine 13","Engine 14","Boiler 0","Boiler 1","Far 2","Far 4","Far 6","Far 8","Far 10","Far 1","Far 14","Tender 1","Tender 3","Far 3","Far 5","Far 7","Far 9","Far 13","Tender 5","Tender 7","Nose 0","Nose 2","Nose 4","Nose 6","Far 11","Far 12","Tender 0","Boiler 2","Boiler 4","Boiler 6","Boiler 8","Boiler 10","Boiler 11","Tender 2","Tender 4","Tender 6","Cab 0","Cab 2","Cab 4","Cab 6","Cab 8","Cab 9","Boiler 3","Boiler 5","Boiler 7","Nose 8","Cab 10","Cab 11","Tender 8","Nose 1","Cab 1","Boiler 9","Drive 0","Drive 2","Drive 4","Drive 1","Drive 3","Wheels 10","Wheels 11","Drive 6","Drive 8","Drive 9","Cab 3","Cab 5","Cab 7","Chassis 6","Wheels 1","Wheels 3","Wheels 5","Wheels 0","Wheels 2","Wheels 4","Drive 5","Drive 7","Drive 11","Wheels 6","Wheels 8","Chassis 7","Wheels 7","Drive 10","Chassis 0","Chassis 1","Chassis 2","Chassis 3","Chassis 4","Chassis 5","Chassis 8","Chassis 9","Chassis 10","Chassis 11"};
                return;
            }
            Colors=new int[Counts.Length][];for(int f=0;f<Counts.Length;f++)Colors[f]=new int[Counts[f]];
            var route=new List<int[]>();
            for(int n=0;n<15;n++)foreach(int f in new[]{0,1,2,3,6,7})if(n<Counts[f])route.Add(new[]{f,n});
            foreach(int f in train?new[]{4,5,8}:new[]{4,5})for(int n=0;n<Counts[f];n++)route.Add(new[]{f,n});
            int block=train?12:9,batches=route.Count/block,jobs=train?4:3;
            Orders=new int[batches*jobs];Solution=new string[route.Count];
            int[] pattern=train?new[]{2,3,2,3,0,1,0,1,0,1,2,3}:new[]{2,0,2,1,2,0,1,0,1};
            for(int b=0;b<batches;b++)
            {
                for(int j=0;j<jobs;j++)Orders[b*jobs+j]=(b*jobs+j)%5;
                for(int n=0;n<block;n++){int i=b*block+n;var socket=route[i];Colors[socket[0]][socket[1]]=Orders[b*jobs+pattern[n]];Solution[i]=Names[socket[0]]+" "+socket[1];}
            }
        }
    }
}




