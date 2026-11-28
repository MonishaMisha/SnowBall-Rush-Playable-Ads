using System.Collections.Generic;
using SnowballRush.Ads;
using SnowballRush.Gameplay;
using SnowballRush.Rendering;
using UnityEngine;

namespace SnowballRush
{
    /// <summary>
    /// The run's state machine: tutorial, running, finale, ended. Owns the track's lifetime,
    /// retries and the store CTA. Per-attempt rules (gems, combo, hit grace, time limit) live in
    /// <see cref="RunRules"/>; commands from the ad page arrive through <see cref="AdHostReceiver"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameFlow : MonoBehaviour, IGameSession
    {
        const float AutoplayStartDelay = 1.5f;

        enum State { Tutorial, Running, Finale, Ended }

        [SerializeField] GameSettings _settings;
        [SerializeField] Snowball _snowball;
        [SerializeField] CameraFollow _cameraFollow;

        readonly List<TrackObject> _overlaps = new List<TrackObject>();

        GameEvents _events;
        IAdBridge _ads;
        StoreCta _storeCta;
        RunRules _rules;
        LevelLayout _layout;
        Track _track;
        SmashSequence _finale;
        DragSteering _dragSteering;
        AutoPilot _autoPilot;
        ISteering _steering;

        State _state;
        bool _paused;
        int _retriesUsed;
        float _endCardDelay;
        RunResult _pendingResult;

        public GameEvents Events => _events ??= new GameEvents();
        // Lazy like Events, so AdAnalytics can grab it in its own Awake.
        public IAdBridge Ads => _ads ??= new AdBridge();
        public GameSettings Settings => _settings;
        public Snowball Snowball => _snowball;
        public int Gems => _rules?.Gems ?? 0;
        public float Progress => _track == null ? 0f : Mathf.Clamp01(_snowball.transform.position.z / _track.FinishZ);

        void Awake()
        {
            Debug.Assert(_settings != null && _snowball != null && _cameraFollow != null,
                "GameFlow is missing scene references.", this);

            Application.targetFrameRate = 60;
            Input.multiTouchEnabled = false;

            // Without it the ad page can't pause, mute or autoplay the game. It belongs in the
            // scene; this only keeps an older scene working.
            if (!TryGetComponent<AdHostReceiver>(out _))
            {
                Debug.LogWarning("GameFlow: no AdHostReceiver on this GameObject, adding one. Add it in the scene to silence this.", this);
                gameObject.AddComponent<AdHostReceiver>();
            }

            MaterialLibrary.Initialize(_settings.BaseMaterial);
            _snowball.Initialize(_settings);
            _cameraFollow.Target = _snowball;

            _rules = new RunRules(_snowball, _settings, Events);
            _storeCta = new StoreCta(Events, Ads, _settings);
            _dragSteering = new DragSteering(_settings.SteerRange);
            _autoPilot = new AutoPilot(_settings.LaneSpacing);
            _steering = _dragSteering;

            _layout = LevelLayout.Generate(_settings.LayoutParams);
        }

        void Start()
        {
            if (!TryRebuildTrack())
                return;
            ResetRun();
            _state = State.Tutorial;
            Events.RaiseTutorialStarted();
            Ads.NotifyReady();
        }

        void OnDestroy() => _track?.Dispose();

        void Update()
        {
            // Time.timeScale = 0 already freezes the run, but input would still start it from the tutorial.
            if (_paused)
                return;

            float dt = Time.deltaTime;
            switch (_state)
            {
                case State.Tutorial:
                    bool autoStart = _steering == _autoPilot && Time.timeSinceLevelLoad > AutoplayStartDelay;
                    if (autoStart || PointerInput.WasPressedOnGameThisFrame())
                        StartRun(isRetry: false);
                    break;

                case State.Running:
                    TickRun(dt);
                    break;

                case State.Finale:
                    _finale.Tick(dt);
                    if (_finale.IsDone)
                        CompleteRun();
                    break;

                case State.Ended:
                    TickEnded(dt);
                    break;
            }
        }

        public void Retry()
        {
            if (_state != State.Ended || _retriesUsed >= _settings.RetriesAllowed)
                return;

            _retriesUsed++;
            if (!TryRebuildTrack())
                return;
            ResetRun();
            StartRun(isRetry: true);
        }

        public void OpenStore(string source) => _storeCta.Open(source);

        /// <summary>While the ad is hidden or backgrounded: freezes time and ignores input.</summary>
        public void SetPaused(bool paused)
        {
            _paused = paused;
            Time.timeScale = paused ? 0f : 1f;
        }

        /// <summary>Switches between finger steering and the self-playing AutoPilot.</summary>
        public void UseAutopilot(bool on)
        {
            _steering = on ? _autoPilot : (ISteering)_dragSteering;
            _steering.Reset();
        }

        // A track that fails to build (e.g. a prefab missing from TrackPrefabs) stops the game with
        // one clear error, instead of letting the run start and throw every frame.
        bool TryRebuildTrack()
        {
            _track?.Dispose();
            _track = null;
            try
            {
                _track = TrackBuilder.Build(_layout, _settings);
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogException(e, this);
                Debug.LogError("GameFlow: the track couldn't be built, so the game is stopped. Fix the error above and press Play again.", this);
                enabled = false;
                return false;
            }
        }

        void ResetRun()
        {
            _rules.Reset();
            _endCardDelay = 0f;
            _finale = null;
            _snowball.ResetRun();
            _steering.Reset();
            _cameraFollow.Snap();
        }

        void StartRun(bool isRetry)
        {
            _state = State.Running;
            Events.RaiseRunStarted(isRetry);
        }

        void TickRun(float dt)
        {
            _rules.Tick(dt);
            _steering.Tick(_snowball, _track, dt);
            _snowball.Tick(dt);
            ResolveOverlaps();

            if (_snowball.IsMelted)
                Melt();
            else if (_rules.IsOutOfTime)
                EndRun(RunOutcome.TimedOut, delay: 0f);
            else if (_snowball.transform.position.z >= _track.FinishZ)
                EnterFinale();
        }

        // Each object's ContactEffect decides what touching it does, through RunRules.
        void ResolveOverlaps()
        {
            _track.CollectOverlaps(_snowball.transform.position, _snowball.Radius, _overlaps);
            foreach (var obj in _overlaps)
                obj.Contact(_rules);
        }

        void Melt()
        {
            var position = _snowball.transform.position;
            _snowball.gameObject.SetActive(false);
            Events.RaiseSnowballMelted(position);
            EndRun(RunOutcome.Melted, delay: 0.9f);
        }

        void EnterFinale()
        {
            _state = State.Finale;
            _finale = new SmashSequence(_snowball, _track.Walls, _settings.WallCost, Events);
            Events.RaiseFinishReached();
        }

        void CompleteRun()
        {
            Events.RaiseRunCompleted(_snowball.transform.position);
            EndRun(RunOutcome.Won, delay: 0.6f);
        }

        void EndRun(RunOutcome outcome, float delay)
        {
            _state = State.Ended;
            int multiplier = outcome == RunOutcome.Won ? _finale.Multiplier : 1;
            bool canRetry = outcome != RunOutcome.Won && _retriesUsed < _settings.RetriesAllowed;
            _pendingResult = new RunResult(outcome, _rules.Gems, multiplier, canRetry);
            _endCardDelay = delay;
            if (delay <= 0f)
                Events.RaiseRunEnded(_pendingResult);
        }

        void TickEnded(float dt)
        {
            // Let the ball coast to a stop behind the end card.
            if (_snowball.gameObject.activeSelf)
            {
                _snowball.SpeedScale = Mathf.MoveTowards(_snowball.SpeedScale, 0f, dt * 2f);
                _snowball.Tick(dt);
            }

            if (_endCardDelay > 0f)
            {
                _endCardDelay -= dt;
                if (_endCardDelay <= 0f)
                    Events.RaiseRunEnded(_pendingResult);
            }
        }
    }
}
