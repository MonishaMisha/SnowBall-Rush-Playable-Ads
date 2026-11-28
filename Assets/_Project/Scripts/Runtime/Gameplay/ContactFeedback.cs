using System;
using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>Synthesised sound effects (see SfxBank). <see cref="None"/> plays nothing.</summary>
    public enum Sfx { None, Pickup, Gem, Hit, Smash, Click, Win, Fail }

    /// <summary>
    /// How a track object looks and sounds when the ball touches it. Lives on the prefab so a new
    /// object type needs no changes to ImpactEffects or AudioFeedback.
    /// </summary>
    [Serializable]
    public struct ContactFeedback
    {
        [Header("Particle burst")]
        public Color BurstColor;
        [Min(0)] public int BurstCount;
        public float BurstSpeed;
        [Tooltip("Particle size in world units.")]
        public float BurstSize;

        [Header("Sound")]
        public Sfx Sound;
        public float Pitch;
        [Tooltip("Pitch added per step of the pickup combo (capped in AudioFeedback).")]
        public float PitchPerCombo;
    }
}
