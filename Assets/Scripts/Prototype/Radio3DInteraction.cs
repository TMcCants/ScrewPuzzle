using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ScrewPuzzle
{
    /// <summary>One pointer owns each gesture. Selection happens only on a stationary release.</summary>
    public sealed class Radio3DInteraction : MonoBehaviour
    {
        public Transform Radio { get; private set; }
        public Camera View { get; private set; }
        public int RemovedCount { get { return puzzle.RemovedCount; } }
        public int TotalCount { get; private set; }
        public bool IsDragging { get; private set; }
        public bool AllowPitch { get; set; }
        public bool ExplainLockedScrews { get; set; }
        public bool DullBlockedFeedback { get; set; }
        public string[] PreferredHintOrder { get; set; }
        public event System.Action<float> Rotated;
        public float DragThreshold { get { return Mathf.Max(18f, Mathf.Min(Screen.width, Screen.height) * 0.025f); } }
        public float TapRadius => Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) * .035f, 22f, 48f);

        private Radio3DPuzzle puzzle;
        private bool tracking;
        private bool waitForRelease;
        private int fingerId;
        private Vector2 start;
        private Vector2 previous;
        private Radio3DScrew pressedScrew;
        private Radio3DScrew queuedScrew;
        private Quaternion initialRotation;
        private Vector2 coastVelocity;
        private Vector2 dragVelocity;
        private float lastMovement;
        private Radio3DScrew[] screws;
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

        public void Configure(Camera camera, Transform radio, Radio3DScrew[] targets)
        {
            puzzle = GetComponent<Radio3DPuzzle>();
            View = camera;
            Radio = radio;
            screws = targets;
            TotalCount = targets.Length;
            initialRotation = radio.localRotation;
            puzzle.Restarted += CancelPointer;
        }

        private void Update()
        {
            if (!tracking && coastVelocity.sqrMagnitude > .01f)
            {
                if (!puzzle.CanInteract || Input.touchCount > 0 || Input.GetMouseButton(0)) coastVelocity = Vector2.zero;
                else
                {
                    float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
                    float decay = Mathf.Exp(-18f * dt);
                    RotateBy(coastVelocity * ((1f - decay) / 18f));
                    coastVelocity *= decay;
                }
            }
            if (queuedScrew != null && puzzle.CanInteract && !tracking && !waitForRelease
                && Input.touchCount == 0 && !Input.GetMouseButton(0))
            {
                var next = queuedScrew; queuedScrew = null;
                if (!next.IsRemoved && next.IsAccessible) puzzle.TryAdd(next);
            }
            if (Input.touchCount > 1)
            {
                queuedScrew = null;
                CancelPointer();
                waitForRelease = true;
                return;
            }
            if (waitForRelease)
            {
                if (Input.touchCount == 0 && !Input.GetMouseButton(0)) waitForRelease = false;
                return;
            }
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    fingerId = touch.fingerId;
                    BeginPointer(touch.position);
                }
                else if (touch.fingerId == fingerId)
                {
                    if (touch.phase == TouchPhase.Canceled) { queuedScrew = null; CancelPointer(); }
                    else if (touch.phase == TouchPhase.Ended) EndPointer(touch.position);
                    else MovePointer(touch.position);
                }
                return; // Never also process the simulated mouse for this touch.
            }
            if (Input.GetMouseButtonDown(0)) BeginPointer(Input.mousePosition);
            else if (Input.GetMouseButtonUp(0)) EndPointer(Input.mousePosition);
            else if (Input.GetMouseButton(0)) MovePointer(Input.mousePosition);
        }

        public Radio3DScrew PickScrew(Vector2 point)
        {
            var screw = PickVisibleScrew(point);
            return screw != null && screw.IsAccessible ? screw : null;
        }

        public Radio3DScrew PickVisibleScrew(Vector2 point)
        {
            if (View == null) return null;
            // The nearest solid surface wins: the cabinet blocks screws on its far side.
            if (!Physics.Raycast(View.ScreenPointToRay(point), out RaycastHit hit, 100f,
                ~0, QueryTriggerInteraction.Ignore)) return null;
            Radio3DScrew screw = hit.collider.GetComponentInParent<Radio3DScrew>();
            if (screw != null && !screw.IsAccessible && !IsHeadVisible(screw)) return null;
            return screw;
        }

        // Screen-space assistance supplements (not replaces) occlusion-tested direct picking.
        public Radio3DScrew PickTapScrew(Vector2 point)
        {
            var direct = PickVisibleScrew(point);
            if (direct != null && !direct.IsRemoved) return direct;
            Radio3DScrew nearest = null;
            float distance = TapRadius;
            foreach (var screw in screws)
            {
                if (screw.IsRemoved || !screw.gameObject.activeInHierarchy) continue;
                Vector3 screen = View.WorldToScreenPoint(screw.transform.position);
                if (screen.z <= 0 || Vector3.Dot(screw.transform.up,
                    (View.transform.position - screw.transform.position).normalized) <= .15f) continue;
                float candidate = Vector2.Distance(point, screen);
                if (candidate >= distance || PickVisibleScrew(screen) != screw || !IsHeadVisible(screw)) continue;
                nearest = screw; distance = candidate;
            }
            return nearest;
        }

        private bool IsHeadVisible(Radio3DScrew screw)
        {
            // The generous tap proxy can protrude through a covering panel. A lock badge
            // must refer to a visible head, not reveal a hidden screw through that panel.
            Transform visual = screw.transform.Find("Head Visual");
            if (visual == null) return true;
            Vector3 target = visual.TransformPoint(Vector3.up * .8f);
            Vector3 direction = target - View.transform.position;
            foreach (var hit in Physics.RaycastAll(View.transform.position, direction.normalized,
                direction.magnitude, ~0, QueryTriggerInteraction.Ignore))
                if (hit.collider.GetComponentInParent<Radio3DScrew>() != screw) return false;
            return true;
        }

        public Radio3DScrew FindHint()
        {
            if (!puzzle.CanInteract) return null;
            queuedScrew = null;
            CancelPointer();
            var candidates = new List<Radio3DScrew>();
            foreach (var screw in screws)
            {
                if (screw.IsRemoved || !screw.IsAccessible) continue;
                if (puzzle.HasMatchingTray(screw.ColorId)) candidates.Add(screw);
            }
            // Prefer filling a tray. Use storage only when no matching screw is accessible.
            if (candidates.Count == 0)
                foreach (var screw in screws)
                    if (!screw.IsRemoved && screw.IsAccessible && puzzle.CanAccept(screw.ColorId)) candidates.Add(screw);
            Physics.SyncTransforms();
            if (PreferredHintOrder == null)
            {
                foreach (var screw in candidates)
                    if (PickScrew(View.WorldToScreenPoint(screw.transform.position)) == screw) return screw;
            }
            else candidates.Sort((a,b)=>HintPriority(a).CompareTo(HintPriority(b)));
            foreach(var screw in candidates)if(FrameScrewForHint(screw))return screw;
            return null;
        }

        public bool AllowObliqueHints {get;set;}
        internal bool FrameScrewForHint(Radio3DScrew screw)
        {
            if(PickScrew(View.WorldToScreenPoint(screw.transform.position))==screw)return true;
            Quaternion original=Radio.rotation;
            Vector3 normal=Radio.InverseTransformDirection(screw.transform.up);
            float yaw=Vector3.SignedAngle(Vector3.ProjectOnPlane(normal,Vector3.up),Vector3.back,Vector3.up);
            foreach(float pitch in AllowObliqueHints?new[]{0f,-15f,15f,-30f,30f}:new[]{0f})
            foreach(float offset in new[]{0f,-15f,15f,-30f,30f})
            {
                Radio.rotation=AllowPitch
                    ? Quaternion.AngleAxis(pitch,View.transform.right)*Quaternion.AngleAxis(offset,View.transform.up)*Quaternion.FromToRotation(normal,-View.transform.forward)
                    : Quaternion.Euler(0,yaw+offset,0);
                Physics.SyncTransforms();
                if(PickScrew(View.WorldToScreenPoint(screw.transform.position))==screw)return true;
            }
            // Some deep casing fasteners need an oblique view beyond their surface normal.
            // Search the same rotations available to the player before abandoning this hint.
            if(AllowObliqueHints)
            foreach(float pitch in new[]{-60f,-45f,45f,60f,80f,-80f})
            for(int orbitYaw=0;orbitYaw<360;orbitYaw+=15)
            {
                Radio.rotation=Quaternion.Euler(pitch,orbitYaw,0);
                Physics.SyncTransforms();
                if(PickScrew(View.WorldToScreenPoint(screw.transform.position))==screw)return true;
            }
            Radio.rotation=original;Physics.SyncTransforms();return false;
        }

        private int HintPriority(Radio3DScrew screw)
        {
            int index=System.Array.IndexOf(PreferredHintOrder,screw.name);
            return index<0?int.MaxValue:index;
        }

        private bool IsOverUi(Vector2 point)
        {
            if (EventSystem.current == null) return false;
            uiHits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, uiHits);
            return uiHits.Count > 0;
        }

        public void BeginPointer(Vector2 point)
        {
            CancelPointer();
            if (Radio == null || puzzle.State != Radio3DPuzzle.PuzzleState.Playing || IsOverUi(point))
            { queuedScrew = null; return; }
            tracking = true;
            start = previous = point;
            pressedScrew = PickTapScrew(point);
        }

        public void MovePointer(Vector2 point)
        {
            if (!tracking) return;
            if (!IsDragging && Vector2.Distance(start, point) >= DragThreshold)
            { IsDragging = true; }
            if (IsDragging)
            {
                queuedScrew = null;
                float degrees = -(point.x - previous.x) * 300f / Mathf.Max(1, Screen.width);
                Radio.Rotate(Vector3.up, degrees, Space.World);
                float pitch = AllowPitch ? (point.y - previous.y) * 300f / Mathf.Max(1, Screen.height) : 0;
                // Camera-relative pitch stays intuitive even after turning the toy around.
                // Quaternions allow continuous rotation through the top and underside.
                if (AllowPitch) Radio.Rotate(View.transform.right, pitch, Space.World);
                if (degrees != 0 || pitch != 0)
                {
                    dragVelocity = Vector2.ClampMagnitude(new Vector2(degrees, pitch) / Mathf.Max(Time.unscaledDeltaTime, .008f), 110f);
                    lastMovement = Time.unscaledTime;
                }
                Rotated?.Invoke(Mathf.Abs(degrees) + Mathf.Abs(pitch));
            }
            previous = point;
        }

        public void EndPointer(Vector2 point)
        {
            if (!tracking) return;
            MovePointer(point); // Account for a final movement arriving on the release frame.
            if (!IsDragging && !IsOverUi(point) && pressedScrew != null
                && pressedScrew.gameObject.activeSelf && !pressedScrew.IsRemoved)
            {
                GetComponent<WorkshopHint>()?.Dismiss();
                if (puzzle.IsBusy && pressedScrew.IsAccessible) queuedScrew = pressedScrew;
                else puzzle.TryAdd(pressedScrew);
            }
            Vector2 releaseVelocity = IsDragging && Time.unscaledTime - lastMovement < .08f ? dragVelocity : Vector2.zero;
            CancelPointer();
            coastVelocity = releaseVelocity;
        }

        private void RotateBy(Vector2 degrees)
        {
            Radio.Rotate(Vector3.up, degrees.x, Space.World);
            if (AllowPitch) Radio.Rotate(View.transform.right, degrees.y, Space.World);
            Rotated?.Invoke(degrees.magnitude);
        }

        public void CancelPointer()
        {
            coastVelocity = dragVelocity = Vector2.zero;
            tracking = false;
            IsDragging = false;
            pressedScrew = null;
        }

        public void ResetView()
        {
            queuedScrew = null;
            CancelPointer();
            Radio.localRotation = initialRotation;
            Rotated?.Invoke(0);
        }

        public void ResetExperiment()
        {
            ResetView();
            puzzle.Restart();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) { queuedScrew = null; CancelPointer(); waitForRelease = true; }
        }

        private void OnDisable() { queuedScrew = null; CancelPointer(); }
        private void OnDestroy() { if (puzzle != null) puzzle.Restarted -= CancelPointer; }
    }
}
