using UnityEngine;
namespace ScrewPuzzle
{
    // Explicit visibility for printed labels: independent of a dynamic font's shader state.
    internal static class WorkshopSurfaceTextVisibility
    {
        internal static bool IsVisible(Transform label,Camera view,Transform model)
        {
            if(view==null || model==null)return false;
            Vector3 towardCamera=view.transform.position-label.position;
            if(Vector3.Dot(-label.forward,towardCamera)<=0)return false;
            Vector3 ray=label.position-view.transform.position;
            foreach(var hit in Physics.RaycastAll(view.transform.position,ray.normalized,Mathf.Max(0,ray.magnitude-.005f),~0,QueryTriggerInteraction.Ignore))
                if(hit.collider.transform.IsChildOf(model) && hit.collider.GetComponentInParent<Radio3DScrew>()==null)return false;
            return true;
        }
    }
}
