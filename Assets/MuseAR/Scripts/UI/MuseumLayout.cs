using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MuseAR
{
    // All dimensions are in the 420-point portrait design space.
    public sealed class MuseumLayout : MonoBehaviour
    {
        public static readonly Color Forest = new Color32(20,35,30,255);
        public static readonly Color Surface = new Color32(38,59,49,255);
        public static readonly Color Gold = new Color32(216,198,156,255);
        public static readonly Color Ivory = new Color32(244,241,232,255);
        public static readonly Color Sage = new Color32(185,201,188,255);
        RectTransform safe, page;
        Rect lastSafe;
        Vector2Int lastScreen;
        public float TextScale { get; set; } = 1;
        public RectTransform Body { get; private set; }
        public RectTransform Header { get; private set; }
        public RectTransform Footer { get; private set; }
        GameObject buttonPrefab;

        public void Initialize(GameObject actionPrefab)
        {
            buttonPrefab = actionPrefab;
            var canvas = new GameObject("Visitor interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(420, 840);
            scaler.matchWidthOrHeight = .32f;
            safe = Rect("Safe area", canvas.transform);
            Resize();
        }

        void Update()
        {
            if (safe && (Screen.safeArea != lastSafe || lastScreen.x != Screen.width || lastScreen.y != Screen.height)) Resize();
        }
        void Resize()
        {
            lastSafe = Screen.safeArea;
            lastScreen = new Vector2Int(Screen.width, Screen.height);
            safe.anchorMin = new Vector2(lastSafe.xMin / Screen.width, lastSafe.yMin / Screen.height);
            safe.anchorMax = new Vector2(lastSafe.xMax / Screen.width, lastSafe.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        static RectTransform Rect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        static void Fill(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static VerticalLayoutGroup Column(RectTransform rect, int pad)
        {
            var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(pad,pad,pad,pad);
            layout.spacing = 9;
            layout.childForceExpandHeight = false;
            layout.childControlHeight = true;
            return layout;
        }

        static void Backdrop(RectTransform rect, Color color)
        {
            rect.gameObject.AddComponent<Image>().color = color;
        }

        public void Open(bool viewer = false)
        {
            if (page) { page.gameObject.SetActive(false); Destroy(page.gameObject); }
            page = Rect("Page", safe);
            Fill(page);
            if (viewer)
            {
                Header = Bar("Exhibit heading", true);
                Footer = Bar("Viewer controls", false);
                Body = null;
                return;
            }
            Backdrop(page, Forest);
            var viewport = Rect("Viewport", page);
            Fill(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            Body = Rect("Content", viewport);
            Body.anchorMin = new Vector2(0,1);
            Body.anchorMax = Body.pivot = Vector2.one;
            Body.sizeDelta = Vector2.zero;
            Column(Body, 22);
            Body.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = page.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = Body;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
        }

        RectTransform Bar(string name, bool top)
        {
            var bar = Rect(name, page);
            float y = top ? 1 : 0;
            bar.anchorMin = new Vector2(0,y);
            bar.anchorMax = new Vector2(1,y);
            bar.pivot = new Vector2(.5f,y);
            bar.sizeDelta = Vector2.zero;
            Backdrop(bar, new Color(Forest.r,Forest.g,Forest.b,.96f));
            Column(bar, 10);
            bar.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return bar;
        }

        public RectTransform Row(Transform parent)
        {
            var row = Rect("Actions", parent);
            var group = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = 7;
            group.childControlHeight = true;
            group.childControlWidth = true;
            group.childForceExpandWidth = true;
            return row;
        }

        public TextMeshProUGUI Label(Transform parent, string value, float size = 17, bool title = false)
        {
            var text = Rect("Label", parent).gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.richText = false;
            text.raycastTarget = false;
            text.fontSize = size * TextScale;
            text.color = title ? Ivory : Sage;
            text.fontStyle = title ? FontStyles.Bold : FontStyles.Normal;
            return text;
        }

        public void Picture(Transform parent, Texture2D texture, int height)
        {
            if (!texture) return;
            var frame = Rect("Specimen plate", parent);
            frame.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
            Backdrop(frame, Ivory);
            var plate = Rect("Specimen image", frame);
            plate.anchorMin = plate.anchorMax = plate.pivot = new Vector2(.5f,.5f);
            plate.sizeDelta = new Vector2(height * texture.width / (float)texture.height, height);
            var image = plate.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
        }

        public void Button(Transform parent, string caption, Action action, bool primary = false)
        {
            var obj = Instantiate(buttonPrefab, parent, false);
            obj.name = caption;
            var btn = obj.GetComponent<Button>();
            btn.targetGraphic.color = primary ? Gold : Surface;
            var text = Label(obj.transform, caption, 15, true);
            text.color = primary ? Forest : Ivory;
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 12;
            text.fontSizeMax = 16 * TextScale;
            Fill(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(4, 2);
            text.rectTransform.offsetMax = new Vector2(-4,-2);
            btn.onClick.AddListener(() => action());
        }

        public void Search(Transform parent, string query, Action<string> changed)
        {
            var rect = Rect("Search exhibits", parent);
            Backdrop(rect, Surface);
            rect.gameObject.AddComponent<LayoutElement>().preferredHeight = 48;
            var field = rect.gameObject.AddComponent<TMP_InputField>();
            var text = Label(rect, query);
            Fill(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(12,6);
            text.rectTransform.offsetMax = new Vector2(-12,-6);
            field.textViewport = rect;
            field.textComponent = text;
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.characterLimit = 100;
            field.text = query;
            field.onValueChanged.AddListener(value => changed(value));
        }
    }
}

