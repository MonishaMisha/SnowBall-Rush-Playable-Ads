using SnowballRush.Gameplay;
using UnityEngine;

namespace SnowballRush
{
    [CreateAssetMenu(menuName = "Snowball Rush/Game Settings", fileName = "GameSettings")]
    public sealed class GameSettings : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] float _forwardSpeed = 10f;
        [Tooltip("World units moved for a drag across the full screen width.")]
        [SerializeField] float _steerRange = 9f;
        [SerializeField] float _trackHalfWidth = 3.2f;

        [Header("Snowball")]
        [SerializeField] float _startSize = 1.2f;
        [Tooltip("Below this the snowball melts and the run is lost.")]
        [SerializeField] float _minSize = 0.5f;
        [SerializeField] float _maxSize = 3f;
        [SerializeField] float _growPerPickup = 0.08f;
        [SerializeField] float _shrinkPerHit = 0.25f;
        [Tooltip("Rocks touched within this window after a hit are smashed for free. " +
                 "Without it a double-rock row can end a run in a single frame.")]
        [SerializeField] float _hitGracePeriod = 0.6f;

        [Header("Level")]
        [SerializeField] int _seed = 1337;
        [SerializeField] float _trackLength = 170f;
        [SerializeField] float _rowSpacing = 9f;
        [SerializeField, Range(1, 8)] int _wallCount = 5;
        [SerializeField] float _wallCost = 0.32f;

        [Header("Ad")]
        [Tooltip("Hard cap per attempt. Networks reject playables that can run forever.")]
        [SerializeField] float _attemptTimeLimit = 35f;
        [SerializeField] int _retriesAllowed = 1;
        [SerializeField] string _androidStoreUrl = "https://play.google.com/store/apps/details?id=com.example.snowballrush";
        [SerializeField] string _iosStoreUrl = "https://apps.apple.com/app/id0000000000";

        [Header("Rendering")]
        [SerializeField] Material _baseMaterial;
        [Tooltip("What each track piece looks like. Where they go comes from the seeded layout.")]
        [SerializeField] TrackPrefabs _trackPrefabs;

        public float ForwardSpeed => _forwardSpeed;
        public float SteerRange => _steerRange;
        public float TrackHalfWidth => _trackHalfWidth;
        public float LaneSpacing => _trackHalfWidth * 0.62f;

        public float StartSize => _startSize;
        public float MinSize => _minSize;
        public float MaxSize => _maxSize;
        public float GrowPerPickup => _growPerPickup;
        public float ShrinkPerHit => _shrinkPerHit;
        public float HitGracePeriod => _hitGracePeriod;

        public int WallCount => _wallCount;
        public float WallCost => _wallCost;

        public float AttemptTimeLimit => _attemptTimeLimit;
        public int RetriesAllowed => _retriesAllowed;
        public string AndroidStoreUrl => _androidStoreUrl;
        public string IosStoreUrl => _iosStoreUrl;

        public Material BaseMaterial => _baseMaterial;
        public TrackPrefabs TrackPrefabs => _trackPrefabs;

        public LayoutParams LayoutParams => new LayoutParams
        {
            Seed = _seed,
            TrackLength = _trackLength,
            RowSpacing = _rowSpacing,
            LaneSpacing = LaneSpacing,
            WallCount = _wallCount,
        };

        void OnValidate()
        {
            _minSize = Mathf.Clamp(_minSize, 0.1f, _startSize);
            _maxSize = Mathf.Max(_maxSize, _startSize);
        }
    }
}
