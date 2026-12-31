using System.Collections.Generic;
using FizzForever.Player;
using UnityEngine;

namespace FizzForever.Progression
{
    /// <summary>
    /// Every upgrade the player can pick, inspired by League of Legends items
    /// and by the Fizz kit.
    /// </summary>
    public static class UpgradeLibrary
    {
        private static readonly List<UpgradeDefinition> _upgrades = new List<UpgradeDefinition>();

        /// <summary>All available upgrades.</summary>
        public static IReadOnlyList<UpgradeDefinition> All => _upgrades;

        static UpgradeLibrary()
        {
            Build();
        }

        private static void Build()
        {
            // --- Common -----------------------------------------------------
            Add(new UpgradeDefinition(
                "fishbones", "Fishbones", "+3 attack damage", UpgradeRarity.Common,
                s => s.Damage += 3f, 12));

            Add(new UpgradeDefinition(
                "boots", "Boots of Swiftness", "+8% move speed", UpgradeRarity.Common,
                s => s.MoveSpeed *= 1.08f, 6));

            Add(new UpgradeDefinition(
                "ruby", "Ruby Crystal", "+25 max health", UpgradeRarity.Common,
                s => s.MaxHealth += 25f, 12));

            Add(new UpgradeDefinition(
                "haste", "Refillable Haste", "+10% attack speed", UpgradeRarity.Common,
                s => s.AttackSpeed *= 1.1f, 8));

            Add(new UpgradeDefinition(
                "amplifying", "Amplifying Tome", "+15% damage", UpgradeRarity.Common,
                s => s.Damage *= 1.15f, 10));

            Add(new UpgradeDefinition(
                "sweeping", "Sweeping Lens", "+20% experience gained", UpgradeRarity.Common,
                s => s.XPGain *= 1.2f, 5));

            // --- Rare -------------------------------------------------------
            Add(new UpgradeDefinition(
                "shiv", "Statikk Shiv", "+12% attack speed, 10% chance to chain lightning", UpgradeRarity.Rare,
                s =>
                {
                    s.AttackSpeed *= 1.12f;
                    s.ChainChance += 0.1f;
                }, 5));

            Add(new UpgradeDefinition(
                "hurricane", "Runaan's Hurricane", "+1 projectile", UpgradeRarity.Rare,
                s => s.ProjectileCount += 1, 4));

            Add(new UpgradeDefinition(
                "bork", "Blade of the Ruined King", "+18% attack speed, heal for 4% of damage dealt", UpgradeRarity.Rare,
                s =>
                {
                    s.AttackSpeed *= 1.18f;
                    s.Lifesteal += 0.04f;
                }, 4));

            Add(new UpgradeDefinition(
                "kraken", "Kraken Slayer", "+25% damage", UpgradeRarity.Rare,
                s => s.Damage *= 1.25f, 6));

            Add(new UpgradeDefinition(
                "nashor", "Nashor's Tooth", "+20% attack speed", UpgradeRarity.Rare,
                s => s.AttackSpeed *= 1.2f, 5));

            Add(new UpgradeDefinition(
                "sunfire", "Sunfire Aegis", "hits set the target on fire", UpgradeRarity.Rare,
                s => s.BurnChance += 0.3f, 5));

            Add(new UpgradeDefinition(
                "thornmail", "Thornmail", "+8 armour, reflect 20% of the damage you take", UpgradeRarity.Rare,
                s =>
                {
                    s.Armor += 8f;
                    s.Thorns += 0.2f;
                }, 4));

            Add(new UpgradeDefinition(
                "zhonya", "Zhonya's Hourglass", "+45 shield", UpgradeRarity.Rare,
                s => s.MaxShield += 45f, 6));

            Add(new UpgradeDefinition(
                "warmog", "Warmog's Armor", "+6 health regenerated per second", UpgradeRarity.Rare,
                s => s.Regen += 6f, 6));

            Add(new UpgradeDefinition(
                "dmp", "Dead Man's Plate", "+12% move speed, +10% max health", UpgradeRarity.Rare,
                s =>
                {
                    s.MoveSpeed *= 1.12f;
                    s.MaxHealth *= 1.1f;
                }, 4));

            Add(new UpgradeDefinition(
                "tide", "Master of the Tide", "abilities recover 15% faster", UpgradeRarity.Rare,
                s => s.AbilityCooldownReduction += 0.15f, 5));

            Add(new UpgradeDefinition(
                "banshee", "Banshee's Veil", "+12% chance to dodge attacks", UpgradeRarity.Rare,
                s => s.DodgeChance = Mathf.Min(0.6f, s.DodgeChance + 0.12f), 4));

            Add(new UpgradeDefinition(
                "range", "Harpoon Hook", "+0.45 melee reach", UpgradeRarity.Rare,
                s => s.AttackRange += 0.45f, 5));

            // --- Epic -------------------------------------------------------
            Add(new UpgradeDefinition(
                "rageblade", "Guinsoo's Rageblade", "+25% attack speed, +12% damage", UpgradeRarity.Epic,
                s =>
                {
                    s.AttackSpeed *= 1.25f;
                    s.Damage *= 1.12f;
                }, 4));

            Add(new UpgradeDefinition(
                "phantom", "Phantom Dancer", "+15% dodge, +10% move speed", UpgradeRarity.Epic,
                s =>
                {
                    s.DodgeChance = Mathf.Min(0.65f, s.DodgeChance + 0.15f);
                    s.MoveSpeed *= 1.1f;
                }, 3));

            Add(new UpgradeDefinition(
                "gunblade", "Hextech Gunblade", "+12% of damage dealt is healed back", UpgradeRarity.Epic,
                s => s.Lifesteal += 0.12f, 3));

            Add(new UpgradeDefinition(
                "ghostblade", "Youmuu's Ghostblade", "+25% critical strike chance", UpgradeRarity.Epic,
                s => s.CritChance = Mathf.Min(0.9f, s.CritChance + 0.25f), 3));

            Add(new UpgradeDefinition(
                "infinity", "Infinity Edge", "+40% critical strike damage", UpgradeRarity.Epic,
                s => s.CritMultiplier += 0.4f, 4));

            Add(new UpgradeDefinition(
                "manamune", "Manamune", "+12% damage, +10% attack speed", UpgradeRarity.Epic,
                s =>
                {
                    s.Damage *= 1.12f;
                    s.AttackSpeed *= 1.1f;
                }, 4));

            Add(new UpgradeDefinition(
                "liandry", "Liandry's Torment", "hits burn the target for 30% of your damage", UpgradeRarity.Epic,
                s =>
                {
                    s.BurnChance += 0.5f;
                    s.BurnDamage += 6f;
                }, 3));

            Add(new UpgradeDefinition(
                "magnet", "Rabadon's Deathcap", "+30% damage, +20% max health", UpgradeRarity.Epic,
                s =>
                {
                    s.Damage *= 1.3f;
                    s.MaxHealth *= 1.2f;
                }, 3));

            // --- Legendary --------------------------------------------------
            Add(new UpgradeDefinition(
                "chum", "Chum the Waters", "+1 projectile, projectiles pierce 2 extra enemies", UpgradeRarity.Legendary,
                s =>
                {
                    s.ProjectileCount += 1;
                    s.Pierce += 2;
                }, 2));

            Add(new UpgradeDefinition(
                "playful", "Fizz's Playful", "+25% move speed, +1 projectile", UpgradeRarity.Legendary,
                s =>
                {
                    s.MoveSpeed *= 1.25f;
                    s.ProjectileCount += 1;
                }, 2));

            Add(new UpgradeDefinition(
                "trickster", "Fizz's Trickster", "+30% attack speed, +25% damage", UpgradeRarity.Legendary,
                s =>
                {
                    s.AttackSpeed *= 1.3f;
                    s.Damage *= 1.25f;
                }, 2));

            Add(new UpgradeDefinition(
                "flash", "Flash", "+20% move speed, +1 projectile, +15% attack speed", UpgradeRarity.Legendary,
                s =>
                {
                    s.MoveSpeed *= 1.2f;
                    s.ProjectileCount += 1;
                    s.AttackSpeed *= 1.15f;
                }, 2));

            Add(new UpgradeDefinition(
                "infinity_edge", "Lord Fizz's Ultima", "+35% damage and every hit chains lightning", UpgradeRarity.Legendary,
                s =>
                {
                    s.Damage *= 1.35f;
                    s.ChainChance += 0.5f;
                    s.ChainDamage += 0.2f;
                }, 1));
        }

        private static void Add(UpgradeDefinition definition)
        {
            _upgrades.Add(definition);
        }
    }
}
