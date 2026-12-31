using System;
using System.Collections.Generic;
using FizzForever.Core;
using FizzForever.Player;
using UnityEngine;

namespace FizzForever.Progression
{
    /// <summary>One of the fighters that can be unlocked and played with.</summary>
    public class FighterDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string Rarity { get; }
        public string Description { get; }
        public int Cost { get; }
        public Color Color { get; }
        public Action<PlayerStats> Apply { get; }

        public FighterDefinition(string id, string name, string rarity, string description, int cost, Color color, Action<PlayerStats> apply)
        {
            Id = id;
            Name = name;
            Rarity = rarity;
            Description = description;
            Cost = cost;
            Color = color;
            Apply = apply;
        }
    }

    /// <summary>
    /// The long term layer of the game: permanent upgrades bought with coins
    /// earned in runs, and a collection of fighters to unlock.
    /// </summary>
    public static class MetaProgression
    {
        /// <summary>Ids of the permanent upgrade tracks, in display order.</summary>
        public static readonly string[] UpgradeIds = { "damage", "health", "speed", "fortune" };

        private static readonly Dictionary<string, string> _upgradeNames = new Dictionary<string, string>
        {
            { "damage", "Sharpened Spurs" },
            { "health", "Thick Hide" },
            { "speed", "Streamlined Fins" },
            { "fortune", "Streetwise" }
        };

        private static readonly Dictionary<string, string> _upgradeDescriptions = new Dictionary<string, string>
        {
            { "damage", "+8% damage" },
            { "health", "+14 max health" },
            { "speed", "+4% move speed" },
            { "fortune", "+12% coins earned" }
        };

        /// <summary>How many levels each upgrade track has.</summary>
        public const int MaxUpgradeLevel = 10;

        private static readonly List<FighterDefinition> _fighters = new List<FighterDefinition>
        {
            new FighterDefinition("fizz", "Fizz", "COMMON", "The original yordle. Balanced in every way.",
                0, new Color(0.36f, 0.78f, 0.98f), stats =>
                {
                    stats.MaxHealth = 140f;
                    stats.MoveSpeed = 6.4f;
                    stats.Damage = 14f;
                    stats.AttackSpeed = 1.15f;
                }),

            new FighterDefinition("vex", "Vex", "RARE", "Fast and fragile. Kites before it hits.",
                250, new Color(0.85f, 0.45f, 1f), stats =>
                {
                    stats.MaxHealth = 110f;
                    stats.MoveSpeed = 7.4f;
                    stats.Damage = 16f;
                    stats.AttackSpeed = 1.35f;
                }),

            new FighterDefinition("onyx", "Onyx", "EPIC", "A living wall. Slow but impossible to kill.",
                700, new Color(1f, 0.6f, 0.3f), stats =>
                {
                    stats.MaxHealth = 210f;
                    stats.MoveSpeed = 5.4f;
                    stats.Damage = 18f;
                    stats.AttackSpeed = 0.95f;
                    stats.Armor = 10f;
                }),

            new FighterDefinition("prism", "Prism", "LEGENDARY", "Refracts light and drains life from every hit.",
                1800, new Color(0.55f, 1f, 0.75f), stats =>
                {
                    stats.MaxHealth = 160f;
                    stats.MoveSpeed = 6.9f;
                    stats.Damage = 21f;
                    stats.AttackSpeed = 1.3f;
                    stats.Lifesteal = 0.08f;
                    stats.CritChance = 0.12f;
                })
        };

        /// <summary>All fighters of the collection.</summary>
        public static IReadOnlyList<FighterDefinition> Fighters => _fighters;

        /// <summary>Name of an upgrade track.</summary>
        public static string GetUpgradeName(string id)
        {
            return _upgradeNames.TryGetValue(id, out string name) ? name : id;
        }

        /// <summary>Description of an upgrade track.</summary>
        public static string GetUpgradeDescription(string id)
        {
            return _upgradeDescriptions.TryGetValue(id, out string description) ? description : string.Empty;
        }

        /// <summary>The level of an upgrade track.</summary>
        public static int GetLevel(SaveData data, string id)
        {
            if (data == null) return 0;

            int index = Array.IndexOf(UpgradeIds, id);
            if (index < 0) return 0;
            if (data.upgradeLevels.Count <= index) return 0;
            return Mathf.Clamp(data.upgradeLevels[index], 0, MaxUpgradeLevel);
        }

        /// <summary>How many coins the next level of a track costs.</summary>
        public static int GetCost(string id, int currentLevel)
        {
            return Mathf.RoundToInt(45f * Mathf.Pow(currentLevel + 1f, 1.45f));
        }

        /// <summary>Buys the next level of an upgrade track.</summary>
        public static bool BuyUpgrade(SaveData data, string id)
        {
            if (data == null) return false;

            int index = Array.IndexOf(UpgradeIds, id);
            if (index < 0) return false;

            int level = GetLevel(data, id);
            if (level >= MaxUpgradeLevel) return false;

            int cost = GetCost(id, level);
            if (data.coins < cost) return false;

            data.coins -= cost;
            while (data.upgradeLevels.Count <= index) data.upgradeLevels.Add(0);
            data.upgradeLevels[index] = level + 1;

            SaveSystem.Save();
            return true;
        }

        /// <summary>True when the fighter can be played.</summary>
        public static bool IsUnlocked(SaveData data, FighterDefinition fighter)
        {
            if (data == null || fighter == null) return false;
            if (fighter.Cost == 0) return true;
            return data.unlockedFighters.Contains(fighter.Id);
        }

        /// <summary>Unlocks a fighter and makes it the active one.</summary>
        public static bool UnlockFighter(SaveData data, FighterDefinition fighter)
        {
            if (data == null || fighter == null) return false;

            if (!data.unlockedFighters.Contains(fighter.Id))
            {
                if (data.coins < fighter.Cost) return false;
                data.coins -= fighter.Cost;
                data.unlockedFighters.Add(fighter.Id);
            }

            data.selectedFighter = fighter.Id;
            SaveSystem.Save();
            return true;
        }

        /// <summary>Picks an already unlocked fighter.</summary>
        public static bool SelectFighter(SaveData data, FighterDefinition fighter)
        {
            if (data == null || fighter == null) return false;
            if (!IsUnlocked(data, fighter)) return false;

            data.selectedFighter = fighter.Id;
            SaveSystem.Save();
            return true;
        }

        /// <summary>The fighter that is currently selected.</summary>
        public static FighterDefinition GetSelectedFighter(SaveData data)
        {
            if (data == null) return _fighters[0];

            for (int i = 0; i < _fighters.Count; i++)
            {
                if (_fighters[i].Id == data.selectedFighter) return _fighters[i];
            }

            return _fighters[0];
        }

        /// <summary>
        /// Applies the permanent upgrades and the selected fighter to the stats
        /// of a fresh run.
        /// </summary>
        public static void ApplyTo(SaveData data, PlayerStats stats)
        {
            if (stats == null) return;

            FighterDefinition fighter = GetSelectedFighter(data);
            fighter?.Apply?.Invoke(stats);

            int damage = GetLevel(data, "damage");
            int health = GetLevel(data, "health");
            int speed = GetLevel(data, "speed");

            if (damage > 0) stats.Damage *= 1f + damage * 0.08f;
            if (health > 0) stats.MaxHealth += health * 14f;
            if (speed > 0) stats.MoveSpeed *= 1f + speed * 0.04f;
        }

        /// <summary>Bonus multiplier for the coins earned in a run.</summary>
        public static float GetCoinMultiplier(SaveData data)
        {
            int fortune = GetLevel(data, "fortune");
            return 1f + fortune * 0.12f;
        }
    }
}
