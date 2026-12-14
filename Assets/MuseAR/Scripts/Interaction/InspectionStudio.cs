using UnityEngine;
using UnityEngine.Rendering;

namespace MuseAR
{
    // The studio owns only the gallery camera. Physical tracking has its own camera.
    public sealed class InspectionStudio : MonoBehaviour
    {
        public Landmark Focused { get; private set; }
        Camera lens;
        Light lamp;
        ExhibitView exhibit;
        Vector3 homeCenter, direction;
        readonly Vector3 homeDirection = new Vector3(0,.14f,-1).normalized;
        GameObject grid;
        Mesh gridMesh;
        Material gridMaterial;
        Color previousColor;
        float previousIntensity;

        public void Open(ExhibitView view, Camera camera, Light light)
        {
            exhibit = view;
            lens = camera;
            lamp = light;
            previousColor = lens.backgroundColor;
            previousIntensity = lamp.intensity;
            lens.backgroundColor = new Color32(47,51,50,255);
            lamp.intensity = PlayerPrefs.GetInt("MuseAR.softLight") == 1 ? .66f : 1.1f;
            homeCenter = view.transform.position;
            direction = homeDirection;
            SetGrid(PlayerPrefs.GetInt("MuseAR.grid") == 1);
            Frame(1);
        }

        public void Focus(Landmark point)
        {
            if (!exhibit) return;
            Focused = point;
            exhibit.Presentation.Highlight(point);
            direction = homeDirection;
            if (point == null) return;
            var offset = exhibit.transform.TransformDirection(point.eye - point.position);
            if (offset.sqrMagnitude > .0001f) direction = offset.normalized;
        }

        public void ResetView()
        {
            if (!exhibit) return;
            exhibit.ResetPose();
            Focus(null);
        }

        public void SetGrid(bool visible)
        {
            if (!exhibit) return;
            if (visible && !grid)
            {
                var shader = Shader.Find("Sprites/Default");
                if (!shader) return;
                grid = new GameObject("Inspection floor");
                grid.transform.SetParent(transform, false);
                var vertices = new Vector3[68];
                var indices = new int[vertices.Length];
                for (int i = 0; i < 17; i++)
                {
                    float step = (i - 8) * .2f;
                    vertices[4*i] = new Vector3(step,-.01f,-1.6f);
                    vertices[4*i+1] = new Vector3(step,-.01f,1.6f);
                    vertices[4*i+2] = new Vector3(-1.6f,-.01f,step);
                    vertices[4*i+3] = new Vector3(1.6f,-.01f,step);
                }
                for (int i = 0; i < indices.Length; i++) indices[i] = i;
                gridMesh = new Mesh { name = "Inspection grid", vertices = vertices };
                gridMesh.SetIndices(indices, MeshTopology.Lines, 0);
                grid.AddComponent<MeshFilter>().sharedMesh = gridMesh;
                gridMaterial = new Material(shader) { color = new Color(.65f,.72f,.66f,.28f) };
                var renderer = grid.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = gridMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
            if (grid) grid.SetActive(visible);
        }

        void LateUpdate()
        {
            if (exhibit) Frame(1 - Mathf.Exp(-9 * Time.unscaledDeltaTime));
        }

        void Frame(float blend)
        {
            bool close = Focused != null;
            Vector3 center = close ? exhibit.transform.TransformPoint(Focused.position) : homeCenter;
            float radius = close ? Focused.frameRadius * exhibit.transform.lossyScale.x : exhibit.LocalBounds.extents.magnitude;
            float size = Mathf.Max(.05f, radius) * 1.2f / Mathf.Max(.05f, Mathf.Min(.64f, lens.aspect));
            Quaternion rotation = Quaternion.LookRotation(-direction, Mathf.Abs(direction.y) > .98f ? Vector3.forward : Vector3.up);
            var cameraTransform = lens.transform;
            cameraTransform.SetPositionAndRotation(Vector3.Lerp(cameraTransform.position, center + direction * 3, blend),
                Quaternion.Slerp(cameraTransform.rotation, rotation, blend));
            lens.orthographicSize = Mathf.Lerp(lens.orthographicSize, size, blend);
        }

        public void Close()
        {
            if (exhibit)
            {
                exhibit.Presentation.Highlight(null);
                lens.backgroundColor = previousColor;
                lamp.intensity = previousIntensity;
            }
            exhibit = null;
            Focused = null;
            if (grid) grid.SetActive(false);
        }

        void OnDestroy()
        {
            if (gridMaterial) Destroy(gridMaterial);
            if (gridMesh) Destroy(gridMesh);
        }
    }
}
