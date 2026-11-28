using NUnit.Framework;
using SnowballRush.Gameplay;

namespace SnowballRush.Tests
{
    public class SnowballSizeTests
    {
        const float Min = 0.5f;
        const float Max = 3f;

        [Test]
        public void Grow_IsClampedToMax()
        {
            var size = new SnowballSize(2.9f, Min, Max);
            size.Grow(1f);
            Assert.AreEqual(Max, size.Value, 1e-5f);
        }

        [Test]
        public void Shrink_NeverGoesNegative()
        {
            var size = new SnowballSize(0.3f, Min, Max);
            size.Shrink(1f);
            Assert.AreEqual(0f, size.Value, 1e-5f);
        }

        [TestCase(0.49f, true)]
        [TestCase(0.50f, false)]
        [TestCase(1.20f, false)]
        public void IsMelted_BelowMinSize(float value, bool expected)
        {
            Assert.AreEqual(expected, new SnowballSize(value, Min, Max).IsMelted);
        }

        [Test]
        public void CanAfford_AllowsDippingBelowMeltLine_ButNotToZero()
        {
            // Floor is Min * WallFloorFactor = 0.3
            Assert.IsTrue(new SnowballSize(0.65f, Min, Max).CanAfford(0.32f));  // ends at 0.33, under the melt line
            Assert.IsFalse(new SnowballSize(0.60f, Min, Max).CanAfford(0.32f)); // would end at 0.28
        }

        [Test]
        public void CleanRun_AtDefaultTuning_BreaksAtLeastOneWall()
        {
            // Sanity check on the default GameSettings numbers: a clean run (no pickups,
            // no hits) must still break at least one wall, or the finale feels broken.
            var size = new SnowballSize(1.2f, Min, Max);
            int walls = 0;
            while (size.CanAfford(0.32f) && walls < 10)
            {
                size.Shrink(0.32f);
                walls++;
            }
            Assert.GreaterOrEqual(walls, 1);
        }
    }
}
