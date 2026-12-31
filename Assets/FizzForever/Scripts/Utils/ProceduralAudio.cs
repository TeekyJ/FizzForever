using System;
using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// Tiny synthesiser that builds the game's sound effects from scratch so the
    /// project needs no audio assets either.
    /// </summary>
    public static class ProceduralAudio
    {
        private const int SampleRate = 44100;

        private static AudioClip _hit;
        private static AudioClip _shoot;
        private static AudioClip _kill;
        private static AudioClip _hurt;
        private static AudioClip _levelUp;
        private static AudioClip _click;
        private static AudioClip _boss;
        private static AudioClip _gameOver;
        private static AudioClip _victory;

        private static AudioSource _source;

        public static AudioClip Hit => _hit ?? (_hit = Build("hit", 0.12f, t => Noise(t) * Envelope(t, 0.12f) * 0.6f));
        public static AudioClip Shoot => _shoot ?? (_shoot = Build("shoot", 0.14f, t => Sweep(t, 880f, 320f) * Envelope(t, 0.14f) * 0.35f));
        public static AudioClip Kill => _kill ?? (_kill = Build("kill", 0.22f, t => (Sweep(t, 520f, 140f) + Noise(t) * 0.3f) * Envelope(t, 0.22f) * 0.5f));
        public static AudioClip Hurt => _hurt ?? (_hurt = Build("hurt", 0.26f, t => Sweep(t, 300f, 110f) * Envelope(t, 0.26f) * 0.55f));
        public static AudioClip LevelUp => _levelUp ?? (_levelUp = Build("levelup", 0.7f, t => Arpeggio(t)));
        public static AudioClip Click => _click ?? (_click = Build("click", 0.07f, t => Sweep(t, 1400f, 900f) * Envelope(t, 0.07f) * 0.4f));
        public static AudioClip Boss => _boss ?? (_boss = Build("boss", 1.1f, t => LowRumble(t)));
        public static AudioClip GameOver => _gameOver ?? (_gameOver = Build("gameover", 1.4f, t => Descending(t)));
        public static AudioClip Victory => _victory ?? (_victory = Build("victory", 1.6f, t => Ascending(t)));

        /// <summary>Plays a clip on the shared effects source.</summary>
        public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (clip == null) return;
            EnsureSource();
            _source.pitch = Mathf.Clamp(pitch, 0.1f, 3f);
            _source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private static void EnsureSource()
        {
            if (_source != null) return;
            GameObject go = new GameObject("SFX");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _source = go.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
        }

        // ------------------------------------------------------------------ //
        // Synthesis helpers
        // ------------------------------------------------------------------ //

        private static float Envelope(float t, float duration)
        {
            float attack = Mathf.Min(0.01f, duration * 0.2f);
            if (t < attack) return t / attack;
            return Mathf.Clamp01(1f - (t - attack) / Mathf.Max(0.0001f, duration - attack));
        }

        private static float Noise(float t)
        {
            return Mathf.PerlinNoise(t * 91.7f, t * 37.3f) * 2f - 1f;
        }

        private static float Sweep(float t, float from, float to)
        {
            float k = Mathf.Clamp01(t / 0.2f);
            float freq = Mathf.Lerp(from, to, k);
            return Mathf.Sin(2f * Mathf.PI * freq * t);
        }

        private static float Arpeggio(float t)
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            int index = Mathf.Min(notes.Length - 1, Mathf.FloorToInt(t / 0.16f));
            float local = Mathf.Repeat(t, 0.16f);
            float value = Mathf.Sin(2f * Mathf.PI * notes[index] * t) * 0.6f;
            return value * Envelope(local, 0.16f);
        }

        private static float LowRumble(float t)
        {
            float value = Mathf.Sin(2f * Mathf.PI * (70f - 30f * t) * t);
            value += Mathf.Sin(2f * Mathf.PI * 43f * t) * 0.6f;
            return value * 0.35f * Envelope(t, 1.1f);
        }

        private static float Descending(float t)
        {
            float freq = Mathf.Lerp(440f, 110f, Mathf.Clamp01(t / 1.2f));
            return Mathf.Sin(2f * Mathf.PI * freq * t) * 0.4f * Envelope(t, 1.4f);
        }

        private static float Ascending(float t)
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f };
            int index = Mathf.Min(notes.Length - 1, Mathf.FloorToInt(t / 0.3f));
            float local = Mathf.Repeat(t, 0.3f);
            return Mathf.Sin(2f * Mathf.PI * notes[index] * t) * 0.45f * Envelope(local, 0.3f);
        }

        private static AudioClip Build(string name, float duration, Func<float, float> generator)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                data[i] = Mathf.Clamp(generator(t), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create("sfx_" + name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
