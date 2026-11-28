using SnowballRush.Gameplay;
using UnityEngine;

namespace SnowballRush.Audio
{
    /// <summary>
    /// Sound effects synthesised at load. Seven short clips as WAV/OGG would be ~60 KB;
    /// generating them is ~100 lines and zero bytes in the build.
    /// </summary>
    public sealed class SfxBank
    {
        const int SampleRate = 22050;

        public AudioClip Pickup { get; private set; }
        public AudioClip Gem { get; private set; }
        public AudioClip Hit { get; private set; }
        public AudioClip Smash { get; private set; }
        public AudioClip Click { get; private set; }
        public AudioClip Win { get; private set; }
        public AudioClip Fail { get; private set; }

        /// <summary>The clip for an <see cref="Sfx"/> id, or null for <see cref="Sfx.None"/>.</summary>
        public AudioClip Get(Sfx sfx)
        {
            switch (sfx)
            {
                case Sfx.Pickup: return Pickup;
                case Sfx.Gem: return Gem;
                case Sfx.Hit: return Hit;
                case Sfx.Smash: return Smash;
                case Sfx.Click: return Click;
                case Sfx.Win: return Win;
                case Sfx.Fail: return Fail;
                default: return null;
            }
        }

        public static SfxBank Synthesize()
        {
            return new SfxBank
            {
                Pickup = Sweep("pickup", 0.08f, 700f, 1100f, noise: 0f, volume: 0.35f),
                Gem = Sweep("gem", 0.18f, 1300f, 1900f, noise: 0f, volume: 0.3f),
                Hit = Sweep("hit", 0.22f, 160f, 60f, noise: 0.7f, volume: 0.6f),
                Smash = Sweep("smash", 0.30f, 120f, 40f, noise: 0.9f, volume: 0.6f),
                Click = Sweep("click", 0.05f, 900f, 900f, noise: 0f, volume: 0.3f),
                Win = Arpeggio("win", 0.11f, 523f, 659f, 784f, 1046f),   // C E G C
                Fail = Arpeggio("fail", 0.14f, 392f, 330f, 262f),        // G E C
            };
        }

        static AudioClip Sweep(string name, float seconds, float fromHz, float toHz, float noise, float volume)
        {
            int count = Mathf.CeilToInt(seconds * SampleRate);
            var data = new float[count];
            var rng = new System.Random(name.Length * 7919);
            float phase = 0f;
            float attackSamples = SampleRate * 0.004f; // 4 ms attack avoids a click

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                phase += 2f * Mathf.PI * Mathf.Lerp(fromHz, toHz, t) / SampleRate;
                float tone = Mathf.Sin(phase) * (1f - noise);
                float hiss = ((float)rng.NextDouble() * 2f - 1f) * noise;
                float envelope = Mathf.Min(1f, i / attackSamples) * (1f - t) * (1f - t);
                data[i] = (tone + hiss) * envelope * volume;
            }
            return ToClip(name, data);
        }

        static AudioClip Arpeggio(string name, float noteSeconds, params float[] notesHz)
        {
            int perNote = Mathf.CeilToInt(noteSeconds * SampleRate);
            int tail = perNote * 2; // let the last note ring
            var data = new float[perNote * notesHz.Length + tail];

            for (int n = 0; n < notesHz.Length; n++)
            {
                bool last = n == notesHz.Length - 1;
                int length = last ? perNote + tail : perNote;
                float phase = 0f;
                for (int i = 0; i < length; i++)
                {
                    float t = i / (float)length;
                    phase += 2f * Mathf.PI * notesHz[n] / SampleRate;
                    // Mostly sine with a little square for a chiptune edge.
                    float wave = Mathf.Sin(phase) * 0.75f + Mathf.Sign(Mathf.Sin(phase)) * 0.25f;
                    data[n * perNote + i] += wave * Mathf.Pow(1f - t, 1.5f) * 0.3f;
                }
            }
            return ToClip(name, data);
        }

        static AudioClip ToClip(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
