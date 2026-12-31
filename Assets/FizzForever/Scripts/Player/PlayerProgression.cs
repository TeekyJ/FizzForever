using System;
using FizzForever.Core;
using FizzForever.Utils;
using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>Experience, levels and the level up curve.</summary>
    public class PlayerProgression : MonoBehaviour
    {
        public int Level { get; private set; } = 1;
        public float Experience { get; private set; }
        public float ExperienceToNext { get; private set; } = 8f;

        public event Action<int> LeveledUp;
        public event Action<float, float> ExperienceChanged;

        private PlayerController _controller;

        /// <summary>Fraction of the current level that is filled.</summary>
        public float ExperienceFraction => ExperienceToNext > 0f ? Mathf.Clamp01(Experience / ExperienceToNext) : 0f;

        public void Initialize(PlayerController controller)
        {
            _controller = controller;
            ExperienceToNext = CalculateRequirement(Level);
        }

        /// <summary>Adds experience and rolls over into as many levels as needed.</summary>
        public void AddExperience(float amount)
        {
            if (amount <= 0f) return;

            Experience += amount * (_controller != null ? _controller.Stats.XPGain : 1f);

            while (Experience >= ExperienceToNext)
            {
                Experience -= ExperienceToNext;
                Level++;
                ExperienceToNext = CalculateRequirement(Level);

                GameManager.Instance?.RegisterLevel(Level);
                LeveledUp?.Invoke(Level);
                ProceduralAudio.Play(ProceduralAudio.LevelUp, 0.55f);

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RequestLevelUp();
                }
            }

            ExperienceChanged?.Invoke(Experience, ExperienceToNext);
        }

        /// <summary>Experience needed to reach the next level.</summary>
        public static float CalculateRequirement(int level)
        {
            return Mathf.Round(8f * Mathf.Pow(1.17f, level - 1) + level * 2.2f);
        }
    }
}
