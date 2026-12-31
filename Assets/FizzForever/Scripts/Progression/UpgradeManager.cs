using System.Collections.Generic;
using FizzForever.Player;
using UnityEngine;

namespace FizzForever.Progression
{
    /// <summary>
    /// Keeps track of the upgrades the player picked and rolls the three cards
    /// that are offered on every level up.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        private readonly Dictionary<string, int> _stacks = new Dictionary<string, int>();

        /// <summary>How often an upgrade was taken.</summary>
        public int GetStacks(UpgradeDefinition definition)
        {
            if (definition == null) return 0;
            return _stacks.TryGetValue(definition.Id, out int value) ? value : 0;
        }

        /// <summary>Rolls the cards that are shown on the level up screen.</summary>
        public List<UpgradeDefinition> RollChoices(int count)
        {
            List<UpgradeDefinition> pool = new List<UpgradeDefinition>();
            foreach (UpgradeDefinition definition in UpgradeLibrary.All)
            {
                if (GetStacks(definition) < definition.MaxStacks)
                {
                    pool.Add(definition);
                }
            }

            List<UpgradeDefinition> result = new List<UpgradeDefinition>();
            while (result.Count < count && pool.Count > 0)
            {
                float total = 0f;
                for (int i = 0; i < pool.Count; i++) total += pool[i].Weight;

                float roll = Random.value * total;
                int index = 0;
                for (int i = 0; i < pool.Count; i++)
                {
                    roll -= pool[i].Weight;
                    if (roll <= 0f)
                    {
                        index = i;
                        break;
                    }
                }

                result.Add(pool[index]);
                pool.RemoveAt(index);
            }

            return result;
        }

        /// <summary>Applies an upgrade to the player.</summary>
        public void Apply(UpgradeDefinition definition)
        {
            if (definition == null) return;

            _stacks.TryGetValue(definition.Id, out int stacks);
            _stacks[definition.Id] = stacks + 1;

            PlayerController player = PlayerController.Instance;
            if (player == null) return;

            definition.Apply?.Invoke(player.Stats);
            player.SyncStatsToHealth();

            if (player.Stats.CritChance > 1f) player.Stats.CritChance = 1f;
            if (player.Stats.DodgeChance > 0.85f) player.Stats.DodgeChance = 0.85f;
        }
    }
}
