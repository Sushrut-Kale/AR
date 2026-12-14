using UnityEngine;

namespace MuseAR
{
    // The parent owns target scale and pose. All visitor edits stay on this pivot.
    public sealed class ExhibitView : MonoBehaviour
    {
        public ExhibitData Data { get; private set; }
        public SpecimenPresentation Presentation { get; private set; }
        public Bounds LocalBounds { get; private set; }
        Vector3 restPosition;
        float yaw, pitch, zoom;
        Vector3 pan;

        public static ExhibitView Create(ExhibitData data, Transform parent, float width)
        {
            var prefab = data.HasModel ? Resources.Load<GameObject>(data.modelResource) : null;
            if (!prefab || width <= 0f) return null;
            var anchor = new GameObject("TrackingAnchor");
            var pivot = new GameObject("ModelPivot").AddComponent<ExhibitView>();
            pivot.transform.SetParent(anchor.transform, false);
            var model = Instantiate(prefab, pivot.transform, false);
            pivot.Presentation = pivot.gameObject.AddComponent<SpecimenPresentation>();
            pivot.Presentation.Initialize(model, data);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(data.initialRotation) * model.transform.localRotation;

            // Normalize in identity space so camera pose and target rotation cannot distort bounds.
            var renderers = model.GetComponentsInChildren<Renderer>();
            var bounds = new Bounds();
            bool hasBounds = false;
            foreach (var renderer in renderers)
            {
                if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer) || !renderer.enabled) continue;
                if (hasBounds) bounds.Encapsulate(renderer.bounds);
                else { bounds = renderer.bounds; hasBounds = true; }
            }
            float extent = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            if (!hasBounds || extent < .00001f || float.IsInfinity(extent) || float.IsNaN(extent))
            {
                Destroy(anchor);
                return null;
            }
            model.transform.localScale /= extent;
            model.transform.localPosition = -bounds.center / extent;
            var collider = pivot.gameObject.AddComponent<BoxCollider>();
            collider.size = Vector3.Max(bounds.size / extent, Vector3.one * .035f);
            pivot.LocalBounds = new Bounds(Vector3.zero, collider.size);
            pivot.Data = data;
            pivot.restPosition = Vector3.up * (bounds.extents.y / extent) + data.initialOffset;
            anchor.transform.SetParent(parent, false);
            anchor.transform.localScale = Vector3.one * width;
            pivot.ResetPose();
            return pivot;
        }

        public void Rotate(Vector2 degrees)
        {
            yaw = Mathf.Repeat(yaw + degrees.x, 360f);
            pitch = Mathf.Clamp(pitch + degrees.y, -80f, 80f);
            transform.localRotation = Quaternion.Euler(pitch, yaw, 0);
        }

        public void Zoom(float ratio)
        {
            zoom = Mathf.Clamp(zoom * ratio, Mathf.Clamp(Data.minZoom, .1f, 1f), Mathf.Max(1f, Data.maxZoom));
            transform.localScale = Vector3.one * zoom;
        }

        public void Pan(Vector2 screenFraction, Camera camera)
        {
            Vector3 movement = camera.transform.right * screenFraction.x + camera.transform.up * screenFraction.y;
            pan = Vector3.ClampMagnitude(pan + transform.parent.InverseTransformDirection(movement) * 2f, .8f);
            transform.localPosition = restPosition + pan;
        }

        public void ResetPose()
        {
            yaw = pitch = 0f;
            zoom = 1f;
            pan = Vector3.zero;
            transform.localPosition = restPosition;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        public void SetVisible(bool visible) => transform.parent.gameObject.SetActive(visible);
        public void Release()
        {
            SetVisible(false);
            Destroy(transform.parent.gameObject);
        }
    }
}

