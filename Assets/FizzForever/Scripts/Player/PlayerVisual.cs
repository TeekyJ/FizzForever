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

        /// <summary>Creates the visual hierarchy of a character.</summary>
        public static PlayerVisual Create(Transform parent, Sprite sprite, float bodyHeight)
        {
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(parent, false);

            PlayerVisual component = visual.AddComponent<PlayerVisual>();
            component.Renderer = visual.AddComponent<SpriteRenderer>();
            component.Renderer.sprite = sprite;
            component.Renderer.sortingOrder = 10;
            component.Body = visual.transform;
            component._baseScale = visual.transform.localScale;
            component._baseHeight = bodyHeight;
            visual.transform.localPosition = new Vector3(0f, bodyHeight, 0f);
            return component;
        }

        private void Update()
        {
            if (Body == null) return;

            _bobTime += Time.deltaTime * 9f;
            float bob = Mathf.Sin(_bobTime) * 0.07f;
            Body.localPosition = new Vector3(0f, _baseHeight + bob, 0f);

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
