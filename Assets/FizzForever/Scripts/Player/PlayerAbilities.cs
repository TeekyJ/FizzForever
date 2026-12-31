using System;
using System.Collections.Generic;
using FizzForever.Combat;
using FizzForever.Core;
using FizzForever.Enemies;
using FizzForever.Utils;
using FizzForever.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace FizzForever.Player
{
    /// <summary>Base class of every active ability of the fighter.</summary>
    public abstract class Ability
    {
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public string Key { get; protected set; }
        public float Cooldown { get; protected set; }
        public float Remaining { get; set; }
        public Color Color { get; protected set; } = new Color(0.4f, 0.8f, 1f);

        public bool IsReady => Remaining <= 0f;

        /// <summary>Fraction of the cooldown that has been used, for the hud.</summary>
        public float CooldownFraction => Cooldown <= 0f ? 0f : Mathf.Clamp01(Remaining / Cooldown);

        protected Ability(string id, string name, string key, string description, float cooldown, Color color)
        {
            Id = id;
            Name = name;
            Key = key;
            Description = description;
            Cooldown = cooldown;
            Color = color;
        }

        /// <summary>Whether the ability can be used right now.</summary>
        public abstract bool CanActivate(PlayerController player);

        /// <summary>Uses the ability.</summary>
        public abstract void Activate(PlayerController player);
    }

    /// <summary>
    /// Holds the four abilities of the fighter and drives their cooldowns.
    /// </summary>
    public class PlayerAbilities : MonoBehaviour
    {
        private PlayerController _controller;
        private readonly List<Ability> _abilities = new List<Ability>();

        /// <summary>All abilities of the fighter.</summary>
        public IReadOnlyList<Ability> Abilities => _abilities;

        public void Initialize(PlayerController controller)
        {
            _controller = controller;

            _abilities.Clear();
            _abilities.Add(new UrchinStrike());
            _abilities.Add(new Playful());
            _abilities.Add(new ChumTheWaters());
            _abilities.Add(new SharkEruption());
        }

        private void Update()
        {
            float cooldownSpeed = 1f + (_controller != null ? _controller.Stats.AbilityCooldownReduction : 0f);

            for (int i = 0; i < _abilities.Count; i++)
            {
                if (_abilities[i].Remaining > 0f)
                {
                    _abilities[i].Remaining = Mathf.Max(0f, _abilities[i].Remaining - Time.deltaTime * cooldownSpeed);
                }
            }

            if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            for (int i = 0; i < _abilities.Count; i++)
            {
                KeyControl key = ResolveKey(keyboard, _abilities[i].Key);
                if (key != null && key.wasPressedThisFrame)
                {
                    TryActivate(_abilities[i]);
                }
            }
        }

        private static KeyControl ResolveKey(Keyboard keyboard, string name)
        {
            switch (name)
            {
                case "Q": return keyboard.qKey;
                case "W": return keyboard.wKey;
                case "E": return keyboard.eKey;
                case "R": return keyboard.rKey;
            }
            return null;
        }

        /// <summary>Uses an ability if it is ready.</summary>
        public bool TryActivate(Ability ability)
        {
            if (ability == null || _controller == null) return false;
            if (!ability.IsReady) return false;
            if (!ability.CanActivate(_controller)) return false;

            ability.Activate(_controller);
            ability.Remaining = ability.Cooldown;
            ProceduralAudio.Play(ProceduralAudio.Click, 0.45f, 1.25f);
            return true;
        }

        /// <summary>Uses an ability by its id, used by the hud buttons.</summary>
        public bool TryActivate(string id)
        {
            for (int i = 0; i < _abilities.Count; i++)
            {
                if (_abilities[i].Id == id) return TryActivate(_abilities[i]);
            }
            return false;
        }
    }

    // ---------------------------------------------------------------------- //
    // The kit
    // ---------------------------------------------------------------------- //

    /// <summary>Q - Urchin Strike: dash forward and cut through everything on the way.</summary>
    public class UrchinStrike : Ability
    {
        public UrchinStrike() : base("q", "Urchin Strike", "Q", "Dash forward, damaging every enemy you cut through", 6f, new Color(0.35f, 0.85f, 1f))
        {
        }

        public override bool CanActivate(PlayerController player)
        {
            return player != null && !player.IsDashing;
        }

        public override void Activate(PlayerController player)
        {
            Vector2 aim = player.Input != null ? player.Input.AimPoint : player.Position;
            Vector2 direction = aim - player.Position;

            if (direction.sqrMagnitude < 0.01f)
            {
                if (player.Input != null && player.Input.HasAttackTarget)
                {
                    direction = GameWorld.ToLocal2D(player.Input.AttackTarget.transform) - player.Position;
                }
                else
                {
                    direction = Vector2.right;
                }
            }

            player.StartDash(direction.normalized, player.Stats.Damage * 0.9f, 0.32f);

            if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.25f);
            ParticleBurst.Spawn(player.transform.position, Color, 10, 8f, 0.35f);
        }
    }

    /// <summary>W - Playful: gain a shield and a burst of movement speed.</summary>
    public class Playful : Ability
    {
        public Playful() : base("w", "Playful", "W", "Become untargetable and gain a shield plus haste", 14f, new Color(0.5f, 1f, 0.75f))
        {
        }

        public override bool CanActivate(PlayerController player)
        {
            return player != null && player.Health != null;
        }

        public override void Activate(PlayerController player)
        {
            float shield = 45f + player.Stats.MaxHealth * 0.12f;
            player.Health.AddShield(shield);
            player.BoostSpeed(1.45f, 2.2f);

            if (player.Visual != null) player.Visual.PlaySquash(-0.2f);
            ParticleBurst.Spawn(player.transform.position, Color, 12, 6f, 0.4f);
        }
    }

    /// <summary>E - Chum the Waters: throw a fish that sticks and slows the target.</summary>
    public class ChumTheWaters : Ability
    {
        public ChumTheWaters() : base("e", "Chum the Waters", "E", "Throw a fish that slows and burns the target", 9f, new Color(1f, 0.7f, 0.35f))
        {
        }

        public override bool CanActivate(PlayerController player)
        {
            return player != null && ProjectileManager.Instance != null;
        }

        public override void Activate(PlayerController player)
        {
            Vector2 aim = player.Input != null ? player.Input.AimPoint : player.Position;
            Vector2 direction = aim - player.Position;
            if (direction.sqrMagnitude < 0.01f) direction = Vector2.right;

            Vector2 origin = player.Position + direction.normalized * 0.6f;

            ProjectileManager.Instance.Spawn(
                origin,
                direction.normalized,
                15f,
                player.Stats.Damage * 0.8f,
                1.8f,
                0,
                new Color(1f, 0.72f, 0.3f),
                1.1f,
                false,
                false,
                null,
                1f,
                0.55f,
                player.Stats.Damage * 0.35f);
        }
    }

    /// <summary>R - Shark Eruption: a shark erupts from the ground under the cursor.</summary>
    public class SharkEruption : Ability
    {
        public SharkEruption() : base("r", "Shark Eruption", "R", "Erupt a shark from the ground, heavy area damage", 28f, new Color(0.95f, 0.35f, 0.45f))
        {
        }

        public override bool CanActivate(PlayerController player)
        {
            return player != null;
        }

        public override void Activate(PlayerController player)
        {
            Vector2 aim = player.Input != null ? player.Input.AimPoint : player.Position;

            GameObject go = new GameObject("SharkEruption");
            go.transform.position = GameWorld.ToWorld(aim);

            SharkEruptionController controller = go.AddComponent<SharkEruptionController>();
            controller.Launch(aim, player.Stats.Damage * 2.4f, player.transform);

            ParticleBurst.Spawn(go.transform.position, Color, 14, 7f, 0.45f);
        }
    }

    /// <summary>Drives the wind up and the eruption of the ultimate.</summary>
    public class SharkEruptionController : MonoBehaviour
    {
        private float _delay = 0.55f;
        private float _damage;
        private Vector2 _position;
        private Transform _source;
        private bool _done;

        /// <summary>Starts the eruption.</summary>
        public void Launch(Vector2 position, float damage, Transform source)
        {
            _position = position;
            _damage = damage;
            _source = source;
        }

        private void Update()
        {
            if (_done) return;

            _delay -= Time.deltaTime;
            if (_delay > 0f) return;

            _done = true;

            const float radius = 3.2f;

            GameObject vfx = new GameObject("Shark");
            vfx.transform.position = transform.position;

            SpriteRenderer renderer = vfx.AddComponent<SpriteRenderer>();
            renderer.sprite = SpriteFactory.Shark;
            renderer.color = new Color(1f, 0.45f, 0.5f);
            renderer.sortingOrder = 270;

            SharkEruptionVfx animation = vfx.AddComponent<SharkEruptionVfx>();
            animation.Play();

            var enemies = EnemyRegistry.FindInRadius(transform.position, radius, new List<EnemyController>());
            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyController enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;

                Vector2 direction = GameWorld.ToLocal2D(enemy.transform) - _position;
                enemy.TakeDamage(new DamageInfo(_damage, direction.normalized, _source, gameObject)
                {
                    Knockback = 6f
                });
            }

            if (CameraRig.Instance != null) CameraRig.Instance.AddShake(0.55f);
            ProceduralAudio.Play(ProceduralAudio.Kill, 0.7f, 0.7f);
            ParticleBurst.Spawn(transform.position, new Color(1f, 0.6f, 0.45f), 26, 11f, 0.55f);

            Destroy(gameObject);
        }
    }

    /// <summary>The shark that erupts from the ground.</summary>
    public class SharkEruptionVfx : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private float _life = 0.8f;

        /// <summary>Starts the animation.</summary>
        public void Play()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float t = 1f - _life / 0.8f;

            Camera camera = Camera.main;
            if (camera != null)
            {
                transform.rotation = Quaternion.LookRotation(camera.transform.position - transform.position, camera.transform.up);
            }

            if (_renderer != null)
            {
                Color color = _renderer.color;
                color.a = 1f - t;
                _renderer.color = color;
                transform.localScale = new Vector3(1f, Mathf.Lerp(0.2f, 1.3f, Mathf.Clamp01(t * 2.2f)), 1f);
            }
        }
    }
}
