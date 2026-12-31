using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Progression;
using FizzForever.UI;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// Moves the player around the arena, applies knockback and reacts to
    /// incoming damage.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        public PlayerStats Stats { get; private set; } = new PlayerStats();
        public PlayerInput Input { get; private set; }
        public PlayerHealth Health { get; private set; }
        public PlayerProgression Progression { get; private set; }
        public PlayerCombat Combat { get; private set; }
        public UpgradeManager Upgrades { get; private set; }
        public PlayerVisual Visual { get; private set; }
        public WorldHealthBar HealthBar { get; private set; }

        public Vector2 Velocity { get; private set; }
        public float Radius => 0.45f * Stats.Size;
        public bool IsAlive => Health != null && Health.IsAlive;

        private Vector2 _knockback;
        private SpriteRenderer _shadowRenderer;

        public void Initialize(PlayerInput input, PlayerHealth health, PlayerProgression progression, PlayerCombat combat, UpgradeManager upgrades)
        {
            Instance = this;

            Input = input;
            Health = health;
            Progression = progression;
            Combat = combat;
            Upgrades = upgrades;

            combat.Initialize(this);
            BuildVisuals();

            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
            Health.Changed += OnHealthChanged;

            SyncStatsToHealth();
        }

        private void BuildVisuals()
        {
            Visual = PlayerVisual.Create(transform, SpriteFactory.Fish, 0.55f);
            Visual.Renderer.color = Color.white;

            GameObject shadow = new GameObject("Shadow");
            shadow.transform.SetParent(transform, false);
            shadow.transform.localPosition = new Vector3(0f, 0.06f, 0.2f);
            shadow.transform.localScale = new Vector3(1.15f, 0.7f, 1f);
            _shadowRenderer = shadow.AddComponent<SpriteRenderer>();
            _shadowRenderer.sprite = SpriteFactory.Shadow;
            _shadowRenderer.color = new Color(0f, 0f, 0f, 0.4f);
            _shadowRenderer.sortingOrder = 1;

            HealthBar = WorldHealthBar.Create(transform, 1.1f, 0.16f, new Color(0.08f, 0.05f, 0.07f, 0.85f), new Color(0.35f, 0.9f, 0.4f), 1.25f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            bool canMove = GameManager.Instance == null || GameManager.Instance.IsPlaying;

            Vector2 direction = canMove && Input != null ? Input.MoveVector : Vector2.zero;
            Vector2 movement = direction * Stats.MoveSpeed;

            _knockback = Vector2.Lerp(_knockback, Vector2.zero, Mathf.Clamp01(dt * 7f));

            Vector2 position = (Vector2)transform.position + (movement + _knockback) * dt;

            if (Arena.Instance != null)
            {
                position = (Vector2)Arena.Instance.ClampToBounds(position, Radius);
                position = (Vector2)Arena.Instance.PushOutOfObstacles(position, Radius);
            }

            transform.position = new Vector3(position.x, position.y, transform.position.z);
            Velocity = movement;

            if (Visual != null && direction.sqrMagnitude > 0.0001f)
            {
                Visual.SetFacing(direction.x);
            }

            UpdateSorting();
            UpdateHealthBar();
        }

        private void UpdateSorting()
        {
            int order = 100 + Mathf.RoundToInt(-transform.position.y * 4f);
            if (Visual != null && Visual.Renderer != null)
            {
                Visual.Renderer.sortingOrder = order;
            }
        }

        private void UpdateHealthBar()
        {
            if (HealthBar == null || Health == null) return;
            HealthBar.SetFill(Health.HealthFraction);
            HealthBar.gameObject.SetActive(Health.HealthFraction < 0.999f);
        }

        /// <summary>Applies a knockback to the player.</summary>
        public void ApplyKnockback(Vector2 direction, float force)
        {
            float resist = Mathf.Clamp01(Stats.KnockbackResist);
            _knockback += direction.normalized * force * (1f - resist);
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

            Enemies.EnemyController attacker = info.Source.GetComponent<Enemies.EnemyController>();
            if (attacker == null || !attacker.IsAlive) return;

            attacker.TakeDamage(new DamageInfo(info.Amount * Stats.Thorns, (info.Source.position - transform.position).normalized, transform, gameObject));
        }

        private void OnHealthChanged(float current)
        {
            UpdateHealthBar();
        }

        private void OnDied(DamageInfo info)
        {
            if (Visual != null && Visual.Renderer != null)
            {
                Visual.Renderer.color = new Color(0.35f, 0.35f, 0.4f, 0.6f);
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
