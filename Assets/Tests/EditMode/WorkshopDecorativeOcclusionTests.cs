using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace ScrewPuzzle.Tests
{
    // Geometry-only dependency traversal: tray ordering is covered by each board's gameplay tests.
    // Check every head when it first becomes accessible, including colliderless decorations.
    public sealed class WorkshopDecorativeOcclusionTests : WorkshopRunTestIsolation
    {
        private const string Output = "C:/Users/Sweet/Unity Projects/ScrewPuzzle-V01/Logs/";
        [Serializable] public sealed class Finding
        {
            public string screw, owner, occluder, surfaceOwner;
            public int route, sample;
            public float distance, alpha;
            public Vector3 mount, normal, hit;
        }
        [Serializable] public sealed class Board
        {
            public string id, name;
            public int number, screws, assemblies, checkedHeads, remaining;
            public Finding[] findings;
            public string[] dependencyChanges;
        }
        [Serializable] public sealed class Report { public Board[] boards; }
        [Serializable] private sealed class Unlocks { public int version=2; public string[] unlocked; }
        [Serializable] public sealed class Correction
        {
            public string level, screw, owner;
            public int total;
            public Vector3 from, to;
        }
        [Serializable] public sealed class Corrections { public Correction[] mounts; }
        private sealed class Surface { public MeshRenderer renderer; public MeshCollider collider; }
        private sealed class PhysicalSurface { public Collider source, collider; }

        [UnityTest, Timeout(1200000)]
        public IEnumerator AllBoardsExposeAccessibleHeads()
        {
            PlayerPrefs.SetInt(WorkshopTutorial.PreferenceKey, 1);
            WorkshopPolishTests.SetGameView(540, 960);
            EditorSceneManager.OpenScene(ThreeDBoardNavigation.Radio);
            yield return new EnterPlayMode();
            yield return AuditBoards();
            yield return new ExitPlayMode();
        }
        private static IEnumerator AuditBoards()
        {
            var results = new List<Board>();
            var corrections = new List<Correction>();
            bool propose=Environment.GetEnvironmentVariable("SCREW_VISIBILITY_PROPOSE")=="1";
            PlayerPrefs.SetString(WorkshopProgressionPaths.Key,JsonUtility.ToJson(new Unlocks{unlocked=WorkshopLevels.All.Select(l=>l.Id).ToArray()}));
            string filter = Environment.GetEnvironmentVariable("SCREW_VISIBILITY_LEVELS");
            foreach (var level in WorkshopLevels.All.Where(l => string.IsNullOrEmpty(filter) || filter.Split(',').Contains(l.Id)))
            {
                WorkshopRunSave.Clear(level.Id);
                PlayerPrefs.DeleteKey(WorkshopLevelProgress.CompletionKey(level.Id));
                Assert.That(ThreeDBoardNavigation.OpenLevel(level.Id), Is.True, level.Id);
                yield return null; yield return null;
                var input = Object.FindFirstObjectByType<Radio3DInteraction>();
                Assert.That(input, Is.Not.Null, level.Id);
                var parts = input.Radio.GetComponentsInChildren<Radio3DPlate>();
                var screws = parts.SelectMany(p => p.Fasteners).ToArray();
                var owners = parts.SelectMany(p => p.Fasteners.Select(s => new { s, p })).ToDictionary(row => row.s, row => row.p);
                var audit = new GameObject("External decorative occlusion audit");
                var surfaces = new List<Surface>();
                var physical = new List<PhysicalSurface>();
                var findings = new List<Finding>();
                var rowResult = new Board { id=level.Id, name=level.Name, number=level.Number, screws=screws.Length, assemblies=parts.Length };
                try
                {
                    if(!propose)rowResult.dependencyChanges=CheckPreservedMountDependencies(level.Id,input.Radio,screws);
                    foreach (var renderer in input.Radio.GetComponentsInChildren<MeshRenderer>())
                    {
                        if (!renderer.enabled || renderer.GetComponentInParent<Radio3DScrew>() != null) continue;
                        var mesh = renderer.GetComponent<MeshFilter>();
                        if (mesh == null || mesh.sharedMesh == null) continue;
                        var obj = new GameObject("Audit " + renderer.name);
                        obj.transform.SetParent(audit.transform, false);
                        obj.transform.SetPositionAndRotation(renderer.transform.position, renderer.transform.rotation);
                        obj.transform.localScale = renderer.transform.lossyScale;
                        var collider = obj.AddComponent<MeshCollider>(); collider.sharedMesh = mesh.sharedMesh;
                        surfaces.Add(new Surface { renderer=renderer, collider=collider });
                    }
                    foreach(var source in input.Radio.GetComponentsInChildren<Collider>())
                    {
                        if(!source.enabled || source.isTrigger)continue;
                        var otherHead=source.GetComponentInParent<Radio3DScrew>();
                        if(otherHead!=null && source.transform.name!="Head Visual")continue;
                        var clone=CopyCollider(source,audit.transform);
                        if(clone!=null)physical.Add(new PhysicalSurface{source=source,collider=clone});
                    }
                    Physics.SyncTransforms();
                    for (int route=0; route<1; route++)
                    {
                        foreach (var part in parts) part.gameObject.SetActive(true);
                        foreach (var screw in screws) screw.gameObject.SetActive(true);
                        var pending = new HashSet<Radio3DScrew>(screws);
                        var visited = new HashSet<Radio3DScrew>();
                        bool captured=false;
                        while (pending.Count>0)
                        {
                            Physics.SyncTransforms();
                            var accessible = pending.Where(s=>s.IsAccessible).ToArray();
                            if (accessible.Length==0) break;
                            if(!propose && !captured && Environment.GetEnvironmentVariable("SCREW_VISIBILITY_CAPTURE")=="1")
                            {
                                var focus=accessible.FirstOrDefault(s=>WorkshopExposedFastenerMounts.All.Any(m=>m.level==level.Id && m.screw==s.name && Vector3.Distance(m.from,m.to)>.25f));
                                if(focus!=null){CaptureMount(level.Id,input.Radio,focus);captured=true;}
                            }
                            foreach (var screw in accessible.Where(s=>visited.Add(s)))
                            {
                                int firstFinding=findings.Count;
                                rowResult.checkedHeads++;
                                var visual = screw.transform.Find("Head Visual");
                                var center = visual.TransformPoint(Vector3.up*.8f);
                                float offset=.06f*input.Radio.lossyScale.x;
                                var samples = new[]{Vector3.zero, screw.transform.right*offset, -screw.transform.right*offset, screw.transform.forward*offset, -screw.transform.forward*offset};
                                for (int sample=0;sample<samples.Length;sample++)
                                foreach (var surface in surfaces)
                                {
                                    if (!surface.renderer.enabled || !surface.renderer.gameObject.activeInHierarchy) continue;
                                    var point = center+samples[sample]; var bounds=surface.collider.bounds;
                                    float reach=Vector3.Distance(point,bounds.center)+bounds.extents.magnitude+.02f;
                                    var ray=new Ray(point+screw.transform.up*reach,-screw.transform.up);
                                    if (!bounds.IntersectRay(ray) || !surface.collider.Raycast(ray,out var hit,reach-.001f)) continue;
                                    var material=surface.renderer.sharedMaterial;
                                    findings.Add(new Finding { screw=screw.name, owner=owners[screw].name, occluder=surface.renderer.name,
                                        surfaceOwner=surface.renderer.GetComponentInParent<Radio3DPlate>()?.name ?? "model", route=route, sample=sample,
                                        distance=Vector3.Dot(hit.point-point,screw.transform.up),alpha=material!=null && material.HasProperty("_Color")?material.color.a:1,
                                        mount=input.Radio.InverseTransformPoint(screw.transform.position),normal=input.Radio.InverseTransformDirection(screw.transform.up),hit=input.Radio.InverseTransformPoint(hit.point) });
                                }
                                if(propose && findings.Count>firstFinding)
                                {
                                    var from=input.Radio.InverseTransformPoint(screw.transform.position);
                                    if(TryExposedMount(input.Radio,screw,owners[screw],screws,surfaces,physical,out var target))
                                    {
                                        corrections.Add(new Correction{level=level.Id,screw=screw.name,owner=owners[screw].name,total=screws.Length,from=from,to=input.Radio.InverseTransformPoint(target)});
                                        screw.transform.position=target; Physics.SyncTransforms();
                                        findings.RemoveRange(firstFinding,findings.Count-firstFinding);
                                    }
                                }
                            }
                            // Removing geometry can only expose more of a head. Checking each
                            // accessibility wave before removing it retains the maximum possible
                            // covering decoration and avoids quadratic per-screw traversal.
                            foreach(var next in accessible)
                            {
                                pending.Remove(next); next.gameObject.SetActive(false);
                                var owner=owners[next]; if(owner.Fasteners.All(s=>!pending.Contains(s)))owner.gameObject.SetActive(false);
                            }
                            yield return null;                        }
                        rowResult.remaining=Math.Max(rowResult.remaining,pending.Count);
                    }
                    if(!propose)
                    {
                        // For each head, remove ONLY its mandatory physical prerequisites.
                        // Every unrelated decorative assembly remains. This is stronger than
                        // checking a single route (which can remove an overlap before noticing it).
                        foreach(var part in parts)part.gameObject.SetActive(true);
                        foreach(var head in screws)head.gameObject.SetActive(true);
                        var byHead=screws.Select((h,n)=>new{h,n}).ToDictionary(v=>v.h,v=>v.n);
                        var dependency=new HashSet<int>[screws.Length];
                        for(int n=0;n<screws.Length;n++)
                        {
                            dependency[n]=new HashSet<int>();var head=screws[n];var point=head.transform.Find("Head Visual").TransformPoint(Vector3.up*.8f);
                            foreach(var body in physical)
                            {
                                var blockingHead=body.source.GetComponentInParent<Radio3DScrew>();
                                if(blockingHead==head || !Blocked(point,head.transform.up,body.collider))continue;
                                if(blockingHead!=null)dependency[n].Add(byHead[blockingHead]);
                                else
                                {
                                    var owner=body.source.GetComponentInParent<Radio3DPlate>();
                                    Assert.That(owner,Is.Not.Null,level.Id+" unremovable physical blocker "+body.source.name);
                                    foreach(var fastener in owner.Fasteners)dependency[n].Add(byHead[fastener]);
                                }
                            }
                        }
                        for(int n=0;n<screws.Length;n++)
                        {
                            var removed=new HashSet<int>();var queue=new Queue<int>(dependency[n]);
                            while(queue.Count>0){int next=queue.Dequeue();if(!removed.Add(next))continue;foreach(int prior in dependency[next])queue.Enqueue(prior);}
                            Assert.That(removed.Contains(n),Is.False,level.Id+" physical dependency cycle at "+screws[n].name);
                            foreach(var part in parts)part.gameObject.SetActive(!part.Fasteners.All(h=>removed.Contains(byHead[h])));
                            for(int k=0;k<screws.Length;k++)screws[k].gameObject.SetActive(!removed.Contains(k));
                            Physics.SyncTransforms();var head=screws[n];Assert.That(head.IsAccessible,Is.True,level.Id+" minimal prerequisites "+head.name);
                            if(Environment.GetEnvironmentVariable("SCREW_VISIBILITY_CAPTURE")=="1" &&
                                ((level.Id=="vintage-arcade-002" && head.name=="Monitor 0") ||
                                 (level.Id=="vintage-arcade-007" && head.name=="Play Deck 0") ||
                                 (level.Id=="vintage-arcade-008" && head.name=="Platform Sensors 4") ||
                                 (level.Id=="music-room-008" && head.name=="Water Key 1") ||
                                 (level.Id=="music-room-010" && head.name=="Register Action 8")))
                                CaptureMount(level.Id+"-"+head.name.Replace(' ','-'),input.Radio,head);
                            rowResult.checkedHeads++;
                            var center=head.transform.Find("Head Visual").TransformPoint(Vector3.up*.8f);float offset=.06f*input.Radio.lossyScale.x;
                            var samples=new[]{Vector3.zero,head.transform.right*offset,-head.transform.right*offset,head.transform.forward*offset,-head.transform.forward*offset};
                            for(int sample=0;sample<samples.Length;sample++)foreach(var surface in surfaces)
                            {
                                if(!surface.renderer.enabled || !surface.renderer.gameObject.activeInHierarchy)continue;
                                var point=center+samples[sample];var bounds=surface.collider.bounds;float reach=Vector3.Distance(point,bounds.center)+bounds.extents.magnitude+.02f;var ray=new Ray(point+head.transform.up*reach,-head.transform.up);
                                if(!bounds.IntersectRay(ray) || !surface.collider.Raycast(ray,out var hit,reach-.001f))continue;
                                findings.Add(new Finding{screw=head.name,owner=owners[head].name,occluder=surface.renderer.name,surfaceOwner=surface.renderer.GetComponentInParent<Radio3DPlate>()?.name ?? "model",route=1,sample=sample,distance=Vector3.Dot(hit.point-point,head.transform.up),alpha=1,mount=input.Radio.InverseTransformPoint(head.transform.position),normal=input.Radio.InverseTransformDirection(head.transform.up),hit=input.Radio.InverseTransformPoint(hit.point)});
                            }
                            if(n%20==0)yield return null;
                        }
                    }
                }
                finally
                {
                    rowResult.findings=findings.ToArray(); results.Add(rowResult); Object.Destroy(audit);
                    System.IO.File.WriteAllText(Output+"AllBoardsDecorativeOcclusion.json",JsonUtility.ToJson(new Report{boards=results.ToArray()},true));
                    if(propose)System.IO.File.WriteAllText(Output+"ProposedExposedMounts.json",JsonUtility.ToJson(new Corrections{mounts=corrections.ToArray()},true));
                    Debug.Log("Decorative audit: "+level.Number+" "+level.Name+" heads="+rowResult.checkedHeads+" findings="+findings.Count+" remaining="+rowResult.remaining);
                }
                yield return null;
            }
            Assert.That(results.SelectMany(b=>b.findings), Is.Empty, "Accessible heads overlap rendered decorations; see AllBoardsDecorativeOcclusion.json.");
            Assert.That(results.All(b=>b.remaining==0), Is.True, "Every board must traverse every screw dependency.");
            Assert.That(results.All(b=>b.dependencyChanges==null || b.dependencyChanges.Length==0),Is.True,"Physical dependencies changed; see report.");
        }
        private static string[] CheckPreservedMountDependencies(string level,Transform model,Radio3DScrew[] heads)
        {
            var mounts=WorkshopExposedFastenerMounts.All.Where(m=>m.level==level && m.total==heads.Length).ToArray();
            var changed=new Dictionary<Radio3DScrew,Vector3>();
            var differences=new List<string>();
            var signatures=heads.Select(h=>h.SaveSignature).ToArray();
            foreach(var mount in mounts)
            {
                var head=heads.FirstOrDefault(h=>h.name==mount.screw);
                if(head==null || Vector3.Distance(model.InverseTransformPoint(head.transform.position),mount.to)>.001f)continue;
                changed[head]=head.transform.position;head.transform.position=model.TransformPoint(mount.from);
            }
            var physical=model.GetComponentsInChildren<Collider>().Where(c=>c.enabled && !c.isTrigger && (c.GetComponentInParent<Radio3DScrew>()==null || c.transform.name=="Head Visual")).ToArray();
            Physics.SyncTransforms();
            var before=HeadDependencies(heads,physical);
            foreach(var pair in changed)pair.Key.transform.position=pair.Value;
            Physics.SyncTransforms();
            var after=HeadDependencies(heads,physical);
            for(int n=0;n<heads.Length;n++)if(!after[n].SequenceEqual(before[n]))differences.Add(heads[n].name+" before="+string.Join(",",before[n].Select(i=>physical[i].name))+" after="+string.Join(",",after[n].Select(i=>physical[i].name)));
            Assert.That(heads.Select(h=>h.SaveSignature),Is.EqualTo(signatures),level+" save identities changed");
            foreach(var pair in changed)
            {
                pair.Key.Detach();pair.Key.Restore();
                Assert.That(Vector3.Distance(pair.Key.transform.position,pair.Value),Is.LessThan(.0001f),pair.Key.name+" reset lost corrected mount");
            }
            return differences.ToArray();
        }
        private static int[][] HeadDependencies(Radio3DScrew[] heads,Collider[] physical)
        {
            return heads.Select(head=>
            {
                var point=head.transform.Find("Head Visual").TransformPoint(Vector3.up*.8f);
                return Enumerable.Range(0,physical.Length).Where(n=>physical[n].GetComponentInParent<Radio3DScrew>()!=head && Blocked(point,head.transform.up,physical[n])).ToArray();
            }).ToArray();
        }
        private static bool Covered(Vector3 point,Vector3 normal,MeshCollider collider,float tolerance=.001f)
        {
            var bounds=collider.bounds;float reach=Vector3.Distance(point,bounds.center)+bounds.extents.magnitude+.02f;
            var ray=new Ray(point+normal*reach,-normal);
            return bounds.IntersectRay(ray) && collider.Raycast(ray,out _,reach-tolerance);
        }
        private static bool TryExposedMount(Transform model,Radio3DScrew screw,Radio3DPlate owner,Radio3DScrew[] heads,List<Surface> surfaces,List<PhysicalSurface> physical,out Vector3 target)
        {
            target=screw.transform.position;var normal=screw.transform.up;var origin=target;
            var visual=screw.transform.Find("Head Visual");var headOffset=visual.TransformPoint(Vector3.up*.8f)-origin;
            float scale=model.lossyScale.x, sample=.06f*scale;
            var samples=new[]{Vector3.zero,screw.transform.right*sample,-screw.transform.right*sample,screw.transform.forward*sample,-screw.transform.forward*sample};
            // Keep the same physical cover dependencies. A candidate cannot jump through a
            // removable layer or trade a hidden head for a floating unsupported head.
            var blockers=physical.Where(p=>p.source.GetComponentInParent<Radio3DScrew>()!=screw).ToArray();
            var baseline=blockers.Where(p=>Blocked(origin+headOffset,normal,p.collider)).ToArray();
            var ownBody=physical.First(p=>p.source.GetComponentInParent<Radio3DScrew>()==screw).collider;
            var otherBodies=physical.Where(p=>p.source.GetComponentInParent<Radio3DScrew>()!=null && p.source.GetComponentInParent<Radio3DScrew>()!=screw).ToArray();
            var support=surfaces.Where(s=>s.renderer.GetComponentInParent<Radio3DPlate>()==owner && s.renderer.gameObject.activeInHierarchy).ToArray();
            for(int ring=0;ring<=32;ring++)
            for(int angle=0;angle<(ring==0?1:24);angle++)
            {
                float theta=angle*Mathf.PI*2/24;
                var lateral=(screw.transform.right*Mathf.Cos(theta)+screw.transform.forward*Mathf.Sin(theta))*(ring*.04f*scale);
                var probe=origin+lateral;var ray=new Ray(probe+normal*2*scale,-normal);
                RaycastHit contact=default;float nearest=float.PositiveInfinity;
                foreach(var surface in support)
                    if(surface.collider.Raycast(ray,out var hit,4*scale) && hit.distance<nearest && Vector3.Dot(hit.normal,normal)>.45f){contact=hit;nearest=hit.distance;}
                if(float.IsPositiveInfinity(nearest))continue;
                foreach(float standOff in new[]{.045f,.065f,.085f})
                {
                    var candidate=contact.point+normal*(standOff*scale);
                    if(Vector3.Distance(candidate,origin)>1.35f*scale)continue;
                    bool crowded=heads.Any(h=>h!=screw && Vector3.Dot(h.transform.up,normal)>.8f && Vector3.Distance(h.transform.position,candidate)<Mathf.Min(.23f*scale,Vector3.Distance(h.transform.position,origin)*.98f));
                    if(crowded)continue;
                    if(blockers.Any(p=>Blocked(candidate+headOffset-(p.source.transform.position-p.collider.transform.position),normal,p.collider)!=baseline.Contains(p)))continue;
                    var delta=candidate-origin;
                    if(otherBodies.Any(p=>Blocked(p.source.transform.TransformPoint(Vector3.up*.8f)-delta,p.source.transform.up,ownBody)!=Blocked(p.collider.transform.TransformPoint(Vector3.up*.8f),p.collider.transform.up,ownBody)))continue;
                    bool covered=false;
                    foreach(var offset in samples)
                    {
                        foreach(var surface in surfaces)
                            if(surface.renderer.enabled && surface.renderer.gameObject.activeInHierarchy && Covered(candidate+headOffset+offset,normal,surface.collider)){covered=true;break;}
                        if(covered)break;
                    }
                    if(covered)continue;
                    target=candidate;return true;
                }
            }
            return false;
        }
        private static Collider CopyCollider(Collider source,Transform parent)
        {
            var obj=new GameObject("Physical audit "+source.name);obj.transform.SetParent(parent,false);
            obj.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);obj.transform.localScale=source.transform.lossyScale;
            if(source is BoxCollider box){var c=obj.AddComponent<BoxCollider>();c.center=box.center;c.size=box.size;return c;}
            if(source is SphereCollider sphere){var c=obj.AddComponent<SphereCollider>();c.center=sphere.center;c.radius=sphere.radius;return c;}
            if(source is CapsuleCollider capsule){var c=obj.AddComponent<CapsuleCollider>();c.center=capsule.center;c.radius=capsule.radius;c.height=capsule.height;c.direction=capsule.direction;return c;}
            if(source is MeshCollider mesh){var c=obj.AddComponent<MeshCollider>();c.sharedMesh=mesh.sharedMesh;c.convex=mesh.convex;return c;}
            Object.Destroy(obj);return null;
        }
        private static void CaptureMount(string level,Transform model,Radio3DScrew head)
        {
            var nodes=model.GetComponentsInChildren<Transform>(true);var layers=nodes.Select(n=>n.gameObject.layer).ToArray();
            var obj=new GameObject("Fastener mounting detail camera");var view=obj.AddComponent<Camera>();var target=new RenderTexture(1000,1000,24);var pixels=new Texture2D(1000,1000,TextureFormat.RGB24,false);var previous=RenderTexture.active;
            try
            {
                foreach(var node in nodes)node.gameObject.layer=31;
                view.cullingMask=1<<31;view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.98f,.95f,.87f);view.orthographic=true;view.orthographicSize=1.25f*model.lossyScale.x;
                view.transform.position=head.transform.position+head.transform.up*5*model.lossyScale.x;view.transform.LookAt(head.transform.position,head.transform.forward);view.targetTexture=target;view.Render();RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,1000,1000),0,0);pixels.Apply();System.IO.File.WriteAllBytes(Output+"FastenerAudit-"+level+".png",pixels.EncodeToPNG());
            }
            finally
            {
                for(int n=0;n<nodes.Length;n++)nodes[n].gameObject.layer=layers[n];view.targetTexture=null;RenderTexture.active=previous;Object.Destroy(obj);Object.Destroy(pixels);target.Release();Object.Destroy(target);
            }
        }
        private static bool Blocked(Vector3 point,Vector3 normal,Collider collider)
        {
            var bounds=collider.bounds;float reach=Vector3.Distance(point,bounds.center)+bounds.extents.magnitude+.01f;
            return collider.Raycast(new Ray(point+normal*reach,-normal),out _,reach);
        }
        [UnityTearDown] public IEnumerator Leave()
        {
            if(Application.isPlaying)yield return new ExitPlayMode();
            WorkshopPolishTests.RestoreGameView();
        }
    }
}
