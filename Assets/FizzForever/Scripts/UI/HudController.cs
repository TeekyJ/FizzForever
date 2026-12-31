using System.Collections.Generic;
using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>The heads up display: health, experience, timer, kills and the ability bar.</summary>
    public class HudController : MonoBehaviour
    {
        private Text _timerText;
        private Text _levelText;
        private Text _killsText;
        private Text _goldText;
        private Text _coinText;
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

        private readonly List<Image> _abilityFills = new List<Image>();
        private readonly List<Text> _abilityLabels = new List<Text>();
        private readonly List<Ability> _abilityRefs = new List<Ability>();

        private float _hintTimer = 8f;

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

            // --- Kills, gold and coins ---------------------------------------
            _killsText = UIFactory.CreateText(root, "Kills", "0 KILLS", 38, TextAnchor.UpperRight, Color.white);
            UIFactory.Place((RectTransform)_killsText.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -24f), new Vector2(320f, 48f));
            UIFactory.AddOutline(_killsText, 2f);

            _goldText = UIFactory.CreateText(root, "Gold", "0 GOLD", 28, TextAnchor.UpperRight, new Color(1f, 0.82f, 0.35f));
            UIFactory.Place((RectTransform)_goldText.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -74f), new Vector2(320f, 36f));
            UIFactory.AddOutline(_goldText, 2f);

            _coinText = UIFactory.CreateText(root, "Coins", "0 COINS", 24, TextAnchor.UpperRight, new Color(0.7f, 0.9f, 1f));
            UIFactory.Place((RectTransform)_coinText.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -110f), new Vector2(320f, 32f));
            UIFactory.AddOutline(_coinText, 2f);

            // --- Ability bar --------------------------------------------------
            BuildAbilityBar(root);

            // --- Hint --------------------------------------------------------
            _hintText = UIFactory.CreateText(root, "Hint", "click an enemy to attack  -  click the ground to walk  -  Q W E R for abilities", 24, TextAnchor.LowerCenter, new Color(1f, 1f, 1f, 0.65f));
            UIFactory.Place((RectTransform)_hintText.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(1100f, 34f));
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

        private void BuildAbilityBar(RectTransform root)
        {
            PlayerController player = PlayerController.Instance;
            if (player == null || player.Abilities == null) return;

            IReadOnlyList<Ability> abilities = player.Abilities.Abilities;

            for (int i = 0; i < abilities.Count; i++)
            {
                Ability ability = abilities[i];
                int index = i;

                float x = -((abilities.Count - 1) * 96f) * 0.5f + i * 96f;

                Image background = UIFactory.CreateImage(root, "Ability" + ability.Key, Utils.SpriteFactory.Rounded, new Color(0.1f, 0.12f, 0.2f, 0.9f));
                UIFactory.Place((RectTransform)background.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-46f + x, 54f), new Vector2(80f, 80f));
                background.raycastTarget = true;

                Image glow = UIFactory.CreateImage(background.transform, "Glow", Utils.SpriteFactory.Rounded, ability.Color);
                UIFactory.Stretch((RectTransform)glow.transform, 6f);
                glow.raycastTarget = false;

                Image cooldown = UIFactory.CreateImage(background.transform, "Cooldown", Utils.SpriteFactory.White, new Color(0f, 0f, 0f, 0.6f));
                UIFactory.Stretch((RectTransform)cooldown.transform, 4f);
                cooldown.type = Image.Type.Filled;
                cooldown.fillMethod = Image.FillMethod.Radial360;
                cooldown.fillOrigin = 2;
                cooldown.fillAmount = 0f;
                cooldown.raycastTarget = false;
                _abilityFills.Add(cooldown);

                Text label = UIFactory.CreateText(background.transform, "Key", ability.Key, 34, TextAnchor.MiddleCenter, Color.white);
                UIFactory.Stretch((RectTransform)label.transform);
                UIFactory.AddOutline(label, 2f);
                _abilityLabels.Add(label);

                Text name = UIFactory.CreateText(background.transform, "Name", ability.Name, 15, TextAnchor.UpperCenter, new Color(1f, 1f, 1f, 0.8f));
                UIFactory.Place((RectTransform)name.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -6f), new Vector2(200f, 24f));

                Button button = background.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.onClick.AddListener(() => OnAbilityClicked(index));

                _abilityRefs.Add(ability);
            }
        }

        private void OnAbilityClicked(int index)
        {
            PlayerController player = PlayerController.Instance;
            if (player == null || player.Abilities == null) return;
            if (index < 0 || index >= _abilityRefs.Count) return;

            player.Abilities.TryActivate(_abilityRefs[index]);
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
                _coinText.text = SaveSystem.Data.coins + " COINS";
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

            UpdateAbilityBar();
            UpdateBossBar();
            UpdateThreatText();

            if (_hintTimer > 0f)
            {
                _hintTimer -= Time.unscaledDeltaTime;
                if (_hintTimer <= 0f && _hintText != null) _hintText.text = string.Empty;
            }
        }

        private void UpdateAbilityBar()
        {
            for (int i = 0; i < _abilityRefs.Count && i < _abilityFills.Count; i++)
            {
                Ability ability = _abilityRefs[i];
                Image fill = _abilityFills[i];
                float fraction = ability.CooldownFraction;
                fill.fillAmount = fraction;

                if (_abilityLabels.Count > i && _abilityLabels[i] != null)
                {
                    Color color = ability.IsReady ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                    _abilityLabels[i].color = color;
                }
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
