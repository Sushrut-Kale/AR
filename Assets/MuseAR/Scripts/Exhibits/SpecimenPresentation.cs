using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace MuseAR
{
    public sealed class SpecimenPresentation : MonoBehaviour
    {
        public int LayerIndex { get; private set; }
        public int ClipIndex { get; private set; } = -1;
        public bool Paused { get; private set; }
        public float Speed { get; private set; } = 1;
        public int LayerCount => groups.Length;
        Transform[] groups = Array.Empty<Transform>();
        Transform model;
        Animator animator;
        ExhibitData data;
        PlayableGraph graph;
        AnimationClipPlayable playable;
        Renderer highlighted;
        Material[] originalMaterials;

        public void Initialize(GameObject instance, ExhibitData exhibit)
        {
            model = instance.transform;
            data = exhibit;
            animator = instance.GetComponentInChildren<Animator>(true);
            foreach (var camera in instance.GetComponentsInChildren<Camera>(true)) camera.enabled = false;
            foreach (var light in instance.GetComponentsInChildren<Light>(true)) light.enabled = false;
            foreach (var listener in instance.GetComponentsInChildren<AudioListener>(true)) listener.enabled = false;
            if (data.layers == null || data.layers.Length < 2) return;
            var resolved = new Transform[data.layers.Length];
            for (int i = 0; i < resolved.Length; i++)
            {
                var layer = data.layers[i];
                if (layer == null || string.IsNullOrWhiteSpace(layer.childPath)) return;
                resolved[i] = model.Find(layer.childPath);
                if (!resolved[i] || Array.IndexOf(resolved, resolved[i], 0, i) >= 0) return;
                for (int j = 0; j < i; j++)
                    if (resolved[i].IsChildOf(resolved[j]) || resolved[j].IsChildOf(resolved[i])) return;
            }
            groups = resolved;
            SetLayer(0);
        }

        public void SetLayer(int index)
        {
            if (index < 0 || index >= groups.Length) return;
            Highlight(null);
            StopAnimation();
            LayerIndex = index;
            for (int i = 0; i < groups.Length; i++) groups[i].gameObject.SetActive(i == index);
        }

        public void Highlight(Landmark point)
        {
            if (highlighted) highlighted.sharedMaterials = originalMaterials;
            highlighted = null;
            originalMaterials = null;
            if (point == null || !point.highlight || string.IsNullOrWhiteSpace(point.rendererPath)) return;
            var part = model.Find(point.rendererPath);
            if (!part || !part.TryGetComponent(out highlighted)) return;
            originalMaterials = highlighted.sharedMaterials;
            var materials = (Material[])originalMaterials.Clone();
            for (int i = 0; i < materials.Length; i++) materials[i] = point.highlight;
            highlighted.sharedMaterials = materials;
        }

        public bool SupportsClip(int i)
        {
            if (LayerIndex != 0 || !animator || !animator.isActiveAndEnabled || data.movements == null ||
                i < 0 || i >= data.movements.Length) return false;
            var clip = data.movements[i];
            return clip && !clip.legacy && (!clip.humanMotion || animator.isHuman);
        }

        public void Play(int index)
        {
            if (!SupportsClip(index)) return;
            StopAnimation();
            graph = PlayableGraph.Create("Museum specimen animation");
            var output = AnimationPlayableOutput.Create(graph, "Model", animator);
            playable = AnimationClipPlayable.Create(graph, data.movements[index]);
            output.SetSourcePlayable(playable);
            ClipIndex = index;
            playable.SetSpeed(Speed);
            graph.Play();
        }

        public void TogglePause()
        {
            if (!graph.IsValid()) return;
            Paused = !Paused;
            playable.SetSpeed(Paused ? 0 : Speed);
        }

        public void SetSpeed(float speed)
        {
            Speed = Mathf.Clamp(speed,.25f,2f);
            if (graph.IsValid() && !Paused) playable.SetSpeed(Speed);
        }

        void StopAnimation()
        {
            if (graph.IsValid()) graph.Destroy();
            Paused = false;
            ClipIndex = -1;
        }

        void OnDestroy() => StopAnimation();
    }
}
