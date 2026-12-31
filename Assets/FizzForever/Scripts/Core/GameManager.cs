using System;
using System.Collections;
using UnityEngine;
using Keyboard = UnityEngine.InputSystem.Keyboard;

namespace FizzForever.Core
{
    /// <summary>
    /// Owns the run state, the run timer and every cross system event the rest
    /// of the game listens to (kills, level ups, announcements, ...).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Rules")]
        [Tooltip("Length of a full run in seconds. Survive this long to win.")]
        public float RunLength = 600f;

        [Tooltip("Seconds a kill streak stays alive before it resets.")]
        public float StreakWindow = 4f;

        public GameState State { get; private set; } = GameState.Booting;
        public float Elapsed { get; private set; }
        public int Kills { get; private set; }
        public int Level { get; private set; } = 1;
        public int Gold { get; private set; }
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        public float StreakTimer { get; private set; }
        public bool IsPlaying => State == GameState.Playing;

        public event Action<GameState> StateChanged;
        public event Action<int> KillRegistered;
        public event Action<int> LevelRegistered;
        public event Action<string> Announcement;
        public event Action<int> LevelUpRequested;
        public event Action<RunSummary> RunEnded;

        private int _pendingLevelUps;
        private float _slowMotionTimer;
        private float _slowMotionScale = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            float unscaled = Time.unscaledDeltaTime;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                TogglePause();
            }

            if (State == GameState.Playing)
            {
                Elapsed += Time.deltaTime;

                if (Streak > 0)
                {
                    StreakTimer -= unscaled;
                    if (StreakTimer <= 0f)
                    {
                        Streak = 0;
                    }
                }
            }

            if (_slowMotionTimer > 0f)
            {
                _slowMotionTimer -= unscaled;
                if (_slowMotionTimer <= 0f)
                {
                    _slowMotionScale = 1f;
                    ApplyTimeScale(State == GameState.Playing ? 1f : 0f);
                }
            }
        }

        /// <summary>True while the main menu is open, pauses are disabled then.</summary>
        public bool MenuOpen { get; set; }

        /// <summary>Pauses and resumes the run.</summary>
        public void TogglePause()
        {
            if (MenuOpen) return;

            if (State == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (State == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        // ------------------------------------------------------------------ //
        // State
        // ------------------------------------------------------------------ //

        public void SetState(GameState newState)
        {
            if (State == newState) return;
            State = newState;

            switch (newState)
            {
                case GameState.Playing:
                    ApplyTimeScale(1f);
                    break;
                case GameState.LevelUp:
                case GameState.Paused:
                    ApplyTimeScale(0f);
                    break;
                case GameState.GameOver:
                case GameState.Victory:
                    ApplyTimeScale(0f);
                    break;
            }

            StateChanged?.Invoke(newState);
        }

        private void ApplyTimeScale(float scale)
        {
            Time.timeScale = Mathf.Clamp(scale, 0f, 10f);
        }

        /// <summary>Brief slow motion, used for boss spawns and heavy hits.</summary>
        public void SlowMotion(float scale, float duration)
        {
            _slowMotionScale = Mathf.Clamp(scale, 0.05f, 1f);
            _slowMotionTimer = Mathf.Max(0.01f, duration);
            ApplyTimeScale(_slowMotionScale);
        }

        // ------------------------------------------------------------------ //
        // Run progress
        // ------------------------------------------------------------------ //

        public void RegisterKill(int gold, bool isBoss)
        {
            Kills++;
            Gold += Mathf.Max(1, gold);

            Streak++;
            StreakTimer = StreakWindow;
            if (Streak > BestStreak) BestStreak = Streak;

            KillRegistered?.Invoke(Kills);

            string callout = GetKillCallout(Streak);
            if (!string.IsNullOrEmpty(callout))
            {
                Announcement?.Invoke(callout);
            }
        }

        /// <summary>League style kill announcements.</summary>
        private static string GetKillCallout(int streak)
        {
            switch (streak)
            {
                case 1: return "FIRST BLOOD!";
                case 2: return "DOUBLE KILL!";
                case 3: return "TRIPLE KILL!";
                case 4: return "QUADRA KILL!";
                case 5: return "PENTA KILL!";
            }

            if (streak >= 30) return "LEGENDARY!";
            if (streak >= 25) return "GODLIKE!";
            if (streak >= 20) return "DOMINATING!";
            if (streak >= 15) return "UNSTOPPABLE!";
            if (streak >= 10) return "RAMPAGE!";
            if (streak >= 6) return "KILLING SPREE!";
            return null;
        }

        public void RegisterLevel(int newLevel)
        {
            Level = newLevel;
            LevelRegistered?.Invoke(newLevel);
        }

        /// <summary>Adds gold to the run total.</summary>
        public void AddGold(int amount)
        {
            if (amount <= 0) return;
            Gold += amount;
        }

        /// <summary>Called by the player when it gains enough experience.</summary>
        public void RequestLevelUp()
        {
            _pendingLevelUps++;
            LevelUpRequested?.Invoke(_pendingLevelUps);
        }

        /// <summary>Called by the level up screen once an upgrade was picked.</summary>
        public void ResolveLevelUp(Progression.UpgradeDefinition upgrade)
        {
            _pendingLevelUps = Mathf.Max(0, _pendingLevelUps - 1);

            if (upgrade != null && Player.PlayerController.Instance != null)
            {
                Player.PlayerController.Instance.Upgrades.Apply(upgrade);
            }

            if (_pendingLevelUps > 0)
            {
                LevelUpRequested?.Invoke(_pendingLevelUps);
            }
            else
            {
                SetState(GameState.Playing);
            }
        }

        /// <summary>Ends the run, pays out the coins and shows the result screen.</summary>
        public void EndRun(bool victory)
        {
            if (State == GameState.GameOver || State == GameState.Victory) return;

            SetState(victory ? GameState.Victory : GameState.GameOver);

            int coins = CalculateCoins(victory);
            SaveProgress(coins, victory);

            RunSummary summary = new RunSummary
            {
                Time = Elapsed,
                Kills = Kills,
                Level = Level,
                Gold = Gold,
                BestStreak = BestStreak,
                Coins = coins,
                Victory = victory
            };

            RunEnded?.Invoke(summary);
        }

        /// <summary>The coins a finished run is worth.</summary>
        public int CalculateCoins(bool victory)
        {
            int coins = Kills * 2 + Level * 4 + Mathf.FloorToInt(Elapsed * 0.4f);
            if (victory) coins += 250;
            return Mathf.RoundToInt(coins * Progression.MetaProgression.GetCoinMultiplier(SaveSystem.Data));
        }

        /// <summary>Stores the result of the run in the save file.</summary>
        private void SaveProgress(int coins, bool victory)
        {
            SaveData data = SaveSystem.Data;

            data.coins += coins;
            data.totalRuns++;
            data.totalKills += Kills;

            if (Elapsed > data.bestTime) data.bestTime = Elapsed;
            if (Level > data.bestLevel) data.bestLevel = Level;
            if (BestStreak > data.bestStreak) data.bestStreak = BestStreak;

            SaveSystem.Save();
        }

        /// <summary>Clears every stat so a new run can start from scratch.</summary>
        public void ResetRun()
        {
            Elapsed = 0f;
            Kills = 0;
            Level = 1;
            Gold = 0;
            Streak = 0;
            BestStreak = 0;
            StreakTimer = 0f;
            _pendingLevelUps = 0;
            _slowMotionTimer = 0f;
            _slowMotionScale = 1f;
            ApplyTimeScale(1f);
        }

        public void Announce(string message)
        {
            Announcement?.Invoke(message);
        }

        /// <summary>Restarts the whole run.</summary>
        public void Restart()
        {
            Time.timeScale = 1f;
            if (GameBootstrap.Instance != null)
            {
                GameBootstrap.Instance.Restart();
            }
        }
    }
}
