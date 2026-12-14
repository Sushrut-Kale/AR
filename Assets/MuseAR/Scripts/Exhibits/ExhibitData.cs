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
        [TextArea] public string description;
        public string sourceTitle;
        public string sourceUrl;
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
    public class QuizQuestion
    {
        public string prompt;
        public string[] choices;
        public int answerIndex;
        [TextArea] public string explanation;
    }
}

