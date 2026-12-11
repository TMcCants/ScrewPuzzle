using System.Collections.Generic;
using UnityEngine;
namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        private ScrewColorId[] JukeboxSodaTrays;
        private string[] JukeboxSodaHints;
        private void ExpandJukeboxSoda(Transform toy,List<Radio3DScrew> screws,Radio3DPlate[] plates)
        {
            bool jukebox=BoardId==ThreeDBoardProgress.Jukebox;var r=new WorkshopJukeboxSodaRecipe(jukebox);
            var colors=new Material[5];for(int c=0;c<5;c++)colors[c]=Material(TrayColor((ScrewColorId)c));var dark=Material(new Color(.06f,.10f,.14f));
            if(!jukebox)foreach(var item in toy.GetComponentsInChildren<Transform>())
                if(item.name.StartsWith("Ivory Fastener Mount ") || item.name.StartsWith("Dark Fastener Seat "))DestroyImmediate(item.gameObject);
            foreach(var child in new List<Transform>(Children(toy)))
                if(child.GetComponent<Radio3DPlate>()==null && child.GetComponent<Radio3DScrew>()==null)child.SetParent(plates[9].transform,true);
            Mesh rimMesh=jukebox?null:CreateSodaContrastRim();var rimMaterial=jukebox?null:Material(new Color(1f,.94f,.79f));
            Physics.SyncTransforms();
            for(int f=0;f<plates.Length;f++)
            {
                var old=plates[f].Fasteners;var group=new Radio3DScrew[r.Counts[f]];
                for(int n=0;n<group.Length;n++)
                {
                    Vector3 normal;var pos=jukebox?JukeboxSocket(f,n,out normal):SodaSocket(f,n,out normal);pos=SeatOnPart(toy,plates[f],pos,normal);int c=r.Colors[f][n];
                    var s=n<old.Length?old[n]:Screw(r.Names[f]+" "+n,toy,pos,normal,colors[c],dark);
                    if(n>=old.Length){s.transform.Find("Head").localScale/=jukebox?.70f:.80f;s.transform.Find("Slot").localScale/=jukebox?.70f:.80f;}
                    s.transform.localPosition=pos;s.transform.localRotation=Quaternion.FromToRotation(Vector3.up,normal);s.Recolor((ScrewColorId)c,colors[c]);
                    var head=s.transform.Find("Head");DestroyImmediate(head.GetComponent<CapsuleCollider>());head.gameObject.AddComponent<MeshCollider>().sharedMesh=head.GetComponent<MeshFilter>().sharedMesh;
                    if(!jukebox)
                    {
                        // A thin painted edge follows the head, including during removal. No collider or locking geometry.
                        var rim=new GameObject("Contrast Rim",typeof(MeshFilter),typeof(MeshRenderer));rim.transform.SetParent(s.transform,false);rim.transform.localPosition=-Vector3.up*.013f;
                        rim.GetComponent<MeshFilter>().sharedMesh=rimMesh;rim.GetComponent<MeshRenderer>().sharedMaterial=rimMaterial;
                    }
                    int cover=jukebox?f==2 && n>=18?0:f==3?2:f==4?3:f==5?1:f==6?5:f==7?1:f==8?7:-1:
                        f==2 && n>=18?0:f==3?2:f==4?3:f==6?5:f==7?1:f==8?7:-1;
                    s.Initialize((ScrewColorId)c,cover<0?null:plates[cover]);group[n]=s;if(n>=old.Length)screws.Add(s);
                }
                plates[f].Configure(group,group[0].transform.localRotation*Vector3.up);
            }
            JukeboxSodaTrays=System.Array.ConvertAll(r.Orders,c=>(ScrewColorId)c);JukeboxSodaHints=r.Solution;
            foreach(var p in plates)p.RefreshObstructions();
        }
        private Mesh CreateSodaContrastRim()
        {
            const int segments=40;var vertices=new List<Vector3>();var triangles=new List<int>();
            for(int i=0;i<=segments;i++){float a=i*Mathf.PI*2/segments;var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));vertices.Add(radial*.098f);vertices.Add(radial*.118f);if(i<segments){int j=i*2;triangles.AddRange(new[]{j,j+2,j+1,j+1,j+2,j+3});}}
            var mesh=new Mesh{name="Soda Screw Contrast Edge"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();modelMeshes.Add(mesh);return mesh;
        }
        private static Vector3 JukeboxSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                var xs=new[]{-1f,-.70f,.70f,1f};if(n<4)return new Vector3(xs[n],.32f,-1.1f);
                if(n<8){normal=Vector3.up;return new Vector3(xs[n-4],.6f,-.87f);}
                if(n<10)return new Vector3(0,n==8?.18f:-.28f,-1.1f);
                normal=n==10?Vector3.left:Vector3.right;return new Vector3(n==10?-1.4f:1.4f,.32f,-.87f);
            }
            if(f==1){float a=(7.5f+(n%12)*15)*Mathf.Deg2Rad;normal=n<12?Vector3.back:Vector3.forward;float radius=n<12?1.38f:1.34f;return new Vector3(Mathf.Cos(a)*radius,.90f+Mathf.Sin(a)*radius,n<12?-.8f:.9f);}
            if(f==2){float x=(n%6-2.5f)*.4f,y=-1.30f+(n/6)*.37f;if(n==8 || n==9){x=n==8?-.35f:.35f;y=-.76f;}if(n==20 || n==21)x=n==20?-.12f:.12f;return new Vector3(x,y,-.95f);}
            if(f==3){if(n<10)return new Vector3(n<5?-.95f:.95f,-1.25f+(n%5)*.29f,-.7f);return new Vector3((n%4-1.5f)*.40f,n<14?-1.34f:.04f,-.7f);}
            if(f==4)return new Vector3((n%6-2.5f)*.36f,new[]{-1.28f,-.30f,.02f}[n/6],-.4f);
            if(f==5){if(n<12)return new Vector3((n%6-2.5f)*.40f,n<6?1.58f:.43f,-.8f);return new Vector3(n<15?-1.10f:1.10f,.76f+(n%3)*.30f,-.8f);}
            if(f==6){if(n<6)return new Vector3((n%6-2.5f)*.36f,1.50f,-.4f);if(n<14)return new Vector3(n<10?-1f:1f,.60f+((n-6)%4)*.23f,-.4f);return new Vector3(new[]{-.72f,-.48f,.48f,.72f}[n-14],.52f,-.4f);}
            if(f==7){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.4f,new[]{.30f,.85f,1.15f,1.45f}[n/6],.8f);}
            if(f==8){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.36f,new[]{.32f,.92f,1.40f}[n/6],.5f);}
            normal=Vector3.down;return new Vector3((n%6-2.5f)*.36f,-2.1f,(n/6-1)*.40f);
        }
        private static Vector3 SodaSocket(int f,int n,out Vector3 normal)
        {
            normal=Vector3.back;
            if(f==0)
            {
                if(n<6)return new Vector3((n%6-2.5f)*.44f,.91f,-1.15f);
                if(n<9)return new Vector3((n-7)*.78f,.65f,-1.3f);
                if(n<11){normal=n==9?Vector3.left:Vector3.right;return new Vector3(n==9?-1.6f:1.6f,.91f,-.82f);}
                return new Vector3(0,.24f,-1.1f);
            }
            if(f==1)
            {
                if(n<6)return new Vector3((n%6-2.5f)*.40f,1.28f,-1f);
                if(n<12){normal=Vector3.up;return new Vector3((n%6-2.5f)*.40f,1.8f,.03f);}
                if(n<18){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.40f,1.29f,1f);}
                normal=n<21?Vector3.left:Vector3.right;return new Vector3(n<21?-1.8f:1.8f,1.29f,-.4f+(n%3)*.40f);
            }
            if(f==2)return new Vector3((n%6-2.5f)*.42f,.08f+(n/6)*.28f,-.85f);
            if(f==3 || f==4)return new Vector3((n%6-2.5f)*(f==3?.42f:.38f),new[]{.08f,.47f,.86f}[n/6],f==3?-.5f:-.2f);
            if(f==5)
            {
                if(n<5){normal=Vector3.up;return new Vector3(new[]{-1.24f,-.84f,0,.84f,1.24f}[n],-.8f,-1.02f);}
                if(n<15)return new Vector3((n%5-2)*.52f,n<5?-.945f:-.93f+(n/5)*.24f,-1.15f);
                normal=Vector3.up;return new Vector3(n%6==0?-1.04f:n%6==5?1.04f:(n%6-2.5f)*.42f,-.8f,-1.16f);
            }
            if(f==6){if(n<12){float x=(n%6-2.5f)*.4f,y=n<6?-.85f:-.51f;if(n==2 || n==3){x=n==2?-.25f:.25f;y=-.93f;}return new Vector3(x,y,-.7f);}normal=Vector3.up;return new Vector3((n%6-2.5f)*.4f,-.8f,.10f);}
            if(f==7){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.42f,.04f+(n/6)*.30f,.75f);}
            if(f==8){normal=Vector3.forward;return new Vector3((n%6-2.5f)*.38f,new[]{.10f,.51f,.92f}[n/6],.65f);}
            if(n<18){normal=Vector3.down;return new Vector3((n%6-2.5f)*.38f,-1.85f,(n/6-1)*.40f);}
            return new Vector3((n-19)*.90f,-1.35f,-1.1f);
        }
    }
    internal sealed class WorkshopJukeboxSodaRecipe
    {
        internal readonly string[] Names,Solution;internal readonly int[] Counts,Orders;internal readonly int[][] Colors;
        internal WorkshopJukeboxSodaRecipe(bool jukebox)
        {
            Names=jukebox?Jukebox3DPrototypeBootstrap.Groups:SodaFountain3DPrototypeBootstrap.Groups;
            Counts=jukebox?new[]{12,24,24,18,18,18,18,24,18,18}:new[]{12,24,24,18,18,21,18,24,18,21};
            // Actual console/tap hardware hides each starting color's ninth match.
            // Four waiting screws reveal them; all five colors balance with complete trays.
            if(jukebox)
            {
                Colors=new[]{new[]{0,0,0,2,1,0,4,2,1,1,1,3},new[]{2,4,4,2,0,4,3,3,2,4,4,3,2,2,3,3,0,4,3,4,2,4,3,3},new[]{3,4,3,2,2,1,4,2,2,4,2,0,3,4,4,3,3,2,2,4,0,1,2,4},new[]{4,1,0,4,1,0,0,0,1,1,1,0,1,2,3,0,3,2},new[]{1,1,2,3,3,0,2,0,0,1,1,4,3,3,1,2,2,0},new[]{0,3,2,3,3,4,1,0,0,1,1,1,2,0,0,3,0,0},new[]{2,1,4,0,0,3,1,0,3,1,0,1,3,0,3,0,0,1},new[]{3,4,3,4,4,2,3,1,1,0,4,1,1,2,4,0,3,0,4,1,3,4,4,4},new[]{0,3,2,1,1,3,2,0,2,4,2,2,1,0,1,1,2,1},new[]{4,2,1,1,2,2,4,3,2,3,4,4,0,2,2,3,3,4}};
                Orders=new[]{0,1,0,1,0,1,2,3,2,3,4,3,4,2,4,2,1,4,4,0,1,4,3,0,1,1,2,0,2,4,2,2,0,0,1,4,4,4,3,3,3,4,1,3,1,0,0,1,3,3,2,4,0,0,2,2,2,3,3,3,2,0,1,1};
                Solution=new[]{"Selection Console 0","Selection Console 1","Selection Console 2","Selection Console 4","Selection Console 5","Selection Console 8","Selection Console 9","Selection Console 10","Speaker Grille 5","Speaker Grille 11","Crown Hood 4","Crown Hood 16","Rear Cover 19","Service Base 2","Service Base 3","Service Base 12","Selection Console 3","Selection Console 6","Selection Console 7","Selection Console 11","Speaker Grille 20","Speaker Grille 3","Speaker Grille 0","Speaker Grille 2","Speaker Grille 4","Speaker Grille 7","Speaker Grille 8","Speaker Grille 12","Speaker Grille 15","Speaker Grille 16","Speaker Grille 1","Speaker Grille 6","Speaker Grille 21","Speaker Grille 9","Speaker Grille 13","Speaker Grille 14","Speaker Grille 10","Speaker Grille 17","Speaker Grille 18","Speaker Grille 19","Speaker Grille 23","Crown Hood 1","Speaker Grille 22","Crown Hood 0","Crown Hood 3","Crown Hood 6","Crown Hood 7","Crown Hood 11","Crown Hood 2","Crown Hood 5","Crown Hood 9","Crown Hood 10","Crown Hood 17","Crown Hood 19","Record Window 6","Record Window 7","Record Window 8","Record Window 9","Record Window 10","Record Window 11","Speaker Driver 1","Speaker Driver 2","Crown Hood 21","Speaker Driver 0","Speaker Driver 3","Crown Hood 14","Crown Hood 15","Crown Hood 18","Speaker Driver 4","Speaker Driver 5","Speaker Driver 6","Speaker Driver 7","Speaker Driver 8","Speaker Driver 9","Speaker Driver 10","Crown Hood 8","Crown Hood 12","Crown Hood 13","Speaker Driver 11","Speaker Driver 12","Speaker Driver 15","Crown Hood 20","Crown Hood 22","Crown Hood 23","Record Window 0","Record Window 2","Record Window 12","Record Window 5","Rear Cover 1","Rear Cover 3","Speaker Driver 13","Speaker Driver 17","Rear Cover 5","Rear Cover 7","Rear Cover 8","Record Window 13","Record Window 14","Record Window 16","Record Window 17","Rear Cover 9","Rear Cover 13","Rear Cover 15","Rear Cover 11","Rear Cover 12","Service Base 1","Service Base 4","Rear Cover 4","Rear Cover 10","Rear Cover 14","Rear Cover 18","Rear Cover 21","Rear Cover 22","Rear Cover 23","Service Base 0","Service Base 6","Record Window 1","Record Window 3","Record Window 4","Record Window 15","Speaker Driver 14","Speaker Driver 16","Amplifier 0","Amplifier 3","Amplifier 1","Amplifier 9","Amplifier 10","Amplifier 4","Amplifier 11","Amplifier 12","Amplifier 13","Amplifier 14","Record Mechanism 1","Record Mechanism 2","Record Mechanism 6","Amplifier 5","Amplifier 7","Amplifier 8","Amplifier 17","Record Mechanism 3","Record Mechanism 4","Record Mechanism 9","Record Mechanism 11","Record Mechanism 17","Record Mechanism 5","Record Mechanism 8","Record Mechanism 12","Record Mechanism 14","Rear Cover 0","Rear Cover 2","Amplifier 2","Amplifier 6","Amplifier 15","Service Base 10","Service Base 11","Service Base 17","Record Mechanism 7","Record Mechanism 10","Record Mechanism 13","Record Mechanism 15","Record Mechanism 16","Rear Cover 17","Amplifier 16","Record Mechanism 0","Service Base 5","Service Base 8","Service Base 13","Service Base 14","Rear Cover 6","Rear Cover 16","Rear Cover 20","Record Motor 2","Record Motor 6","Record Motor 8","Record Motor 1","Record Motor 5","Record Motor 9","Service Base 7","Record Motor 10","Record Motor 11","Record Motor 16","Record Motor 0","Record Motor 7","Record Motor 13","Record Motor 3","Record Motor 4","Record Motor 12","Record Motor 14","Record Motor 15","Record Motor 17","Service Base 9","Service Base 15","Service Base 16"};
            }
            else
            {
                Colors=new[]{new[]{0,2,1,2,1,1,0,0,0,3,1,4},new[]{2,4,3,4,2,2,4,0,2,4,4,3,3,3,2,4,2,3,4,2,4,0,3,2},new[]{1,4,3,4,3,3,4,2,3,2,2,2,3,3,3,2,1,3,0,1,3,1,0,1},new[]{0,1,0,4,0,1,1,2,1,4,1,2,0,1,1,1,0,1},new[]{4,1,1,1,3,0,0,0,0,3,0,1,2,2,4,4,4,4},new[]{3,2,0,0,4,3,3,4,3,4,0,3,4,3,2,3,4,4,4,4,4},new[]{0,1,0,1,0,0,1,0,1,3,0,0,0,0,0,2,1,2},new[]{4,3,4,2,2,2,3,0,4,4,2,1,0,3,0,1,0,0,3,2,3,1,3,2},new[]{0,0,0,0,1,1,1,1,3,0,2,2,1,1,1,3,1,0},new[]{4,2,3,2,4,3,2,2,4,4,4,2,4,4,3,3,1,3,2,2,2}};
                Orders=new[]{0,1,0,1,0,1,2,3,3,4,2,4,0,2,4,3,1,3,3,3,2,4,3,2,2,3,4,4,4,0,1,0,1,1,4,2,3,3,0,0,2,4,3,1,4,3,2,2,1,4,2,0,2,1,0,3,1,4,0,0,0,4,2,1,0,1};
                Solution=new[]{"Tap Handles 0","Tap Handles 2","Tap Handles 4","Tap Handles 5","Tap Handles 6","Tap Handles 7","Tap Handles 8","Tap Handles 10","Ivory Fascia 0","Cherry Hood 7","Cherry Hood 21","Drip Grate 10","Rear Service Cover 7","Rear Service Cover 11","Rear Service Cover 21","Service Base 16","Tap Handles 1","Tap Handles 3","Tap Handles 9","Tap Handles 11","Ivory Fascia 16","Ivory Fascia 7","Ivory Fascia 2","Ivory Fascia 4","Ivory Fascia 5","Ivory Fascia 8","Ivory Fascia 12","Ivory Fascia 1","Ivory Fascia 3","Ivory Fascia 9","Ivory Fascia 10","Ivory Fascia 11","Ivory Fascia 6","Ivory Fascia 18","Ivory Fascia 22","Cherry Hood 1","Cherry Hood 3","Ivory Fascia 15","Cherry Hood 0","Cherry Hood 4","Cherry Hood 6","Cherry Hood 9","Cherry Hood 10","Ivory Fascia 13","Ivory Fascia 14","Ivory Fascia 17","Ivory Fascia 19","Ivory Fascia 21","Ivory Fascia 23","Ivory Fascia 20","Cherry Hood 2","Cherry Hood 11","Cherry Hood 12","Cherry Hood 13","Cherry Hood 17","Cherry Hood 22","Syrup Manifold 0","Syrup Manifold 2","Cherry Hood 5","Cherry Hood 8","Cherry Hood 14","Cherry Hood 15","Cherry Hood 18","Cherry Hood 20","Drip Grate 0","Drip Grate 5","Cherry Hood 16","Cherry Hood 19","Cherry Hood 23","Syrup Manifold 7","Syrup Manifold 11","Drip Grate 1","Drip Grate 6","Drip Grate 8","Drip Grate 11","Syrup Manifold 3","Syrup Manifold 9","Drip Grate 4","Drip Grate 7","Drip Grate 9","Drip Grate 12","Drip Grate 13","Drip Grate 15","Drip Grate 16","Drip Grate 17","Drip Grate 18","Syrup Manifold 4","Syrup Manifold 12","Syrup Manifold 16","Syrup Manifold 1","Syrup Manifold 5","Syrup Manifold 6","Drip Grate 2","Drip Grate 3","Rear Service Cover 1","Syrup Manifold 8","Syrup Manifold 10","Syrup Manifold 13","Syrup Manifold 14","Syrup Manifold 15","Syrup Manifold 17","Cooling Coil 0","Cooling Coil 5","Cooling Coil 12","Cooling Coil 13","Cooling Coil 14","Cooling Coil 15","Cooling Coil 4","Cooling Coil 9","Drip Grate 14","Rear Service Cover 6","Rear Service Cover 13","Rear Service Cover 18","Cooling Coil 6","Cooling Coil 7","Cooling Coil 8","Cooling Coil 10","Rear Service Cover 12","Rear Service Cover 14","Rear Service Cover 3","Rear Service Cover 4","Rear Service Cover 5","Cooling Coil 16","Cooling Coil 17","Drip Grate 19","Rear Service Cover 20","Rear Service Cover 22","Service Base 2","Cooling Coil 1","Cooling Coil 2","Cooling Coil 3","Drip Grate 20","Drain Basin 9","Rear Service Cover 0","Rear Service Cover 2","Rear Service Cover 10","Rear Service Cover 19","Rear Service Cover 23","Service Base 1","Service Base 3","Service Base 5","Service Base 6","Cooling Coil 11","Drain Basin 1","Drain Basin 3","Rear Service Cover 8","Rear Service Cover 9","Service Base 0","Service Base 7","Service Base 11","Service Base 14","Service Base 15","Drain Basin 0","Drain Basin 2","Drain Basin 4","Service Base 18","Drain Basin 6","Drain Basin 8","Rear Service Cover 15","Drain Basin 5","Drain Basin 7","Drain Basin 10","Service Base 17","Service Base 19","Service Base 20","Drain Basin 11","Rear Service Cover 16","Rear Service Cover 17","Carbonator Pump 8","Carbonator Pump 10","Carbonator Pump 4","Carbonator Pump 5","Carbonator Pump 6","Carbonator Pump 15","Carbonator Pump 0","Carbonator Pump 1","Carbonator Pump 2","Carbonator Pump 3","Carbonator Pump 9","Carbonator Pump 17","Service Base 4","Service Base 8","Service Base 9","Carbonator Pump 11","Service Base 10","Service Base 12","Service Base 13","Carbonator Pump 7","Carbonator Pump 12","Carbonator Pump 13","Carbonator Pump 14","Carbonator Pump 16","Drain Basin 12","Drain Basin 13","Drain Basin 14","Drain Basin 15","Drain Basin 16","Drain Basin 17"};
            }
        }
    }
}

