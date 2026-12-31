using System;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>
    /// Base health component shared by the player and every enemy.
    /// Handles armour, invulnerability windows, healing and death.
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        public float MaxHealth = 100f;
        public float Armor;
        public float HitRadius = 0.5f;

        [Header("Invulnerability")]
        [Tooltip("Seconds the entity ignores incoming damage after being hit.")]
        public float InvulnerabilityTime;

        [Header("Regeneration")]
        [Tooltip("Health restored per second.")]
        public float Regen;

        public float Current { get; set; }
        public bool IsDead { get; protected set; }
        public float HealthFraction => MaxHealth > 0f ? Mathf.Clamp01(Current / MaxHealth) : 0f;

        public Transform Transform => transform;
        public float Radius => HitRadius;

        public event Action<DamageInfo, float> Damaged;
        public event Action<float> Healed;
        public event Action<DamageInfo> Died;
        public event Action<float> Changed;

        /// <summary>Raises the damaged event, only the declaring type may do that.</summary>
        protected void RaiseDamaged(DamageInfo info, float remaining)
        {
            Damaged?.Invoke(info, remaining);
        }

        /// <summary>Raises the changed event, only the declaring type may do that.</summary>
        protected void RaiseChanged(float current)
        {
            Changed?.Invoke(current);
        }

        private float _invulnerableUntil;
        private float _regenAccumulator;

        protected virtual void Awake()
        {
            Current = MaxHealth;
        }

        protected virtual void Update()
        {
            if (IsDead) return;

            if (Regen > 0f && Current < MaxHealth)
            {
                _regenAccumulator += Regen * Time.deltaTime;
                if (_regenAccumulator >= 1f)
                {
                    float amount = Mathf.Floor(_regenAccumulator);
                    _regenAccumulator -= amount;
                    Heal(amount);
                }
            }
        }

        public virtual bool IsAlive => !IsDead;

        public virtual void TakeDamage(DamageInfo info)
        {
            if (IsDead) return;
            if (Time.time < _invulnerableUntil) return;

            float amount = info.Amount;
            if (info.Type == DamageType.Physical && Armor > 0f)
            {
                amount = Mathf.Max(amount * 0.15f, amount - Armor);
            }
            else if (info.Type == DamageType.Magical && Armor > 0f)
            {
                amount = Mathf.Max(amount * 0.25f, amount - Armor * 0.5f);
            }

            amount = Mathf.Max(1f, amount);
            Current = Mathf.Max(0f, Current - amount);
            _invulnerableUntil = Time.time + InvulnerabilityTime;

            RaiseDamaged(info, Current);
            RaiseChanged(Current);

            if (Current <= 0f)
            {
                IsDead = true;
                Died?.Invoke(info);
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            float before = Current;
            Current = Mathf.Min(MaxHealth, Current + amount);
            if (Current <= before) return;

            Healed?.Invoke(Current - before);
            RaiseChanged(Current);
        }

        /// <summary>Changes the maximum health, optionally healing the difference.</summary>
        public void SetMaxHealth(float value, bool healToFull)
        {
            MaxHealth = Mathf.Max(1f, value);
            if (healToFull)
            {
                Current = MaxHealth;
            }
            else
            {
                Current = Mathf.Min(Current, MaxHealth);
            }

            RaiseChanged(Current);
        }

        /// <summary>Removes health without any of the hit reactions (used by dots).</summary>
        public void ApplyDirectDamage(float amount, Vector2 direction)
        {
            if (IsDead) return;
            Current = Mathf.Max(0f, Current - amount);
            RaiseChanged(Current);
            if (Current <= 0f)
            {
                IsDead = true;
                Died?.Invoke(new DamageInfo(amount, direction));
            }
        }

        protected void TriggerInvulnerability(float duration)
        {
            _invulnerableUntil = Time.time + duration;
        }
    }
}
