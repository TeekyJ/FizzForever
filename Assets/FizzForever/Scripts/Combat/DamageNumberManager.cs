using System;
using FizzForever.Utils;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>Spawns the floating damage numbers above the fight.</summary>
    public class DamageNumberManager : MonoBehaviour
    {
        public static DamageNumberManager Instance { get; private set; }

        private GameObjectPool _pool;
        private Font _font;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _font = LoadFont();
            _pool = new GameObjectPool(CreateText, transform, 16);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private static Font LoadFont()
        {
            try
            {
                Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font != null) return font;
            }
            catch (Exception)
            {
                // Falls through to the OS fonts below.
            }

            try
            {
                Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (font != null) return font;
            }
            catch (Exception)
            {
                // Falls through to the OS fonts below.
            }

            return Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Liberation Sans" }, 16);
        }

        private GameObject CreateText()
        {
            GameObject go = new GameObject("DamageNumber");
            TextMesh text = go.AddComponent<TextMesh>();
            text.font = _font;
            text.fontSize = 64;
            text.characterSize = 0.08f;
            text.anchor = TextAnchor.LowerCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;

            MeshRenderer meshRenderer = go.GetComponent<MeshRenderer>();
            if (meshRenderer != null) meshRenderer.sortingOrder = 320;

            return go;
        }

        /// <summary>Shows a number that floats upwards and fades away.</summary>
        public void Show(Vector3 position, float amount, bool crit, bool onPlayer)
        {
            if (_pool == null || amount <= 0f) return;

            Vector3 offset = (Vector3)(UnityEngine.Random.insideUnitCircle * 0.25f);
            GameObject go = _pool.Get(position + offset, Quaternion.identity);
            go.transform.position = position + offset;
            TextMesh text = go.GetComponent<TextMesh>();
            text.text = Mathf.RoundToInt(amount).ToString();
            text.color = onPlayer ? new Color(1f, 0.35f, 0.35f) : (crit ? new Color(1f, 0.85f, 0.25f) : Color.white);
            text.fontSize = crit ? 84 : 64;

            DamageNumber number = go.GetComponent<DamageNumber>();
            if (number == null) number = go.AddComponent<DamageNumber>();
            number.Begin(new Color(text.color.r, text.color.g, text.color.b, 1f), crit ? 1.15f : 1f);
        }

        /// <summary>Returns a damage number to the pool.</summary>
        public void ReleaseToPool(GameObject go)
        {
            if (go == null) return;
            if (_pool == null)
            {
                Destroy(go);
                return;
            }

            _pool.Release(go);
        }

        /// <summary>Removes every visible number.</summary>
        public void Clear()
        {
            if (_pool == null) return;

            DamageNumber[] numbers = FindObjectsByType<DamageNumber>(FindObjectsSortMode.None);
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != null) _pool.Release(numbers[i].gameObject);
            }
        }
    }

    /// <summary>Moves a damage number upwards before it fades out.</summary>
    public class DamageNumber : MonoBehaviour
    {
        private TextMesh _text;
        private float _life;
        private float _duration = 0.7f;
        private Vector3 _velocity;
        private Color _color;
        private float _scale = 1f;

        /// <summary>Starts the floating animation.</summary>
        public void Begin(Color color, float scale)
        {
            _text = GetComponent<TextMesh>();
            _color = color;
            _scale = scale;
            _life = _duration;
            _velocity = new Vector3(UnityEngine.Random.Range(-0.6f, 0.6f), UnityEngine.Random.Range(2.2f, 3.4f), 0f);
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                DamageNumberManager.Instance?.ReleaseToPool(gameObject);
                return;
            }

            float t = 1f - _life / _duration;
            transform.position += _velocity * Time.deltaTime;
            _velocity.y = Mathf.Lerp(_velocity.y, 0.6f, Time.deltaTime * 3f);

            // The camera is tilted, so the text has to be turned towards it.
            Camera camera = Camera.main;
            if (camera != null)
            {
                transform.rotation = Quaternion.LookRotation(camera.transform.position - transform.position, camera.transform.up);
            }

            if (_text != null)
            {
                float alpha = Mathf.Clamp01(1f - Mathf.Pow(t, 3f));
                _text.color = new Color(_color.r, _color.g, _color.b, alpha);
                float pop = 1f + Mathf.Max(0f, 0.4f - t) * 1.4f;
                transform.localScale = Vector3.one * (_scale * pop);
            }
        }
    }
}
