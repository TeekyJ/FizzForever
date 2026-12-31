using FizzForever.Enemies;
using FizzForever.Player;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>
    /// A travelling hit box. Used for the fish that Chum the Waters throws and
    /// for the projectiles the caster enemies fire.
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

        [Header("Status effects")]
        [Tooltip("Multiplier applied to the target speed while the effect lasts.")]
        public float SlowMultiplier = 1f;
        public float SlowDuration;
        public float BurnDamagePerSecond;

        private SpriteRenderer _renderer;
        private Vector2 _direction = Vector2.right;
        private Transform _target;
        private float _life;
        private bool _spent;
        private float _burnTime;

        /// <summary>The gameplay position of the projectile.</summary>
        public Vector2 Position => GameWorld.ToLocal2D(transform);

        /// <summary>Configures and starts the projectile.</summary>
        public void Launch(Vector2 direction, float speed, float damage, float lifetime, int pierce, Color tint,
            float scale, bool enemyBolt, bool homing = false, Transform target = null, float knockback = 2f,
            float slowMultiplier = 1f, float slowDuration = 0f, float burnDamagePerSecond = 0f)
        {
            _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            Speed = speed;
            Damage = damage;
            Lifetime = lifetime;
            Pierce = pierce;
            EnemyBolt = enemyBolt;
            Homing = homing;
            _target = target;
            Knockback = knockback;
            SlowMultiplier = slowMultiplier;
            SlowDuration = slowDuration;
            BurnDamagePerSecond = burnDamagePerSecond;
            _life = lifetime;
            _spent = false;
            _burnTime = 0f;

            if (_renderer != null)
            {
                _renderer.color = tint;
                _renderer.sortingOrder = 250;
            }

            Transform body = transform.Find("Body");
            if (body != null) body.localScale = new Vector3(scale, scale, 1f);
        }

        private void Awake()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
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
                Vector2 toTarget = GameWorld.ToLocal2D(_target) - Position;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    _direction = Utils.Math2.RotateTowards(_direction, toTarget.normalized, HomingTurn * dt);
                }
            }

            Vector2 next = Position + _direction * (Speed * dt);
            GameWorld.SetLocal2D(transform, next);

            if (Arena.Instance != null)
            {
                float limit = Arena.Instance.HalfSize + 4f;
                if (Mathf.Abs(next.x) > limit || Mathf.Abs(next.y) > limit)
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
            Vector2 position = Position;

            if (EnemyBolt)
            {
                PlayerController player = PlayerController.Instance;
                if (player == null) return;

                float reach = Radius + player.Radius;
                if (((Vector2)player.Position - position).sqrMagnitude <= reach * reach)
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
                if (((Vector2)GameWorld.ToLocal2D(enemy.transform) - position).sqrMagnitude > reach * reach) continue;

                enemy.TakeDamage(new DamageInfo(Damage, _direction, transform, gameObject)
                {
                    Knockback = Knockback
                });

                ApplyStatus(enemy);

                if (Pierce <= 0)
                {
                    Despawn();
                    return;
                }

                Pierce--;
            }
        }

        private void ApplyStatus(EnemyController enemy)
        {
            if (enemy == null) return;

            if (SlowDuration > 0f && SlowMultiplier < 1f)
            {
                enemy.ApplySlow(SlowMultiplier, SlowDuration);
            }

            if (BurnDamagePerSecond > 0f)
            {
                enemy.ApplyBurn(BurnDamagePerSecond, 3f);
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
