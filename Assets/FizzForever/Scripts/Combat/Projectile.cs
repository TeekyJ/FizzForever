using FizzForever.Enemies;
using FizzForever.Player;
using FizzForever.Utils;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>
    /// A travelling hit box. Used for the player's auto attack and for the
    /// projectiles the caster enemies throw.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        public float Speed = 14f;
        public float Damage = 10f;
        public float Lifetime = 1.6f;
        public float Radius = 0.28f;
        public int Pierce;
        public float Knockback = 2f;
        public bool Homing;
        public float HomingTurn = 6f;
        public bool EnemyBolt;
        public Color Tint = Color.white;

        private SpriteRenderer _renderer;
        private Vector2 _direction = Vector2.right;
        private Transform _target;
        private float _life;
        private bool _spent;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Configures and starts the projectile.</summary>
        public void Launch(Vector2 direction, float speed, float damage, float lifetime, int pierce, Color tint, float scale, bool enemyBolt, bool homing = false, Transform target = null, float knockback = 2f)
        {
            _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            Speed = speed;
            Damage = damage;
            Lifetime = lifetime;
            Pierce = pierce;
            Tint = tint;
            EnemyBolt = enemyBolt;
            Homing = homing;
            _target = target;
            Knockback = knockback;
            _life = lifetime;
            _spent = false;

            transform.localScale = new Vector3(scale, scale, 1f);
            if (_renderer != null)
            {
                _renderer.color = tint;
                _renderer.sortingOrder = 250;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _life -= dt;
            if (_life <= 0f)
            {
                Despawn();
                return;
            }

            if (Homing && _target != null)
            {
                Vector2 toTarget = (Vector2)_target.position - (Vector2)transform.position;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    Vector2 desired = toTarget.normalized;
                    _direction = Vector2.RotateTowards(_direction, desired, HomingTurn * dt);
                }
            }

            transform.position += (Vector3)(_direction * (Speed * dt));

            if (Arena.Instance != null)
            {
                float limit = Arena.Instance.HalfSize + 4f;
                if (Mathf.Abs(transform.position.x) > limit || Mathf.Abs(transform.position.y) > limit)
                {
                    Despawn();
                    return;
                }
            }

            CheckCollisions();
        }

        private void CheckCollisions()
        {
            if (_spent) return;
            Vector2 position = transform.position;

            if (EnemyBolt)
            {
                PlayerController player = PlayerController.Instance;
                if (player == null) return;
                float reach = Radius + player.Radius;
                if (((Vector2)player.transform.position - position).sqrMagnitude <= reach * reach)
                {
                    player.TakeHit(new DamageInfo(Damage, _direction, transform, gameObject));
                    Despawn();
                }
                return;
            }

            var enemies = EnemyRegistry.All;
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                float reach = Radius + enemy.Radius;
                if (((Vector2)enemy.transform.position - position).sqrMagnitude > reach * reach) continue;

                enemy.TakeDamage(new DamageInfo(Damage, _direction, transform, gameObject)
                {
                    Knockback = Knockback
                });

                TryChainLightning(position, Damage);

                if (Pierce <= 0)
                {
                    Despawn();
                    return;
                }

                Pierce--;
            }
        }

        /// <summary>Chains the hit into nearby enemies when the player has the upgrade.</summary>
        private void TryChainLightning(Vector2 position, float damage)
        {
            PlayerController player = PlayerController.Instance;
            if (player == null || player.Stats.ChainChance <= 0f) return;
            if (Random.value > player.Stats.ChainChance) return;

            System.Collections.Generic.List<EnemyController> nearby =
                EnemyRegistry.FindInRadius(position, 4.5f, new System.Collections.Generic.List<EnemyController>());

            int hits = 0;
            for (int i = 0; i < nearby.Count && hits < 3; i++)
            {
                EnemyController target = nearby[i];
                if (target == null || !target.IsAlive) continue;

                Vector2 delta = (Vector2)target.transform.position - position;
                if (delta.magnitude < 0.7f) continue;

                target.TakeDamage(new DamageInfo(damage * player.Stats.ChainDamage, delta.normalized, transform, gameObject));
                hits++;
            }

            if (hits > 0)
            {
                Utils.ParticleBurst.Spawn(position, new Color(0.6f, 0.85f, 1f), 4, 6f, 0.22f);
            }
        }

        private void Despawn()
        {
            if (_spent) return;
            _spent = true;
            ProjectileManager.Instance.Release(this);
        }
    }
}
