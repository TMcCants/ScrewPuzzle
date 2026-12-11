using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>A 3D screw keeps its original mount so Restart can restore it after tray movement.</summary>
    public sealed class Radio3DScrew : MonoBehaviour
    {
        public ScrewColorId ColorId { get; private set; }
        public bool IsRemoved { get; private set; }
        public bool IsInnerLayer => coveringPlate != null;
        public string LockReason
        {
            get
            {
                Collider blocker = FindBlocker();
                if (blocker == null) return "";
                if (blocker.GetComponentInParent<Radio3DScrew>() != null)
                    return "Remove the screw blocking this one first.";
                var plate = blocker.GetComponentInParent<Radio3DPlate>();
                string label = plate != null ? plate.DisplayName : blocker.name;
                return "Remove the " + label.ToLowerInvariant() + " blocking this screw first.";
            }
        }
        internal string SaveSignature => name + ":" + (int)ColorId + ":" + (coveringPlate == null ? "" : coveringPlate.name);
        public bool IsAccessible => FindBlocker() == null;
        private Radio3DPlate coveringPlate;
        private Transform mount;
        private Vector3 position;
        private Quaternion rotation;
        private Vector3 scale;
        private Collider[] colliders;
        private readonly List<Collider> obstructionCandidates = new List<Collider>();

        private Collider FindBlocker()
        {
            if (mount == null || IsRemoved) return null;
            Physics.SyncTransforms();
            Transform visual = transform.Find("Head Visual");
            Vector3 head = visual != null ? visual.TransformPoint(Vector3.up * .8f)
                : transform.TransformPoint(Vector3.up * .06f);
            Vector3 outward = transform.up;
            Collider nearest = null;
            float nearestDistance = float.PositiveInfinity;
            mount.GetComponentsInChildren(false, obstructionCandidates);
            foreach (Collider candidate in obstructionCandidates)
            {
                if (!candidate.enabled || candidate.isTrigger || candidate.transform.IsChildOf(transform)) continue;
                var otherScrew = candidate.GetComponentInParent<Radio3DScrew>();
                // The oversized Head/Slot colliders are finger-sized tap targets,
                // not solid geometry. Only the rendered head can block another screw.
                if (otherScrew != null && otherScrew.transform.Find("Head Visual") is Transform otherHead
                    && candidate.transform != otherHead) continue;
                // Cast inward from outside each collider so a head inside a covering
                // object is detected too. Geometry behind the head cannot block removal.
                Bounds bounds = candidate.bounds;
                float reach = Vector3.Distance(head, bounds.center) + bounds.extents.magnitude + .01f;
                if (!candidate.Raycast(new Ray(head + outward * reach, -outward), out RaycastHit hit, reach)) continue;
                float distance = Vector3.Distance(head, hit.point);
                if (distance >= nearestDistance) continue;
                nearest = candidate;
                nearestDistance = distance;
            }
            return nearest;
        }
        public void Recolor(ScrewColorId color, Material material)
        {
            ColorId = color;
            transform.Find("Head").GetComponent<Renderer>().sharedMaterial = material;
            transform.Find("Head Visual").GetComponent<Renderer>().sharedMaterial = material;
        }

        public void Initialize(ScrewColorId color, Radio3DPlate cover = null)
        {
            ColorId = color;
            coveringPlate = cover;
            mount = transform.parent;
            position = transform.localPosition;
            rotation = transform.localRotation;
            scale = transform.localScale;
            colliders = GetComponentsInChildren<Collider>();
        }

        public void Detach()
        {
            IsRemoved = true;
            foreach (Collider collider in colliders) collider.enabled = false;
            transform.SetParent(null, true);
        }

        internal void RememberMountPose()
        {
            position=transform.localPosition;
            rotation=transform.localRotation;
            scale=transform.localScale;
        }

        public void Restore()
        {
            transform.SetParent(mount, false);
            transform.localPosition = position;
            transform.localRotation = rotation;
            transform.localScale = scale;
            foreach (Collider collider in colliders) collider.enabled = true;
            IsRemoved = false;
            gameObject.SetActive(true);
        }
    }
}
