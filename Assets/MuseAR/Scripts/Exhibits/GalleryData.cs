using UnityEngine;

namespace MuseAR
{
    [CreateAssetMenu(menuName = "MuseAR/Gallery")]
    public sealed class GalleryData : ScriptableObject
    {
        public string galleryId;
        public string displayName;
        [TextArea] public string description;
        public Texture2D cover;
        public int displayOrder;
        public bool open = true;
    }
}
