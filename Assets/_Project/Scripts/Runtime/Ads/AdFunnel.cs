using UnityEngine;

namespace SnowballRush.Ads
{
    /// <summary>
    /// Maps game events to the funnel events the UA team looks at. Plain C# so the mapping is
    /// tested (AdFunnelTests); <see cref="AdAnalytics"/> only hooks it up to the scene.
    /// </summary>
    public sealed class AdFunnel
    {
        readonly GameEvents _events;
        readonly IAdBridge _ads;
        bool _subscribed;
        bool _endCardReported;

        public AdFunnel(GameEvents events, IAdBridge ads)
        {
            _events = events;
            _ads = ads;
        }

        public void Subscribe()
        {
            if (_subscribed) return;
            _subscribed = true;
            _events.RunStarted += OnRunStarted;
            _events.FinishReached += OnFinishReached;
            _events.SnowballMelted += OnMelted;
            _events.RunEnded += OnRunEnded;
            _events.CtaClicked += OnCtaClicked;
        }

        public void Unsubscribe()
        {
            if (!_subscribed) return;
            _subscribed = false;
            _events.RunStarted -= OnRunStarted;
            _events.FinishReached -= OnFinishReached;
            _events.SnowballMelted -= OnMelted;
            _events.RunEnded -= OnRunEnded;
            _events.CtaClicked -= OnCtaClicked;
        }

        void OnRunStarted(bool isRetry) => _ads.Track(isRetry ? "level_retry" : "level_start");

        void OnFinishReached() => _ads.Track("reached_finish");

        void OnMelted(Vector3 _) => _ads.Track("level_fail");

        void OnRunEnded(RunResult result)
        {
            if (result.Won)
                _ads.Track("level_complete_x" + result.Multiplier);
            else if (result.Outcome == RunOutcome.TimedOut)
                _ads.Track("level_timeout");

            // Only the first end card counts for the funnel; retries would double-count.
            if (!_endCardReported)
            {
                _endCardReported = true;
                _ads.Track("endcard_shown");
            }
            _ads.NotifyGameEnd(result.Won);
        }

        void OnCtaClicked(string source) => _ads.Track("cta_click_" + source);
    }
}
