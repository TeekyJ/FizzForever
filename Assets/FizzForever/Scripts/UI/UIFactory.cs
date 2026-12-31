using System;
using UnityEngine;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>Small helpers that build the interface in code.</summary>
    public static class UIFactory
    {
        private static Font _font;

        /// <summary>The font used by every piece of text in the game.</summary>
        public static Font GetFont()
        {
            if (_font != null) return _font;

            try
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (_font != null) return _font;
            }
            catch (Exception)
            {
                // Falls through to the next option.
            }

            try
            {
                _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (_font != null) return _font;
            }
            catch (Exception)
            {
                // Falls through to the next option.
            }

            _font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Liberation Sans" }, 16);
            return _font;
        }

        /// <summary>Creates an empty rectangle transform.</summary>
        public static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = LayerMask.NameToLayer("UI");
            return (RectTransform)go.transform;
        }

        /// <summary>Creates a simple image.</summary>
        public static Image CreateImage(Transform parent, string name, Sprite sprite, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = Image.Type.Simple;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Creates a rounded panel.</summary>
        public static Image CreatePanel(Transform parent, string name, Color color)
        {
            Image image = CreateImage(parent, name, Utils.SpriteFactory.Rounded, color);
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Creates a text element.</summary>
        public static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor anchor, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = GetFont();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>Adds a readable outline to a text element.</summary>
        public static Text AddOutline(Text text, float distance = 2f)
        {
            Outline outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            outline.effectDistance = new Vector2(distance, -distance);
            return text;
        }

        /// <summary>Places a rectangle using anchors and a size.</summary>
        public static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
        }

        /// <summary>Stretches a rectangle over its parent.</summary>
        public static void Stretch(RectTransform rect, float padding = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
        }

        /// <summary>Creates a bar made of a background and a fill.</summary>
        public static Image CreateBar(Transform parent, string name, Color background, Color fill, Vector2 size, Vector2 anchor, Vector2 position)
        {
            Image back = CreateImage(parent, name + "Background", Utils.SpriteFactory.Rounded, background);
            Place((RectTransform)back.transform, anchor, new Vector2(0f, 0.5f), position, size);

            Image fillImage = CreateImage(back.transform, name + "Fill", Utils.SpriteFactory.Rounded, fill);
            Stretch((RectTransform)fillImage.transform, 3f);
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = 0;
            fillImage.fillAmount = 1f;
            fillImage.raycastTarget = false;

            return fillImage;
        }
    }
}
