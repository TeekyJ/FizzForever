using UnityEngine;

namespace FizzForever.View
{
    /// <summary>
    /// Owns the tilted 2.5D world.
    ///
    /// All gameplay still happens on a flat 2D plane, but the plane is rotated
    /// by -90 degrees on X so that a perspective camera can look at it from an
    /// angle. That gives the League of Legends "top down but angled" look while
    /// keeping every bit of game logic plain 2D.
    ///
    /// Coordinate rules:
    ///   - Gameplay position = localPosition of an entity under this root (x, y).
    ///   - local +Y points away from the camera (into the screen).
    ///   - local +Z points straight up in the world.
    /// </summary>
    public class GameWorld : MonoBehaviour
    {
        public static GameWorld Instance { get; private set; }

        /// <summary>How far below the horizon the camera looks, in degrees.</summary>
        public const float CameraPitch = 40f;

        /// <summary>How far a billboard has to tilt towards the camera, in degrees.</summary>
        public const float SpriteTilt = 90f - CameraPitch;

        /// <summary>
        /// The rotation the game camera has to use.
        ///
        /// The camera sits south of the player, on the +Z side of the tilted
        /// world, and looks north (gameplay +Y) and downwards. A camera that
        /// only pitches down would look at +Z, away from the arena, so the
        /// yaw has to be 180 degrees as well.
        /// </summary>
        public static Quaternion CameraRotation => Quaternion.Euler(CameraPitch, 180f, 0f);

        // ------------------------------------------------------------------ //
        // Sorting
        // ------------------------------------------------------------------ //

        /// <summary>Sorting order base for everything that lies on the ground.</summary>
        public const int GroundOrderBase = 0;

        /// <summary>Sorting order base for everything that stands up on the ground.</summary>
        public const int StandingOrderBase = 200;

        /// <summary>
        /// The sorting order of something that sits at the given gameplay
        /// position. The camera looks north, so a bigger y means further away
        /// and has to be drawn first.
        /// </summary>
        public static int DepthOrder(int baseOrder, Vector2 position)
        {
            return baseOrder - Mathf.RoundToInt(position.y);
        }

        public Transform ProjectileRoot { get; private set; }
        public Transform EffectRoot { get; private set; }
        public Transform ActorRoot { get; private set; }
        public Transform GroundRoot { get; private set; }

        private void Awake()
        {
            Instance = this;
            transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            transform.localPosition = Vector3.zero;

            ProjectileRoot = CreateChild("Projectiles");
            EffectRoot = CreateChild("Effects");
            ActorRoot = CreateChild("Actors");
            GroundRoot = CreateChild("Ground");
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private Transform CreateChild(string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.transform;
        }

        // ------------------------------------------------------------------ //
        // Conversions
        // ------------------------------------------------------------------ //

        /// <summary>Reads the 2D gameplay position of a transform.</summary>
        public static Vector2 ToLocal2D(Transform t)
        {
            if (t == null) return Vector2.zero;
            return new Vector2(t.localPosition.x, t.localPosition.y);
        }

        /// <summary>Writes the 2D gameplay position of a transform.</summary>
        public static void SetLocal2D(Transform t, Vector2 position)
        {
            if (t == null) return;
            t.localPosition = new Vector3(position.x, position.y, 0f);
        }

        /// <summary>Converts a gameplay position into a world position.</summary>
        public static Vector3 ToWorld(Vector2 local)
        {
            if (Instance == null) return new Vector3(local.x, local.y, 0f);
            return Instance.transform.TransformPoint(new Vector3(local.x, local.y, 0f));
        }

        /// <summary>Converts a world position into a gameplay position.</summary>
        public static Vector2 ToLocal(Vector3 world)
        {
            if (Instance == null) return new Vector2(world.x, world.y);
            Vector3 local = Instance.transform.InverseTransformPoint(world);
            return new Vector2(local.x, local.y);
        }

        // ------------------------------------------------------------------ //
        // Billboard helpers
        // ------------------------------------------------------------------ //

        /// <summary>Creates a child that stands upright and faces the camera.</summary>
        public Transform CreateBillboard(Transform parent, string name, float height)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localRotation = Quaternion.Euler(SpriteTilt, 0f, 0f);
            go.transform.localPosition = new Vector3(0f, 0f, height);
            return go.transform;
        }

        /// <summary>Creates a child that lies flat on the ground.</summary>
        public Transform CreateFlat(Transform parent, string name, float height)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            // The world root is already rotated by -90 degrees, which turns the
            // gameplay plane into the ground plane. An identity rotation here
            // therefore lies the sprite flat on the ground; rotating it again
            // would stand it up like a wall.
            go.transform.localRotation = Quaternion.identity;
            go.transform.localPosition = new Vector3(0f, 0f, height);
            return go.transform;
        }
    }
}
