using FizzForever.Player;
using UnityEngine;

namespace FizzForever.View
{
    /// <summary>
    /// The camera rig. It follows the player with a small look ahead, zooms out
    /// as the run gets bigger and shakes when something big happens.
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        public static CameraRig Instance { get; private set; }

        [Header("Follow")]
        public Transform Target;
        public float LookAhead = 1.5f;
        public float SmoothTime = 0.14f;

        [Header("Zoom")]
        public float BaseSize = 9f;
        public float SizePerLevel = 0.16f;
        public float MaxSize = 15f;

        [Header("Shake")]
        public float ShakeDecay = 2.2f;
        public float ShakeOffset = 0.45f;

        private Camera _camera;
        private Vector3 _velocity;
        private float _shake;
        private float _zoomPunch;
        private float _currentSize;

        /// <summary>Half of the visible diagonal, used to spawn enemies off screen.</summary>
        public float ViewRadius
        {
            get
            {
                if (_camera == null) return 12f;
                float halfHeight = _camera.orthographicSize;
                float halfWidth = halfHeight * _camera.aspect;
                return Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight);
            }
        }

        /// <summary>Current orthographic size of the camera.</summary>
        public float CurrentSize => _currentSize;

        private void Awake()
        {
            Instance = this;
            _camera = GetComponent<Camera>();
            if (_camera != null) _currentSize = _camera.orthographicSize;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Wires the rig up after the scene has been built.</summary>
        public void Configure(Core.GameBootstrap bootstrap)
        {
            _camera = GetComponent<Camera>();
            if (_camera != null)
            {
                _camera.orthographic = true;
                _currentSize = _camera.orthographicSize;
            }
        }

        /// <summary>Adds camera shake. Amounts stack but decay quickly.</summary>
        public void AddShake(float amount)
        {
            _shake = Mathf.Clamp(_shake + amount, 0f, 1.4f);
        }

        /// <summary>Punches the camera outwards, used on level ups.</summary>
        public void AddZoomPunch(float amount)
        {
            _zoomPunch = Mathf.Max(_zoomPunch, amount);
        }

        private void LateUpdate()
        {
            if (Target == null)
            {
                PlayerController player = PlayerController.Instance;
                if (player != null) Target = player.transform;
            }

            if (_camera == null) _camera = GetComponent<Camera>();
            if (_camera == null) return;

            float dt = Time.unscaledDeltaTime;

            Vector3 desiredPosition = transform.position;
            if (Target != null)
            {
                Vector3 targetPosition = Target.position;
                PlayerController player = PlayerController.Instance;
                if (player != null)
                {
                    targetPosition += (Vector3)(player.Velocity.normalized * LookAhead);
                }

                desiredPosition = new Vector3(targetPosition.x, targetPosition.y, -10f);
                transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref _velocity, SmoothTime, Mathf.Infinity, dt);
            }

            // Shake
            _shake = Mathf.Max(0f, _shake - dt * ShakeDecay);
            if (_shake > 0f)
            {
                float amount = _shake * _shake * ShakeOffset;
                transform.position += new Vector3(Random.Range(-amount, amount), Random.Range(-amount, amount), 0f);
            }

            // Zoom
            _zoomPunch = Mathf.Max(0f, _zoomPunch - dt * 2.2f);

            int level = 1;
            if (PlayerController.Instance != null && PlayerController.Instance.Progression != null)
            {
                level = PlayerController.Instance.Progression.Level;
            }

            float desiredSize = Mathf.Min(MaxSize, BaseSize + (level - 1) * SizePerLevel);
            _currentSize = Mathf.Lerp(_currentSize, desiredSize, Mathf.Clamp01(dt * 2.2f));
            _camera.orthographicSize = Mathf.Max(2f, _currentSize + _shake * 0.35f + _zoomPunch);
        }
    }
}
