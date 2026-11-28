using SnowballRush.Gameplay;
using SnowballRush.Rendering;
using UnityEngine;

namespace SnowballRush.Effects
{
    [RequireComponent(typeof(GameFlow))]
    public sealed class ImpactEffects : MonoBehaviour
    {
        [SerializeField] CameraFollow _cameraFollow;
        [SerializeField] Snowball _snowball;
        [Tooltip("One burst particle, modelled at scale 1. Its colour is set per burst.")]
        [SerializeField] Debris _particlePrefab;

        [Header("Shake")]
        [SerializeField] float _hitShake = 0.35f;
        [SerializeField] float _smashShake = 0.45f;

        GameEvents _events;
        ParticlePool _particles;

        void Awake()
        {
            Debug.Assert(_particlePrefab != null, "ImpactEffects has no Particle Prefab.", this);
            Debug.Assert(_cameraFollow != null && _snowball != null, "ImpactEffects is missing scene references.", this);
            _events = GetComponent<IGameSession>().Events;
            var root = new GameObject("Particles").transform;
            root.SetParent(transform, false);
            _particles = new ParticlePool(root, _particlePrefab);
        }

        void OnEnable()
        {
            var e = _events;
            e.Collected += OnCollected;
            e.ObstacleHit += OnObstacleHit;
            e.WallSmashed += OnWallSmashed;
            e.WallBlocked += OnWallBlocked;
            e.SnowballMelted += OnMelted;
            e.RunCompleted += OnRunCompleted;
        }

        void OnDisable()
        {
            var e = _events;
            e.Collected -= OnCollected;
            e.ObstacleHit -= OnObstacleHit;
            e.WallSmashed -= OnWallSmashed;
            e.WallBlocked -= OnWallBlocked;
            e.SnowballMelted -= OnMelted;
            e.RunCompleted -= OnRunCompleted;
        }

        void OnCollected(TrackObject source, Vector3 position, int combo) => Burst(source.Feedback, position);

        void OnObstacleHit(TrackObject source, Vector3 position, bool tookDamage)
        {
            // A free smash (inside the hit grace period) is a smaller burst.
            Burst(source.Feedback, position, tookDamage ? 1f : 0.75f);
            if (!tookDamage) return;

            // Damage is about the ball, so this part is the same for every obstacle.
            _particles.Burst(_snowball.transform.position, Palette.Snow, 14, 7f, 0.25f);
            _cameraFollow.Shake(_hitShake, 0.25f);
        }

        void Burst(in ContactFeedback feedback, Vector3 position, float countScale = 1f)
        {
            int count = Mathf.RoundToInt(feedback.BurstCount * countScale);
            if (count <= 0) return;
            _particles.Burst(position, feedback.BurstColor, count, feedback.BurstSpeed, feedback.BurstSize);
        }

        void OnWallSmashed(SmashWall wall, Vector3 hitPoint)
        {
            _particles.Burst(hitPoint + Vector3.forward * _snowball.Radius, Palette.Snow, 10, 8f);
            _cameraFollow.Shake(_smashShake, 0.2f);
        }

        void OnWallBlocked() => _cameraFollow.Shake(0.2f, 0.15f);

        void OnMelted(Vector3 position) => _particles.Burst(position, Palette.Snow, 25, 7f, 0.3f);

        void OnRunCompleted(Vector3 position)
        {
            var confetti = position + Vector3.up * 2f;
            _particles.Burst(confetti, Palette.Finish, 30, 10f, 0.25f);
            _particles.Burst(confetti, Palette.Gem, 30, 10f, 0.25f);
        }
    }
}
