using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private string[] StarterHintNames;
        private ScrewColorId[] StarterTrays => BoardId==ThreeDBoardProgress.Radio
            ? new[]{ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Red}
            : new[]{ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Red,ScrewColorId.Yellow,ScrewColorId.Yellow,ScrewColorId.Blue,ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Red,ScrewColorId.Blue,ScrewColorId.Yellow,ScrewColorId.Red,ScrewColorId.Blue};

        private void ExpandStarter(Transform toy,List<Radio3DScrew> screws,ref Radio3DPlate[] plates)
        {
            bool car=BoardId==ThreeDBoardProgress.ToyCar;
            var paint=Material(car?new Color(.88f,.12f,.075f):new Color(.035f,.48f,.48f));
            var trim=Material(new Color(.95f,.87f,.68f));var dark=Material(new Color(.07f,.10f,.12f));
            var colors=new[]{Material(TrayColor(ScrewColorId.Red)),Material(TrayColor(ScrewColorId.Blue)),Material(TrayColor(ScrewColorId.Yellow))};
            int oldCount=plates.Length;System.Array.Resize(ref plates,oldCount+2);
            for(int n=0;n<2;n++)
            {
                plates[oldCount+n]=new GameObject(n==0?"Top Service Assembly":"Underside Service Assembly").AddComponent<Radio3DPlate>();
                plates[oldCount+n].transform.SetParent(toy,false);
                RoundedBody(n==0?"Top Service Cover":"Underside Service Cover",plates[oldCount+n].transform,
                    car?new Vector3(n==0?-.3f:0,n==0?.99f:-.54f,0):new Vector3(0,n==0?1.275f:-1.285f,-.50f),
                    car?new Vector3(n==0?1.22f:2.7f,.045f,n==0?1.14f:1.05f):new Vector3(1.9f,.045f,.48f),.02f,n==0?paint:trim);
            }
            var groups=new List<Radio3DScrew[]>();
            string[] prefixes=car?new[]{"Near","Far","Rear","Nose","Inner","Roof","Underbody"}:new[]{"Front","Back","Left","Right","Inner","Circuit","Top","Underside"};
            int[][] pattern=car?new[]{new[]{2,2,0,2,1,0},new[]{1,2,0,1,2,0},new[]{0,0,2,0,1,1},new[]{2,2,1,2,0,0},new[]{0,1,1,0,1,0},new[]{0,1,0,0,1,2},new[]{2,1,1,2,1,1}}
                :new[]{new[]{0,0,0,1,1,1},new[]{2,2,2,0,0,0},new[]{1,1,1},new[]{2,2,2},new[]{0,0,0},new[]{1,1,1},new[]{2,2,2},new[]{0,0,0}};
            for(int face=0;face<plates.Length;face++)
            {
                var old=face<oldCount?plates[face].Fasteners:new Radio3DScrew[0];
                var fasteners=new Radio3DScrew[pattern[face].Length];
                for(int i=0;i<fasteners.Length;i++)
                {
                    Vector3 normal=face==oldCount?Vector3.up:face==oldCount+1?Vector3.down:
                        car?(face==0||face==4?Vector3.back:face==1?Vector3.forward:face==2?Vector3.left:Vector3.right):
                        face==0||face>=4?Vector3.back:face==1?Vector3.forward:face==2?Vector3.left:Vector3.right;
                    Vector3 position;
                    if(!car)
                    {
                        position=face<2?new Vector3((i%3-1)*1.30f,i<3?.78f:-.88f,face==0?-1.105f:1.04f):
                            face<4?new Vector3(face==2?-1.83f:1.83f,i==0?.65f:i==1?-.65f:0,i<2?-.48f:.48f):
                            face<6?old[i].transform.localPosition:new Vector3((i-1)*.65f,face==6?1.345f:-1.355f,-.50f);
                    }
                    else if(face==2)position=new Vector3(-2.29f,i<3?.15f:-.22f,(i%3-1)*.55f);
                    else if(face<oldCount && i<3)
                    {position=old[i].transform.localPosition;normal=old[i].transform.localRotation*Vector3.up;}
                    else if(face<2)position=new Vector3(i==3?-.72f:i==4?.72f:0,i==5?-.26f:.46f,face==0?-.99f:.99f);
                    else if(face<4)position=new Vector3(face==2?-2.29f:2.29f,i==5?-.25f:.32f,i==3?-.50f:.50f);
                    else if(face==4)position=new Vector3((i-4)*.70f,-.36f,-.82f);
                    else if(face==5)position=new Vector3(-.70f+(i%3)*.4f,1.045f,i<3?-.40f:.40f);
                    else position=new Vector3((i%3-1)*1.05f,-.61f,i<3?-.38f:.38f);
                    var screw=i<old.Length?old[i]:Screw(prefixes[face]+" "+i,toy,position,normal,colors[pattern[face][i]],dark);
                    screw.transform.localPosition=position;screw.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);
                    screw.Recolor((ScrewColorId)pattern[face][i],colors[pattern[face][i]]);
                    screw.Initialize((ScrewColorId)pattern[face][i],face==4?plates[0]:!car&&face==5?plates[4]:null);
                    fasteners[i]=screw;if(i>=old.Length)screws.Add(screw);
                }
                groups.Add(fasteners);
                plates[face].Configure(fasteners,face==oldCount?Vector3.up:face==oldCount+1?Vector3.down:face<2?face==0?Vector3.back:Vector3.forward:face==2?Vector3.left:face==3?Vector3.right:Vector3.back);
            }
            if(car)
            {
                // The roof is a real cover over the cabin service screws, not a logical lock.
                foreach(Transform item in toy.GetComponentsInChildren<Transform>())
                    if(item.name=="Race Roof" || item.name=="Roof Racing Stripe" || item.name=="Cabin")item.SetParent(plates[1].transform,true);
            }
            foreach(var plate in plates)plate.RefreshObstructions();
            var hints=new List<string>();foreach(var group in groups)foreach(var screw in group)hints.Add(screw.name);StarterHintNames=hints.ToArray();
            if(car)toy.localRotation=Quaternion.Euler(-12,25,0);
        }
    }
}
