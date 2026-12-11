using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Brief, non-interactive feedback; never changes the puzzle or permanent layout.</summary>
    public sealed class WorkshopMotionFeedback : MonoBehaviour
    {
        private sealed class Pulse
        {
            public Transform Target;
            public Vector3 Scale;
            public float Started, Amount;
        }
        private readonly List<Pulse> pulses = new List<Pulse>();
        private Radio3DPuzzle puzzle;
        private Transform layout;

        public void Configure(Transform parent, Radio3DPuzzle board)
        {
            layout = parent; puzzle = board;
            puzzle.BoosterUsed += ToolUsed;
            puzzle.ScrewArrived += Arrived;
            puzzle.Restarted += Clear;
        }
        private void ToolUsed(WorkshopBooster kind, int target)
        {
            GetComponent<Radio3DInteraction>()?.CancelPointer();
            Add(layout.Find("Booster Controls/" + kind + " Booster/" + kind + " Symbol"), .16f);
            Add(layout.Find(kind == WorkshopBooster.Magnet ? "Tray " + (target + 1) : "Holding Rack"), .035f);
        }
        private void Arrived(int tray, int hole)
        {
            Transform target = tray < 0 ? layout.Find("Holding Rack/Holding Socket " + hole)
                : layout.Find("Tray " + (tray + 1));
            Add(target, tray < 0 ? .14f : .025f);
        }
        private void Add(Transform target, float amount)
        {
            if (target == null) return;
            var active = pulses.Find(p => p.Target == target);
            if (active != null) { target.localScale = active.Scale; pulses.Remove(active); }
            pulses.Add(new Pulse { Target = target, Scale = target.localScale, Started = Time.unscaledTime, Amount = amount });
        }
        private void LateUpdate()
        {
            for (int i = pulses.Count - 1; i >= 0; i--)
            {
                var pulse = pulses[i];
                if (pulse.Target == null) { pulses.RemoveAt(i); continue; }
                float t = Mathf.Clamp01((Time.unscaledTime - pulse.Started) / .34f);
                pulse.Target.localScale = pulse.Scale * (1f + pulse.Amount * Mathf.Sin(t * Mathf.PI));
                if (t >= 1) { pulse.Target.localScale = pulse.Scale; pulses.RemoveAt(i); }
            }
        }
        private void Clear()
        {
            foreach (var pulse in pulses) if (pulse.Target != null) pulse.Target.localScale = pulse.Scale;
            pulses.Clear();
        }
        private void OnApplicationFocus(bool focused) { if (!focused) Clear(); }
        private void OnDisable() { Clear(); }
        private void OnDestroy()
        {
            if (puzzle == null) return;
            puzzle.BoosterUsed -= ToolUsed; puzzle.ScrewArrived -= Arrived; puzzle.Restarted -= Clear;
        }
    }
}
