using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Player;
using FizzForever.UI;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Enemies
{
    /// <summary>
    /// A single enemy. Handles chasing, separation from its neighbours, dealing
    /// contact damage, shooting and dying.
    /// </summary>
    public class EnemyController : MonoBehaviour
    {
        public EnemyData Data { get; private set; }
        public Health Health { get; private set; }
        public SpriteRenderer BodyRenderer { get; private set; }
        public WorldHealthBar HealthBar { get; private set; }

        public bool IsAlive => Health != null && Health.IsAlive;
        public float Radius => Data != null ? Data.Radius : 0.45f;
        public float HealthFraction => Health != null ? Health.HealthFraction : 0f;
        public Transform Transform => transform;

        /// <summary>The gameplay position of the enemy.</summary>
        public Vector2 Position => GameWorld.ToLocal2D(transform);

        private Vector2 _knockback;
        private float _attackTimer;
        private float _flashTimer;
        private float _bobTime;
        private float _chargeTimer;
        private float _rageTimer;
        private bool _enraged;
        private float _burnTime;
        private float _burnDamagePerSecond;
        private float _burnTick;
        private float _slowTime;
        private float _slowMultiplier = 1f;
        private Color _baseColor = Color.white;
        private SpriteRenderer _shadowRenderer;
        private SpriteRenderer _selectionRenderer;
        private readonly System.Collections.Generic.List<EnemyController> _neighbours = new System.Collections.Generic.List<EnemyController>();

        /// <summary>Creates an enemy of the given kind.</summary>
        public static EnemyController Create(EnemyKind kind, Vector2 position, float difficulty, Transform parent)
        {
            GameObject go = new GameObject("Enemy_" + kind);
            go.transform.SetParent(parent, false);
            GameWorld.SetLocal2D(go.transform, position);

            EnemyController enemy = go.AddComponent<EnemyController>();
            enemy.Setup(kind, difficulty);
            return enemy;
        }

        private void Setup(EnemyKind kind, float difficulty)
        {
            Data = EnemyData.Create(kind, difficulty);

            Health = gameObject.AddComponent<Health>();
            Health.MaxHealth = Data.MaxHealth;
            Health.Current = Data.MaxHealth;
            Health.HitRadius = Data.Radius;
            Health.Armor = kind == EnemyKind.Brute ? 4f : 0f;

            BuildVisuals();

            Health.Damaged += OnDamaged;
            Health.Died += OnDied;

            EnemyRegistry.Register(this);
        }

        private void BuildVisuals()
        {
            Sprite sprite;
            switch (Data.Kind)
            {
                case EnemyKind.Runner: sprite = SpriteFactory.Blob; break;
                case EnemyKind.Brute: sprite = SpriteFactory.Brute; break;
                case EnemyKind.Caster: sprite = SpriteFactory.Caster; break;
                case EnemyKind.Boss: sprite = SpriteFactory.Boss; break;
                default: sprite = SpriteFactory.Blob; break;
            }

            Transform billboard = GameWorld.Instance != null
                ? GameWorld.Instance.CreateBillboard(transform, "Visual", 0.5f * Data.Scale)
                : transform;

            BodyRenderer = billboard.gameObject.AddComponent<SpriteRenderer>();
            BodyRenderer.sprite = sprite;
            BodyRenderer.sortingOrder = GameWorld.StandingOrderBase;

            _baseColor = Data.Kind switch
            {
                EnemyKind.Runner => new Color(1f, 0.72f, 0.25f),
                EnemyKind.Brute => new Color(0.85f, 0.75f, 1f),
                EnemyKind.Caster => new Color(0.75f, 1f, 0.95f),
                EnemyKind.Boss => new Color(1f, 0.85f, 0.55f),
                _ => new Color(1f, 0.62f, 0.62f)
            };
            BodyRenderer.color = _baseColor;

            Transform shadow = GameWorld.Instance != null
                ? GameWorld.Instance.CreateFlat(transform, "Shadow", 0.03f)
                : transform;

            _shadowRenderer = shadow.gameObject.AddComponent<SpriteRenderer>();
            _shadowRenderer.sprite = SpriteFactory.Shadow;
            _shadowRenderer.color = new Color(0f, 0f, 0f, 0.4f);
            _shadowRenderer.sortingOrder = GameWorld.GroundOrderBase;

            // Ring that lights up when the player targets this enemy.
            Transform selection = GameWorld.Instance != null
                ? GameWorld.Instance.CreateFlat(transform, "Selection", 0.05f)
                : transform;

            _selectionRenderer = selection.gameObject.AddComponent<SpriteRenderer>();
            _selectionRenderer.sprite = SpriteFactory.Ring;
            _selectionRenderer.color = new Color(1f, 0.45f, 0.45f, 0.85f);
            _selectionRenderer.sortingOrder = GameWorld.GroundOrderBase + 1;
            _selectionRenderer.enabled = false;

            if (!Data.IsBoss)
            {
                HealthBar = WorldHealthBar.Create(transform, 0.9f * Data.Scale, 0.13f,
                    new Color(0.08f, 0.05f, 0.07f, 0.8f), new Color(0.95f, 0.35f, 0.3f), 1.15f * Data.Scale);
            }
        }

        private void Update()
        {
            if (!IsAlive) return;

            PlayerController player = PlayerController.Instance;
            if (player == null || !player.IsAlive) return;

            float dt = Time.deltaTime;

            if (_burnTime > 0f)
            {
                _burnTime -= dt;
                _burnTick += dt * _burnDamagePerSecond;
                if (_burnTick >= 1f)
                {
                    float amount = Mathf.Floor(_burnTick);
                    _burnTick -= amount;
                    Health.ApplyDirectDamage(amount, Vector2.zero);
                    if (!IsAlive) return;
                }
            }

            if (_slowTime > 0f)
            {
                _slowTime -= dt;
                if (_slowTime <= 0f) _slowMultiplier = 1f;
            }

            Vector2 toPlayer = player.Position - Position;
            float distance = toPlayer.magnitude;
            Vector2 direction = distance > 0.01f ? toPlayer / distance : Vector2.right;

            float speed = Data.MoveSpeed * _slowMultiplier;
            if (_enraged) speed *= 1.35f;

            Vector2 desired = Vector2.zero;

            if (Data.Ranged)
            {
                if (distance < Data.PreferredDistance - 1f)
                {
                    desired = -direction * 0.85f;
                }
                else if (distance > Data.PreferredDistance + 1.5f)
                {
                    desired = direction;
                }
                else
                {
                    desired = Vector2.Perpendicular(direction) * 0.35f;
                }
            }
            else
            {
                desired = direction;
            }

            if (Data.IsBoss)
            {
                _chargeTimer -= dt;
                if (_chargeTimer <= 0f)
                {
                    _chargeTimer = Random.Range(4.5f, 7f);
                    _rageTimer = 1.1f;
                }

                if (_rageTimer > 0f)
                {
                    _rageTimer -= dt;
                    desired = direction;
                    speed *= 2.4f;
                }
            }

            Vector2 separation = ComputeSeparation();
            Vector2 velocity = desired * speed + separation * 2.6f + _knockback;

            Vector2 next = Position + velocity * dt;

            if (Arena.Instance != null)
            {
                next = (Vector2)Arena.Instance.ClampToBounds(next, Radius);
                next = (Vector2)Arena.Instance.PushOutOfObstacles(next, Radius);
            }

            GameWorld.SetLocal2D(transform, next);

            _knockback = Vector2.Lerp(_knockback, Vector2.zero, Mathf.Clamp01(dt * 6f));

            // Animation
            _bobTime += dt * (Data.IsBoss ? 4f : 8f);
            if (BodyRenderer != null)
            {
                float bob = Mathf.Sin(_bobTime) * 0.06f;
                BodyRenderer.transform.localPosition = new Vector3(0f, 0f, 0.5f * Data.Scale + bob);
                BodyRenderer.sortingOrder = GameWorld.DepthOrder(GameWorld.StandingOrderBase, Position);
            }

            if (_shadowRenderer != null)
            {
                _shadowRenderer.sortingOrder = GameWorld.DepthOrder(GameWorld.GroundOrderBase, Position);
            }

            if (_selectionRenderer != null)
            {
                _selectionRenderer.sortingOrder = GameWorld.DepthOrder(GameWorld.GroundOrderBase, Position) + 1;

                bool targeted = player.Input != null && player.Input.AttackTarget == this;
                if (_selectionRenderer.enabled != targeted)
                {
                    _selectionRenderer.enabled = targeted;
                }

                if (targeted)
                {
                    float pulse = 1.1f + Mathf.Sin(Time.time * 8f) * 0.12f;
                    _selectionRenderer.transform.localScale = new Vector3(pulse, pulse, 1f);
                }
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= dt;
                if (_flashTimer <= 0f && BodyRenderer != null) BodyRenderer.color = _baseColor;
            }

            // Attacks
            _attackTimer -= dt;
            if (distance <= Radius + player.Radius + 0.15f && !Data.Ranged)
            {
                if (_attackTimer <= 0f)
                {
                    _attackTimer = Data.AttackInterval;
                    player.TakeHit(new DamageInfo(Data.Damage, direction, transform, gameObject));
                }
            }
            else if (Data.Ranged && distance <= Data.ProjectileRange)
            {
                if (_attackTimer <= 0f)
                {
                    _attackTimer = Data.AttackInterval;
                    ShootAt(player, direction);
                }
            }
        }

        private void ShootAt(PlayerController player, Vector2 direction)
        {
            if (ProjectileManager.Instance == null) return;

            Vector2 origin = Position + direction.normalized * 0.5f;
            Vector2 target = player.Position;
            Vector2 shotDirection = (target - origin).normalized;

            ProjectileManager.Instance.Spawn(
                origin,
                shotDirection,
                Data.ProjectileSpeed,
                Data.Damage,
                3f,
                0,
                new Color(0.85f, 0.45f, 1f),
                0.95f,
                true);
        }

        private Vector2 ComputeSeparation()
        {
            _neighbours.Clear();
            EnemyRegistry.FindInRadius(transform.position, 1.8f, _neighbours);

            Vector2 push = Vector2.zero;
            int count = 0;
            Vector2 self = Position;

            for (int i = 0; i < _neighbours.Count; i++)
            {
                EnemyController other = _neighbours[i];
                if (other == this || other == null) continue;

                Vector2 delta = self - other.Position;
                float sqr = delta.sqrMagnitude;
                float minDistance = Radius + other.Radius;
                if (sqr >= minDistance * minDistance || sqr < 0.0001f) continue;

                push += delta.normalized * (1f - Mathf.Sqrt(sqr) / minDistance);
                count++;
            }

            return count > 0 ? push / count : Vector2.zero;
        }

        /// <summary>Applies damage to this enemy.</summary>
        public void TakeDamage(DamageInfo info)
        {
            if (Health == null || !IsAlive) return;
            Health.TakeDamage(info);

            if (info.Knockback > 0f)
            {
                _knockback += info.Direction.normalized * info.Knockback;
            }
        }

        /// <summary>Slows the enemy down for a while.</summary>
        public void ApplySlow(float multiplier, float duration)
        {
            _slowMultiplier = Mathf.Min(_slowMultiplier, multiplier);
            _slowTime = Mathf.Max(_slowTime, duration);
        }

        /// <summary>Sets the enemy on fire.</summary>
        public void ApplyBurn(float damagePerSecond, float duration)
        {
            _burnDamagePerSecond = Mathf.Max(_burnDamagePerSecond, damagePerSecond);
            _burnTime = Mathf.Max(_burnTime, duration);
        }

        private void OnDamaged(DamageInfo info, float remaining)
        {
            _flashTimer = 0.09f;
            if (BodyRenderer != null) BodyRenderer.color = Color.white;

            if (DamageNumberManager.Instance != null)
            {
                Vector3 position = transform.position + Vector3.up * (0.9f * Data.Scale);
                DamageNumberManager.Instance.Show(position, info.Amount, info.IsCrit, false);
            }

            PlayerController player = PlayerController.Instance;
            if (player != null)
            {
                player.OnDamageDealt(info.Amount);

                if (player.Stats.BurnChance > 0f && Random.value < player.Stats.BurnChance)
                {
                    ApplyBurn(Mathf.Max(1f, player.Stats.BurnDamage), 3f);
                }
            }

            if (Data.IsBoss && !_enraged && remaining <= Health.MaxHealth * 0.5f)
            {
                _enraged = true;
                if (GameManager.Instance != null) GameManager.Instance.Announce("THE BARON IS ENRAGED!");
                if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.5f);
            }
        }

        private void OnDied(DamageInfo info)
        {
            EnemyRegistry.Unregister(this);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterKill(Data.Gold, Data.IsBoss);
            }

            XpOrb.Spawn(Position, Data.Experience, 0);
            ParticleBurst.Spawn(transform.position + Vector3.up * 0.4f, _baseColor, Data.IsBoss ? 34 : 9, Data.IsBoss ? 9f : 5f);

            if (HealthBar != null) HealthBar.SetVisible(false);
            if (BodyRenderer != null) BodyRenderer.enabled = false;
            if (_shadowRenderer != null) _shadowRenderer.enabled = false;
            if (_selectionRenderer != null) _selectionRenderer.enabled = false;

            if (Data.IsBoss)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SlowMotion(0.35f, 1.2f);
                    if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.9f);
                }

                if (EnemySpawner.Instance != null)
                {
                    EnemySpawner.Instance.OnBossDefeated(this);
                }
            }

            Destroy(gameObject, 0.05f);
        }

        private void OnDestroy()
        {
            EnemyRegistry.Unregister(this);
        }
    }
}
