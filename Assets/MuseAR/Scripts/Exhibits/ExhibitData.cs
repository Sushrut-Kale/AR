using System;
using UnityEngine;

namespace MuseAR
{
    [CreateAssetMenu(menuName = "MuseAR/Exhibit")]
    public sealed class ExhibitData : ScriptableObject
    {
        public string exhibitId;
        public string displayName;
        public string scientificName;
        public string category;
        public string galleryId;
        [TextArea] public string description;
        public string sourceTitle;
        public string sourceUrl;
        public string additionalSourceUrl;
        public string habitat;
        public string diet;
        public string dimensions;
        public string conservation;
        [TextArea] public string educationalFact;
        [TextArea] public string modelAttribution;
        public AudioClip animalSound;
        public Landmark[] hotspots = Array.Empty<Landmark>();
        public SpecimenLayer[] layers = Array.Empty<SpecimenLayer>();
        [Tooltip("Clips for the model's Animator. Put the idle clip first.")]
        public AnimationClip[] movements = Array.Empty<AnimationClip>();
        [Tooltip("Path under StreamingAssets")] public string databasePath;
        public string targetName;
        [Tooltip("Path inside Resources, without the extension")] public string modelResource;
        public Texture2D thumbnail;
        public Vector3 initialRotation;
        public Vector3 initialOffset;
        [Range(.05f, 2f)] public float targetCoverage = .78f;
        [Range(.1f, 1f)] public float minZoom = .4f;
        [Range(1f, 6f)] public float maxZoom = 3f;
        public AudioClip narration;
        public QuizQuestion question;
        public bool HasModel => !string.IsNullOrWhiteSpace(modelResource);
        public bool HasMarker => HasModel && !string.IsNullOrWhiteSpace(databasePath) && !string.IsNullOrWhiteSpace(targetName);
    }

    [Serializable]
    public sealed class Landmark
    {
        public string id, label;
        [TextArea] public string description;
        [Tooltip("Coordinates in the normalized ModelPivot (longest model dimension = 1).")]
        public Vector3 position;
        [Tooltip("Camera position in the same coordinate system.")]
        public Vector3 eye = Vector3.back;
        [Range(.05f, .5f)] public float frameRadius = .16f;
        public AudioClip audio;
        [Tooltip("Optional renderer path relative to the model root.")] public string rendererPath;
        public Material highlight;
    }

    [Serializable]
    public sealed class SpecimenLayer
    {
        public string label;
        [Tooltip("Child path in one aligned prefab. First layer is the default.")]
        public string childPath;
        [TextArea] public string interpretation;
    }

    [Serializable]
    public class QuizQuestion
    {
        public string prompt;
        public string[] choices;
        public int answerIndex;
        [TextArea] public string explanation;
    }
}

