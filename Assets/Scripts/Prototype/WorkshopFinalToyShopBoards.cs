using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] FinalToyShopTrays;
        private string[] FinalToyShopHints;
        private void ExpandFinalToyShop(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool plane=BoardId==ThreeDBoardProgress.ToyPlane;var recipe=new WorkshopFinalToyRecipe(plane);
            var palette=plane?new[]{GetComponent<ToyPlane3DPrototypeBootstrap>().Layout.Trays[0],GetComponent<ToyPlane3DPrototypeBootstrap>().Layout.Trays[1],GetComponent<ToyPlane3DPrototypeBootstrap>().Layout.Trays[2],ScrewColorId.Green,ScrewColorId.Purple}:new[]{ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Green,ScrewColorId.Purple};
            var colors=new Material[5];for(int n=0;n<5;n++)colors[n]=Material(TrayColor(palette[n]));var dark=Material(new Color(.07f,.11f,.15f));
            foreach(var capsule in toy.GetComponentsInChildren<CapsuleCollider>())
                if(capsule.GetComponentInParent<Radio3DScrew>()==null && capsule.GetComponent<MeshFilter>() is MeshFilter mesh)
                {capsule.enabled=false;capsule.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;}
            if(!plane)
            {
                var glass=toy.Find("Globe Assembly/Clear Globe");glass.GetComponent<Collider>().enabled=false;glass.gameObject.AddComponent<MeshCollider>().sharedMesh=glass.GetComponent<MeshFilter>().sharedMesh;
            }
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[recipe.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;Vector3 position=plane?PlanePlanningSocket(f,n,out normal):GumballPlanningSocket(f,n,out normal);
                    position=SeatOnPart(toy,plates[f],position,normal);
                    int color=recipe.Colors[f][n];var screw=n<old.Length?old[n]:Screw(recipe.Names[f]+" "+n,toy,position,normal,colors[color],dark);
                    if(!plane && n>=old.Length){screw.transform.Find("Head").localScale/=.9f;screw.transform.Find("Slot").localScale/=.9f;}
                    screw.transform.localPosition=position;screw.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);screw.Recolor(palette[color],colors[color]);
                    if(plane)
                    {
                        // Preserve the wide finger target without a capsule bulging into another face.
                        var head=screw.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());
                        head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    }
                    int cover=plane?f==4?0:f==5?4:f==6 && n>=6?5:f==8 && n>=6?7:-1:f==1?0:f>=3 && f<=5?2:f==7?1:-1;
                    screw.Initialize(palette[color],cover<0?null:plates[cover]);group[n]=screw;if(n>=old.Length)screws.Add(screw);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            FinalToyShopTrays=System.Array.ConvertAll(recipe.Orders,c=>palette[c]);FinalToyShopHints=recipe.Solution;
            foreach(var plate in plates)plate.RefreshObstructions();
        }
        // Seat each fastener on the actual shell, including curved glass, candy and propeller.
        // No decorative squares are needed to support a head or invent a blocking rule.
        private static Vector3 SeatOnPart(Transform toy,Radio3DPlate plate,Vector3 probe,Vector3 normal)
        {
            Physics.SyncTransforms();var ray=new Ray(toy.TransformPoint(probe+normal*8),toy.TransformDirection(-normal));
            float nearest=float.PositiveInfinity;Vector3 position=probe;
            foreach(var collider in plate.GetComponentsInChildren<Collider>())
                if(collider.enabled && !collider.isTrigger && collider.Raycast(ray,out var hit,20) && hit.distance<nearest)
                {nearest=hit.distance;position=toy.InverseTransformPoint(hit.point)+normal*.045f;}
            if(float.IsPositiveInfinity(nearest))Debug.LogError("No toy surface beneath "+plate.name+" socket at "+probe);
            return position;
        }
        private static Vector3 PlanePlanningSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f<2){if(n>=18){normal=f==0?Vector3.back:Vector3.forward;return new Vector3(-.95f+(n-18)*.42f,.36f,f==0?-.78f:.78f);}normal=n<9?Vector3.up:Vector3.down;return new Vector3(-.55f+(n%3)*.60f,n<9?.25f:-.25f,(f==0?-1:1)*(n<9?.85f+(n%9/3)*.50f:1.12f+(n%9/3)*.38f));}
            if(f==2)
            {
                if(n<3){normal=Vector3.left;return new Vector3(-1.94f,-.06f,(n-1)*.28f);}
                if(n<7){normal=Vector3.up;return new Vector3(n<5?-1.70f:-1.30f,.42f,n%2==0?.65f:-.65f);}
                normal=n==7?Vector3.back:Vector3.forward;return new Vector3(-1.50f,.76f,n==7?-.16f:.16f);
            }
            if(f==3){normal=Vector3.right;return new Vector3(2.25f,.26f-(n/3)*.26f,(n%3-1)*.32f);}
            if(f==4 || f==5)return new Vector3((n%6-2.5f)*.46f,n<6?.02f:-.24f,f==4?-.60f:-.36f);
            if(f==6)
            {
                if(n<6){normal=Vector3.up;return new Vector3(new[]{-1.15f,.55f,1.15f}[n%3],.8f,n<3?-.28f:.28f);}
                return new Vector3((n%3-1)*.90f,n<9?.02f:-.24f,-.13f);
            }
            if(f==7)
            {
                if(n<6){float a=(90+n%3*120)*Mathf.Deg2Rad;normal=n<3?Vector3.back:Vector3.forward;return new Vector3(.65f+Mathf.Cos(a)*.16f,-.80f+Mathf.Sin(a)*.16f,n<3?-.85f:.85f);}
                normal=Vector3.down;return new Vector3(new[]{-1.10f,-.40f,1.15f}[n%3],-.65f,n<9?-.12f:.12f);
            }
            if(n<6){normal=Vector3.down;return new Vector3(new[]{-1.10f,-.35f,1.15f}[n%3],-.57f,n<3?-.30f:.30f);}
            return new Vector3((n%3-1)*.90f,n<9?.02f:-.24f,.31f);
        }
        private static Vector3 GumballPlanningSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0 || f==1 || f==7)return new Vector3((n%3-1)*(f==0?.48f:.43f),-.42f-(n/3)*.32f,f==0?-1.02f:f==1?-.89f:-.20f);
            if(f==2)
            {
                float a=(n%6*60+30)*Mathf.Deg2Rad;
                if(n<6){normal=Vector3.up;return new Vector3(Mathf.Cos(a)*.50f,2.18f,Mathf.Sin(a)*.50f);}
                normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));return new Vector3(0,n<12?.04f:1.08f,0)+normal*1.15f;
            }
            if(f>=3 && f<=5)
            {
                var center=new[]{new Vector3(-.43f,.67f,0),new Vector3(.43f,.67f,0),new Vector3(0,1.43f,0)}[f-3];
                if(n<6){float a=(90+n%3*120)*Mathf.Deg2Rad;normal=new Vector3(Mathf.Cos(a)*.5f,Mathf.Sin(a)*.5f,n<3?-.8660254f:.8660254f);}
                else if(f==3)normal=n==6?Vector3.left:n==7?Vector3.down:new Vector3(-1,1,0).normalized;
                else if(f==4)normal=n==6?Vector3.right:n==7?Vector3.down:new Vector3(1,1,0).normalized;
                else normal=n==6?Vector3.up:n==7?Vector3.left:Vector3.right;
                return center+normal*.45f;
            }
            if(f==6)
            {
                if(n<6){normal=Vector3.forward;return new Vector3((n%3-1)*.56f,n<3?-.47f:-1.25f,.83f);}
                normal=n<12?Vector3.left:Vector3.right;return new Vector3(n<12?-1.02f:1.02f,-.47f-(n%6/2)*.39f,n%2==0?-.43f:.43f);
            }
            if(n<9){normal=Vector3.down;return new Vector3((n%3-1)*.72f,-2.04f,(n/3-1)*.50f);}
            normal=n<12?Vector3.back:Vector3.forward;return new Vector3((n%3-1)*.72f,-1.67f,n<12?-1.06f:1.06f);
        }
    }
    internal sealed class WorkshopFinalToyRecipe
    {
        internal readonly string[] Names,Solution;
        internal readonly int[] Counts,Orders;
        internal readonly int[][] Colors;
        internal WorkshopFinalToyRecipe(bool plane)
        {
            Names=plane?new[]{"Near Wing","Far Wing","Tail","Nose","Spring","Gearbox","Cockpit","Landing Gear","Chassis"}:new[]{"Coin Door","Crank","Globe","Red Gumball","Blue Gumball","Yellow Gumball","Body","Dispenser","Base"};
            Counts=plane?new[]{24,24,9,9,12,12,12,12,12}:new[]{12,12,18,9,9,9,18,12,15};
            if(plane)
            {
                Colors=new[]{new[]{1,0,1,2,0,0,0,1,0,1,1,1,0,1,4,1,1,0,3,0,0,0,1,2},new[]{2,2,3,3,2,2,3,2,2,2,2,2,3,3,3,3,4,2,2,3,3,4,4,4},new[]{2,4,2,3,4,3,3,4,2},new[]{0,3,3,3,3,4,2,4,2},new[]{0,0,0,0,0,4,0,1,1,1,1,1},new[]{0,1,0,1,0,1,3,1,0,0,2,1},new[]{2,3,4,2,4,4,0,0,1,1,0,1},new[]{1,2,4,3,4,4,4,4,3,3,4,4},new[]{4,2,3,3,4,4,1,0,2,1,1,0}};
                Orders=new[]{0,1,0,1,0,1,0,1,2,3,4,4,0,2,3,1,3,3,2,2,4,3,2,0,3,4,0,3,2,2,4,4,3,1,4,2,0,1,0,1,4,1};
                Solution=new[]{"Near Wing 0","Near Wing 1","Near Wing 2","Near Wing 4","Near Wing 5","Near Wing 6","Near Wing 7","Near Wing 8","Near Wing 9","Near Wing 10","Near Wing 11","Near Wing 12","Near Wing 13","Near Wing 15","Near Wing 16","Near Wing 17","Near Wing 19","Near Wing 20","Near Wing 21","Near Wing 22","Nose 0","Landing Gear 0","Near Wing 3","Near Wing 14","Near Wing 18","Near Wing 23","Spring 0","Spring 7","Cockpit 0","Spring 5","Cockpit 1","Cockpit 2","Cockpit 4","Cockpit 5","Far Wing 2","Spring 1","Spring 2","Spring 3","Cockpit 3","Far Wing 0","Far Wing 1","Far Wing 3","Far Wing 6","Far Wing 12","Spring 8","Spring 9","Spring 10","Far Wing 13","Far Wing 14","Far Wing 15","Far Wing 16","Far Wing 4","Far Wing 5","Far Wing 7","Far Wing 8","Far Wing 9","Far Wing 10","Far Wing 19","Far Wing 20","Far Wing 21","Far Wing 22","Far Wing 23","Tail 3","Far Wing 11","Far Wing 17","Far Wing 18","Spring 4","Spring 6","Tail 5","Tail 6","Nose 1","Nose 2","Nose 3","Nose 4","Tail 1","Tail 4","Tail 7","Spring 11","Gearbox 0","Gearbox 2","Gearbox 4","Gearbox 6","Gearbox 8","Gearbox 10","Tail 0","Tail 2","Tail 8","Nose 6","Nose 8","Nose 5","Nose 7","Landing Gear 2","Landing Gear 3","Landing Gear 4","Landing Gear 5","Landing Gear 6","Landing Gear 8","Gearbox 1","Gearbox 3","Landing Gear 7","Landing Gear 9","Landing Gear 10","Landing Gear 11","Landing Gear 1","Chassis 1","Chassis 2","Chassis 3","Gearbox 9","Gearbox 5","Gearbox 7","Gearbox 11","Cockpit 6","Cockpit 7","Cockpit 10","Cockpit 8","Cockpit 9","Cockpit 11","Chassis 7","Chassis 8","Chassis 0","Chassis 4","Chassis 5","Chassis 6","Chassis 9","Chassis 10","Chassis 11"};
                return;
            }
            if(!plane)
            {
                Colors=new[]{new[]{1,0,4,1,1,2,0,0,2,1,0,3},new[]{1,1,0,1,0,0,1,0,0,1,0,1},new[]{2,3,2,3,4,4,3,3,4,3,4,3,4,4,2,3,2,2},new[]{2,1,4,1,0,4,1,3,2},new[]{3,4,2,2,4,0,0,3,2},new[]{4,3,3,0,3,2,1,0,1},new[]{0,4,4,1,3,2,0,3,4,1,2,4,0,4,3,1,3,2},new[]{1,3,1,1,0,0,2,0,0,1,0,1},new[]{0,2,4,2,3,2,4,2,1,2,2,3,4,4,2}};
                Orders=new[]{0,1,0,1,0,1,2,3,2,3,4,1,0,4,2,2,4,4,2,1,3,4,0,3,1,4,0,2,1,3,3,4,2,0,3,0,1,2};
                Solution=new[]{"Coin Door 0","Coin Door 1","Coin Door 3","Coin Door 4","Coin Door 6","Coin Door 7","Coin Door 9","Coin Door 10","Body 0","Body 3","Body 6","Body 9","Body 12","Body 15","Base 0","Base 8","Coin Door 2","Coin Door 5","Coin Door 8","Coin Door 11","Crank 0","Crank 2","Globe 0","Globe 1","Globe 2","Globe 3","Globe 6","Globe 7","Globe 9","Globe 4","Globe 5","Crank 1","Crank 3","Crank 6","Crank 4","Crank 5","Crank 7","Globe 8","Globe 10","Globe 12","Globe 14","Globe 16","Globe 17","Body 5","Body 10","Globe 13","Body 1","Body 2","Body 8","Body 11","Body 13","Body 17","Base 1","Base 3","Crank 9","Crank 11","Base 5","Base 7","Base 9","Globe 11","Globe 15","Red Gumball 1","Red Gumball 2","Red Gumball 5","Blue Gumball 0","Crank 8","Crank 10","Red Gumball 4","Blue Gumball 1","Red Gumball 3","Red Gumball 6","Yellow Gumball 1","Yellow Gumball 2","Yellow Gumball 4","Blue Gumball 4","Yellow Gumball 0","Yellow Gumball 6","Blue Gumball 5","Blue Gumball 6","Yellow Gumball 3","Red Gumball 0","Red Gumball 8","Blue Gumball 2","Yellow Gumball 8","Dispenser 0","Dispenser 2","Body 4","Body 7","Body 14","Body 16","Dispenser 1","Base 2","Base 4","Blue Gumball 3","Blue Gumball 8","Yellow Gumball 5","Yellow Gumball 7","Dispenser 4","Dispenser 5","Base 6","Base 11","Base 12","Base 13","Dispenser 7","Dispenser 8","Dispenser 10","Dispenser 3","Dispenser 9","Dispenser 11","Dispenser 6","Base 10","Base 14","Red Gumball 7","Blue Gumball 7"};
                return;
            }
        }
    }
}





