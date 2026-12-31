using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.UI
{
    /// <summary>A tiny sprite based health bar that lives in the world.</summary>
    public class WorldHealthBar : MonoBehaviour
    {
        public Transform Fill { get; private set; }
        public float Width { get; private set; } = 1f;
        public float Height { get; private set; } = 0.14f;

        private SpriteRenderer _fillRenderer;

        /// <summary>Creates a health bar as a child of the given parent.</summary>
        public static WorldHealthBar Create(Transform parent, float width, float height, Color backColor, Color fillColor, float offsetY)
        {
            Transform billboard = GameWorld.Instance != null
                ? GameWorld.Instance.CreateBillboard(parent, "HealthBar", offsetY)
                : parent;

            billboard.localPosition = new Vector3(0f, 0f, offsetY);

            WorldHealthBar bar = billboard.gameObject.AddComponent<WorldHealthBar>();
            bar.Width = width;
            bar.Height = height;

            GameObject back = new GameObject("Back");
            back.transform.SetParent(billboard, false);
            back.transform.localScale = new Vector3(width, height, 1f);
            SpriteRenderer backRenderer = back.AddComponent<SpriteRenderer>();
            backRenderer.sprite = SpriteFactory.White;
            backRenderer.color = backColor;
            backRenderer.sortingOrder = 300;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(billboard, false);
            fill.transform.localScale = new Vector3(width, height * 0.72f, 1f);
            SpriteRenderer fillRenderer = fill.AddComponent<SpriteRenderer>();
            fillRenderer.sprite = SpriteFactory.White;
            fillRenderer.color = fillColor;
            fillRenderer.sortingOrder = 301;

            bar.Fill = fill.transform;
            bar._fillRenderer = fillRenderer;
            return bar;
        }

        /// <summary>Updates the filled part of the bar.</summary>
        public void SetFill(float fraction)
        {
            if (Fill == null) return;

            fraction = Mathf.Clamp01(fraction);
            Vector3 scale = Fill.localScale;
            scale.x = Width * fraction;
            Fill.localScale = scale;
            Fill.localPosition = new Vector3(-Width * 0.5f * (1f - fraction), 0f, 0f);
        }

        /// <summary>Hides the bar completely.</summary>
        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}
