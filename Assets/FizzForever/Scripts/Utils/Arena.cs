using System.Collections.Generic;
using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// The playable arena. It owns the ground, the boundary and the scattered
    /// obstacles that both the player and the enemies have to walk around.
    /// </summary>
    public class Arena : MonoBehaviour
    {
        public static Arena Instance { get; private set; }

        [Header("Bounds")]
        [Tooltip("Half size of the square arena in world units.")]
        public float HalfSize = 58f;

        [Tooltip("Radius of the soft border that pushes units back inside.")]
        public float WallPadding = 1.5f;

        public List<Obstacle> Obstacles { get; } = new List<Obstacle>();

        private Texture2D _groundTexture;

        /// <summary>A circular rock the player and enemies collide with.</summary>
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

        /// <summary>Builds the ground, the wall visuals and the obstacle layout.</summary>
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
            ground.transform.position = Vector3.zero;

            SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateGroundSprite(HalfSize * 2f);
            renderer.sortingOrder = -100;
            renderer.color = Color.white;

            GameObject grid = new GameObject("Grid");
            grid.transform.SetParent(ground.transform, false);
            SpriteRenderer gridRenderer = grid.AddComponent<SpriteRenderer>();
            gridRenderer.sprite = SpriteFactory.White;
            gridRenderer.color = new Color(1f, 1f, 1f, 0.03f);
            gridRenderer.sortingOrder = -99;
            gridRenderer.drawMode = SpriteDrawMode.Tiled;
            gridRenderer.size = new Vector2(HalfSize * 2f, HalfSize * 2f);
            gridRenderer.tileMode = SpriteTileMode.Continuous;
        }

        private void BuildWalls()
        {
            CreateWall("WallNorth", new Vector3(0f, HalfSize + 0.5f, 0f), new Vector2(HalfSize * 2f + 2f, 1f));
            CreateWall("WallSouth", new Vector3(0f, -HalfSize - 0.5f, 0f), new Vector2(HalfSize * 2f + 2f, 1f));
            CreateWall("WallEast", new Vector3(HalfSize + 0.5f, 0f, 0f), new Vector2(1f, HalfSize * 2f + 2f));
            CreateWall("WallWest", new Vector3(-HalfSize - 0.5f, 0f, 0f), new Vector2(1f, HalfSize * 2f + 2f));
        }

        private void CreateWall(string name, Vector3 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(transform, false);
            wall.transform.position = position;
            wall.transform.localScale = new Vector3(size.x, size.y, 1f);

            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Rounded;
            renderer.color = new Color(0.16f, 0.26f, 0.42f, 1f);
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
            GameObject rock = new GameObject("Rock");
            rock.transform.SetParent(transform, false);
            rock.transform.position = new Vector3(obstacle.Position.x, obstacle.Position.y, 0f);

            SpriteRenderer renderer = rock.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Brute;
            renderer.color = new Color(0.45f, 0.52f, 0.66f);
            renderer.sortingOrder = -10;

            float scale = obstacle.Radius * 2f;
            rock.transform.localScale = new Vector3(scale, scale, 1f);

            GameObject shadow = new GameObject("RockShadow");
            shadow.transform.SetParent(rock.transform, false);
            shadow.transform.localPosition = new Vector3(0f, -obstacle.Radius * 0.35f, 0.1f);
            shadow.transform.localScale = new Vector3(1.15f, 0.75f, 1f);
            SpriteRenderer shadowRenderer = shadow.AddComponent<SpriteRenderer>();
            shadowRenderer.sprite = SpriteFactory.Shadow;
            shadowRenderer.color = new Color(0f, 0f, 0f, 0.35f);
            shadowRenderer.sortingOrder = -11;
        }

        /// <summary>Creates the ground texture with a grid and a soft vignette.</summary>
        private Sprite CreateGroundSprite(float size)
        {
            const int resolution = 1024;
            Color[] pixels = new Color[resolution * resolution];

            Color deep = new Color(0.07f, 0.13f, 0.19f, 1f);
            Color deepAlt = new Color(0.08f, 0.15f, 0.22f, 1f);
            Color grid = new Color(0.16f, 0.29f, 0.4f, 0.55f);
            Color edge = new Color(0.22f, 0.45f, 0.62f, 0.85f);

            float unitsPerPixel = size / resolution;
            float gridStep = 8f;
            float half = size * 0.5f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float wx = (x + 0.5f) * unitsPerPixel - half;
                    float wy = (y + 0.5f) * unitsPerPixel - half;

                    bool lineX = Mathf.Abs(Mathf.Repeat(wx + gridStep * 0.5f, gridStep) - gridStep * 0.5f) < 0.06f;
                    bool lineY = Mathf.Abs(Mathf.Repeat(wy + gridStep * 0.5f, gridStep) - gridStep * 0.5f) < 0.06f;

                    Color color = ((x / 32 + y / 32) % 2 == 0) ? deep : deepAlt;
                    if (lineX || lineY) color = Color.Lerp(color, grid, 0.75f);

                    float edgeDistance = Mathf.Min(half - Mathf.Abs(wx), half - Mathf.Abs(wy));
                    if (edgeDistance < 1.2f) color = Color.Lerp(color, edge, Mathf.Clamp01(1f - edgeDistance / 1.2f));

                    pixels[y * resolution + x] = color;
                }
            }

            _groundTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            _groundTexture.SetPixels(pixels);
            _groundTexture.Apply();
            _groundTexture.filterMode = FilterMode.Bilinear;
            _groundTexture.wrapMode = TextureWrapMode.Clamp;

            Sprite sprite = Sprite.Create(
                _groundTexture,
                new Rect(0f, 0f, resolution, resolution),
                new Vector2(0.5f, 0.5f),
                resolution / size,
                0,
                SpriteMeshType.FullRect);
            return sprite;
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
