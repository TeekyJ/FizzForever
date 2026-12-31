using FizzForever.Core;
using FizzForever.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>
    /// The front screen of the game. It holds the play button, the fighter
    /// collection and the permanent upgrade shop.
    /// </summary>
    public class MainMenuScreen : MonoBehaviour
    {
        private RectTransform _root;
        private RectTransform _mainPanel;
        private RectTransform _fightersPanel;
        private RectTransform _upgradesPanel;
        private Text _coinsText;

        /// <summary>The root panel of the menu.</summary>
        public RectTransform Root => _root;
        private GameBootstrap _bootstrap;

        /// <summary>Builds the menu.</summary>
        public void Initialize(Core.GameBootstrap bootstrap)
        {
            _bootstrap = bootstrap;

            _root = UIFactory.CreateRect("MainMenu", transform);
            UIFactory.Stretch(_root);

            // The backdrop only dims the arena a little, the player has to see
            // the game behind the menu.
            Image background = UIFactory.CreateImage(_root, "Background", Utils.SpriteFactory.White, new Color(0.03f, 0.02f, 0.07f, 0.62f));
            UIFactory.Stretch((RectTransform)background.transform);

            BuildMainPanel();
            BuildFightersPanel();
            BuildUpgradesPanel();

            _root.gameObject.SetActive(true);
            ShowMain();
        }

        // ------------------------------------------------------------------ //
        // Main panel
        // ------------------------------------------------------------------ //

        private void BuildMainPanel()
        {
            _mainPanel = UIFactory.CreateRect("Main", _root);
            UIFactory.Stretch(_mainPanel);

            Text title = UIFactory.CreateText(_mainPanel, "Title", "FIZZ FOREVER", 96, TextAnchor.MiddleCenter, new Color(0.55f, 0.9f, 1f));
            UIFactory.Place((RectTransform)title.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1100f, 130f));
            UIFactory.AddOutline(title, 4f);

            Text subtitle = UIFactory.CreateText(_mainPanel, "Subtitle", "survive the arena  -  climb the collection", 28, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.65f));
            UIFactory.Place((RectTransform)subtitle.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 230f), new Vector2(1000f, 40f));
            UIFactory.AddOutline(subtitle, 2f);

            _coinsText = UIFactory.CreateText(_mainPanel, "Coins", "", 32, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.35f));
            UIFactory.Place((RectTransform)_coinsText.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 160f), new Vector2(700f, 44f));
            UIFactory.AddOutline(_coinsText, 2f);

            CreateButton(_mainPanel, "PlayButton", "PLAY", new Vector2(0f, 60f), new Color(0.2f, 0.6f, 0.95f), StartRun);
            CreateButton(_mainPanel, "FightersButton", "FIGHTERS", new Vector2(0f, -40f), new Color(0.45f, 0.25f, 0.7f), () => ShowFighters());
            CreateButton(_mainPanel, "UpgradesButton", "UPGRADES", new Vector2(0f, -140f), new Color(0.2f, 0.55f, 0.45f), () => ShowUpgrades());

            Text controls = UIFactory.CreateText(_mainPanel, "Controls",
                "left click an enemy to attack it   -   left click the ground to walk there   -   right click to move   -   Q W E R for abilities",
                22, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.5f));
            UIFactory.Place((RectTransform)controls.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(1400f, 40f));
            UIFactory.AddOutline(controls, 1f);
        }

        private void CreateButton(Transform parent, string name, string label, Vector2 position, Color color, UnityEngine.Events.UnityAction action)
        {
            Image background = UIFactory.CreateImage(parent, name, Utils.SpriteFactory.Rounded, color);
            UIFactory.Place((RectTransform)background.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(360f, 78f));
            background.raycastTarget = true;

            Text text = UIFactory.CreateText(background.transform, "Label", label, 34, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Stretch((RectTransform)text.transform);
            UIFactory.AddOutline(text, 2f);

            Button button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(action);
        }

        // ------------------------------------------------------------------ //
        // Fighters
        // ------------------------------------------------------------------ //

        private void BuildFightersPanel()
        {
            _fightersPanel = UIFactory.CreateRect("Fighters", _root);
            UIFactory.Stretch(_fightersPanel);

            Text title = UIFactory.CreateText(_fightersPanel, "Title", "FIGHTERS", 60, TextAnchor.MiddleCenter, new Color(0.85f, 0.65f, 1f));
            UIFactory.Place((RectTransform)title.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(900f, 80f));
            UIFactory.AddOutline(title, 3f);

            RectTransform list = UIFactory.CreateRect("List", _fightersPanel);
            UIFactory.Place(list, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(1100f, 620f));

            for (int i = 0; i < MetaProgression.Fighters.Count; i++)
            {
                FighterDefinition fighter = MetaProgression.Fighters[i];
                float y = 250f - i * 145f;

                RectTransform row = UIFactory.CreateRect("Fighter" + i, list);
                UIFactory.Place(row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(1000f, 125f));

                Image background = UIFactory.CreateImage(row, "Background", Utils.SpriteFactory.Rounded, new Color(0.08f, 0.08f, 0.15f, 0.95f));
                UIFactory.Stretch((RectTransform)background.transform);
                background.raycastTarget = true;

                Image border = UIFactory.CreateImage(row, "Border", Utils.SpriteFactory.Rounded, fighter.Color);
                UIFactory.Stretch((RectTransform)border.transform, 4f);

                Image inner = UIFactory.CreateImage(row, "Inner", Utils.SpriteFactory.Rounded, new Color(0.09f, 0.09f, 0.17f, 1f));
                UIFactory.Stretch((RectTransform)inner.transform, 10f);

                Text name = UIFactory.CreateText(row, "Name", fighter.Name, 34, TextAnchor.UpperLeft, Color.white);
                UIFactory.Place((RectTransform)name.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -18f), new Vector2(320f, 44f));
                UIFactory.AddOutline(name, 2f);

                Text rarity = UIFactory.CreateText(row, "Rarity", fighter.Rarity, 20, TextAnchor.UpperLeft, fighter.Color);
                UIFactory.Place((RectTransform)rarity.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -62f), new Vector2(300f, 28f));

                Text description = UIFactory.CreateText(row, "Description", fighter.Description, 22, TextAnchor.UpperLeft, new Color(0.85f, 0.88f, 0.95f));
                UIFactory.Place((RectTransform)description.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(330f, -24f), new Vector2(420f, 80f));
                description.horizontalOverflow = HorizontalWrapMode.Wrap;

                Text status = UIFactory.CreateText(row, "Status", "", 26, TextAnchor.MiddleRight, Color.white);
                UIFactory.Place((RectTransform)status.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(300f, 40f));
                status.name = "Status";
                UIFactory.AddOutline(status, 2f);

                int index = i;
                Button button = background.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.onClick.AddListener(() => OnFighterClicked(index));
            }

            CreateButton(_fightersPanel, "BackButton", "BACK", new Vector2(0f, -400f), new Color(0.3f, 0.3f, 0.4f), ShowMain);
        }

        private void OnFighterClicked(int index)
        {
            SaveData data = SaveSystem.Data;
            if (index < 0 || index >= MetaProgression.Fighters.Count) return;

            FighterDefinition fighter = MetaProgression.Fighters[index];

            if (MetaProgression.IsUnlocked(data, fighter))
            {
                MetaProgression.SelectFighter(data, fighter);
            }
            else
            {
                MetaProgression.UnlockFighter(data, fighter);
            }

            Refresh();
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.Click, 0.5f);
        }

        // ------------------------------------------------------------------ //
        // Upgrades
        // ------------------------------------------------------------------ //

        private void BuildUpgradesPanel()
        {
            _upgradesPanel = UIFactory.CreateRect("Upgrades", _root);
            UIFactory.Stretch(_upgradesPanel);

            Text title = UIFactory.CreateText(_upgradesPanel, "Title", "PERMANENT UPGRADES", 54, TextAnchor.MiddleCenter, new Color(0.55f, 1f, 0.8f));
            UIFactory.Place((RectTransform)title.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(1000f, 80f));
            UIFactory.AddOutline(title, 3f);

            RectTransform list = UIFactory.CreateRect("List", _upgradesPanel);
            UIFactory.Place(list, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(1000f, 620f));

            for (int i = 0; i < MetaProgression.UpgradeIds.Length; i++)
            {
                string id = MetaProgression.UpgradeIds[i];
                float y = 190f - i * 135f;

                RectTransform row = UIFactory.CreateRect("Upgrade" + i, list);
                UIFactory.Place(row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(900f, 115f));

                Image background = UIFactory.CreateImage(row, "Background", Utils.SpriteFactory.Rounded, new Color(0.08f, 0.08f, 0.15f, 0.95f));
                UIFactory.Stretch((RectTransform)background.transform);
                background.raycastTarget = true;

                Image inner = UIFactory.CreateImage(row, "Inner", Utils.SpriteFactory.Rounded, new Color(0.1f, 0.1f, 0.18f, 1f));
                UIFactory.Stretch((RectTransform)inner.transform, 6f);

                Text name = UIFactory.CreateText(row, "Name", MetaProgression.GetUpgradeName(id), 30, TextAnchor.UpperLeft, Color.white);
                UIFactory.Place((RectTransform)name.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -16f), new Vector2(420f, 40f));
                UIFactory.AddOutline(name, 2f);

                Text description = UIFactory.CreateText(row, "Description", MetaProgression.GetUpgradeDescription(id), 22, TextAnchor.UpperLeft, new Color(0.85f, 0.88f, 0.95f));
                UIFactory.Place((RectTransform)description.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -58f), new Vector2(420f, 30f));

                Text level = UIFactory.CreateText(row, "Level", "", 24, TextAnchor.MiddleRight, new Color(0.7f, 0.85f, 1f));
                UIFactory.Place((RectTransform)level.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-30f, 0f), new Vector2(300f, 40f));
                level.name = "Level";
                UIFactory.AddOutline(level, 2f);

                int index = i;
                Button button = background.gameObject.AddComponent<Button>();
                button.targetGraphic = background;
                button.onClick.AddListener(() => OnUpgradeClicked(index));
            }

            CreateButton(_upgradesPanel, "BackButton", "BACK", new Vector2(0f, -400f), new Color(0.3f, 0.3f, 0.4f), ShowMain);
        }

        private void OnUpgradeClicked(int index)
        {
            if (index < 0 || index >= MetaProgression.UpgradeIds.Length) return;

            if (MetaProgression.BuyUpgrade(SaveSystem.Data, MetaProgression.UpgradeIds[index]))
            {
                Utils.ProceduralAudio.Play(Utils.ProceduralAudio.LevelUp, 0.35f);
            }

            Refresh();
        }

        // ------------------------------------------------------------------ //
        // Navigation
        // ------------------------------------------------------------------ //

        private void ShowMain()
        {
            _mainPanel.gameObject.SetActive(true);
            _fightersPanel.gameObject.SetActive(false);
            _upgradesPanel.gameObject.SetActive(false);
            Refresh();
        }

        private void ShowFighters()
        {
            _mainPanel.gameObject.SetActive(false);
            _fightersPanel.gameObject.SetActive(true);
            _upgradesPanel.gameObject.SetActive(false);
            Refresh();
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.Click, 0.4f);
        }

        private void ShowUpgrades()
        {
            _mainPanel.gameObject.SetActive(false);
            _fightersPanel.gameObject.SetActive(false);
            _upgradesPanel.gameObject.SetActive(true);
            Refresh();
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.Click, 0.4f);
        }

        /// <summary>Refreshes every label that shows progress.</summary>
        public void Refresh()
        {
            SaveData data = SaveSystem.Data;

            if (_coinsText != null) _coinsText.text = data.coins + " COINS";

            for (int i = 0; i < MetaProgression.Fighters.Count; i++)
            {
                FighterDefinition fighter = MetaProgression.Fighters[i];
                Text status = _fightersPanel?.Find("Fighter" + i + "/Status")?.GetComponent<Text>();
                if (status == null) continue;

                if (MetaProgression.IsUnlocked(data, fighter))
                {
                    bool selected = data.selectedFighter == fighter.Id;
                    status.text = selected ? "SELECTED" : "SELECT";
                    status.color = selected ? new Color(0.5f, 1f, 0.7f) : Color.white;
                }
                else
                {
                    status.text = "UNLOCK  " + fighter.Cost;
                    status.color = new Color(1f, 0.82f, 0.35f);
                }
            }

            for (int i = 0; i < MetaProgression.UpgradeIds.Length; i++)
            {
                string id = MetaProgression.UpgradeIds[i];
                Text level = _upgradesPanel?.Find("Upgrade" + i + "/Level")?.GetComponent<Text>();
                if (level == null) continue;

                int current = MetaProgression.GetLevel(data, id);
                if (current >= MetaProgression.MaxUpgradeLevel)
                {
                    level.text = "MAXED";
                    level.color = new Color(0.5f, 1f, 0.7f);
                }
                else
                {
                    int cost = MetaProgression.GetCost(id, current);
                    level.text = current + " / " + MetaProgression.MaxUpgradeLevel + "   -   " + cost + " COINS";
                    level.color = data.coins >= cost ? Color.white : new Color(1f, 0.5f, 0.5f);
                }
            }
        }

        private void StartRun()
        {
            Utils.ProceduralAudio.Play(Utils.ProceduralAudio.Click, 0.5f);
            _root.gameObject.SetActive(false);
            if (_bootstrap != null) _bootstrap.StartRun();
        }
    }
}
