using FizzForever.Core;
using UnityEngine;
using Keyboard = UnityEngine.InputSystem.Keyboard;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>The end of run screen with the statistics of the run.</summary>
    public class GameOverScreen : MonoBehaviour
    {
        private RectTransform _root;
        private Text _title;
        private Text _stats;
        private GameBootstrap _bootstrap;

        /// <summary>Builds the screen.</summary>
        public void Initialize(Core.GameBootstrap bootstrap)
        {
            _bootstrap = bootstrap;

            _root = UIFactory.CreateRect("GameOverScreen", transform);
            UIFactory.Stretch(_root);

            Image dim = UIFactory.CreateImage(_root, "Dim", Utils.SpriteFactory.White, new Color(0.02f, 0.02f, 0.04f, 0.82f));
            UIFactory.Stretch((RectTransform)dim.transform);
            dim.raycastTarget = true;

            Image panel = UIFactory.CreateImage(_root, "Panel", Utils.SpriteFactory.Rounded, new Color(0.06f, 0.08f, 0.13f, 0.98f));
            UIFactory.Place((RectTransform)panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 520f));
            panel.raycastTarget = true;

            Image border = UIFactory.CreateImage(panel.transform, "Border", Utils.SpriteFactory.Rounded, new Color(0.9f, 0.35f, 0.3f, 0.9f));
            UIFactory.Stretch((RectTransform)border.transform, 4f);

            Image inner = UIFactory.CreateImage(panel.transform, "Inner", Utils.SpriteFactory.Rounded, new Color(0.07f, 0.09f, 0.15f, 1f));
            UIFactory.Stretch((RectTransform)inner.transform, 10f);

            _title = UIFactory.CreateText(panel.transform, "Title", "YOU DIED", 68, TextAnchor.UpperCenter, new Color(0.95f, 0.35f, 0.3f));
            UIFactory.Place((RectTransform)_title.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(640f, 80f));
            UIFactory.AddOutline(_title, 3f);

            _stats = UIFactory.CreateText(panel.transform, "Stats", "", 30, TextAnchor.UpperCenter, new Color(0.9f, 0.93f, 0.98f));
            UIFactory.Place((RectTransform)_stats.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(600f, 220f));
            _stats.horizontalOverflow = HorizontalWrapMode.Wrap;
            UIFactory.AddOutline(_stats, 1f);

            Image buttonBackground = UIFactory.CreateImage(panel.transform, "Button", Utils.SpriteFactory.Rounded, new Color(0.2f, 0.55f, 0.95f, 0.95f));
            UIFactory.Place((RectTransform)buttonBackground.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(320f, 74f));
            buttonBackground.raycastTarget = true;

            Text buttonText = UIFactory.CreateText(buttonBackground.transform, "Label", "PLAY AGAIN", 32, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Stretch((RectTransform)buttonText.transform);
            UIFactory.AddOutline(buttonText, 2f);

            Button button = buttonBackground.gameObject.AddComponent<Button>();
            button.targetGraphic = buttonBackground;
            button.onClick.AddListener(Restart);

            Text hint = UIFactory.CreateText(panel.transform, "Hint", "press ENTER", 22, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.55f));
            UIFactory.Place((RectTransform)hint.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(320f, 30f));

            Image menuBackground = UIFactory.CreateImage(panel.transform, "MenuButton", Utils.SpriteFactory.Rounded, new Color(0.3f, 0.3f, 0.45f, 0.95f));
            UIFactory.Place((RectTransform)menuBackground.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-190f, 60f), new Vector2(280f, 74f));
            menuBackground.raycastTarget = true;

            Text menuText = UIFactory.CreateText(menuBackground.transform, "Label", "MAIN MENU", 30, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Stretch((RectTransform)menuText.transform);
            UIFactory.AddOutline(menuText, 2f);

            Button menuButton = menuBackground.gameObject.AddComponent<Button>();
            menuButton.targetGraphic = menuBackground;
            menuButton.onClick.AddListener(OpenMenu);

            _root.gameObject.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RunEnded += OnRunEnded;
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
                GameManager.Instance.RunEnded -= OnRunEnded;
                GameManager.Instance.StateChanged -= OnStateChanged;
            }
        }

        private void OnRunEnded(RunSummary summary)
        {
            _title.text = summary.Victory ? "VICTORY" : "YOU DIED";
            _title.color = summary.Victory ? new Color(1f, 0.82f, 0.35f) : new Color(0.95f, 0.35f, 0.3f);

            _stats.text =
                "Survived for        " + HudController.FormatTime(summary.Time) + "\n" +
                "Level reached       " + summary.Level + "\n" +
                "Enemies slain       " + summary.Kills + "\n" +
                "Best kill streak    " + summary.BestStreak + "\n" +
                "Gold collected      " + summary.Gold + "\n" +
                "Coins earned        " + summary.Coins;

            _root.gameObject.SetActive(true);
            Utils.ProceduralAudio.Play(summary.Victory ? Utils.ProceduralAudio.Victory : Utils.ProceduralAudio.GameOver, 0.6f);
        }

        private void OpenMenu()
        {
            _root.gameObject.SetActive(false);
            if (Core.GameBootstrap.Instance != null)
            {
                Core.GameBootstrap.Instance.OpenMenu();
            }
        }

        private void Update()
        {
            if (!_root.gameObject.activeSelf) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
            {
                Restart();
            }
        }

        private void Restart()
        {
            _root.gameObject.SetActive(false);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Restart();
            }
        }
    }
}
