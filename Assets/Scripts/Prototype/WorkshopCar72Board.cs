using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {public partial class Radio3DPrototypeBootstrap {
// New attempts only. Frozen 54/84 recipes and mounts remain available for saved runs.
private void ApplyCar72(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates){
var recipe=new WorkshopCar72Recipe(LayoutSeed);var dark=Material(new Color(.07f,.10f,.12f));var red=Material(TrayColor(ScrewColorId.Red));
for(int f=0;f<plates.Length;f++){
var kept=new List<Radio3DScrew>();var old=plates[f].Fasteners;
for(int n=0;n<old.Length;n++){if(n<recipe.Counts[f])kept.Add(old[n]);else{old[n].gameObject.SetActive(false);Destroy(old[n].gameObject);}}
while(kept.Count<recipe.Counts[f])kept.Add(Screw(recipe.Names[f]+" "+kept.Count,toy,Vector3.zero,Vector3.up,red,dark));
for(int n=0;n<kept.Count;n++){var h=kept[n];h.name=recipe.Names[f]+" "+n;var p=h.transform.localPosition;var normal=toy.InverseTransformDirection(h.transform.up);
if(f<2){normal=f==0?Vector3.back:Vector3.forward;float[] xs=n<3?new[]{-1.45f,-.18f,1.20f}:new[]{-.68f,.02f,.85f};p=new Vector3(xs[n%3],n<3?.31f:n<6?.04f:-.25f,f==0?-.99f:.99f);p.y+=(n%2==0?.012f:-.012f);}
if(f==4){normal=Vector3.back;p=new Vector3((n%3-1)*.84f,.30f-(n/3)*.28f+(n%2==0?.012f:-.012f),-.85f);}
if(f==5){normal=Vector3.up;p=new Vector3(-.7f+n*.4f,1.05f,0);}
if(f==6){normal=Vector3.down;p=new Vector3((n%3-1)*.9f,-.61f,(n/3-1)*.4f+(n%2==0?.015f:-.015f));}
if(f==11){normal=Quaternion.Euler(0,0,-6)*Vector3.up;p=new Vector3(.98f+(n%3)*.40f,.72f,(n/3-1)*.55f+(n%2==0?.015f:-.015f));}
if(f==12){normal=n<3?Vector3.up:Vector3.back;p=n<3?new Vector3(-1.30f,.72f,(n-1)*.53f):new Vector3(-1.82f+(n-3)*.28f,.55f,-.95f);}
h.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);h.transform.localPosition=SeatOnPart(toy,plates[f],p,normal);
Radio3DPlate cover=f==4?plates[0]:(f==2||f==3)&&n>0?plates[f==2?12:11]:null;h.Initialize(h.ColorId,cover);
}
Vector3 outward=f==0?Vector3.back:f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.down:f>=7&&f<=10?(f<9?Vector3.back:Vector3.forward):Vector3.up;
plates[f].Configure(kept.ToArray(),outward);plates[f].RefreshObstructions();
}
screws.Clear();foreach(var part in plates)screws.AddRange(part.Fasteners);
}
}}
