using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private void ReduceCarTo54(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            int[][] keep={new[]{0,1,2,3,4,5},new[]{0,1,2,3,4,5},new[]{0,1,2},new[]{0,1,2},
                new[]{0,2,4,6,8,10},new[]{0,1,2},new[]{0,1,2,3,4,5},
                new[]{0,1,2},new[]{0,1,2},new[]{0,1,2},new[]{0,1,2},new[]{0,1,2,3,4,5},new[]{0,1,2}};
            for(int f=0;f<plates.Length;f++)
            {
                var original=plates[f].Fasteners;var retained=new List<Radio3DScrew>();
                for(int n=0;n<original.Length;n++)
                {
                    if(System.Array.IndexOf(keep[f],n)>=0)retained.Add(original[n]);
                    else {screws.Remove(original[n]);original[n].gameObject.SetActive(false);Destroy(original[n].gameObject);}
                }
                for(int n=0;n<retained.Count;n++)
                {
                    var s=retained[n];Vector3 normal=toy.InverseTransformDirection(s.transform.up);
                    Vector3 position=s.transform.localPosition;
                    if(f<2)position=new Vector3(n<3?(n-1)*1.30f:(n-4)*.75f,n<3?.32f:-.15f,f==0?-.99f:.99f);
                    if(f==4)position=new Vector3((n%3-1)*.85f,n<3?.30f:-.22f,-.85f);
                    if(f==5)position=new Vector3(-.7f+n*.4f,1.05f,0);
                    if(f==6)position=new Vector3((n%3-1)*.90f,-.61f,n<3?-.30f:.30f);
                    if(f==12)position=new Vector3(-1.34f,.72f,(n-1)*.53f);
                    s.transform.localPosition=position;
                    // Find the real surface of this removable assembly, rather than leaving
                    // the old outward offset from a different version of the body shape.
                    Physics.SyncTransforms();Vector3 direction=toy.TransformDirection(normal);
                    var ray=new Ray(s.transform.position+direction*2,-direction);float nearest=float.PositiveInfinity;
                    Vector3 seated=s.transform.position;bool found=false;
                    foreach(var collider in plates[f].GetComponentsInChildren<Collider>())
                    {
                        if(!collider.enabled || collider.isTrigger || collider.GetComponentInParent<Radio3DScrew>()!=null)continue;
                        if(collider.Raycast(ray,out var hit,4) && hit.distance<nearest)
                        {nearest=hit.distance;seated=hit.point+direction*.04f;found=true;}
                    }
                    if(!found)throw new System.InvalidOperationException("No Car surface for "+s.name);
                    s.transform.position=seated;
                    Radio3DPlate cover=f==4?plates[0]:(f==2 || f==3) && n>0?plates[f==2?12:11]:null;
                    s.Initialize(s.ColorId,cover);
                }
                Vector3 outward=f==0?Vector3.back:f==1?Vector3.forward:f==2?Vector3.left:f==3?Vector3.right:f==6?Vector3.down:f>=7&&f<=10?(f<9?Vector3.back:Vector3.forward):Vector3.up;
                plates[f].Configure(retained.ToArray(),outward);plates[f].RefreshObstructions();
            }
        }
    }
}
