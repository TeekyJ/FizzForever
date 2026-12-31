using System.Collections.Generic;
using UnityEngine;

namespace FizzForever.Enemies
{
    /// <summary>Keeps track of every living enemy so lookups stay cheap.</summary>
    public static class EnemyRegistry
    {
        private static readonly List<EnemyController> _enemies = new List<EnemyController>();

        /// <summary>All living enemies.</summary>
        public static IReadOnlyList<EnemyController> All => _enemies;

        /// <summary>Number of enemies currently alive.</summary>
        public static int Count => _enemies.Count;

        public static void Register(EnemyController enemy)
        {
            if (enemy == null) return;
            if (_enemies.Contains(enemy)) return;
            _enemies.Add(enemy);
        }

        public static void Unregister(EnemyController enemy)
        {
            if (enemy == null) return;
            _enemies.Remove(enemy);
        }

        public static void Clear()
        {
            _enemies.Clear();
        }

        /// <summary>Finds the closest living enemy within the given radius.</summary>
        public static EnemyController FindNearest(Vector3 origin, float maxDistance)
        {
            EnemyController best = null;
            float bestSqr = maxDistance * maxDistance;

            for (int i = 0; i < _enemies.Count; i++)
            {
                EnemyController enemy = _enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                float sqr = ((Vector2)enemy.transform.position - (Vector2)origin).sqrMagnitude;
                if (sqr >= bestSqr) continue;

                bestSqr = sqr;
                best = enemy;
            }

            return best;
        }

        /// <summary>Finds the enemy closest to a point, used when clicking on one.</summary>
        public static EnemyController FindAt(Vector2 point, float radius)
        {
            EnemyController best = null;
            float bestSqr = radius * radius;

            for (int i = 0; i < _enemies.Count; i++)
            {
                EnemyController enemy = _enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                Vector2 position = View.GameWorld.ToLocal2D(enemy.transform);
                float sqr = (position - point).sqrMagnitude;
                if (sqr > bestSqr) continue;

                bestSqr = sqr;
                best = enemy;
            }

            return best;
        }

        /// <summary>Returns every enemy inside the given radius.</summary>
        public static List<EnemyController> FindInRadius(Vector3 origin, float radius, List<EnemyController> results)
        {
            if (results == null) results = new List<EnemyController>();
            results.Clear();

            float sqr = radius * radius;
            for (int i = 0; i < _enemies.Count; i++)
            {
                EnemyController enemy = _enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (((Vector2)enemy.transform.position - (Vector2)origin).sqrMagnitude <= sqr)
                {
                    results.Add(enemy);
                }
            }

            return results;
        }
    }
}
