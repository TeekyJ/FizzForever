using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Utils;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// The automatic attack. The player never aims, the fish simply fires at the
    /// closest enemy in range, exactly like a survivor game.
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        public Color ProjectileColor = new Color(0.45f, 0.85f, 1f);
        public float ProjectileSpeed = 17f;
        public float ProjectileLifetime = 1.4f;

        private PlayerController _controller;
        private float _cooldown;
        private float _animTimer;

        public void Initialize(PlayerController controller)
        {
            _controller = controller;
            _cooldown = 0.15f;
        }

        private void Update()
        {
            if (_controller == null) return;
            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

            float attackSpeed = _controller.Stats.AttacksPerSecond;
            _cooldown -= Time.deltaTime;

            if (_cooldown > 0f) return;

            EnemyController target = EnemyRegistry.FindNearest(transform.position, _controller.Stats.AttackRange);
            if (target == null)
            {
                _cooldown = 0.05f;
                return;
            }

            Fire(target);
            _cooldown = 1f / attackSpeed;
        }

        private void Fire(EnemyController target)
        {
            PlayerStats stats = _controller.Stats;
            Vector2 origin = (Vector2)transform.position + Vector2.up * 0.55f;
            Vector2 direction = ((Vector2)target.transform.position - origin).normalized;

            int count = Mathf.Max(1, stats.ProjectileCount);
            float spread = count > 1 ? Mathf.Min(0.22f, 0.07f * count) : 0f;

            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (float)(count - 1);
                float angle = count == 1 ? 0f : Mathf.Lerp(-spread, spread, t) * Mathf.Rad2Deg;
                Vector2 shotDirection = Quaternion.Euler(0f, 0f, angle) * direction;

                bool crit = Random.value < stats.CritChance;
                float damage = stats.Damage * (crit ? stats.CritMultiplier : 1f);

                if (ProjectileManager.Instance != null)
                {
                    ProjectileManager.Instance.Spawn(
                        origin,
                        shotDirection,
                        ProjectileSpeed,
                        damage,
                        ProjectileLifetime,
                        stats.Pierce,
                        crit ? new Color(1f, 0.85f, 0.3f) : ProjectileColor,
                        crit ? 1.15f : 0.9f,
                        false,
                        false,
                        null,
                        stats.AttackKnockback);
                }
            }

            _animTimer = 0.12f;
            ProceduralAudio.Play(ProceduralAudio.Shoot, 0.22f, Random.Range(0.92f, 1.12f));

            if (_controller.Visual != null)
            {
                _controller.Visual.PlaySquash(0.1f);
            }
        }

        private void LateUpdate()
        {
            if (_animTimer <= 0f) return;
            _animTimer -= Time.deltaTime;
        }
    }
}
