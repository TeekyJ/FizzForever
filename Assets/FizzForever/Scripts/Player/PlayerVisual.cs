using UnityEngine;

namespace FizzForever.Player
{
    /// <summary>
    /// Drives the look of the player: the fish flips towards its movement
    /// direction, bobs while it swims and squashes when it takes a hit.
    /// </summary>
    public class PlayerVisual : MonoBehaviour
    {
        public SpriteRenderer Renderer { get; private set; }
        public Transform Body { get; private set; }

        private float _bobTime;
        private float _squash;
        private float _facing = 1f;
        private Vector3 _baseScale = Vector3.one;
        private float _baseHeight;

        /// <summary>Wires the visual up after the billboard was created.</summary>
        public void Setup(SpriteRenderer renderer, Transform body, float baseHeight)
        {
            Renderer = renderer;
            Body = body;
            _baseHeight = baseHeight;
            _baseScale = body != null ? body.localScale : Vector3.one;
        }

        private void Update()
        {
            if (Body == null) return;

            _bobTime += Time.deltaTime * 9f;
            float bob = Mathf.Sin(_bobTime) * 0.07f;

            // The height axis of a billboard is local Z, local Y stays on the floor.
            Body.localPosition = new Vector3(0f, 0f, _baseHeight + bob);

            _squash = Mathf.Lerp(_squash, 0f, Time.deltaTime * 8f);
            float sx = 1f + _squash;
            float sy = 1f - _squash * 0.7f;
            Body.localScale = new Vector3(_baseScale.x * sx * _facing, _baseScale.y * sy, _baseScale.z);
        }

        /// <summary>Flips the sprite towards the given direction.</summary>
        public void SetFacing(float x)
        {
            if (Mathf.Abs(x) < 0.05f) return;
            _facing = x >= 0f ? 1f : -1f;
        }

        /// <summary>Plays a squash reaction.</summary>
        public void PlaySquash(float amount = 0.25f)
        {
            _squash = amount;
        }
    }
}
