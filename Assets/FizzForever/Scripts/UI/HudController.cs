using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>The heads up display: health, experience, timer, kills and gold.</summary>
    public class HudController : MonoBehaviour
    {
        private Text _timerText;
        private Text _levelText;
        private Text _killsText;
        private Text _goldText;
        private Text _threatText;
        private Text _bossNameText;
        private Image _healthFill;
        private Image _experienceFill;
        private Image _shieldFill;
        private Image _bossFill;
        private RectTransform _bossBar;
        private Text _hintText;
        private Text _pauseText;
        private RectTransform _pauseRoot;

        private float _hintTimer = 6f;

        /// <summary>Builds the interface.</summary>
        public void Initialize(Core.GameBootstrap bootstrap)
        {
            RectTransform root = (RectTransform)transform;

            // --- Level badge ------------------------------------------------
            Image badge = UIFactory.CreateImage(root, "LevelBadge", Utils.SpriteFactory.Circle, new Color(0.1f, 0.16f, 0.26f, 0.92f));
            UIFactory.Place((RectTransform)badge.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -26f), new Vector2(84f, 84f));

            _levelText = UIFactory.CreateText(badge.transform, "LevelText", "1", 42, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.35f));
            UIFactory.Stretch((RectTransform)_levelText.transform);
            UIFactory.AddOutline(_levelText, 2f);

            // --- Health, shield and experience -----------------------------
            Image healthBack = UIFactory.CreateImage(root, "HealthBack", Utils.SpriteFactory.Rounded, new Color(0.08f, 0.05f, 0.07f, 0.85f));
            UIFactory.Place((RectTransform)healthBack.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(132f, -30f), new Vector2(420f, 42f));

            _healthFill = UIFactory.CreateImage(healthBack.transform, "HealthFill", Utils.SpriteFactory.Rounded, new Color(0.35f, 0.88f, 0.42f));
            UIFactory.Stretch((RectTransform)_healthFill.transform, 3f);
            _healthFill.type = Image.Type.Filled;
            _healthFill.fillMethod = Image.FillMethod.Horizontal;
            _healthFill.fillOrigin = 0;

            _shieldFill = UIFactory.CreateImage(healthBack.transform, "ShieldFill", Utils.SpriteFactory.Rounded, new Color(0.45f, 0.75f, 1f, 0.9f));
            UIFactory.Stretch((RectTransform)_shieldFill.transform, 3f);
            _shieldFill.type = Image.Type.Filled;
            _shieldFill.fillMethod = Image.FillMethod.Horizontal;
            _shieldFill.fillOrigin = 0;
            _shieldFill.fillAmount = 0f;

            Image experienceBack = UIFactory.CreateImage(root, "ExperienceBack", Utils.SpriteFactory.Rounded, new Color(0.05f, 0.08f, 0.05f, 0.85f));
            UIFactory.Place((RectTransform)experienceBack.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(132f, -80f), new Vector2(420f, 18f));

            _experienceFill = UIFactory.CreateImage(experienceBack.transform, "ExperienceFill", Utils.SpriteFactory.Rounded, new Color(0.45f, 0.95f, 0.55f));
            UIFactory.Stretch((RectTransform)_experienceFill.transform, 2f);
            _experienceFill.type = Image.Type.Filled;
            _experienceFill.fillMethod = Image.FillMethod.Horizontal;
            _experienceFill.fillOrigin = 0;

            // --- Timer ------------------------------------------------------
            _timerText = UIFactory.CreateText(root, "Timer", "00:00", 58, TextAnchor.UpperCenter, Color.white);
            UIFactory.Place((RectTransform)_timerText.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(460f, 70f));
            UIFactory.AddOutline(_timerText, 2f);

            _threatText = UIFactory.CreateText(root, "Threat", "", 26, TextAnchor.UpperCenter, new Color(1f, 0.75f, 0.45f));
            UIFactory.Place((RectTransform)_threatText.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(700f, 34f));

            // --- Boss bar ---------------------------------------------------
            _bossBar = UIFactory.CreateRect("BossBar", root);
            UIFactory.Place(_bossBar, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -128f), new Vector2(920f, 40f));

            Image bossBack = UIFactory.CreateImage(_bossBar, "Background", Utils.SpriteFactory.Rounded, new Color(0.08f, 0.04f, 0.04f, 0.9f));
            UIFactory.Stretch((RectTransform)bossBack.transform);

            _bossFill = UIFactory.CreateImage(bossBack.transform, "Fill", Utils.SpriteFactory.Rounded, new Color(0.95f, 0.35f, 0.25f));
            UIFactory.Stretch((RectTransform)_bossFill.transform, 3f);
            _bossFill.type = Image.Type.Filled;
            _bossFill.fillMethod = Image.FillMethod.Horizontal;
            _bossFill.fillOrigin = 0;

            _bossNameText = UIFactory.CreateText(_bossBar, "Name", "", 22, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.75f));
            UIFactory.Stretch((RectTransform)_bossNameText.transform);
            UIFactory.AddOutline(_bossNameText, 2f);

            _bossBar.gameObject.SetActive(false);

            // --- Kills and gold ---------------------------------------------
            _killsText = UIFactory.CreateText(root, "Kills", "0 KILLS", 38, TextAnchor.UpperRight, Color.white);
            UIFactory.Place((RectTransform)_killsText.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -24f), new Vector2(320f, 48f));
            UIFactory.AddOutline(_killsText, 2f);

            _goldText = UIFactory.CreateText(root, "Gold", "0 GOLD", 28, TextAnchor.UpperRight, new Color(1f, 0.82f, 0.35f));
            UIFactory.Place((RectTransform)_goldText.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -74f), new Vector2(320f, 36f));
            UIFactory.AddOutline(_goldText, 2f);

            // --- Hint --------------------------------------------------------
            _hintText = UIFactory.CreateText(root, "Hint", "WASD or drag to move  -  the fish attacks on its own", 24, TextAnchor.LowerCenter, new Color(1f, 1f, 1f, 0.65f));
            UIFactory.Place((RectTransform)_hintText.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(900f, 34f));
            UIFactory.AddOutline(_hintText, 1f);

            // --- Pause overlay -------------------------------------------------
            _pauseRoot = UIFactory.CreateRect("PauseOverlay", root);
            UIFactory.Stretch(_pauseRoot);

            _pauseText = UIFactory.CreateText(_pauseRoot, "Paused", "PAUSED", 82, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.5f));
            UIFactory.Place((RectTransform)_pauseText.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(800f, 110f));
            UIFactory.AddOutline(_pauseText, 3f);

            Text pauseHint = UIFactory.CreateText(_pauseRoot, "PauseHint", "press ESC to resume", 26, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.7f));
            UIFactory.Place((RectTransform)pauseHint.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(600f, 36f));
            UIFactory.AddOutline(pauseHint, 1f);

            _pauseRoot.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StateChanged += OnStateChanged;
            }
        }

        private void OnStateChanged(GameState state)
        {
            if (_pauseRoot == null) return;
            _pauseRoot.gameObject.SetActive(state == GameState.Paused);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StateChanged -= OnStateChanged;
            }
        }

        private void Update()
        {
            GameManager game = GameManager.Instance;
            PlayerController player = PlayerController.Instance;

            if (game != null)
            {
                _timerText.text = FormatTime(game.Elapsed);
                _killsText.text = game.Kills + " KILLS";
                _goldText.text = game.Gold + " GOLD";
            }

            if (player != null && player.Health != null && player.Progression != null)
            {
                _levelText.text = player.Progression.Level.ToString();
                _healthFill.fillAmount = player.Health.HealthFraction;
                _experienceFill.fillAmount = player.Progression.ExperienceFraction;

                float shieldFraction = player.Health.MaxShield > 0f ? player.Health.CurrentShield / player.Health.MaxShield : 0f;
                _shieldFill.fillAmount = shieldFraction;
                _shieldFill.gameObject.SetActive(shieldFraction > 0.01f);
            }

            UpdateBossBar();
            UpdateThreatText();

            if (_hintTimer > 0f)
            {
                _hintTimer -= Time.unscaledDeltaTime;
                if (_hintTimer <= 0f && _hintText != null) _hintText.text = string.Empty;
            }
        }

        private void UpdateThreatText()
        {
            if (_threatText == null) return;

            GameManager game = GameManager.Instance;
            if (game == null) return;

            float elapsed = game.Elapsed;
            int alive = EnemyRegistry.Count;

            string bossCountdown = null;
            if (EnemySpawner.Instance != null)
            {
                bossCountdown = EnemySpawner.Instance.GetBossCountdown(elapsed);
            }

            if (!string.IsNullOrEmpty(bossCountdown))
            {
                _threatText.text = bossCountdown;
            }
            else
            {
                _threatText.text = alive + " enemies";
            }
        }

        private void UpdateBossBar()
        {
            EnemyController boss = null;
            var enemies = EnemyRegistry.All;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i] != null && enemies[i].IsAlive && enemies[i].Data != null && enemies[i].Data.IsBoss)
                {
                    boss = enemies[i];
                    break;
                }
            }

            if (boss == null)
            {
                if (_bossBar.gameObject.activeSelf) _bossBar.gameObject.SetActive(false);
                return;
            }

            if (!_bossBar.gameObject.activeSelf) _bossBar.gameObject.SetActive(true);
            _bossFill.fillAmount = boss.HealthFraction;
            _bossNameText.text = boss.Data.DisplayName + "   " + Mathf.CeilToInt(boss.Health.Current) + " HP";
        }

        /// <summary>Formats seconds as minutes and seconds.</summary>
        public static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int minutes = total / 60;
            int rest = total % 60;
            return minutes.ToString("00") + ":" + rest.ToString("00");
        }
    }
}
