using FizzForever.Utils;
using UnityEngine;

namespace FizzForever.Combat
{
    /// <summary>Creates and recycles every projectile in the game.</summary>
    public class ProjectileManager : MonoBehaviour
    {
        public static ProjectileManager Instance { get; private set; }

        private GameObjectPool _pool;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _pool = new GameObjectPool(CreateProjectile, transform, 32);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private static GameObject CreateProjectile()
        {
            GameObject go = new GameObject("Projectile");
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Ring;
            renderer.sortingOrder = 250;
            return go;
        }

        /// <summary>Spawns a projectile at the given position.</summary>
        public Projectile Spawn(Vector2 position, Vector2 direction, float speed, float damage, float lifetime,
            int pierce, Color tint, float scale, bool enemyBolt, bool homing = false, Transform target = null, float knockback = 2f)
        {
            if (_pool == null)
            {
                _pool = new GameObjectPool(CreateProjectile, transform, 8);
            }

            GameObject go = _pool.Get(position, Quaternion.identity);
            Projectile projectile = go.GetComponent<Projectile>();
            projectile.Launch(direction, speed, damage, lifetime, pierce, tint, scale, enemyBolt, homing, target, knockback);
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
