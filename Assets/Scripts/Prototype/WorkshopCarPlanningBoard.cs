using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        // Car is the surface-led difficulty benchmark. Radio keeps its approved recipe.
        private ScrewColorId[] CarPlanningTrays;
        private void ExpandCarPlanning(Transform toy, List<Radio3DScrew> screws, ref Radio3DPlate[] plates)
        {
            var cream = Material(new Color(.95f,.87f,.68f));
            var dark = Material(new Color(.07f,.10f,.12f));
            var colors = new[]{Material(TrayColor(ScrewColorId.Red)),Material(TrayColor(ScrewColorId.Blue)),Material(TrayColor(ScrewColorId.Yellow)),Material(TrayColor(ScrewColorId.Green)),Material(TrayColor(ScrewColorId.Purple))};
            var all = new List<Radio3DPlate>(plates);

            for(int face=0;face<plates.Length;face++)
            {
                var fasteners = new List<Radio3DScrew>(plates[face].Fasteners);
                int extra = face<2?3:face==4||face==6?6:0;
                for(int n=0;n<extra;n++)
                {
                    Vector3 position, normal;
                    if(face<2){position=new Vector3(-.95f+n*.65f,.85f,face==0?-.80f:.80f);normal=face==0?Vector3.back:Vector3.forward;}
                    else if(face==4){position=Vector3.zero;normal=Vector3.back;}
                    else {position=new Vector3(n<3?-1.65f:1.65f,-.72f,(n%3-1)*.42f);normal=Vector3.down;}
                    string prefix=face==0?"Near":face==1?"Far":face==4?"Inner":"Underbody";
                    var screw=Screw(prefix+" "+fasteners.Count,toy,position,normal,colors[0],dark);
                    screw.Initialize(ScrewColorId.Red);fasteners.Add(screw);screws.Add(screw);
                }
                if(face==4)
                {
                    for(int n=0;n<fasteners.Count;n++)
                    {
                        var screw=fasteners[n];screw.transform.localPosition=new Vector3((n%4-1.5f)*.48f,.36f-(n/4)*.32f,-.85f);
                        screw.Initialize(screw.ColorId,plates[0]);
                    }
                }
                plates[face].Configure(fasteners.ToArray(),face<2?face==0?Vector3.back:Vector3.forward:face==2?Vector3.left:face==3?Vector3.right:face==5?Vector3.up:face==6?Vector3.down:Vector3.back);

            }
            // Wheel heads fit a wide triangle; they do not overlap like a six-head ring would.
            foreach(float side in new[]{-1f,1f})foreach(float axle in new[]{-1.35f,1.35f})
            {
                string label=(side<0?"Near":"Far")+(axle<0?" Rear Wheel":" Front Wheel");
                var plate=new GameObject(label+" Assembly").AddComponent<Radio3DPlate>();plate.transform.SetParent(toy,false);all.Add(plate);
                foreach(var item in toy.GetComponentsInChildren<Transform>())
                    if((item.name=="Wheel"||item.name=="Wheel Hub"||item.name=="Cream Wheel Rim"||item.name=="Race Wheel Spoke") && Mathf.Abs(item.localPosition.x-axle)<.3f && Mathf.Sign(item.localPosition.z)==side)item.SetParent(plate.transform,true);
                var fasteners=new Radio3DScrew[3];
                for(int n=0;n<3;n++)
                {
                    float angle=(90+n*120)*Mathf.Deg2Rad;
                    var pos=new Vector3(axle+Mathf.Cos(angle)*.29f,-.65f+Mathf.Sin(angle)*.29f,side*1.21f);
                    fasteners[n]=Screw(label+" "+n,toy,pos,side<0?Vector3.back:Vector3.forward,colors[2],dark);
                    fasteners[n].Initialize(ScrewColorId.Yellow);screws.Add(fasteners[n]);
                }
                foreach(var collider in plate.GetComponentsInChildren<CapsuleCollider>())
                {
                    collider.enabled=false;
                    var mesh=collider.gameObject.AddComponent<MeshCollider>();mesh.sharedMesh=collider.GetComponent<MeshFilter>().sharedMesh;
                }
                plate.Configure(fasteners,side<0?Vector3.back:Vector3.forward);
            }
            for(int deck=0;deck<2;deck++)
            {
                string label=deck==0?"Hood Service":"Rear Deck";
                var plate=new GameObject(label+" Assembly").AddComponent<Radio3DPlate>();plate.transform.SetParent(toy,false);all.Add(plate);
                foreach(var item in toy.GetComponentsInChildren<Transform>())
                    if(deck==0?(item.name=="Hood"||item.name=="Hood Racing Stripe"):(item.name=="Trunk"||item.name=="Trunk Racing Stripe"))item.SetParent(plate.transform,true);
                var fasteners=new Radio3DScrew[6];
                for(int n=0;n<6;n++)
                {
                    float x=deck==0?(n<3?.98f:1.78f):(n<3?-1.83f:-1.35f);
                    float y=deck==0?.55f-(x-1.38f)*.105f+.18f:.72f;
                    var pos=new Vector3(x,y,(n%3-1)*.53f);
                    var normal=deck==0?Quaternion.Euler(0,0,-6)*Vector3.up:Vector3.up;
                    fasteners[n]=Screw(label+" "+n,toy,pos,normal,colors[n%3],dark);fasteners[n].Initialize((ScrewColorId)(n%3));screws.Add(fasteners[n]);
                }
                plate.Configure(fasteners,Vector3.up);
            }
            plates=all.ToArray();
            // Mixed colors reward exploring the body and wheels as new orders appear.
            int[][] pattern={
                new[]{4,4,0,4,1,0,3,0,1},
                new[]{1,0,0,3,0,2,2,3,3},
                new[]{2,3,3,3,0,0},
                new[]{0,4,4,4,1,1},
                new[]{1,1,1,0,1,0,0,3,1,2,3,2},
                new[]{2,3,2,1,2,4},
                new[]{4,1,1,4,1,3,3,3,2,2,2,4},
                new[]{4,4,2},
                new[]{2,2,3},
                new[]{3,2,2},
                new[]{2,4,4},
                new[]{1,2,4,3,0,1},
                new[]{3,0,1,3,0,1}};
            for(int face=0;face<plates.Length;face++)for(int n=0;n<plates[face].Fasteners.Length;n++)plates[face].Fasteners[n].Recolor((ScrewColorId)pattern[face][n],colors[pattern[face][n]]);
            // 15 red/purple and 18 blue/yellow/green: all 84 screws finish whole trays.
            CarPlanningTrays=System.Array.ConvertAll(new[]{0,1,2,0,1,1,0,0,2,3,3,1,2,0,1,4,3,4,2,4,3,3,4,4,2,3,2,1},c=>(ScrewColorId)c);
            foreach(var plate in plates)plate.RefreshObstructions();
            StarterHintNames=ToyCar3DPrototypeBootstrap.Solution;
            ConfigureCarBodyParts(toy,plates);
        }

        private void ConfigureCarBodyParts(Transform toy,Radio3DPlate[] plates)
        {
            var silver=Material(new Color(.48f,.57f,.61f));
            plates[11].DisplayNameOverride="Hood";plates[12].DisplayNameOverride="Trunk";
            // The hood and trunk themselves cover these service screws; no added clips or frames.
            for(int n=1;n<=2;n++)
            {
                MoveCarHead(plates[3].Fasteners[n],new Vector3(1.38f,.50f,n==1?-.45f:.45f),Vector3.up,plates[11]);
                MoveCarHead(plates[2].Fasteners[n],new Vector3(-1.30f,.50f,n==1?-.38f:.38f),Vector3.up,plates[12]);
            }
            // Keep the trunk fasteners outside the spoiler's footprint; its service heads sit below.
            for(int n=0;n<6;n++)
                MoveCarHead(plates[12].Fasteners[n],n<3?new Vector3(-1.30f,.72f,(n-1)*.53f):new Vector3(-1.85f+(n-3)*.30f,.55f,-.89f),n<3?Vector3.up:Vector3.back,null);
            RoundedBody("Engine Service Deck",plates[3].transform,new Vector3(1.38f,.40f,0),new Vector3(1.05f,.05f,1.20f),.02f,silver);
            RoundedBody("Rear Lamp Service Deck",plates[2].transform,new Vector3(-1.60f,.40f,0),new Vector3(.65f,.05f,1.20f),.02f,silver);
            foreach(var item in toy.GetComponentsInChildren<Transform>())
                if(item.name=="Hood Screw Seat") { item.gameObject.SetActive(false); }
            foreach(var plate in plates)plate.RefreshObstructions();
        }
        private static void MoveCarHead(Radio3DScrew screw,Vector3 position,Vector3 normal,Radio3DPlate cover)
        {screw.transform.localPosition=position;screw.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);screw.Initialize(screw.ColorId,cover);}
    }
}
