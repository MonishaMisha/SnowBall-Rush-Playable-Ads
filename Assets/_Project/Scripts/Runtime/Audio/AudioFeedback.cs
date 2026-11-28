using SnowballRush.Gameplay;
using UnityEngine;

namespace SnowballRush.Audio
{
    [RequireComponent(typeof(GameFlow))]
    public sealed class AudioFeedback : MonoBehaviour
    {
        [SerializeField, Range(1, 12)] int _voices = 6;
        [Tooltip("Pitch climbs with the pickup combo (ContactFeedback.PitchPerCombo), capped at this many steps.")]
        [SerializeField] int _maxComboSteps = 12;

        GameEvents _events;
        SfxBank _bank;
        AudioSource[] _sources;
        int _nextSource;

        void Awake()
        {
            _events = GetComponent<IGameSession>().Events;
            _bank = SfxBank.Synthesize();
            _sources = new AudioSource[_voices];
            for (int i = 0; i < _voices; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _sources[i] = source;
            }
        }

        void OnEnable()
        {
            var e = _events;
            e.RunStarted += OnRunStarted;
            e.Collected += OnCollected;
            e.ObstacleHit += OnObstacleHit;
            e.WallSmashed += OnWallSmashed;
            e.SnowballMelted += OnMelted;
            e.RunCompleted += OnRunCompleted;
            e.CtaClicked += OnCtaClicked;
        }

        void OnDisable()
        {
            var e = _events;
            e.RunStarted -= OnRunStarted;
            e.Collected -= OnCollected;
            e.ObstacleHit -= OnObstacleHit;
            e.WallSmashed -= OnWallSmashed;
            e.SnowballMelted -= OnMelted;
            e.RunCompleted -= OnRunCompleted;
            e.CtaClicked -= OnCtaClicked;
        }

        void OnRunStarted(bool isRetry) => Play(_bank.Click);

        void OnCollected(TrackObject source, Vector3 position, int combo) => Play(source.Feedback, combo);

        void OnObstacleHit(TrackObject source, Vector3 position, bool tookDamage)
        {
            // Taking damage is about the ball, not the obstacle, so it has one sound for every obstacle.
            if (tookDamage)
                Play(_bank.Hit);
            else
                Play(source.Feedback, 0);
        }

        void OnWallSmashed(SmashWall wall, Vector3 hitPoint) => Play(_bank.Smash, 1f + wall.Index * 0.08f);

        void OnMelted(Vector3 position) => Play(_bank.Fail);

        void OnRunCompleted(Vector3 position) => Play(_bank.Win);

        void OnCtaClicked(string source) => Play(_bank.Click);

        void Play(in ContactFeedback feedback, int combo)
        {
            var clip = _bank.Get(feedback.Sound);
            if (clip == null) return;
            float pitch = feedback.Pitch > 0f ? feedback.Pitch : 1f;
            Play(clip, pitch + Mathf.Min(combo, _maxComboSteps) * feedback.PitchPerCombo);
        }

        // Round-robin voices: PlayOneShot can't vary pitch per shot.
        void Play(AudioClip clip, float pitch = 1f)
        {
            var source = _sources[_nextSource];
            _nextSource = (_nextSource + 1) % _sources.Length;
            source.pitch = pitch;
            source.clip = clip;
            source.Play();
        }
    }
}
