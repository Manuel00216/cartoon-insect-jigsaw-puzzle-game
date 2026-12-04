using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    internal static class BookUI
    {
        internal static readonly Color Ink = Hex(0x164658);
        internal static readonly Color Body = Hex(0x483027);
        internal static readonly Color Cream = Hex(0xFFF5D9);
        internal static readonly Color Paper = Hex(0xFFF9E8);
        internal static readonly Color Gold = Hex(0xF6BC58);
        internal static readonly Color Wood = Hex(0xE8B772);
        internal static readonly Color Spine = Hex(0x257895);
        internal static readonly Color Sky = Hex(0xBDE5EC);
        internal static readonly Color Teal = Hex(0x087D82);
        internal static readonly Color Coral = Hex(0xB74F36);
        internal static readonly Color Sage = Hex(0xE4EBCB);
        internal static readonly Color White = Hex(0xFFFFFF);
        internal static readonly Color Shadow = new(.18f, .13f, .08f, .20f);
        private static Sprite rounded;
        private static float textScale = 1f;
        private static readonly List<TextMeshProUGUI> texts = new();

        internal static void SetTextScale(float scale)
        {
            textScale = Mathf.Clamp(scale, 1f, 1.2f);
            for (int i = texts.Count - 1; i >= 0; i--)
            {
                var text = texts[i];
                if (text == null) { texts.RemoveAt(i); continue; }
                // Each generated label stores its design size for reversible scaling.
                var design = text.GetComponent<BookTextDesignSize>();
                if (design == null) continue;
                text.fontSizeMax = design.Maximum * textScale;
                text.fontSizeMin = design.Minimum * textScale;
                text.fontSize = design.Maximum * textScale;
            }
        }

        internal static void UnregisterText(TextMeshProUGUI text)
        {
            texts.Remove(text);
        }

        internal static Color Hex(int value) => new Color32(
            (byte)(value >> 16), (byte)(value >> 8), (byte)value, 255);

        internal static RectTransform Rect(string name, Transform parent, Vector2 topLeft, Vector2 size)
        {
            var transform = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            transform.SetParent(parent, false);
            Place(transform, topLeft, size);
            return transform;
        }

        internal static RectTransform GraphicRect(string name, Transform parent, Vector2 topLeft, Vector2 size)
        {
            var transform = Rect(name, parent, topLeft, size);
            if (!transform.TryGetComponent<CanvasRenderer>(out _))
                transform.gameObject.AddComponent<CanvasRenderer>();
            return transform;
        }

        internal static void Place(RectTransform target, Vector2 topLeft, Vector2 size)
        {
            target.anchorMin = target.anchorMax = new Vector2(0, 1);
            target.pivot = new Vector2(0, 1);
            target.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);
            target.sizeDelta = size;
        }

        internal static void Fill(RectTransform target)
        {
            target.anchorMin = Vector2.zero;
            target.anchorMax = Vector2.one;
            target.offsetMin = target.offsetMax = Vector2.zero;
        }

        // Preserve the design-time offsets while moving or sizing the element with its parent's width.
        internal static void AnchorHorizontally(RectTransform target, float referenceWidth, float left, float right)
        {
            Vector2 min = target.offsetMin;
            Vector2 max = target.offsetMax;
            target.anchorMin = new Vector2(left, target.anchorMin.y);
            target.anchorMax = new Vector2(right, target.anchorMax.y);
            target.offsetMin = new Vector2(min.x - referenceWidth * left, min.y);
            target.offsetMax = new Vector2(max.x - referenceWidth * right, max.y);
        }

        internal static Rect CropToAspect(Rect uv, float targetAspect)
        {
            if (targetAspect <= 0) return uv;
            float sourceAspect = uv.width / uv.height;
            if (sourceAspect > targetAspect)
            {
                float width = uv.height * targetAspect;
                uv.x += (uv.width - width) * .5f;
                uv.width = width;
            }
            else
            {
                float height = uv.width / targetAspect;
                uv.y += (uv.height - height) * .48f;
                uv.height = height;
            }
            return uv;
        }

        internal static UnityEngine.UI.Image Panel(Transform parent, string name, float x, float y,
            float w, float h, Color color, bool round = true)
        {
            var rect = Rect(name, parent, new(x, y), new(w, h));
            var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            if (round)
            {
                image.sprite = Rounded();
                image.type = UnityEngine.UI.Image.Type.Sliced;
            }
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Sprite Rounded()
        {
            if (rounded != null) return rounded;
            const int side = 64;
            const float radius = 15;
            var atlas = new Texture2D(side, side, TextureFormat.RGBA32, false)
            {
                name = "Storybook rounded panel",
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[side * side];
            for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                float dx = Mathf.Max(0, radius - Mathf.Min(x, side - 1 - x));
                float dy = Mathf.Max(0, radius - Mathf.Min(y, side - 1 - y));
                byte a = (byte)(255 * Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy)));
                pixels[y * side + x] = new Color32(255, 255, 255, a);
            }
            atlas.SetPixels32(pixels);
            atlas.Apply(false, true);
            rounded = Sprite.Create(atlas, new UnityEngine.Rect(0, 0, side, side), new(.5f, .5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(19, 19, 19, 19));
            return rounded;
        }

        internal static UnityEngine.UI.RawImage Picture(Transform parent, string name, Texture texture, float x, float y,
            float width, float height)
        {
            var rect = Rect(name, parent, new(x, y), new(width, height));
            var image = rect.gameObject.AddComponent<UnityEngine.UI.RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        internal static UnityEngine.Rect AtlasUV(float x, float y, float w, float h, float atlasWidth, float atlasHeight)
            => new(x / atlasWidth, 1 - (y + h) / atlasHeight, w / atlasWidth, h / atlasHeight);

        internal static TextMeshProUGUI Text(Transform parent, string name, string value, float x, float y,
            float w, float h, float size, Color color, TextAlignmentOptions alignment, bool bold = false,
            float minimum = 24)
        {
            var rect = Rect(name, parent, new(x, y), new(w, h));
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            text.raycastTarget = false;
            text.enableAutoSizing = true;
            text.fontSizeMin = minimum * textScale;
            text.fontSizeMax = size * textScale;
            text.fontSize = size * textScale;
            text.overflowMode = TextOverflowModes.Ellipsis;
            var designSize = rect.gameObject.AddComponent<BookTextDesignSize>();
            designSize.Minimum = minimum;
            designSize.Maximum = size;
            texts.Add(text);
            return text;
        }

        internal static UnityEngine.UI.Button Button(Transform parent, string label, float x, float y, float w, float h,
            Color surface, Color ink, Action action)
        {
            var image = Panel(parent, label, x, y, w, h, surface);
            image.raycastTarget = true;
            var shadow = image.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = Shadow;
            shadow.effectDistance = new Vector2(0, -4);
            var button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = White;
            colors.highlightedColor = Hex(0xEEF5E9);
            colors.pressedColor = Hex(0xCFDCCE);
            colors.disabledColor = new Color(.66f, .64f, .57f, .55f);
            colors.fadeDuration = .08f;
            button.colors = colors;
            button.onClick.AddListener(() => action());
            Text(image.transform, "Label", label, 8, 1, w - 16, h - 2, 29, ink, TextAlignmentOptions.Center, true, 18);
            return button;
        }
    }
}
