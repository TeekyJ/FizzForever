using FizzForever.Combat;
using FizzForever.Enemies;
using FizzForever.Player;
using FizzForever.UI;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace FizzForever.Core
{
    /// <summary>
    /// Builds the entire game at runtime. The scene only contains this component,
    /// everything else (camera rig, arena, player, spawner, UI) is created here so
    /// the project can be reset and rebuilt at any time.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Arena")]
        public float ArenaHalfSize = 58f;
        public int ObstacleCount = 16;

        [Header("Rules")]
        public float PlayerStartHealth = 140f;

        public CameraRig CameraRig { get; private set; }
        public Arena Arena { get; private set; }
        public EnemySpawner Spawner { get; private set; }
        public HudController Hud { get; private set; }
        public LevelUpScreen LevelUpScreen { get; private set; }
        public GameOverScreen GameOverScreen { get; private set; }
        public Announcer Announcer { get; private set; }
        public VirtualJoystick Joystick { get; private set; }

        private readonly System.Collections.Generic.List<GameObject> _spawned = new System.Collections.Generic.List<GameObject>();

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

            camera.orthographic = true;
            camera.orthographicSize = 9f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.transform.rotation = Quaternion.identity;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.07f, 0.11f, 1f);
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 100f;

            CameraRig = camera.gameObject.GetComponent<CameraRig>();
            if (CameraRig == null) CameraRig = camera.gameObject.AddComponent<CameraRig>();
            CameraRig.Configure(this);
        }

        private void BuildArena()
        {
            GameObject go = new GameObject("Arena");
            go.transform.SetParent(transform, false);
            Arena = go.AddComponent<Arena>();
            Arena.Build(ArenaHalfSize, ObstacleCount);
            _spawned.Add(go);
        }

        private void BuildPlayer()
        {
            GameObject go = new GameObject("Fizz");
            go.transform.position = Vector3.zero;

            PlayerController controller = go.AddComponent<PlayerController>();
            PlayerInput input = go.AddComponent<PlayerInput>();
            PlayerHealth health = go.AddComponent<PlayerHealth>();
            PlayerProgression progression = go.AddComponent<PlayerProgression>();
            PlayerCombat combat = go.AddComponent<PlayerCombat>();
            Progression.UpgradeManager upgrades = go.AddComponent<Progression.UpgradeManager>();

            controller.Initialize(input, health, progression, combat, upgrades);
            health.Initialize(PlayerStartHealth);
            progression.Initialize(controller);

            _spawned.Add(go);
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
            Joystick = canvasGo.AddComponent<VirtualJoystick>();

            Hud.Initialize(this);
            Announcer.Initialize();
            LevelUpScreen.Initialize(this);
            GameOverScreen.Initialize(this);
            Joystick.Initialize();

            _spawned.Add(canvasGo);
        }
    }
}
