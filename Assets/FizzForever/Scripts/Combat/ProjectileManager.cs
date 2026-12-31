using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>Creates and recycles every projectile in the game.</summary>
    public class ProjectileManager : MonoBehaviour
    {
        public static ProjectileManager Instance { get; private set; }

        private GameObjectPool _pool;
        private Transform _root;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (GameWorld.Instance != null)
            {
                _root = GameWorld.Instance.ProjectileRoot;
            }

            if (_root == null)
            {
                GameObject go = new GameObject("ProjectileRoot");
                go.transform.SetParent(transform, false);
                _root = go.transform;
            }

            _pool = new GameObjectPool(CreateProjectile, _root, 24);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private static GameObject CreateProjectile()
        {
            GameObject go = new GameObject("Projectile");

            Transform body = GameWorld.Instance != null
                ? GameWorld.Instance.CreateBillboard(go.transform, "Body", 0.55f)
                : go.transform;

            SpriteRenderer renderer = body.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Ring;
            renderer.sortingOrder = 350;

            go.AddComponent<Projectile>();
            return go;
        }

        /// <summary>Spawns a projectile at the given gameplay position.</summary>
        public Projectile Spawn(Vector2 position, Vector2 direction, float speed, float damage, float lifetime,
            int pierce, Color tint, float scale, bool enemyBolt, bool homing = false, Transform target = null,
            float knockback = 2f, float slowMultiplier = 1f, float slowDuration = 0f, float burnDamagePerSecond = 0f)
        {
            if (_pool == null)
            {
                _pool = new GameObjectPool(CreateProjectile, _root, 8);
            }

            GameObject go = _pool.Get(Vector3.zero, Quaternion.identity);
            go.transform.SetParent(_root, false);
            go.transform.localRotation = Quaternion.identity;
            GameWorld.SetLocal2D(go.transform, position);

            Projectile projectile = go.GetComponent<Projectile>();
            projectile.Launch(direction, speed, damage, lifetime, pierce, tint, scale, enemyBolt, homing, target,
                knockback, slowMultiplier, slowDuration, burnDamagePerSecond);
            return projectile;
        }

        /// <summary>Returns a projectile to the pool.</summary>
        public void Release(Projectile projectile)
        {
            if (projectile == null) return;
            if (_pool == null)
            {
                Destroy(projectile.gameObject);
                return;
            }

            _pool.Release(projectile.gameObject);
        }

        /// <summary>Clears every live projectile.</summary>
        public void Clear()
        {
            if (_pool == null) return;

            Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsSortMode.None);
            for (int i = 0; i < projectiles.Length; i++)
            {
                if (projectiles[i] != null) _pool.Release(projectiles[i].gameObject);
            }
        }
    }
}
