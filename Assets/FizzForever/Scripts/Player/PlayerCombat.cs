using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// Melee combat. The player picks an enemy with the mouse, walks up to it
    /// and strikes it on every attack tick, exactly like the League of Legends
    /// auto attack but on a target you chose yourself.
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        public Color SlashColor = new Color(0.55f, 0.9f, 1f);

        private PlayerController _controller;
        private float _cooldown;

        public void Initialize(PlayerController controller)
        {
            _controller = controller;
            _cooldown = 0.2f;
        }

        private void Update()
        {
            if (_controller == null) return;
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;

            EnemyController target = ResolveTarget();
            if (target == null) return;

            float range = _controller.Stats.AttackRange;

            Vector2 delta = GameWorld.ToLocal2D(target.transform) - _controller.Position;
            if (delta.magnitude > range + target.Radius) return;

            Strike(target, delta.normalized);
            _cooldown = 1f / Mathf.Max(0.1f, _controller.Stats.AttacksPerSecond);
        }

        /// <summary>The enemy that is being fought right now.</summary>
        public EnemyController ResolveTarget()
        {
            if (_controller == null || _controller.Input == null) return null;

            if (_controller.Input.HasAttackTarget) return _controller.Input.AttackTarget;

            // Nothing selected: pick up whatever is already in reach so the
            // player is never completely helpless.
            return EnemyRegistry.FindNearest(transform.position, _controller.Stats.AttackRange + 0.6f);
        }

        private void Strike(EnemyController target, Vector2 direction)
        {
            PlayerStats stats = _controller.Stats;

            bool crit = Random.value < stats.CritChance;
            float damage = stats.Damage * (crit ? stats.CritMultiplier : 1f);

            target.TakeDamage(new DamageInfo(damage, direction, transform, gameObject)
            {
                Knockback = stats.AttackKnockback,
                IsCrit = crit
            });

            SpawnSlash(target, direction, crit);
            ProceduralAudio.Play(ProceduralAudio.Shoot, 0.3f, Random.Range(0.95f, 1.15f));

            if (_controller.Visual != null) _controller.Visual.PlaySquash(0.12f);
        }

        private void SpawnSlash(EnemyController target, Vector2 direction, bool crit)
        {
            Vector3 world = target.transform.position + Vector3.up * 0.6f;

            GameObject go = new GameObject("Slash");
            go.transform.position = world;
            go.transform.rotation = Quaternion.LookRotation(-CameraRig.Instance.transform.forward, CameraRig.Instance.transform.up);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Slash;
            renderer.color = crit ? new Color(1f, 0.85f, 0.3f) : SlashColor;
            renderer.sortingOrder = 320;

            Slash slash = go.AddComponent<Slash>();
            slash.Play(direction);
        }
    }

    /// <summary>The crescent that appears when the player strikes.</summary>
    public class Slash : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private float _life;
        private float _duration = 0.22f;

        /// <summary>Starts the slash animation.</summary>
        public void Play(Vector2 direction)
        {
            _renderer = GetComponent<SpriteRenderer>();
            _life = _duration;

            // Keep the billboard rotation towards the camera and spin inside it.
            Camera camera = Camera.main;
            if (camera != null)
            {
                Quaternion billboard = Quaternion.LookRotation(camera.transform.position - transform.position, camera.transform.up);
                transform.rotation = billboard * Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float t = 1f - _life / _duration;
            if (_renderer != null)
            {
                Color color = _renderer.color;
                color.a = 1f - t;
                _renderer.color = color;
                transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.25f, t);
            }
        }
    }
}
