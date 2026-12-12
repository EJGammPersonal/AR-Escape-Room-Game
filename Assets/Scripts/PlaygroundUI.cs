using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace PhysicsPlayground
{
    /// <summary>Screen-space interface: a status panel, an instruction card and a row of buttons.</summary>
    public sealed class PlaygroundUI : MonoBehaviour
    {
        public static readonly Color Ink = new Color(0.035f, 0.075f, 0.12f, 0.9f);
        public static readonly Color Mint = new Color(0.3f, 1f, 0.8f);
        public static readonly Color Amber = new Color(1f, 0.72f, 0.2f);
        static readonly Color Slate = new Color(0.18f, 0.27f, 0.34f);

        Font font;
        RectTransform safeArea;
        Text status, warning, cardTitle, cardBody;
        GameObject card;
        Button primary, secondary, tertiary;

        public void Create(Action onPrimary, Action onSecondary, Action onTertiary)
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvasObject = new GameObject("Playground interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
             var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            // An even width/height match gives the same scale in portrait and landscape.
            scaler.matchWidthOrHeight = 0.5f;
            safeArea = Rect("Safe area", canvasObject.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var top = Panel("Status", safeArea, new Vector2(0, 1), Vector2.one, new Vector2(16, -220), new Vector2(-16, -12));
            var heading = Label("Prison & Prism", top, 32, TextAnchor.UpperLeft, new Vector2(24, -14), new Vector2(-24, -56));
            heading.color = Mint;
            status = Label("", top, 28, TextAnchor.UpperLeft, new Vector2(24, -60), new Vector2(-24, -150));
            warning = Label("", top, 28, TextAnchor.UpperLeft, new Vector2(24, -154), new Vector2(-24, -200));
            warning.color = Amber; warning.fontStyle = FontStyle.Bold;

            var cardRect = Panel("Instructions", safeArea, Vector2.zero, Vector2.one, new Vector2(40, 200), new Vector2(-40, -250));
            card = cardRect.gameObject;
            cardTitle = Label("", cardRect, 44, TextAnchor.UpperLeft, new Vector2(32, -26), new Vector2(-32, -90));
            cardTitle.color = Mint;
            cardBody = Label("", cardRect, 30, TextAnchor.UpperLeft, Vector2.zero, Vector2.zero);
            cardBody.rectTransform.anchorMin = Vector2.zero;
            cardBody.rectTransform.offsetMin = new Vector2(32, 24);
            cardBody.rectTransform.offsetMax = new Vector2(-32, -104);
            cardBody.resizeTextForBestFit = true; cardBody.resizeTextMinSize = 20; cardBody.resizeTextMaxSize = 30;
            cardBody.verticalOverflow = VerticalWrapMode.Truncate;

            var bottom = Panel("Controls", safeArea, Vector2.zero, new Vector2(1, 0), new Vector2(16, 12), new Vector2(-16, 148));
            var row = Rect("Buttons", bottom, Vector2.zero, Vector2.one, new Vector2(20, 18), new Vector2(-20, -18));
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 14; layout.childControlWidth = true; layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = true;
            primary = MakeButton("Start", row, Mint, Ink, onPrimary, 1.4f);
            secondary = MakeButton("", row, Slate, Color.white, onSecondary, 1f);
            tertiary = MakeButton("", row, Slate, Color.white, onTertiary, 1f);

            if (FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Update();
        }

        void Update()
        {
            if (safeArea == null || Screen.width == 0 || Screen.height == 0) return;
            var area = Screen.safeArea;
            safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
        }

        public void ShowCard(string title, string body) { card.SetActive(true); cardTitle.text = title; cardBody.text = body; }
        public void HideCard() => card.SetActive(false);

        public void Status(string value, string warningValue)
        {
            Set(status, value);
            Set(warning, warningValue ?? "");
        }

        public void Buttons(string first, string second, string third)
        {
            SetButton(primary, first); SetButton(secondary, second); SetButton(tertiary, third);
        }

        public static bool IsPointerOverUI(Vector2 point)
        {
            if (EventSystem.current == null) return false;
            var data = new PointerEventData(EventSystem.current) { position = point };
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(data, results);
            return results.Count > 0;
        }

        static void Set(Text text, string value) { if (text.text != value) text.text = value; }

        static void SetButton(Button button, string label)
        {
            bool visible = !string.IsNullOrEmpty(label);
            button.gameObject.SetActive(visible);
            if (visible) Set(button.GetComponentInChildren<Text>(), label);
        }

        Button MakeButton(string label, Transform parent, Color colour, Color textColour, Action action, float weight)
        {
            var rect = Rect(label, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = colour;
            rect.gameObject.AddComponent<LayoutElement>().flexibleWidth = weight;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var text = Label(label, rect, 30, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.offsetMin = new Vector2(10, 2); text.rectTransform.offsetMax = new Vector2(-10, -2);
            text.color = textColour; text.fontStyle = FontStyle.Bold;
            text.resizeTextForBestFit = true; text.resizeTextMinSize = 16; text.resizeTextMaxSize = 30;
            button.onClick.AddListener(() => action());
            return button;
        }

        Text Label(string value, Transform parent, int size, TextAnchor alignment, Vector2 min, Vector2 max)
        {
            var rect = Rect(value.Length > 0 ? value : "Label", parent, new Vector2(0, 1), Vector2.one,
                new Vector2(min.x, Mathf.Min(min.y, max.y)), new Vector2(max.x, Mathf.Max(min.y, max.y)));
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font; text.fontSize = size; text.color = Color.white;
            text.text = value; text.alignment = alignment; text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        static RectTransform Panel(string name, Transform parent, Vector2 a, Vector2 b, Vector2 min, Vector2 max)
        {
            var rect = Rect(name, parent, a, b, min, max);
            rect.gameObject.AddComponent<Image>().color = Ink;
            return rect;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 a, Vector2 b, Vector2 min, Vector2 max)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = a; rect.anchorMax = b;
            rect.offsetMin = min; rect.offsetMax = max;
            return rect;
        }
    }
}
