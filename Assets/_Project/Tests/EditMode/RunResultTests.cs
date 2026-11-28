using NUnit.Framework;

namespace SnowballRush.Tests
{
    public class RunResultTests
    {
        [Test]
        public void Win_ScoresGemsTimesMultiplier()
        {
            Assert.AreEqual(8 * 10 * 4, new RunResult(RunOutcome.Won, gems: 8, multiplier: 4, canRetry: false).Score);
        }

        [Test]
        public void Win_WithNoGems_StillScores()
        {
            // A zero on the win screen reads as a bug to players.
            Assert.Greater(new RunResult(RunOutcome.Won, gems: 0, multiplier: 2, canRetry: false).Score, 0);
        }

        [Test]
        public void Loss_IgnoresMultiplier()
        {
            Assert.AreEqual(30, new RunResult(RunOutcome.Melted, gems: 3, multiplier: 5, canRetry: true).Score);
        }
    }
}
