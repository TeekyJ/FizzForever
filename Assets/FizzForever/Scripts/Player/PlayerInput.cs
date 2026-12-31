using FizzForever.Enemies;
using FizzForever.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FizzForever.Player
{
    /// <summary>
    /// League of Legends style controls.
    ///
    ///   - Left click on an enemy  -> select that enemy and attack it.
    ///   - Left click on the ground -> walk to that spot.
    ///   - Right click              -> walk to that spot (classic LoL move).
    ///   - WASD / arrows            -> optional direct movement, overrides the
    ///                                move order while a key is held.
    ///
    /// The keyboard is only a convenience for testing, the mouse is the real
    /// control scheme.
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        [Tooltip("How forgiving clicking on an enemy is, in world units.")]
        public float TargetPickRadius = 0.9f;

        /// <summary>Keyboard movement, only used while a key is held.</summary>
        public Vector2 MoveVector { get; private set; }

        /// <summary>The position the player was ordered to walk to.</summary>
        public Vector2 MoveTarget { get; private set; }

        /// <summary>True while there is a move order.</summary>
        public bool HasMoveTarget { get; private set; }

        /// <summary>The enemy the player is currently fighting.</summary>
        public EnemyController AttackTarget { get; private set; }

        /// <summary>True while an enemy is selected.</summary>
        public bool HasAttackTarget => AttackTarget != null && AttackTarget.IsAlive;

        /// <summary>The ground position under the cursor, in gameplay space.</summary>
        public Vector2 AimPoint { get; private set; }

        /// <summary>True while the player is actively steering with the keyboard.</summary>
        public bool HasInput => MoveVector.sqrMagnitude > 0.0001f;

        private void Update()
        {
            ReadKeyboard();
            ReadMouse();
        }

        private void ReadKeyboard()
        {
            Vector2 direction = Vector2.zero;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1f;

                // The camera looks north, so the horizontal gameplay axis is
                // mirrored on screen. The keys are turned with the screen, not
                // with the gameplay coordinates, otherwise "D" would walk to
                // the left.
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x += 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x -= 1f;
            }

            if (direction.sqrMagnitude > 0.0001f)
            {
                MoveVector = Vector2.ClampMagnitude(direction, 1f);
                ClearMoveTarget();
                return;
            }

            MoveVector = Vector2.zero;
        }

        private void ReadMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 screen = mouse.position.ReadValue();

            if (CameraRig.Instance != null && CameraRig.Instance.ScreenPointToGround(screen, out Vector3 world))
            {
                AimPoint = GameWorld.ToLocal(world);
            }

            // Clicks are only orders while a run is going, otherwise the menu
            // buttons would also move the player.
            bool playing = Core.GameManager.Instance == null || Core.GameManager.Instance.IsPlaying;
            if (!playing) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                EnemyController enemy = EnemyRegistry.FindAt(AimPoint, TargetPickRadius);
                if (enemy != null)
                {
                    AttackTarget = enemy;
                    ClearMoveTarget();
                }
                else
                {
                    MoveTarget = AimPoint;
                    HasMoveTarget = true;
                    AttackTarget = null;
                }
            }

            if (mouse.rightButton.wasPressedThisFrame)
            {
                MoveTarget = AimPoint;
                HasMoveTarget = true;
                AttackTarget = null;
            }
        }

        /// <summary>Removes the current move order.</summary>
        public void ClearMoveTarget()
        {
            HasMoveTarget = false;
        }

        /// <summary>Orders the player to walk to a position.</summary>
        public void OrderMove(Vector2 position)
        {
            MoveTarget = position;
            HasMoveTarget = true;
        }

        /// <summary>Selects an enemy to attack.</summary>
        public void SelectTarget(EnemyController enemy)
        {
            AttackTarget = enemy;
        }

        /// <summary>Drops the current enemy selection.</summary>
        public void ClearTarget()
        {
            AttackTarget = null;
        }
    }
}
