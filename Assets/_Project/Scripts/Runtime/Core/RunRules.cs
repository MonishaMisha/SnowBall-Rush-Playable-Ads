using SnowballRush.Gameplay;

namespace SnowballRush
{
    /// <summary>What the run rules need from the ball. Snowball implements it; tests use a fake.</summary>
    public interface IRunBall
    {
        void Grow(float amount);
        void TakeHit(float amount);
    }

    /// <summary>
    /// Per-attempt rules state: gems, the pickup combo, the hit grace period and the attempt timer.
    /// Contact effects change the run only through this (via <see cref="IRunContext"/>).
    /// Plain C# with no scene dependencies, so it's covered by EditMode tests.
    /// </summary>
    public sealed class RunRules : IRunContext
    {
        /// <summary>Pickups this close together (seconds) keep the combo going.</summary>
        public const float ComboWindow = 0.6f;

        readonly IRunBall _ball;
        readonly GameEvents _events;
        float _comboTimer;
        float _graceTimer;

        public RunRules(IRunBall ball, GameSettings settings, GameEvents events)
        {
            _ball = ball;
            Settings = settings;
            _events = events;
        }

        public GameSettings Settings { get; }
        public int Gems { get; private set; }
        public int Combo { get; private set; }
        public float RunTime { get; private set; }

        /// <summary>Networks reject playables that can run forever, so each attempt is capped.</summary>
        public bool IsOutOfTime => RunTime > Settings.AttemptTimeLimit;

        public void Reset()
        {
            Gems = 0;
            Combo = 0;
            RunTime = 0f;
            _comboTimer = 0f;
            _graceTimer = 0f;
        }

        public void Tick(float dt)
        {
            RunTime += dt;
            _graceTimer -= dt;
            _comboTimer -= dt;
            if (_comboTimer <= 0f)
                Combo = 0;
        }

        // --- IRunContext ---

        public void Grow(float amount) => _ball.Grow(amount);

        public int AddCombo()
        {
            Combo++;
            _comboTimer = ComboWindow;
            _events.RaiseComboIncreased(Combo);
            return Combo;
        }

        public void AddGems(int amount)
        {
            Gems += amount;
            _events.RaiseGemsChanged(Gems);
        }

        public bool TryDamage(float amount)
        {
            if (_graceTimer > 0f)
                return false;

            _ball.TakeHit(amount);
            _graceTimer = Settings.HitGracePeriod;
            Combo = 0;
            return true;
        }

        public void ReportPickup(TrackObject source) =>
            _events.RaiseCollected(source, source.transform.position, Combo);

        public void ReportObstacle(TrackObject source, bool tookDamage) =>
            _events.RaiseObstacleHit(source, source.transform.position, tookDamage);
    }
}
