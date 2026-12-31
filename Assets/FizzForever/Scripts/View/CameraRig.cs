using UnityEngine;

namespace FizzForever.View
{
    /// <summary>
    /// The League style camera: a perspective camera tilted 40 degrees above the
    /// ground that follows the player, looks slightly ahead of the movement
    /// direction and pulls back as the run gets bigger.
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig Instance { get; private set; }

        [Header("Follow")]
        public Transform Target;
        public float LookAhead = 1.4f;
        public float SmoothTime = 0.11f;

        [Header("Distance")]
        [Tooltip("Distance from the player to the camera, measured along the ground.")]
        public float BaseDistance = 31f;
        public float DistancePerLevel = 1.15f;
        public float MaxDistance = 46f;

        [Header("Shake")]
        public float ShakeDecay = 2.4f;
        public float ShakeOffset = 0.5f;

        [Header("Field of view")]
        public float BaseFieldOfView = 42f;

        private Camera _camera;
        private Vector3 _velocity;
        private float _shake;
        private float _distance;
        private float _fovPunch;
        private Vector3 _focus;
        private bool _focusReady;

        private void Awake()
        {
            Instance = this;
            _camera = GetComponent<Camera>();
            _distance = BaseDistance;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Prepares the camera after the scene has been built.</summary>
        public void Configure(Core.GameBootstrap bootstrap)
        {
            _camera = GetComponent<Camera>();
            if (_camera == null) return;

            _camera.orthographic = false;
            _camera.fieldOfView = BaseFieldOfView;
            _camera.nearClipPlane = 0.3f;
            _camera.farClipPlane = 200f;
            _distance = BaseDistance;
        }

        /// <summary>Adds camera shake. Amounts stack but decay quickly.</summary>
        public void AddShake(float amount)
        {
            _shake = Mathf.Clamp(_shake + amount, 0f, 1.4f);
        }

        /// <summary>Punches the field of view, used on level ups.</summary>
        public void AddZoomPunch(float amount)
        {
            _fovPunch = Mathf.Max(_fovPunch, amount);
        }

        private void LateUpdate()
        {
            if (_camera == null) _camera = GetComponent<Camera>();
            if (_camera == null) return;

            float dt = Time.unscaledDeltaTime;

            if (Target == null)
            {
                Player.PlayerController player = Player.PlayerController.Instance;
                if (player != null) Target = player.transform;
            }

            int level = 1;
            if (Player.PlayerController.Instance != null && Player.PlayerController.Instance.Progression != null)
            {
                level = Player.PlayerController.Instance.Progression.Level;
            }

            float desiredDistance = Mathf.Min(MaxDistance, BaseDistance + (level - 1) * DistancePerLevel);
            _distance = Mathf.Lerp(_distance, desiredDistance, Mathf.Clamp01(dt * 1.8f));

            // Follow the player on the ground plane only. The focus point is
            // tracked on its own: smoothing from the camera position instead
            // (which sits _distance units behind the focus) makes the camera
            // run away from the arena until the arena is past the far clip plane.
            Vector3 focus = _focus;
            if (Target != null)
            {
                Vector3 targetPosition = Target.position;
                Player.PlayerController player = Player.PlayerController.Instance;
                if (player != null && player.Velocity.sqrMagnitude > 0.01f)
                {
                    // The velocity lives in the tilted gameplay space, so it has
                    // to be converted before it can be used in world space.
                    Vector3 worldVelocity = GameWorld.ToWorld(player.Velocity) - GameWorld.ToWorld(Vector2.zero);
                    worldVelocity.y = 0f;

                    if (worldVelocity.sqrMagnitude > 0.001f)
                    {
                        targetPosition += worldVelocity.normalized * LookAhead;
                    }
                }

                Vector3 desired = new Vector3(targetPosition.x, 0f, targetPosition.z);
                if (!_focusReady)
                {
                    _focus = desired;
                    _focusReady = true;
                }

                _focus = Vector3.SmoothDamp(_focus, desired, ref _velocity, SmoothTime, Mathf.Infinity, dt);
                focus = _focus;
            }

            float height = _distance * Mathf.Tan(GameWorld.CameraPitch * Mathf.Deg2Rad);

            Vector3 cameraPosition = new Vector3(focus.x, height, focus.z + _distance);

            _shake = Mathf.Max(0f, _shake - dt * ShakeDecay);
            if (_shake > 0f)
            {
                float amount = _shake * _shake * ShakeOffset;
                cameraPosition += new Vector3(Random.Range(-amount, amount), 0f, Random.Range(-amount, amount));
            }

            transform.position = cameraPosition;
            transform.rotation = GameWorld.CameraRotation;

            _fovPunch = Mathf.Max(0f, _fovPunch - dt * 3f);
            _camera.fieldOfView = BaseFieldOfView + _fovPunch + _shake * 1.5f;
        }

        /// <summary>
        /// Converts a screen position into the point where it hits the ground.
        /// </summary>
        public bool ScreenPointToGround(Vector2 screenPoint, out Vector3 worldPoint)
        {
            worldPoint = Vector3.zero;
            if (_camera == null) return false;

            Ray ray = _camera.ScreenPointToRay(screenPoint);
            if (Mathf.Abs(ray.direction.y) < 0.0001f) return false;

            float distance = -ray.origin.y / ray.direction.y;
            if (distance < 0f) return false;

            worldPoint = ray.origin + ray.direction * distance;
            return true;
        }

        /// <summary>
        /// The rectangle of the ground that is currently on screen. Used to spawn
        /// enemies just outside of the view.
        /// </summary>
        public void GetGroundViewBounds(out Vector2 min, out Vector2 max)
        {
            min = new Vector2(-20f, -20f);
            max = new Vector2(20f, 20f);

            if (_camera == null) return;

            bool any = false;
            Vector2[] corners =
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                Vector3 screen = new Vector3(
                    corners[i].x * Screen.width,
                    corners[i].y * Screen.height,
                    0f);

                if (!ScreenPointToGround(screen, out Vector3 world)) continue;

                Vector2 local = GameWorld.ToLocal(world);
                if (!any)
                {
                    min = local;
                    max = local;
                    any = true;
                }
                else
                {
                    min = new Vector2(Mathf.Min(min.x, local.x), Mathf.Min(min.y, local.y));
                    max = new Vector2(Mathf.Max(max.x, local.x), Mathf.Max(max.y, local.y));
                }
            }
        }

        /// <summary>Radius of the visible area, measured from the middle of the view.</summary>
        public float ViewRadius
        {
            get
            {
                GetGroundViewBounds(out Vector2 min, out Vector2 max);
                float width = (max.x - min.x) * 0.5f;
                float depth = (max.y - min.y) * 0.5f;
                return Mathf.Sqrt(width * width + depth * depth);
            }
        }
    }
}
