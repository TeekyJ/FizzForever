using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// Every number that describes how strong the player currently is. Upgrades
    /// mutate this object, the rest of the game only ever reads from it.
    /// </summary>
    public class PlayerStats
    {
        public float MaxHealth = 140f;
        public float MoveSpeed = 6.4f;

        public float Damage = 14f;
        public float AttackSpeed = 1.15f;
        public int ProjectileCount = 1;
        public float AttackRange = 1.6f;
        public int Pierce;
        public float AttackKnockback = 2.5f;

        public float CritChance = 0.05f;
        public float CritMultiplier = 1.9f;

        public float Lifesteal;
        public float Armor;
        public float DodgeChance;
        public float Regen;
        public float KnockbackResist;

        /// <summary>Fraction of the damage you take that is reflected back.</summary>
        public float Thorns;

        public float PickupRadius = 2.6f;
        public float XPGain = 1f;
        public float GoldGain = 1f;

        public float Size = 1f;

        /// <summary>Chance that a hit chains lightning into a nearby enemy.</summary>
        public float ChainChance;
        public float ChainDamage = 0.55f;

        /// <summary>Chance that a hit sets the target on fire.</summary>
        public float BurnChance;
        public float BurnDamage = 4f;

        public float MaxShield;
        public float CurrentShield;

        /// <summary>Cooldown reduction in seconds, used by the special abilities.</summary>
        public float AbilityCooldownReduction;

        /// <summary>Returns the number of attacks per second, guarded against zero.</summary>
        public float AttacksPerSecond => Mathf.Max(0.05f, AttackSpeed);
    }
}
