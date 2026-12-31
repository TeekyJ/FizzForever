using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// Small 2D math helpers. Unity has no Vector2.RotateTowards, so the game
    /// uses this one instead.
    /// </summary>
    public static class Math2
    {
        /// <summary>
        /// Rotates a direction towards another one, by at most
        /// <paramref name="maxDeltaDegrees"/> degrees.
        /// </summary>
        public static Vector2 RotateTowards(Vector2 current, Vector2 target, float maxDeltaDegrees)
        {
            if (current.sqrMagnitude < 0.000001f) return target;
            if (target.sqrMagnitude < 0.000001f) return current;

            float angle = Vector2.SignedAngle(current, target);
            float step = Mathf.Clamp(angle, -maxDeltaDegrees, maxDeltaDegrees);
            return Quaternion.Euler(0f, 0f, step) * current;
        }

        /// <summary>The angle of a direction in degrees.</summary>
        public static float Angle(Vector2 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }
    }
}
