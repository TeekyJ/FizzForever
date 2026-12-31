using UnityEngine;

namespace FizzForever.Combat
{
    public enum DamageType
    {
        Physical,
        Magical,
        True
    }

    /// <summary>Everything a hit needs to know about itself.</summary>
    public struct DamageInfo
    {
        public float Amount;
        public DamageType Type;
        public Vector2 Direction;
        public float Knockback;
        public bool IsCrit;
        public Transform Source;
        public GameObject Instigator;

        public DamageInfo(float amount, Vector2 direction, Transform source = null, GameObject instigator = null)
        {
            Amount = amount;
            Type = DamageType.Physical;
            Direction = direction;
            Knockback = 0f;
            IsCrit = false;
            Source = source;
            Instigator = instigator;
        }
    }

    /// <summary>Anything that can be hurt.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        Transform Transform { get; }
        float Radius { get; }
        float HealthFraction { get; }
        void TakeDamage(DamageInfo info);
    }
}
