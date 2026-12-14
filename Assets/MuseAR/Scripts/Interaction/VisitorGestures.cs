using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MuseAR
{
    public sealed class VisitorGestures : MonoBehaviour
    {
        public Camera ViewingCamera { get; set; }
        public ExhibitView Selected { get; set; }
        public bool Locked { get; set; }
        public event Action<ExhibitView> Picked;
        readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        bool captured, consumed, mouseHeld;
        int previousCount;
        Vector2 lastMouse;
        Vector2 angularVelocity;
        public bool Inertia { get; set; }
        public void StopRotation() => angularVelocity = Vector2.zero;

        bool OverUI(Vector2 point)
        {
            if (!EventSystem.current) return false;
            var pointer = new PointerEventData(EventSystem.current) { position = point };
            EventSystem.current.RaycastAll(pointer, uiHits);
            bool result = uiHits.Count != 0;
            uiHits.Clear();
            return result;
        }

        void Begin(Vector2 point)
        {
            captured = false;
            StopRotation();
            if (OverUI(point) || !ViewingCamera) { consumed = true; return; }
            var ray = ViewingCamera.ScreenPointToRay(point);
            if (!Physics.Raycast(ray, out var hit)) return;
            var picked = hit.collider.GetComponentInParent<ExhibitView>();
            if (!picked || (Locked && picked != Selected)) return;
            captured = true;
            if (picked != Selected) { Selected = picked; Picked?.Invoke(picked); }
        }

        void Update()
        {
            if (!ViewingCamera) return;
            int count = Input.touchCount;
            if (count > 0)
            {
                var first = Input.GetTouch(0);
                if (first.phase == TouchPhase.Began && previousCount == 0)
                {
                    consumed = false;
                    Begin(first.position);
                }
                for (int i = 0; i < count; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began && OverUI(touch.position)) consumed = true;
                }
                if (count > 2) consumed = true;
                if (count != 1 || first.phase == TouchPhase.Stationary) StopRotation();
                if (captured && !consumed && Selected && Selected.isActiveAndEnabled && count == previousCount)
                {
                    if (count == 1 && first.phase == TouchPhase.Moved)
                        Drag(first.deltaPosition);
                    if (count == 2)
                    {
                        var second = Input.GetTouch(1);
                        Vector2 separation = first.position - second.position;
                        float previous = (separation - first.deltaPosition + second.deltaPosition).magnitude;
                        if (previous > 6f) Selected.Zoom(separation.magnitude / previous);
                        Selected.Pan((first.deltaPosition + second.deltaPosition) / (2f * Screen.height), ViewingCamera);
                    }
                }
                previousCount = count;
                return;
            }
            if (previousCount > 0) { previousCount = 0; captured = false; return; }
            if (Inertia && !Input.GetMouseButton(0) && Selected && Selected.isActiveAndEnabled && angularVelocity.sqrMagnitude > .5f)
            {
                Selected.Rotate(angularVelocity * Time.unscaledDeltaTime);
                angularVelocity *= Mathf.Exp(-6f * Time.unscaledDeltaTime);
            }
            if (!Input.mousePresent) return;
            Vector2 mouse = Input.mousePosition;
            if (Input.GetMouseButtonDown(0))
            {
                mouseHeld = true;
                consumed = false;
                Begin(mouse);
                lastMouse = mouse;
            }
            if (!Input.GetMouseButton(0)) mouseHeld = false;
            if (mouseHeld && captured && !consumed && Selected && Selected.isActiveAndEnabled)
            {
                if (Input.GetKey(KeyCode.LeftShift)) Selected.Pan((mouse - lastMouse) / Screen.height, ViewingCamera);
                else Drag(mouse - lastMouse);
            }
            lastMouse = mouse;
            float wheel = Input.mouseScrollDelta.y;
            if (Selected && Selected.isActiveAndEnabled && wheel != 0f && !OverUI(mouse))
                Selected.Zoom(Mathf.Pow(1.15f, wheel));
        }

        void Drag(Vector2 delta)
        {
            var degrees = new Vector2(-delta.x, delta.y) * (240f / Screen.height);
            Selected.Rotate(degrees);
            angularVelocity = Vector2.ClampMagnitude(degrees / Mathf.Max(.001f, Time.unscaledDeltaTime), 280);
        }
        public void Cancel()
        {
            captured = false;
            mouseHeld = false;
            consumed = true;
            Selected = null;
            StopRotation();
        }
    }
}

