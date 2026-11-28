using System.Linq;
using NUnit.Framework;
using SnowballRush.Gameplay;

namespace SnowballRush.Tests
{
    public class LevelLayoutTests
    {
        static LayoutParams Params(int seed = 1337) => new LayoutParams
        {
            Seed = seed,
            TrackLength = 170f,
            RowSpacing = 9f,
            LaneSpacing = 2f,
            WallCount = 5,
        };

        [Test]
        public void SameSeed_ProducesIdenticalLayout()
        {
            var a = LevelLayout.Generate(Params());
            var b = LevelLayout.Generate(Params());

            CollectionAssert.AreEqual(a.Placements, b.Placements);
        }

        [Test]
        public void DifferentSeed_ProducesDifferentLayout()
        {
            var a = LevelLayout.Generate(Params(1));
            var b = LevelLayout.Generate(Params(2));

            CollectionAssert.AreNotEqual(a.Placements, b.Placements);
        }

        [Test]
        public void Placements_AreSortedByZ()
        {
            var layout = LevelLayout.Generate(Params());

            for (int i = 1; i < layout.Placements.Count; i++)
                Assert.LessOrEqual(layout.Placements[i - 1].Z, layout.Placements[i].Z);
        }

        [Test]
        public void OpeningRows_HaveNoRocks()
        {
            var layout = LevelLayout.Generate(Params());
            float safeUntil = layout.RowZs[LevelLayout.SafeOpeningRows];

            Assert.IsFalse(layout.Placements.Any(p => p.Kind == TrackObjectKind.Rock && p.Z < safeUntil - 2f));
        }

        // The design rule that matters most: no row may be unavoidable.
        [TestCase(1), TestCase(42), TestCase(1337), TestCase(9001), TestCase(123456)]
        public void EveryRow_LeavesAtLeastOneLaneFreeOfRocks(int seed)
        {
            var p = Params(seed);
            var layout = LevelLayout.Generate(p);

            foreach (float rowZ in layout.RowZs)
            {
                var rockLanes = layout.Placements
                    .Where(x => x.Kind == TrackObjectKind.Rock && x.Z >= rowZ - 2f && x.Z < rowZ + p.RowSpacing - 2f)
                    .Select(x => UnityEngine.Mathf.RoundToInt(x.X / p.LaneSpacing))
                    .Distinct()
                    .Count();

                Assert.Less(rockLanes, LevelLayout.LaneCount, $"Row at z={rowZ} blocks every lane (seed {seed})");
            }
        }

        [Test]
        public void Placements_StayInsideLanes()
        {
            var p = Params();
            var layout = LevelLayout.Generate(p);

            foreach (var placement in layout.Placements)
                Assert.LessOrEqual(UnityEngine.Mathf.Abs(placement.X), p.LaneSpacing + 1e-4f, placement.ToString());
        }

        [Test]
        public void Walls_StartAfterFinish_AndAreEvenlySpaced()
        {
            var layout = LevelLayout.Generate(Params());

            Assert.AreEqual(5, layout.WallZs.Count);
            Assert.Greater(layout.WallZs[0], layout.FinishZ);
            for (int i = 1; i < layout.WallZs.Count; i++)
                Assert.AreEqual(LevelLayout.WallSpacing, layout.WallZs[i] - layout.WallZs[i - 1], 1e-4f);
        }
    }
}
