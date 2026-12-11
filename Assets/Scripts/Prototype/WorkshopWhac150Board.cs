using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle {public partial class Radio3DPrototypeBootstrap {
protected void BuildWhac150(out Transform toy,out List<Radio3DScrew> screws,out Radio3DPlate[] plates){
BuildWhacAMole(out toy,out screws,out plates);var r=new WorkshopWhac150Recipe();var dark=Material(new Color(.025f,.025f,.045f));var ivory=Material(new Color(.97f,.92f,.76f));var rimMesh=CreateSodaContrastRim();modelMeshes.Add(rimMesh);var palette=new Material[5];for(int c=0;c<5;c++)palette[c]=Material(TrayColor((ScrewColorId)c));
for(int f=0;f<plates.Length;f++){var heads=new List<Radio3DScrew>(plates[f].Fasteners);int existing=heads.Count;
while(heads.Count<r.Counts[f]){int n=heads.Count;var h=Screw(r.Names[f]+" "+n,toy,Vector3.zero,Vector3.up,palette[0],dark);foreach(bool shadow in new[]{true,false}){var rim=new GameObject(shadow?"Contrast Shadow":"Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(h.transform,false);rim.transform.localPosition=-Vector3.up*(shadow?.016f:.013f);rim.transform.localScale=Vector3.one*(shadow?1.17f:1);rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=shadow?dark:ivory;}heads.Add(h);}
for(int n=0;n<heads.Count;n++){var h=heads[n];Vector3 normal=toy.InverseTransformDirection(h.transform.up),p=h.transform.localPosition;
if(f<2){normal=f==0?Vector3.back:Vector3.forward;p=new Vector3(-1.43f+(n%6)*.572f,-.50f+(n/6)*.44f+(n%2==0?.018f:-.018f),f==0?-1.85f:1.85f);}
if(f==2){normal=Vector3.up;p=n<14?new Vector3(-1.86f+(n%7)*.62f,.95f,n<7?-1.35f:1.35f):new Vector3(n<16?-2.20f:2.20f,.95f,n%2==0?-.65f:.65f);}
if(f==7){normal=n<9?Vector3.left:Vector3.right;int k=n%9;p=new Vector3(n<9?-2.45f:2.45f,-.72f+(k/3)*.53f+(k%2==0?.015f:-.015f),-1f+(k%3));}
if(f==11){normal=Vector3.down;p=new Vector3(-1.30f+(n%5)*.65f,-1.70f,-.8f+(n/5)*.8f+(n%2==0?.015f:-.015f));}
if(f<3||f==7||f==11){h.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);h.transform.localPosition=SeatOnPart(toy,plates[f],p,normal);}
h.Recolor((ScrewColorId)r.Colors[f][n],palette[r.Colors[f][n]]);h.Initialize((ScrewColorId)r.Colors[f][n]);}
plates[f].Configure(heads.ToArray(),f==0||f==5||f==6||f==9?Vector3.back:f==1?Vector3.forward:f==11?Vector3.down:Vector3.up);plates[f].RefreshObstructions();}
screws.Clear();foreach(var part in plates)screws.AddRange(part.Fasteners);
}
}}

