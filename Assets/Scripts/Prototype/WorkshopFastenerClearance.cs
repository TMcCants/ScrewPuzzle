using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    // Small clearance reliefs in trim around an already accessible fastener.
    // Colliders and assembly ownership stay unchanged; this removes only decorative
    // overlap at the visible head, preserving every existing removal dependency.
    internal static class WorkshopFastenerClearance
    {
        [Serializable] internal sealed class Relief
        {
            public string level,screw,surfaceOwner,mesh;
            public int total;
            public float depth;
            public Vector3 at;
        }
        [Serializable] private sealed class Data { public Relief[] reliefs; }
        private static Data cached;
        private struct Vertex
        {
            public Vector3 position,normal;
            public Vector2 uv;
            public static Vertex Lerp(Vertex a,Vertex b,float t)=>new Vertex{position=Vector3.Lerp(a.position,b.position,t),normal=Vector3.Lerp(a.normal,b.normal,t).normalized,uv=Vector2.Lerp(a.uv,b.uv,t)};
        }
        internal static void Apply(string level,Transform model,List<Radio3DScrew> heads,List<Mesh> ownedMeshes)
        {
            if(cached==null)
            {
                var resource=Resources.Load<TextAsset>("WorkshopFastenerClearance");
                cached=resource==null?new Data():JsonUtility.FromJson<Data>(resource.text);
            }
            foreach(var relief in cached.reliefs ?? Array.Empty<Relief>())
            {
                if(relief.level!=level || relief.total!=heads.Count)continue;
                var head=heads.Find(s=>s.name==relief.screw);if(head==null)continue;
                if(Vector3.Distance(model.InverseTransformPoint(head.transform.position),relief.at)>.001f)continue;
                var visual=head.transform.Find("Head Visual");
                var center=model.InverseTransformPoint(visual.TransformPoint(Vector3.up*.8f));
                var outward=model.InverseTransformDirection(head.transform.up).normalized;
                var across=model.InverseTransformDirection(head.transform.right).normalized;
                var along=Vector3.Cross(outward,across).normalized;
                float radius=visual.GetComponent<MeshFilter>().sharedMesh.bounds.extents.x*model.InverseTransformVector(visual.TransformVector(Vector3.right)).magnitude*1.25f;
                foreach(var renderer in model.GetComponentsInChildren<MeshRenderer>())
                {
                    if(renderer.name!=relief.mesh || renderer.GetComponentInParent<Radio3DPlate>()?.name!=relief.surfaceOwner)continue;
                    var filter=renderer.GetComponent<MeshFilter>();if(filter==null)continue;
                    var mesh=Cut(filter.sharedMesh,filter.transform,model,center,outward,across,along,radius,relief.depth);
                    if(mesh==null)continue;filter.sharedMesh=mesh;ownedMeshes.Add(mesh);
                }
            }
        }
        private static Mesh Cut(Mesh original,Transform surface,Transform model,Vector3 center,Vector3 outward,Vector3 across,Vector3 along,float radius,float depth)
        {
            const int sides=24;
            var normals=new Vector3[sides+2];var distances=new float[sides+2];
            for(int n=0;n<sides;n++){float angle=n*Mathf.PI*2/sides;normals[n]=across*Mathf.Cos(angle)+along*Mathf.Sin(angle);distances[n]=radius;}
            normals[sides]=-outward;distances[sides]=.002f;
            normals[sides+1]=outward;distances[sides+1]=depth;
            var vertices=original.vertices;var sourceNormals=original.normals;var uv=original.uv;var triangles=original.triangles;
            var output=new List<Vertex>();var indices=new List<int>();bool changed=false;
            for(int n=0;n<triangles.Length;n+=3)
            {
                var polygon=new List<Vertex>(3);
                for(int k=0;k<3;k++){int i=triangles[n+k];polygon.Add(new Vertex{position=model.InverseTransformPoint(surface.TransformPoint(vertices[i])),normal=sourceNormals.Length==vertices.Length?sourceNormals[i]:Vector3.up,uv=uv.Length==vertices.Length?uv[i]:Vector2.zero});}
                var originalTriangle=polygon;var outside=new List<List<Vertex>>();
                for(int plane=0;plane<normals.Length && polygon.Count>0;plane++)
                {
                    var inside=new List<Vertex>();var rejected=new List<Vertex>();
                    for(int k=0;k<polygon.Count;k++)
                    {
                        var a=polygon[k];var b=polygon[(k+1)%polygon.Count];
                        float da=Vector3.Dot(normals[plane],a.position-center)-distances[plane],db=Vector3.Dot(normals[plane],b.position-center)-distances[plane];
                        if(da<=0)inside.Add(a);else rejected.Add(a);
                        if((da<0 && db>0)||(da>0 && db<0)){var crossing=Vertex.Lerp(a,b,da/(da-db));inside.Add(crossing);rejected.Add(crossing);}
                    }
                    if(rejected.Count>=3)outside.Add(rejected);polygon=inside;
                }
                if(polygon.Count<3){Emit(originalTriangle,output,indices);continue;}
                changed=true;foreach(var piece in outside)Emit(piece,output,indices);
            }
            if(!changed)return null;
            var positions=new Vector3[output.Count];var vertexNormals=new Vector3[output.Count];var texture=new Vector2[output.Count];
            for(int n=0;n<output.Count;n++){positions[n]=surface.InverseTransformPoint(model.TransformPoint(output[n].position));vertexNormals[n]=output[n].normal;texture[n]=output[n].uv;}
            var result=new Mesh{name=original.name+" fastener clearance"};
            if(positions.Length>65535)result.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            result.vertices=positions;result.normals=vertexNormals;result.uv=texture;result.SetTriangles(indices,0);result.RecalculateBounds();return result;
        }
        private static void Emit(List<Vertex> polygon,List<Vertex> vertices,List<int> triangles)
        {
            int start=vertices.Count;vertices.AddRange(polygon);
            for(int n=1;n<polygon.Count-1;n++){triangles.Add(start);triangles.Add(start+n);triangles.Add(start+n+1);}
        }
    }
}
