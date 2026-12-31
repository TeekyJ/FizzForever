using System;
using FizzForever.Player;
using UnityEngine;

namespace FizzForever.Progression
{
    public enum UpgradeRarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    /// <summary>One of the upgrades the player can pick when levelling up.</summary>
    public class UpgradeDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public UpgradeRarity Rarity { get; }
        public int MaxStacks { get; }
        public Action<PlayerStats> Apply { get; }

        public UpgradeDefinition(string id, string name, string description, UpgradeRarity rarity, Action<PlayerStats> apply, int maxStacks = 5)
        {
            Id = id;
            Name = name;
            Description = description;
            Rarity = rarity;
            Apply = apply;
            MaxStacks = maxStacks;
        }

        /// <summary>Colour used for the card of this upgrade.</summary>
        public Color Color
        {
            get
            {
                switch (Rarity)
                {
                    case UpgradeRarity.Rare: return new Color(0.35f, 0.65f, 1f);
                    case UpgradeRarity.Epic: return new Color(0.72f, 0.45f, 1f);
                    case UpgradeRarity.Legendary: return new Color(1f, 0.78f, 0.25f);
                    default: return new Color(0.6f, 0.85f, 0.6f);
                }
            }
        }

        /// <summary>Weight used when rolling the level up cards.</summary>
        public float Weight
        {
            get
            {
                switch (Rarity)
                {
                    case UpgradeRarity.Rare: return 30f;
                    case UpgradeRarity.Epic: return 12f;
                    case UpgradeRarity.Legendary: return 4f;
                    default: return 60f;
                }
            }
        }
    }
}
