using System.Collections.Generic;
using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// Lightweight sprite based particles. Every burst is a handful of small
    /// quads that fly out and fade, pooled so the garbage collector stays quiet.
    /// </summary>
    public static class ParticleBurst
    {
        private static readonly List<Particle> _free = new List<Particle>();
        private static readonly List<Particle> _active = new List<Particle>();
        private static Transform _root;

        /// <summary>Creates a burst of particles at the given position.</summary>
        public static void Spawn(Vector3 position, Color color, int count, float speed = 6f, float size = 0.32f)
        {
            if (count <= 0) return;

            if (_root == null)
            {
                GameObject root = new GameObject("Particles");
                Object.DontDestroyOnLoad(root);
                _root = root.transform;
            }

            for (int i = 0; i < count; i++)
            {
                Particle particle = Get();
                particle.Launch(position, color, speed, size);
            }
        }

        private static Particle Get()
        {
            Particle particle = null;
            while (_free.Count > 0 && particle == null)
            {
                particle = _free[_free.Count - 1];
                _free.RemoveAt(_free.Count - 1);
            }

            if (particle == null)
            {
                GameObject go = new GameObject("Particle");
                go.transform.SetParent(_root, false);
                particle = go.AddComponent<Particle>();
                particle.Prepare();
            }

            _active.Add(particle);
            return particle;
        }

        internal static void Recycle(Particle particle)
        {
            _active.Remove(particle);
            _free.Add(particle);
        }
    }

    /// <summary>A single particle of a burst.</summary>
    public class Particle : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Vector2 _velocity;
        private float _life;
        private float _duration = 0.5f;
        private Color _color;
        private float _size;

        /// <summary>Creates the sprite renderer of the particle.</summary>
        public void Prepare()
        {
            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = SpriteFactory.Spark;
            _renderer.sortingOrder = 300;
        }

        /// <summary>Starts the particle.</summary>
        public void Launch(Vector3 position, Color color, float speed, float size)
        {
            transform.position = position;
            _color = color;
            _size = size;
            _duration = Random.Range(0.32f, 0.6f);
            _life = _duration;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            _velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(speed * 0.45f, speed);

            gameObject.SetActive(true);
            if (_renderer != null)
            {
                _renderer.color = color;
                _renderer.sortingOrder = 300;
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                gameObject.SetActive(false);
                ParticleBurst.Recycle(this);
                return;
            }

            transform.position += (Vector3)(_velocity * Time.deltaTime);
            _velocity *= 1f - Mathf.Clamp01(Time.deltaTime * 3.2f);

            if (_renderer != null)
            {
                float t = _life / _duration;
                Color color = _color;
                color.a = t;
                _renderer.color = color;
                transform.localScale = Vector3.one * (_size * (0.4f + t * 0.8f));
            }
        }
    }
}
