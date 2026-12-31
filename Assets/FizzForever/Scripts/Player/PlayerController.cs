using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Progression;
using FizzForever.UI;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// Moves the player around the arena, applies knockback and reacts to
    /// incoming damage. Movement follows the League of Legends scheme: the
    /// player walks to the spot that was clicked.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        public PlayerStats Stats { get; private set; } = new PlayerStats();
        public PlayerInput Input { get; private set; }
        public PlayerHealth Health { get; private set; }
        public PlayerProgression Progression { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public PlayerAbilities Abilities { get; private set; }
        public UpgradeManager Upgrades { get; private set; }
        public PlayerVisual Visual { get; private set; }
        public WorldHealthBar HealthBar { get; private set; }

        public Vector2 Velocity { get; private set; }
        public Vector2 Position => GameWorld.ToLocal2D(transform);
        public float Radius => 0.45f * Stats.Size;
        public bool IsAlive => Health != null && Health.IsAlive;

        /// <summary>Set while the player is dashing, used by Urchin Strike.</summary>
        public bool IsDashing => _dashTimer > 0f;

        private Vector2 _knockback;
        private float _dashTimer;
        private float _dashDamage;
        private Vector2 _dashDirection;
        private float _speedMultiplier = 1f;
        private float _speedTimer;
        private SpriteRenderer _bodyRenderer;
        private SpriteRenderer _shadowRenderer;

        public void Initialize(PlayerInput input, PlayerHealth health, PlayerProgression progression,
            PlayerCombat combat, PlayerAbilities abilities, UpgradeManager upgrades)
        {
            Instance = this;

            Input = input;
            Health = health;
            Progression = progression;
            Combat = combat;
            Abilities = abilities;
            Upgrades = upgrades;

            combat.Initialize(this);
            abilities.Initialize(this);
            BuildVisuals();

            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
            Health.Changed += OnHealthChanged;

            SyncStatsToHealth();
        }

        private void BuildVisuals()
        {
            Transform billboard = GameWorld.Instance != null
                ? GameWorld.Instance.CreateBillboard(transform, "Visual", 0.55f)
                : transform;

            _bodyRenderer = billboard.gameObject.AddComponent<SpriteRenderer>();
            _bodyRenderer.sprite = SpriteFactory.Fish;
            _bodyRenderer.sortingOrder = GameWorld.StandingOrderBase;

            Visual = billboard.gameObject.AddComponent<PlayerVisual>();
            Visual.Setup(_bodyRenderer, billboard, 0.55f);

            Transform shadow = GameWorld.Instance != null
                ? GameWorld.Instance.CreateFlat(transform, "Shadow", 0.03f)
                : transform;

            _shadowRenderer = shadow.gameObject.AddComponent<SpriteRenderer>();
            _shadowRenderer.sprite = SpriteFactory.Shadow;
            _shadowRenderer.color = new Color(0f, 0f, 0f, 0.45f);
            _shadowRenderer.sortingOrder = GameWorld.GroundOrderBase;

            HealthBar = WorldHealthBar.Create(transform, 1.15f, 0.16f,
                new Color(0.08f, 0.05f, 0.07f, 0.85f), new Color(0.35f, 0.9f, 0.42f), 1.3f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            bool canMove = GameManager.Instance == null || GameManager.Instance.IsPlaying;

            Vector2 position = Position;
            Vector2 movement = Vector2.zero;

            if (canMove && !IsDashing)
            {
                movement = ComputeMovement(position, dt);
            }
            else if (IsDashing)
            {
                movement = _dashDirection * DashSpeed;
            }

            _speedTimer = Mathf.Max(0f, _speedTimer - dt);
            if (_speedTimer <= 0f) _speedMultiplier = 1f;

            Vector2 velocity = movement * _speedMultiplier + _knockback;
            Vector2 next = position + velocity * dt;

            if (Arena.Instance != null)
            {
                next = (Vector2)Arena.Instance.ClampToBounds(next, Radius);
                next = (Vector2)Arena.Instance.PushOutOfObstacles(next, Radius);
            }

            GameWorld.SetLocal2D(transform, next);
            Velocity = movement * _speedMultiplier;

            if (_dashTimer > 0f)
            {
                _dashTimer -= dt;
                DamageDashEnemies();
            }

            if (Visual != null && movement.sqrMagnitude > 0.0001f)
            {
                Visual.SetFacing(movement.x);
            }

            UpdateSorting();
            UpdateHealthBar();
        }

        /// <summary>Speed of the Urchin Strike dash.</summary>
        public const float DashSpeed = 26f;

        private Vector2 ComputeMovement(Vector2 position, float dt)
        {
            if (Input == null) return Vector2.zero;

            // Direct keyboard steering wins over every order.
            if (Input.HasInput)
            {
                return Input.MoveVector * Stats.MoveSpeed;
            }

            // Chase the selected enemy, but only walk into melee range.
            if (Input.HasAttackTarget)
            {
                Vector2 targetPosition = GameWorld.ToLocal2D(Input.AttackTarget.transform);
                Vector2 toTarget = targetPosition - position;
                float distance = toTarget.magnitude;

                float stopDistance = Radius + Input.AttackTarget.Radius + 0.15f;
                if (distance <= stopDistance) return Vector2.zero;

                return toTarget / distance * Stats.MoveSpeed;
            }

            if (Input.HasMoveTarget)
            {
                Vector2 toTarget = Input.MoveTarget - position;
                float distance = toTarget.magnitude;

                if (distance <= 0.12f)
                {
                    Input.ClearMoveTarget();
                    return Vector2.zero;
                }

                float speed = Mathf.Min(Stats.MoveSpeed, distance / Mathf.Max(dt, 0.0001f));
                return toTarget / distance * speed;
            }

            return Vector2.zero;
        }

        /// <summary>Applies a knockback to the player.</summary>
        public void ApplyKnockback(Vector2 direction, float force)
        {
            float resist = Mathf.Clamp01(Stats.KnockbackResist);
            _knockback += direction.normalized * force * (1f - resist);
        }

        /// <summary>Starts the Urchin Strike dash.</summary>
        public void StartDash(Vector2 direction, float damage, float duration)
        {
            _dashDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            _dashDamage = damage;
            _dashTimer = duration;
        }

        private void DamageDashEnemies()
        {
            var enemies = EnemyRegistry.FindInRadius(transform.position, 1.1f, new System.Collections.Generic.List<EnemyController>());
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                Vector2 delta = Position - GameWorld.ToLocal2D(enemy.transform);
                enemy.TakeDamage(new DamageInfo(_dashDamage, delta.normalized, transform, gameObject)
                {
                    Knockback = 4f
                });
            }
        }

        /// <summary>Temporarily boosts the movement speed.</summary>
        public void BoostSpeed(float multiplier, float duration)
        {
            _speedMultiplier = Mathf.Max(_speedMultiplier, multiplier);
            _speedTimer = Mathf.Max(_speedTimer, duration);
        }

        /// <summary>Called when an enemy projectile or a contact hit lands.</summary>
        public void TakeHit(DamageInfo info)
        {
            if (Health == null || !Health.IsAlive) return;

            if (Health.TryDodge())
            {
                ShowFloatingText("MISS", new Color(0.75f, 0.85f, 1f));
                return;
            }

            Health.TakeDamage(info);
        }

        /// <summary>Called by the projectiles the player fired.</summary>
        public void OnDamageDealt(float amount)
        {
            if (Stats.Lifesteal <= 0f || Health == null) return;
            Health.Heal(amount * Stats.Lifesteal);
        }

        /// <summary>Pushes the current stats into the health component.</summary>
        public void SyncStatsToHealth()
        {
            if (Health == null) return;

            float before = Health.MaxHealth;
            Health.MaxHealth = Stats.MaxHealth;
            Health.Armor = Stats.Armor;
            Health.Regen = Stats.Regen;
            Health.DodgeChance = Stats.DodgeChance;
            Health.HitRadius = Radius;

            if (Health.MaxHealth > before)
            {
                Health.Heal(Health.MaxHealth - before);
            }
            else
            {
                Health.Current = Mathf.Min(Health.Current, Health.MaxHealth);
            }

            Health.SetMaxShield(Stats.MaxShield);
            if (Stats.CurrentShield > 0f)
            {
                Health.AddShield(Stats.CurrentShield);
                Stats.CurrentShield = 0f;
            }
        }

        private void UpdateSorting()
        {
            Vector2 position = Position;
            if (_bodyRenderer != null)
            {
                _bodyRenderer.sortingOrder = GameWorld.DepthOrder(GameWorld.StandingOrderBase, position);
            }

            if (_shadowRenderer != null)
            {
                _shadowRenderer.sortingOrder = GameWorld.DepthOrder(GameWorld.GroundOrderBase, position);
            }
        }

        private void UpdateHealthBar()
        {
            if (HealthBar == null || Health == null) return;
            HealthBar.SetFill(Health.HealthFraction);
            HealthBar.gameObject.SetActive(Health.HealthFraction < 0.999f);
        }

        private void OnDamaged(DamageInfo info, float remaining)
        {
            if (Visual != null) Visual.PlaySquash(0.3f);
            if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.35f);
            if (DamageNumberManager.Instance != null)
            {
                DamageNumberManager.Instance.Show(transform.position + Vector3.up * 1.1f, info.Amount, false, true);
            }
            ProceduralAudio.Play(ProceduralAudio.Hurt, 0.5f);

            ReflectThorns(info);
        }

        /// <summary>Thornmail style damage reflection.</summary>
        private void ReflectThorns(DamageInfo info)
        {
            if (Stats.Thorns <= 0f || info.Source == null) return;

            EnemyController attacker = info.Source.GetComponent<EnemyController>();
            if (attacker == null || !attacker.IsAlive) return;

            attacker.TakeDamage(new DamageInfo(info.Amount * Stats.Thorns,
                (info.Source.position - transform.position).normalized, transform, gameObject));
        }

        private void OnHealthChanged(float current)
        {
            UpdateHealthBar();
        }

        private void OnDied(DamageInfo info)
        {
            if (_bodyRenderer != null)
            {
                _bodyRenderer.color = new Color(0.35f, 0.35f, 0.4f, 0.6f);
            }

            if (HealthBar != null) HealthBar.SetVisible(false);
            ProceduralAudio.Play(ProceduralAudio.GameOver, 0.6f);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndRun(false);
            }
        }

        private void ShowFloatingText(string message, Color color)
        {
            if (DamageNumberManager.Instance == null) return;

            GameObject go = new GameObject("FloatText");
            go.transform.position = transform.position + Vector3.up * 1.2f;
            TextMesh text = go.AddComponent<TextMesh>();
            text.text = message;
            text.fontSize = 56;
            text.characterSize = 0.09f;
            text.anchor = TextAnchor.LowerCenter;
            text.alignment = TextAlignment.Center;
            text.color = color;

            DamageNumber number = go.AddComponent<DamageNumber>();
            number.Begin(color, 1f);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
