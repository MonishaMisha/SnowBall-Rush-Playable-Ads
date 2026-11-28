using System;
using SnowballRush.Gameplay;
using UnityEngine;

namespace SnowballRush
{
    public enum RunOutcome { Won, Melted, TimedOut }

    public readonly struct RunResult
    {
        public readonly RunOutcome Outcome;
        public readonly int Gems;
        public readonly int Multiplier;
        public readonly int Score;
        public readonly bool CanRetry;

        public RunResult(RunOutcome outcome, int gems, int multiplier, bool canRetry)
        {
            Outcome = outcome;
            Gems = gems;
            Multiplier = multiplier;
            CanRetry = canRetry;
            Score = outcome == RunOutcome.Won ? Mathf.Max(1, gems) * 10 * multiplier : gems * 10;
        }

        public bool Won => Outcome == RunOutcome.Won;
    }

    /// <summary>
    /// Everything presentation-side (UI, audio, VFX, ad analytics) listens to these
    /// instead of being called from GameFlow, so the rules stay free of feedback code.
    /// Contact events pass the TrackObject so listeners read its Feedback instead of checking its kind.
    /// </summary>
    public sealed class GameEvents
    {
        public event Action TutorialStarted;
        public event Action<bool> RunStarted;                          // isRetry
        public event Action<TrackObject, Vector3, int> Collected;      // source, position, combo
        public event Action<TrackObject, Vector3, bool> ObstacleHit;   // source, position, tookDamage
        public event Action<int> GemsChanged;                          // total
        public event Action<int> ComboIncreased;                       // new combo
        public event Action<Vector3> SnowballMelted;
        public event Action FinishReached;
        public event Action<SmashWall, Vector3> WallSmashed;
        public event Action WallBlocked;
        public event Action<Vector3> RunCompleted;
        public event Action<RunResult> RunEnded;
        public event Action<string> CtaClicked;                        // source

        internal void RaiseTutorialStarted() => TutorialStarted?.Invoke();
        internal void RaiseRunStarted(bool isRetry) => RunStarted?.Invoke(isRetry);
        internal void RaiseCollected(TrackObject source, Vector3 position, int combo) => Collected?.Invoke(source, position, combo);
        internal void RaiseObstacleHit(TrackObject source, Vector3 position, bool tookDamage) => ObstacleHit?.Invoke(source, position, tookDamage);
        internal void RaiseGemsChanged(int total) => GemsChanged?.Invoke(total);
        internal void RaiseComboIncreased(int combo) => ComboIncreased?.Invoke(combo);
        internal void RaiseSnowballMelted(Vector3 position) => SnowballMelted?.Invoke(position);
        internal void RaiseFinishReached() => FinishReached?.Invoke();
        internal void RaiseWallSmashed(SmashWall wall, Vector3 hitPoint) => WallSmashed?.Invoke(wall, hitPoint);
        internal void RaiseWallBlocked() => WallBlocked?.Invoke();
        internal void RaiseRunCompleted(Vector3 position) => RunCompleted?.Invoke(position);
        internal void RaiseRunEnded(RunResult result) => RunEnded?.Invoke(result);
        internal void RaiseCtaClicked(string source) => CtaClicked?.Invoke(source);
    }
}
