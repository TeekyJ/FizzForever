using System.Collections.Generic;
using FizzForever.Core;
using FizzForever.Player;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Enemies
{
    /// <summary>
    /// Decides what shows up and when. The pressure ramps up with the run timer
    /// and bosses arrive on fixed milestones.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public static EnemySpawner Instance { get; private set; }

        [Header("Spawning")]
        public float FirstDelay = 2.5f;
        public float BaseInterval = 1.5f;
        public float MinInterval = 0.32f;
        public int BaseCount = 3;
        public int MaxCount = 26;
        public int MaxAlive = 140;

        [Header("Milestones")]
        public float WaveInterval = 45f;
        public float FinalBossTime = 480f;

        public Transform EnemyRoot { get; private set; }

        private readonly float[] _bossTimes = { 120f, 240f, 360f };
        private int _bossIndex;
        private bool _finalBossSpawned;
        private bool _finalBossAlive;
        private float _timer;
        private float _nextWaveTime = 40f;
        private int _waveNumber;

        private void Awake()
        {
            Instance = this;

            GameObject root = new GameObject("Enemies");
            root.transform.SetParent(transform, false);
            EnemyRoot = root.transform;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Prepares the spawner for a new run.</summary>
        public void Configure(Core.GameBootstrap bootstrap)
        {
            _timer = FirstDelay;
            _bossIndex = 0;
            _finalBossSpawned = false;
            _finalBossAlive = false;
            _waveNumber = 0;
            _nextWaveTime = WaveInterval;
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

            float elapsed = GameManager.Instance.Elapsed;
            float difficulty = elapsed / 60f;

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                SpawnWave(difficulty);
                _timer = ComputeInterval(difficulty);
            }

            if (elapsed >= _nextWaveTime)
            {
                _nextWaveTime += WaveInterval;
                _waveNumber++;
                GameManager.Instance.Announce("WAVE " + _waveNumber + " INCOMING");
                ProceduralAudio.Play(ProceduralAudio.Boss, 0.25f);
            }

            if (_bossIndex < _bossTimes.Length && elapsed >= _bossTimes[_bossIndex])
            {
                _bossIndex++;
                SpawnBoss(difficulty, false);
            }

            if (!_finalBossSpawned && elapsed >= FinalBossTime)
            {
                _finalBossSpawned = true;
                SpawnBoss(difficulty, true);
            }
        }

        private float ComputeInterval(float difficulty)
        {
            float interval = BaseInterval - difficulty * 0.12f;
            return Mathf.Max(MinInterval, interval);
        }

        private void SpawnWave(float difficulty)
        {
            if (EnemyRegistry.Count >= MaxAlive) return;

            int count = Mathf.Clamp(Mathf.RoundToInt(BaseCount + difficulty * 2.4f), 1, MaxCount);
            for (int i = 0; i < count; i++)
            {
                EnemyKind kind = PickKind(difficulty);
                CreateEnemy(kind, difficulty);
            }
        }

        private EnemyKind PickKind(float difficulty)
        {
            float roll = Random.value;

            if (difficulty >= 3f && roll < 0.14f) return EnemyKind.Caster;
            if (difficulty >= 1.5f && roll < 0.32f) return EnemyKind.Brute;
            if (roll < 0.58f) return EnemyKind.Runner;
            return EnemyKind.Grunt;
        }

        private EnemyController CreateEnemy(EnemyKind kind, float difficulty)
        {
            Vector2 position = FindSpawnPoint();
            EnemyController enemy = EnemyController.Create(kind, position, difficulty, EnemyRoot);
            return enemy;
        }

        private void SpawnBoss(float difficulty, bool finalBoss)
        {
            if (EnemyRegistry.Count >= MaxAlive) return;

            Vector2 position = FindSpawnPoint(10f);
            EnemyController boss = EnemyController.Create(EnemyKind.Boss, position, difficulty, EnemyRoot);

            if (finalBoss)
            {
                _finalBossAlive = true;
                GameManager.Instance.Announce("THE VOID BARON AWAKENS!");
            }
            else
            {
                GameManager.Instance.Announce("A BARON APPROACHES!");
            }

            GameManager.Instance.SlowMotion(0.35f, 1.4f);
            if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.8f);
            ProceduralAudio.Play(ProceduralAudio.Boss, 0.7f);
            ParticleBurst.Spawn(boss.transform.position, new Color(1f, 0.6f, 0.2f), 40, 10f, 0.5f);
        }

        /// <summary>Time left until the next boss arrives, used by the hud.</summary>
        public string GetBossCountdown(float elapsed)
        {
            if (_finalBossSpawned) return null;

            if (_bossIndex < _bossTimes.Length)
            {
                float remaining = _bossTimes[_bossIndex] - elapsed;
                if (remaining > 0f && remaining < 60f)
                {
                    return "BARON IN " + FormatTime(remaining);
                }
            }

            float finalRemaining = FinalBossTime - elapsed;
            if (finalRemaining > 0f && finalRemaining < 90f)
            {
                return "FINAL BARON IN " + FormatTime(finalRemaining);
            }

            return null;
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = total / 60;
            int rest = total % 60;
            return minutes.ToString("00") + ":" + rest.ToString("00");
        }

        /// <summary>Called by a boss that just died.</summary>
        public void OnBossDefeated(EnemyController boss)
        {
            if (_finalBossAlive)
            {
                _finalBossAlive = false;
                GameManager.Instance.Announce("THE BARON FALLS!");
                GameManager.Instance.EndRun(true);
            }
        }

        private Vector2 FindSpawnPoint(float radiusOverride = 0f)
        {
            PlayerController player = PlayerController.Instance;
            Vector2 center = player != null ? (Vector2)player.transform.position : Vector2.zero;

            float radius = radiusOverride;
            if (radius <= 0f)
            {
                radius = CameraRig.Instance != null ? CameraRig.Instance.ViewRadius + Random.Range(1.5f, 4f) : 16f;
            }

            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            if (Arena.Instance != null)
            {
                Vector3 clamped = Arena.Instance.ClampToBounds(point, 1f);
                point = new Vector2(clamped.x, clamped.y);
            }

            return point;
        }
    }
}
