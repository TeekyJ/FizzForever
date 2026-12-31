using System.Collections.Generic;
using FizzForever.Core;
using FizzForever.Player;
using FizzForever.Progression;
using UnityEngine;
using Keyboard = UnityEngine.InputSystem.Keyboard;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>
    /// The level up screen. It offers three upgrade cards that can be picked
    /// with the mouse, with a tap or with the number keys.
    /// </summary>
    public class LevelUpScreen : MonoBehaviour
    {
        private RectTransform _root;
        private Text _title;
        private RectTransform _cardRoot;
        private readonly List<UpgradeDefinition> _choices = new List<UpgradeDefinition>();
        private GameBootstrap _bootstrap;
        private int _pending;

        /// <summary>Builds the screen and hooks it into the game manager.</summary>
        public void Initialize(Core.GameBootstrap bootstrap)
        {
            _bootstrap = bootstrap;

            _root = UIFactory.CreateRect("LevelUpScreen", transform);
            UIFactory.Stretch(_root);

            Image dim = UIFactory.CreateImage(_root, "Dim", Utils.SpriteFactory.White, new Color(0.02f, 0.03f, 0.06f, 0.78f));
            UIFactory.Stretch((RectTransform)dim.transform);
            dim.raycastTarget = true;

            _title = UIFactory.CreateText(_root, "Title", "LEVEL UP", 76, TextAnchor.MiddleCenter, new Color(1f, 0.88f, 0.45f));
            UIFactory.Place((RectTransform)_title.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(900f, 90f));
            UIFactory.AddOutline(_title, 3f);

            Text subtitle = UIFactory.CreateText(_root, "Subtitle", "Choose an upgrade", 30, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
            UIFactory.Place((RectTransform)subtitle.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 40f));
            UIFactory.AddOutline(subtitle, 2f);

            _cardRoot = UIFactory.CreateRect("Cards", _root);
            UIFactory.Place(_cardRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(1160f, 470f));

            _root.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LevelUpRequested += OnLevelUpRequested;
                GameManager.Instance.StateChanged += OnStateChanged;
            }
        }

        private void OnStateChanged(GameState state)
        {
            if (state == GameState.Playing) _root.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LevelUpRequested -= OnLevelUpRequested;
                GameManager.Instance.StateChanged -= OnStateChanged;
            }
        }

        private void OnLevelUpRequested(int pending)
        {
            _pending = pending;

            PlayerController player = PlayerController.Instance;
            _choices.Clear();
            if (player != null && player.Upgrades != null)
            {
                _choices.AddRange(player.Upgrades.RollChoices(3));
            }

            BuildCards();
            _root.gameObject.SetActive(true);
            GameManager.Instance.SetState(GameState.LevelUp);
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.LevelUp, 0.4f);
        }

        private void BuildCards()
        {
            for (int i = _cardRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_cardRoot.GetChild(i).gameObject);
            }

            int count = _choices.Count;
            if (count == 0) return;

            const float cardWidth = 340f;
            const float cardHeight = 440f;
            const float spacing = 30f;
            float totalWidth = count * cardWidth + (count - 1) * spacing;

            for (int i = 0; i < count; i++)
            {
                UpgradeDefinition upgrade = _choices[i];
                float x = -totalWidth * 0.5f + cardWidth * 0.5f + i * (cardWidth + spacing);

                RectTransform card = UIFactory.CreateRect("Card" + (i + 1), _cardRoot);
                UIFactory.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(cardWidth, cardHeight));

                Image background = UIFactory.CreateImage(card, "Background", Utils.SpriteFactory.Rounded, new Color(0.07f, 0.09f, 0.14f, 0.98f));
                UIFactory.Stretch((RectTransform)background.transform);
                background.raycastTarget = true;

                Image border = UIFactory.CreateImage(card, "Border", Utils.SpriteFactory.Rounded, upgrade.Color);
                UIFactory.Stretch((RectTransform)border.transform, 4f);
                border.raycastTarget = false;

                Image inner = UIFactory.CreateImage(card, "Inner", Utils.SpriteFactory.Rounded, new Color(0.09f, 0.12f, 0.18f, 1f));
                UIFactory.Stretch((RectTransform)inner.transform, 10f);
                inner.raycastTarget = false;

                Image header = UIFactory.CreateImage(card, "Header", Utils.SpriteFactory.Rounded, new Color(upgrade.Color.r, upgrade.Color.g, upgrade.Color.b, 0.35f));
                UIFactory.Place((RectTransform)header.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(cardWidth - 40f, 62f));

                Text name = UIFactory.CreateText(card, "Name", upgrade.Name, 32, TextAnchor.MiddleCenter, Color.white);
                UIFactory.Place((RectTransform)name.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(cardWidth - 40f, 60f));
                name.horizontalOverflow = HorizontalWrapMode.Wrap;
                UIFactory.AddOutline(name, 2f);

                Text description = UIFactory.CreateText(card, "Description", upgrade.Description, 24, TextAnchor.UpperCenter, new Color(0.86f, 0.9f, 0.96f));
                UIFactory.Place((RectTransform)description.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(cardWidth - 56f, 140f));
                description.horizontalOverflow = HorizontalWrapMode.Wrap;
                UIFactory.AddOutline(description, 1f);

                Text rarity = UIFactory.CreateText(card, "Rarity", upgrade.Rarity.ToString().ToUpperInvariant(), 22, TextAnchor.MiddleCenter, upgrade.Color);
                UIFactory.Place((RectTransform)rarity.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 78f), new Vector2(cardWidth - 40f, 30f));

                Text hint = UIFactory.CreateText(card, "Hint", "[" + (i + 1) + "]", 26, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.75f));
                UIFactory.Place((RectTransform)hint.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(cardWidth - 40f, 34f));

                Button button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.transition = Selectable.Transition.ColorTint;
                ColorBlock colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
                colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
                colors.fadeDuration = 0.08f;
                button.colors = colors;

                int index = i;
                button.onClick.AddListener(() => Select(index));
            }
        }

        private void Update()
        {
            if (!_root.gameObject.activeSelf) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.digit1Key.wasPressedThisFrame) Select(0);
            else if (keyboard.digit2Key.wasPressedThisFrame) Select(1);
            else if (keyboard.digit3Key.wasPressedThisFrame) Select(2);
        }

        /// <summary>Picks the upgrade on the given card.</summary>
        public void Select(int index)
        {
            if (index < 0 || index >= _choices.Count) return;
            if (!_root.gameObject.activeSelf) return;

            UpgradeDefinition upgrade = _choices[index];
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.Click, 0.5f);
            _root.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResolveLevelUp(upgrade);
            }
        }
    }
}
