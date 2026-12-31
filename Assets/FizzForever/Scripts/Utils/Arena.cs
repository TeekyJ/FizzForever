using System.Collections.Generic;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// The playable arena. It owns the ground, the glowing border and the
    /// scattered obstacles that both the player and the enemies have to walk
    /// around.
    /// </summary>
    public class Arena : MonoBehaviour
    {
        public static Arena Instance { get; private set; }

        [Header("Bounds")]
        [Tooltip("Half size of the square arena in world units.")]
        public float HalfSize = 46f;

        [Tooltip("Radius of the soft border that pushes units back inside.")]
        public float WallPadding = 1.5f;

        public List<Obstacle> Obstacles { get; } = new List<Obstacle>();

        private Texture2D _groundTexture;

        /// <summary>A circular block the player and enemies collide with.</summary>
        [System.Serializable]
        public class Obstacle
        {
            public Vector2 Position;
            public float Radius = 1.6f;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Builds the ground, the border and the obstacle layout.</summary>
        public void Build(float halfSize, int obstacleCount)
        {
            HalfSize = halfSize;
            Obstacles.Clear();

            BuildGround();
            BuildWalls();
            BuildObstacles(obstacleCount);
        }

        private void BuildGround()
        {
            GameObject ground = new GameObject("Ground");
            ground.transform.SetParent(transform, false);
            ground.transform.localPosition = Vector3.zero;

            SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateGroundSprite(HalfSize * 2f);
            renderer.sortingOrder = -100;
            renderer.color = Color.white;

            // Soft blue wash on top of the ground. The grid lines themselves are
            // baked into the ground texture, so this layer only tints it.
            //
            // This used to be a tiled sprite renderer. The white sprite is 8x8
            // pixels (0.125 units at 64 pixels per unit), so tiling it over the
            // 116 unit wide arena asked Unity for 928 x 928 tiles: 3,444,736
            // vertices and 5,167,104 indices, far past the 16 bit limit of the
            // sprite mesh. Unity refused to build it and logged "Cannot
            // generate 9 slice most likely because the size is too big".
            // Tiling a solid texture only ever produced a flat wash anyway, so a
            // single stretched quad looks the same and costs four vertices.
            GameObject grid = new GameObject("Grid");
            grid.transform.SetParent(ground.transform, false);
            grid.transform.localPosition = new Vector3(0f, 0f, 0.01f);
            SpriteRenderer gridRenderer = grid.AddComponent<SpriteRenderer>();
            gridRenderer.sprite = SpriteFactory.White;
            gridRenderer.color = new Color(0.55f, 0.85f, 1f, 0.05f);
            gridRenderer.sortingOrder = -99;
            gridRenderer.drawMode = SpriteDrawMode.Simple;

            float washScale = HalfSize * 2f / SpriteFactory.WhiteSize;
            grid.transform.localScale = new Vector3(washScale, washScale, 1f);
        }

        private void BuildWalls()
        {
            Color neon = new Color(0.35f, 0.85f, 1f, 0.75f);
            CreateWall("WallNorth", new Vector3(0f, HalfSize + 0.35f, 0f), new Vector2(HalfSize * 2f + 1.4f, 0.7f), neon);
            CreateWall("WallSouth", new Vector3(0f, -HalfSize - 0.35f, 0f), new Vector2(HalfSize * 2f + 1.4f, 0.7f), neon);
            CreateWall("WallEast", new Vector3(HalfSize + 0.35f, 0f, 0f), new Vector2(0.7f, HalfSize * 2f + 1.4f), neon);
            CreateWall("WallWest", new Vector3(-HalfSize - 0.35f, 0f, 0f), new Vector2(0.7f, HalfSize * 2f + 1.4f), neon);
        }

        private void CreateWall(string name, Vector3 position, Vector2 size, Color color)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(transform, false);
            wall.transform.localPosition = position;
            wall.transform.localScale = new Vector3(size.x, size.y, 1f);

            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Rounded;
            renderer.color = color;
            renderer.sortingOrder = -50;
        }

        private void BuildObstacles(int count)
        {
            System.Random random = new System.Random(20240);
            for (int i = 0; i < count; i++)
            {
                Vector2 position;
                int attempts = 0;
                do
                {
                    position = new Vector2(
                        (float)(random.NextDouble() * 2d - 1d) * (HalfSize - 6f),
                        (float)(random.NextDouble() * 2d - 1d) * (HalfSize - 6f));
                    attempts++;
                }
                while (attempts < 20 && Vector2.Distance(position, Vector2.zero) < 9f);

                Obstacle obstacle = new Obstacle
                {
                    Position = position,
                    Radius = 1.3f + (float)random.NextDouble() * 1.3f
                };
                Obstacles.Add(obstacle);
                CreateObstacleVisual(obstacle);
            }
        }

        private void CreateObstacleVisual(Obstacle obstacle)
        {
            Transform flat = GameWorld.Instance != null
                ? GameWorld.Instance.CreateFlat(transform, "Block", 0.02f)
                : transform;

            flat.localPosition = new Vector3(obstacle.Position.x, obstacle.Position.y, 0.02f);

            SpriteRenderer renderer = flat.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Rounded;
            renderer.color = new Color(0.16f, 0.12f, 0.3f, 0.95f);
            renderer.sortingOrder = -10;

            float scale = obstacle.Radius * 2f;
            flat.localScale = new Vector3(scale, scale, 1f);

            Transform rim = GameWorld.Instance != null
                ? GameWorld.Instance.CreateFlat(transform, "Rim", 0.015f)
                : flat;

            rim.localPosition = new Vector3(obstacle.Position.x, obstacle.Position.y, 0.015f);
            rim.localScale = new Vector3(scale * 1.14f, scale * 1.14f, 1f);

            SpriteRenderer rimRenderer = rim.gameObject.AddComponent<SpriteRenderer>();
            rimRenderer.sprite = SpriteFactory.Rounded;
            rimRenderer.color = new Color(0.6f, 0.4f, 1f, 0.55f);
            rimRenderer.sortingOrder = -9;
        }

        /// <summary>Creates the ground texture with a grid and a soft vignette.</summary>
        private Sprite CreateGroundSprite(float size)
        {
            const int resolution = 1024;
            Color[] pixels = new Color[resolution * resolution];

            Color deep = new Color(0.06f, 0.05f, 0.12f, 1f);
            Color deepAlt = new Color(0.07f, 0.06f, 0.15f, 1f);
            Color grid = new Color(0.35f, 0.65f, 0.95f, 0.5f);
            Color edge = new Color(0.55f, 0.25f, 0.95f, 0.85f);

            float unitsPerPixel = size / resolution;
            float gridStep = 6f;
            float half = size * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float wx = (x + 0.5f) * unitsPerPixel - half;
                    float wy = (y + 0.5f) * unitsPerPixel - half;

                    bool lineX = Mathf.Abs(Mathf.Repeat(wx + gridStep * 0.5f, gridStep) - gridStep * 0.5f) < 0.07f;
                    bool lineY = Mathf.Abs(Mathf.Repeat(wy + gridStep * 0.5f, gridStep) - gridStep * 0.5f) < 0.07f;

                    Color color = ((x / 32 + y / 32) % 2 == 0) ? deep : deepAlt;
                    if (lineX || lineY) color = Color.Lerp(color, grid, 0.7f);

                    float edgeDistance = Mathf.Min(half - Mathf.Abs(wx), half - Mathf.Abs(wy));
                    if (edgeDistance < 1.1f) color = Color.Lerp(color, edge, Mathf.Clamp01(1f - edgeDistance / 1.1f));

                    pixels[y * resolution + x] = color;
                }
            }

            _groundTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            _groundTexture.SetPixels(pixels);
            _groundTexture.Apply();
            _groundTexture.filterMode = FilterMode.Bilinear;
            _groundTexture.wrapMode = TextureWrapMode.Clamp;

            return Sprite.Create(
                _groundTexture,
                new Rect(0f, 0f, resolution, resolution),
                new Vector2(0.5f, 0.5f),
                resolution / size,
                0,
                SpriteMeshType.FullRect);
        }

        /// <summary>Keeps a position inside the arena walls.</summary>
        public Vector3 ClampToBounds(Vector3 position, float radius)
        {
            float limit = HalfSize - radius - WallPadding;
            Vector3 clamped = position;
            clamped.x = Mathf.Clamp(clamped.x, -limit, limit);
            clamped.y = Mathf.Clamp(clamped.y, -limit, limit);
            return clamped;
        }

        /// <summary>Pushes a position out of every obstacle it overlaps.</summary>
        public Vector3 PushOutOfObstacles(Vector3 position, float radius)
        {
            Vector3 result = position;
            for (int i = 0; i < Obstacles.Count; i++)
            {
                Obstacle obstacle = Obstacles[i];
                Vector2 delta = new Vector2(result.x - obstacle.Position.x, result.y - obstacle.Position.y);
                float minDistance = obstacle.Radius + radius;
                float distance = delta.magnitude;
                if (distance >= minDistance || distance < 0.0001f) continue;

                Vector2 push = delta / distance * (minDistance - distance);
                result.x += push.x;
                result.y += push.y;
            }
            return result;
        }

        /// <summary>Random point inside the arena, used for spawning and pickups.</summary>
        public Vector2 RandomPointInside(System.Random random)
        {
            return new Vector2(
                (float)(random.NextDouble() * 2d - 1d) * (HalfSize - 3f),
                (float)(random.NextDouble() * 2d - 1d) * (HalfSize - 3f));
        }
    }
}
