using FizzForever.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>Big centre screen announcements such as "FIRST BLOOD!".</summary>
    public class Announcer : MonoBehaviour
    {
        private RectTransform _root;
        private Text _text;
        private float _timer;
        private float _duration = 2.4f;
        private Color _color = new Color(1f, 0.85f, 0.35f);

        /// <summary>Builds the announcer.</summary>
        public void Initialize()
        {
            _root = UIFactory.CreateRect("Announcer", transform);
            UIFactory.Place(_root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(1500f, 130f));

            _text = UIFactory.CreateText(_root, "Text", "", 70, TextAnchor.MiddleCenter, _color);
            UIFactory.Stretch((RectTransform)_text.transform);
            UIFactory.AddOutline(_text, 3f);

            _root.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.Announcement += Show;
            }
        }

        /// <summary>Shows an announcement.</summary>
        public void Show(string message)
        {
            if (string.IsNullOrEmpty(message)) return;

            _text.text = message;
            _timer = _duration;
            _root.gameObject.SetActive(true);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Announcement -= Show;
            }
        }

        private void Update()
        {
            if (_timer <= 0f) return;

            _timer -= Time.unscaledDeltaTime;
            float t = 1f - _timer / _duration;

            float alpha;
            if (t < 0.12f) alpha = t / 0.12f;
            else if (t > 0.72f) alpha = Mathf.Clamp01((1f - t) / 0.28f);
            else alpha = 1f;

            _text.color = new Color(_color.r, _color.g, _color.b, alpha);

            float scale = 1f + Mathf.Max(0f, 0.18f - t) * 1.8f;
            _root.localScale = Vector3.one * scale;

            if (_timer <= 0f)
            {
                _root.gameObject.SetActive(false);
            }
        }
    }
}
