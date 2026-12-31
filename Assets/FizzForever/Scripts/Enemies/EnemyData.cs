using UnityEngine;

namespace FizzForever.Enemies
{
    public enum EnemyKind
    {
        Grunt,
        Runner,
        Brute,
        Caster,
        Boss
    }

    /// <summary>Base values of an enemy type plus the difficulty scaling.</summary>
    public class EnemyData
    {
        public EnemyKind Kind;
        public string DisplayName = "Grunt";

        public float MaxHealth = 30f;
        public float MoveSpeed = 2.4f;
        public float Damage = 8f;
        public float Radius = 0.45f;
        public float Scale = 1f;

        public int Gold = 1;
        public float Experience = 3f;

        public float AttackInterval = 0.9f;
        public bool Ranged;
        public float ProjectileSpeed = 9f;
        public float ProjectileRange = 8f;
        public float PreferredDistance = 5.5f;

        public bool IsBoss;

        /// <summary>Builds the stats of an enemy for the given difficulty (minutes played).</summary>
        public static EnemyData Create(EnemyKind kind, float difficulty)
        {
            EnemyData data = new EnemyData { Kind = kind };

            switch (kind)
            {
                case EnemyKind.Grunt:
                    data.DisplayName = "Minion";
                    data.MaxHealth = 26f;
                    data.MoveSpeed = 2.5f;
                    data.Damage = 8f;
                    data.Radius = 0.45f;
                    data.Scale = 1f;
                    data.Gold = 1;
                    data.Experience = 3f;
                    break;

                case EnemyKind.Runner:
                    data.DisplayName = "Sprinter";
                    data.MaxHealth = 16f;
                    data.MoveSpeed = 4.4f;
                    data.Damage = 6f;
                    data.Radius = 0.38f;
                    data.Scale = 0.85f;
                    data.Gold = 1;
                    data.Experience = 3.5f;
                    data.AttackInterval = 0.7f;
                    break;

                case EnemyKind.Brute:
                    data.DisplayName = "Juggernaut";
                    data.MaxHealth = 110f;
                    data.MoveSpeed = 1.75f;
                    data.Damage = 17f;
                    data.Radius = 0.7f;
                    data.Scale = 1.55f;
                    data.Gold = 4;
                    data.Experience = 12f;
                    data.AttackInterval = 1.2f;
                    break;

                case EnemyKind.Caster:
                    data.DisplayName = "Hex Caster";
                    data.MaxHealth = 40f;
                    data.MoveSpeed = 2.1f;
                    data.Damage = 9f;
                    data.Radius = 0.45f;
                    data.Scale = 1f;
                    data.Gold = 2;
                    data.Experience = 6f;
                    data.Ranged = true;
                    data.ProjectileSpeed = 8.5f;
                    data.ProjectileRange = 8.5f;
                    data.PreferredDistance = 5.5f;
                    data.AttackInterval = 1.6f;
                    break;

                case EnemyKind.Boss:
                    data.DisplayName = "Void Baron";
                    data.MaxHealth = 2600f;
                    data.MoveSpeed = 1.85f;
                    data.Damage = 26f;
                    data.Radius = 1.35f;
                    data.Scale = 2.6f;
                    data.Gold = 60;
                    data.Experience = 120f;
                    data.AttackInterval = 1.1f;
                    data.IsBoss = true;
                    break;
            }

            // Difficulty scaling: enemies get tougher the longer the run lasts.
            float healthScale = 1f + difficulty * 0.55f;
            float damageScale = 1f + difficulty * 0.22f;

            data.MaxHealth *= healthScale;
            data.Damage *= damageScale;
            data.Experience *= 1f + difficulty * 0.12f;

            return data;
        }
    }
}
