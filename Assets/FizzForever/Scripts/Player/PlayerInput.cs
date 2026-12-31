using UnityEngine;
using UnityEngine.InputSystem;

namespace FizzForever.Player
{
    /// <summary>
    /// Reads the movement input. Keyboard works on desktop, the virtual joystick
    /// feeds the same value on touch devices.
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        private Vector2 _externalStick;

        /// <summary>Normalised movement direction for this frame.</summary>
        public Vector2 MoveVector { get; private set; }

        /// <summary>True while the player is actively moving.</summary>
        public bool HasInput { get; private set; }

        /// <summary>Called by the virtual joystick.</summary>
        public void SetExternalStick(Vector2 value)
        {
            _externalStick = Vector2.ClampMagnitude(value, 1f);
        }

        private void Update()
        {
            Vector2 direction = Vector2.zero;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
            }

            if (direction.sqrMagnitude > 0.0001f)
            {
                direction = Vector2.ClampMagnitude(direction, 1f);
            }
            else
            {
                direction = _externalStick;
            }

            MoveVector = direction;
            HasInput = direction.sqrMagnitude > 0.0001f;
        }
    }
}
