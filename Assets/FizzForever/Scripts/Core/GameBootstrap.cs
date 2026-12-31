using FizzForever.Combat;
using FizzForever.Enemies;
using FizzForever.Player;
using FizzForever.Progression;
using FizzForever.UI;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FizzForever.Core
{
    /// <summary>
    /// Builds the entire game at runtime. The scene only contains this
    /// component, everything else (camera rig, tilted world, arena, player,
    /// spawner, UI) is created here so the project can be reset and rebuilt at
    /// any time.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Arena")]
        public float ArenaHalfSize = 46f;
        public int ObstacleCount = 14;

        [Header("Rules")]
        public float PlayerStartHealth = 140f;

        public CameraRig CameraRig { get; private set; }
        public GameWorld World { get; private set; }
        public Arena Arena { get; private set; }
        public EnemySpawner Spawner { get; private set; }
        public HudController Hud { get; private set; }
        public LevelUpScreen LevelUpScreen { get; private set; }
        public GameOverScreen GameOverScreen { get; private set; }
        public MainMenuScreen MainMenu { get; private set; }
        public Announcer Announcer { get; private set; }

        private readonly System.Collections.Generic.List<GameObject> _spawned = new System.Collections.Generic.List<GameObject>();
        private bool _menuOpen = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBootstrap()
        {
            if (UnityEngine.Object.FindFirstObjectByType<GameBootstrap>() != null) return;

            GameObject go = new GameObject("FizzForever");
            go.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            CreateSystems();
            Build();
            OpenMenu();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// Creates the services that live for the whole session: the game manager
        /// and the pools for projectiles and damage numbers.
        /// </summary>
        private void CreateSystems()
        {
            GameObject go = new GameObject("Systems");
            go.transform.SetParent(transform, false);
            go.AddComponent<GameManager>();
            go.AddComponent<ProjectileManager>();
            go.AddComponent<DamageNumberManager>();
        }

        /// <summary>Creates the whole game world.</summary>
        public void Build()
        {
            Time.timeScale = 1f;

            EnsureEventSystem();
            BuildWorld();
            BuildCamera();
            BuildArena();
            BuildPlayer();
            BuildSpawner();
            BuildUi();

            GameManager.Instance.ResetRun();
            GameManager.Instance.SetState(GameState.Playing);
        }

        /// <summary>Destroys the current world and builds a fresh one.</summary>
        public void Restart()
        {
            for (int i = 0; i < _spawned.Count; i++)
            {
                if (_spawned[i] != null) Destroy(_spawned[i]);
            }
            _spawned.Clear();

            EnemyRegistry.Clear();
            XpOrb.Clear();
            ProjectileManager.Instance.Clear();
            DamageNumberManager.Instance.Clear();

            GameManager.Instance.ResetRun();
            Build();
            StartRun();
        }

        /// <summary>Starts a run from the main menu.</summary>
        public void StartRun()
        {
            SetMenuVisible(false);
            GameManager.Instance.SetState(GameState.Playing);
        }

        /// <summary>Opens the main menu again.</summary>
        public void OpenMenu()
        {
            SetMenuVisible(true);
        }

        private void SetMenuVisible(bool visible)
        {
            _menuOpen = visible;
            if (GameManager.Instance != null) GameManager.Instance.MenuOpen = visible;
            if (MainMenu != null && MainMenu.Root != null) MainMenu.Root.gameObject.SetActive(visible);
            if (visible && MainMenu != null) MainMenu.Refresh();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(visible ? GameState.Paused : GameState.Playing);
            }
        }

        private void EnsureEventSystem()
        {
            EventSystem eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject go = new GameObject("EventSystem");
                eventSystem = go.AddComponent<EventSystem>();
            }

            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                InputSystemUIInputModule module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                module.AssignDefaultActions();
            }
        }

        private void BuildWorld()
        {
            GameObject go = new GameObject("World");
            go.transform.SetParent(transform, false);
            World = go.AddComponent<GameWorld>();
            _spawned.Add(go);
        }

        private void BuildCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                camera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }

            camera.orthographic = false;
            camera.orthographicSize = 9f;
            camera.fieldOfView = 42f;
            camera.transform.position = new Vector3(0f, 24f, 31f);
            camera.transform.rotation = Quaternion.Euler(-GameWorld.CameraPitch, 0f, 0f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.03f, 0.02f, 0.06f, 1f);
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 200f;

            CameraRig = camera.gameObject.GetComponent<CameraRig>();
            if (CameraRig == null) CameraRig = camera.gameObject.AddComponent<CameraRig>();
            CameraRig.Configure(this);
        }

        private void BuildArena()
        {
            GameObject go = new GameObject("Arena");
            go.transform.SetParent(World.GroundRoot, false);
            Arena = go.AddComponent<Arena>();
            Arena.Build(ArenaHalfSize, ObstacleCount);
            _spawned.Add(go);
        }

        private void BuildPlayer()
        {
            GameObject go = new GameObject("Fizz");
            go.transform.SetParent(World.ActorRoot, false);

            PlayerController controller = go.AddComponent<PlayerController>();
            PlayerInput input = go.AddComponent<PlayerInput>();
            PlayerHealth health = go.AddComponent<PlayerHealth>();
            PlayerProgression progression = go.AddComponent<PlayerProgression>();
            PlayerCombat combat = go.AddComponent<PlayerCombat>();
            PlayerAbilities abilities = go.AddComponent<PlayerAbilities>();
            Progression.UpgradeManager upgrades = go.AddComponent<Progression.UpgradeManager>();

            // The permanent upgrades and the selected fighter shape the run.
            MetaProgression.ApplyTo(SaveSystem.Data, controller.Stats);

            controller.Initialize(input, health, progression, combat, abilities, upgrades);
            health.Initialize(Mathf.Max(1f, controller.Stats.MaxHealth));
            progression.Initialize(controller);

            ApplyFighterColor();

            _spawned.Add(go);
        }

        private void ApplyFighterColor()
        {
            PlayerController player = PlayerController.Instance;
            if (player == null || player.Visual == null || player.Visual.Renderer == null) return;

            FighterDefinition fighter = MetaProgression.GetSelectedFighter(SaveSystem.Data);
            if (fighter != null) player.Visual.Renderer.color = fighter.Color;
        }

        private void BuildSpawner()
        {
            GameObject go = new GameObject("EnemySpawner");
            go.transform.SetParent(transform, false);
            Spawner = go.AddComponent<EnemySpawner>();
            Spawner.Configure(this);
            _spawned.Add(go);
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("Canvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.layer = LayerMask.NameToLayer("UI");

            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            Hud = canvasGo.AddComponent<HudController>();
            Announcer = canvasGo.AddComponent<Announcer>();
            LevelUpScreen = canvasGo.AddComponent<LevelUpScreen>();
            GameOverScreen = canvasGo.AddComponent<GameOverScreen>();
            MainMenu = canvasGo.AddComponent<MainMenuScreen>();

            Hud.Initialize(this);
            Announcer.Initialize();
            LevelUpScreen.Initialize(this);
            GameOverScreen.Initialize(this);
            MainMenu.Initialize(this);

            _spawned.Add(canvasGo);
        }
    }
}
