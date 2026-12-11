using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    // Reviewed mount corrections from the cross-board rendered-geometry audit.
    // Exact source poses and counts guard older saved layouts that reuse screw names.
    internal static class WorkshopExposedFastenerMounts
    {
        [Serializable] internal sealed class Mount
        {
            public string level, screw, owner;
            public int total;
            public Vector3 from, to;
        }
        [Serializable] internal sealed class Data { public Mount[] mounts; }
        private static Data cached;
        internal static Mount[] All
        {
            get
            {
                if(cached==null)
                {
                    var file=Resources.Load<TextAsset>("WorkshopExposedFastenerMounts");
                    cached=file==null?new Data():JsonUtility.FromJson<Data>(file.text);
                }
                return cached.mounts ?? Array.Empty<Mount>();
            }
        }
        internal static void Apply(string level,Transform model,List<Radio3DScrew> screws,Radio3DPlate[] parts)
        {
            foreach(var mount in All)
            {
                if(mount.level!=level || mount.total!=screws.Count)continue;
                var head=screws.Find(s=>s.name==mount.screw);
                if(head==null || Vector3.Distance(model.InverseTransformPoint(head.transform.position),mount.from)>.001f)continue;
                if(Array.Find(parts,p=>p.name==mount.owner && Array.IndexOf(p.Fasteners,head)>=0)==null)continue;
                // Keep the original covering plate, palette, screw name and save identity.
                head.transform.position=model.TransformPoint(mount.to);
                head.RememberMountPose();
            }
        }
    }
}
