using System.Collections.Generic;
using FizzForever.Core;
using FizzForever.Player;
using UnityEngine;

namespace FizzForever.Enemies
{
    /// <summary>
    /// The experience gems that enemies drop. They idle on the ground until the
    /// player comes close enough for them to be pulled in.
    /// </summary>
    public class XpOrb : MonoBehaviour
    {
        private static readonly List<XpOrb> _free = new List<XpOrb>();
        private static readonly List<XpOrb> _active = new List<XpOrb>();
        private static Transform _root;

        public float Value { get; private set; } = 1f;
        public float Gold { get; private set; }

        private SpriteRenderer _renderer;
        private Vector2 _wander;
        private float _life;
        private float _bob;
        private bool _collected;

        /// <summary>Drops an experience orb into the world.</summary>
        public static void Spawn(Vector3 position, float value, int gold)
        {
            if (_root == null)
            {
                GameObject root = new GameObject("XpOrbs");
                Object.DontDestroyOnLoad(root);
                _root = root.transform;
            }

            XpOrb orb = null;
            while (_free.Count > 0 && orb == null)
            {
                orb = _free[_free.Count - 1];
                _free.RemoveAt(_free.Count - 1);
            }

            if (orb == null)
            {
                GameObject go = new GameObject("XpOrb");
                go.transform.SetParent(_root, false);
                orb = go.AddComponent<XpOrb>();
                SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = SpriteFactory.Gem;
                renderer.sortingOrder = 8;
                orb._renderer = renderer;
            }

            orb.Value = value;
            orb.Gold = gold;
            orb.transform.position = position;
            orb.transform.localScale = Vector3.one * Random.Range(0.7f, 1f);
            orb.gameObject.SetActive(true);
            _active.Add(orb);
        }

        private void Update()
        {
            _life += Time.deltaTime;
            _bob += Time.deltaTime * 4f;

            if (_renderer != null)
            {
                float pulse = 1f + Mathf.Sin(_bob * 2f) * 0.12f;
                _renderer.transform.localScale = new Vector3(pulse, pulse, 1f);
                _renderer.sortingOrder = 101 + Mathf.RoundToInt(-transform.position.y * 4f);
            }

            PlayerController player = PlayerController.Instance;
            if (player == null) return;

            Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)transform.position;
            float distance = toPlayer.magnitude;
            float pickupRadius = Mathf.Max(1.5f, player.Stats.PickupRadius);

            if (distance <= pickupRadius && !_collected)
            {
                _collected = true;
                float pull = Mathf.Clamp01(1f - distance / pickupRadius);
                transform.position += (Vector3)(toPlayer.normalized * (6f + 10f * pull) * Time.deltaTime);
            }

            if (distance <= 0.55f)
            {
                Collect(player);
                return;
            }

            if (_life > 45f)
            {
                Recycle();
            }
        }

        private void Collect(PlayerController player)
        {
            if (player.Progression != null)
            {
                player.Progression.AddExperience(Value);
            }

            if (Gold > 0 && GameManager.Instance != null)
            {
                GameManager.Instance.AddGold(Gold);
            }

            Recycle();
        }

        private void Recycle()
        {
            gameObject.SetActive(false);
            _active.Remove(this);
            _free.Add(this);
        }

        /// <summary>Removes every orb from the world.</summary>
        public static void Clear()
        {
            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i] != null)
                {
                    _active[i].gameObject.SetActive(false);
                    _free.Add(_active[i]);
                }
            }
            _active.Clear();
        }
    }
}
