using NUnit.Framework;
using SnowballRush.Ads;
using UnityEngine;

namespace SnowballRush.Tests
{
    public class AdFunnelTests
    {
        GameEvents _events;
        FakeAdBridge _ads;
        AdFunnel _funnel;

        [SetUp]
        public void SetUp()
        {
            _events = new GameEvents();
            _ads = new FakeAdBridge();
            _funnel = new AdFunnel(_events, _ads);
            _funnel.Subscribe();
        }

        [Test]
        public void RunStart_TracksStartOrRetry()
        {
            _events.RaiseRunStarted(isRetry: false);
            _events.RaiseRunStarted(isRetry: true);

            CollectionAssert.AreEqual(new[] { "level_start", "level_retry" }, _ads.Tracked);
        }

        [Test]
        public void Win_TracksMultiplier_AndNotifiesGameEnd()
        {
            _events.RaiseFinishReached();
            _events.RaiseRunEnded(new RunResult(RunOutcome.Won, gems: 4, multiplier: 3, canRetry: false));

            CollectionAssert.AreEqual(new[] { "reached_finish", "level_complete_x3", "endcard_shown" }, _ads.Tracked);
            CollectionAssert.AreEqual(new[] { true }, _ads.GameEnds);
        }

        [Test]
        public void Melt_TracksFail_WithoutExtraOutcomeEvent()
        {
            _events.RaiseSnowballMelted(Vector3.zero);
            _events.RaiseRunEnded(new RunResult(RunOutcome.Melted, 0, 1, canRetry: true));

            CollectionAssert.AreEqual(new[] { "level_fail", "endcard_shown" }, _ads.Tracked);
            CollectionAssert.AreEqual(new[] { false }, _ads.GameEnds);
        }

        [Test]
        public void Timeout_TracksTimeout()
        {
            _events.RaiseRunEnded(new RunResult(RunOutcome.TimedOut, 2, 1, canRetry: true));

            CollectionAssert.AreEqual(new[] { "level_timeout", "endcard_shown" }, _ads.Tracked);
        }

        [Test]
        public void EndCardShown_IsTrackedOnce_ButEveryEndNotifiesContainer()
        {
            _events.RaiseRunEnded(new RunResult(RunOutcome.Melted, 0, 1, canRetry: true));
            _events.RaiseRunEnded(new RunResult(RunOutcome.Won, 1, 2, canRetry: false));

            Assert.AreEqual(1, _ads.Tracked.FindAll(e => e == "endcard_shown").Count);
            CollectionAssert.AreEqual(new[] { false, true }, _ads.GameEnds);
        }

        [Test]
        public void CtaClick_TracksSource()
        {
            _events.RaiseCtaClicked("hud");

            CollectionAssert.AreEqual(new[] { "cta_click_hud" }, _ads.Tracked);
        }

        [Test]
        public void Unsubscribe_StopsTracking_AndSubscribeTwiceDoesNotDoubleCount()
        {
            _funnel.Subscribe();
            _events.RaiseFinishReached();
            Assert.AreEqual(1, _ads.Tracked.Count);

            _funnel.Unsubscribe();
            _events.RaiseFinishReached();
            Assert.AreEqual(1, _ads.Tracked.Count);
        }
    }
}
