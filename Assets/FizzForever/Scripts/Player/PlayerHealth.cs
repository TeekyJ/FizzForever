using System;
using FizzForever.Combat;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>Player health with shields, dodge and hit reactions.</summary>
    public class PlayerHealth : Health
    {
        [Header("Defence")]
        public float DodgeChance;
        public float MaxShield;
        public float CurrentShield;

        [Header("Hit reaction")]
        public float InvulnerabilityAfterHit = 0.35f;

        public event Action<float> ShieldChanged;
        public event Action ShieldBroken;

        /// <summary>Sets the starting health of the player.</summary>
        public void Initialize(float maxHealth)
        {
            MaxHealth = Mathf.Max(1f, maxHealth);
            Current = MaxHealth;
        }

        /// <summary>Rolls a dodge, returning true when the hit is avoided.</summary>
        public bool TryDodge()
        {
            return DodgeChance > 0f && UnityEngine.Random.value < DodgeChance;
        }

        public override void TakeDamage(DamageInfo info)
        {
            if (IsDead) return;
            if (CurrentShield > 0f)
            {
                float absorbed = Mathf.Min(CurrentShield, info.Amount);
                CurrentShield -= absorbed;
                info.Amount -= absorbed;
                ShieldChanged?.Invoke(CurrentShield);

                if (CurrentShield <= 0f)
                {
                    CurrentShield = 0f;
                    ShieldBroken?.Invoke();
                }

                if (info.Amount <= 0f)
                {
                    Damaged?.Invoke(info, Current);
                    Changed?.Invoke(Current);
                    return;
                }
            }

            InvulnerabilityTime = Mathf.Max(InvulnerabilityTime, InvulnerabilityAfterHit);
            base.TakeDamage(info);
        }

        /// <summary>Grants shield points, refreshing the shield when it was broken.</summary>
        public void AddShield(float amount)
        {
            if (amount <= 0f) return;

            if (CurrentShield <= 0f)
            {
                CurrentShield = 0f;
            }

            CurrentShield = Mathf.Min(MaxShield, CurrentShield + amount);
            ShieldChanged?.Invoke(CurrentShield);
        }

        /// <summary>Sets the maximum shield and tops the current shield up.</summary>
        public void SetMaxShield(float value)
        {
            MaxShield = Mathf.Max(0f, value);
            CurrentShield = Mathf.Min(CurrentShield, MaxShield);
            ShieldChanged?.Invoke(CurrentShield);
        }
    }
}
