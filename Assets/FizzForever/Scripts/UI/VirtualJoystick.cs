using FizzForever.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FizzForever.UI
{
    /// <summary>
    /// An on screen stick for touch devices. It also works with the mouse,
    /// which makes the game easy to play on a desktop without a keyboard.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour
    {
        public float Radius = 82f;

        private RectTransform _background;
        private RectTransform _handle;
        private Image _backgroundImage;
        private Image _handleImage;
        private Vector2 _value;
        private bool _active;

        /// <summary>Current stick direction.</summary>
        public Vector2 Value => _value;

        /// <summary>Builds the joystick.</summary>
        public void Initialize()
        {
            _background = UIFactory.CreateRect("Joystick", transform);
            UIFactory.Place(_background, new Vector2(0f, 0f), new Vector2(0.5f, 0.5f), new Vector2(160f, 170f), new Vector2(240f, 240f));

            _backgroundImage = UIFactory.CreateImage(_background, "Background", Utils.SpriteFactory.Ring, new Color(1f, 1f, 1f, 0.12f));
            UIFactory.Stretch((RectTransform)_backgroundImage.transform);

            _handle = UIFactory.CreateRect("Handle", _background);
            UIFactory.Place(_handle, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f));

            _handleImage = UIFactory.CreateImage(_handle, "Image", Utils.SpriteFactory.Circle, new Color(1f, 1f, 1f, 0.3f));
            UIFactory.Stretch((RectTransform)_handleImage.transform);
        }

        private void Update()
        {
            Vector2 pointer = Vector2.zero;
            bool pressed = false;

            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                foreach (var touch in touchscreen.touches)
                {
                    if (touch.press.isPressed)
                    {
                        pointer = touch.position.ReadValue();
                        pressed = true;
                        break;
                    }
                }
            }

            if (!pressed)
            {
                Mouse mouse = Mouse.current;
                if (mouse != null && mouse.leftButton.isPressed)
                {
                    pointer = mouse.position.ReadValue();
                    pressed = true;
                }
            }

            UpdateStick(pointer, pressed);

            PlayerController player = PlayerController.Instance;
            if (player != null && player.Input != null)
            {
                player.Input.SetExternalStick(_value);
            }
        }

        private void UpdateStick(Vector2 pointer, bool pressed)
        {
            if (_background == null) return;

            Canvas canvas = GetComponentInParent<Canvas>();
            Camera eventCamera = null;
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                eventCamera = canvas.worldCamera;
            }

            Vector2 centre = RectTransformUtility.WorldToScreenPoint(eventCamera, _background.position);
            Vector2 delta = pointer - centre;

            if (!pressed || delta.magnitude > Radius * 1.45f)
            {
                _active = false;
                _value = Vector2.zero;
                _handle.anchoredPosition = Vector2.zero;
                SetAlpha(0.12f, 0.3f);
                return;
            }

            _active = true;
            Vector2 clamped = Vector2.ClampMagnitude(delta, Radius);
            _handle.anchoredPosition = clamped;
            _value = clamped / Radius;
            SetAlpha(0.2f, 0.5f);
        }

        private void SetAlpha(float backgroundAlpha, float handleAlpha)
        {
            if (_backgroundImage != null)
            {
                Color color = _backgroundImage.color;
                color.a = backgroundAlpha;
                _backgroundImage.color = color;
            }

            if (_handleImage != null)
            {
                Color color = _handleImage.color;
                color.a = handleAlpha;
                _handleImage.color = color;
            }
        }
    }
}
