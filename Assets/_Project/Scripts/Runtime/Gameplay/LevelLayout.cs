using System.Collections.Generic;

namespace SnowballRush.Gameplay
{
    public enum TrackObjectKind { Snow, Gem, Rock }

    public readonly struct Placement
    {
        public readonly TrackObjectKind Kind;
        public readonly float X;
        public readonly float Z;

        public Placement(TrackObjectKind kind, float x, float z)
        {
            Kind = kind;
            X = x;
            Z = z;
        }

        public override string ToString() => $"{Kind} ({X:0.##}, {Z:0.##})";
    }

    public struct LayoutParams
    {
        public int Seed;
        public float TrackLength;
        public float RowSpacing;
        public float LaneSpacing;
        public int WallCount;
    }

    /// <summary>
    /// Pure data: where everything goes. No GameObjects, so it is cheap to unit test
    /// and the same seed always gives every viewer the same, hand-tuned run.
    /// </summary>
    public sealed class LevelLayout
    {
        public const int LaneCount = 3;
        public const float FirstRowZ = 16f;
        public const int SafeOpeningRows = 2;
        public const float WallSpacing = 3.2f;
        const float FinishMargin = 8f;
        const float WallsOffset = 8f;

        readonly List<Placement> _placements = new List<Placement>();
        readonly List<float> _wallZs = new List<float>();
        readonly List<float> _rowZs = new List<float>();

        public IReadOnlyList<Placement> Placements => _placements;
        public IReadOnlyList<float> RowZs => _rowZs;
        public IReadOnlyList<float> WallZs => _wallZs;
        public float FinishZ { get; private set; }
        public float LaneSpacing { get; private set; }
        public float EndZ => _wallZs.Count > 0 ? _wallZs[_wallZs.Count - 1] + 10f : FinishZ + 10f;

        LevelLayout() { }

        public float LaneX(int lane) => (lane - 1) * LaneSpacing;

        public static LevelLayout Generate(LayoutParams p)
        {
            var layout = new LevelLayout { FinishZ = p.TrackLength, LaneSpacing = p.LaneSpacing };
            var rng = new System.Random(p.Seed);

            int row = 0;
            for (float z = FirstRowZ; z < p.TrackLength - FinishMargin; z += p.RowSpacing, row++)
            {
                layout._rowZs.Add(z);
                // Teach first (snow only), then introduce one rock row, then mix.
                int pattern = row < SafeOpeningRows ? 0 : row == SafeOpeningRows ? 1 : rng.Next(0, 5);
                switch (pattern)
                {
                    case 0: layout.SnowLine(row % LaneCount, z, 5); break;
                    case 1: layout.RocksWithOpenLane(rng.Next(0, LaneCount), z); break;
                    case 2: layout.SnowZigZag(z); break;
                    case 3: layout.GemsBesideRock(rng.Next(0, 2) == 0 ? 0 : 2, z); break;
                    default: layout.DoubleWallWithGap(rng.Next(0, LaneCount), z); break;
                }
            }

            for (int i = 0; i < p.WallCount; i++)
                layout._wallZs.Add(p.TrackLength + WallsOffset + i * WallSpacing);

            layout._placements.Sort((a, b) => a.Z.CompareTo(b.Z));
            return layout;
        }

        void Add(TrackObjectKind kind, float x, float z) => _placements.Add(new Placement(kind, x, z));

        void SnowLine(int lane, float z, int count)
        {
            for (int i = 0; i < count; i++)
                Add(TrackObjectKind.Snow, LaneX(lane), z + i * 1.2f);
        }

        void SnowZigZag(float z)
        {
            for (int i = 0; i < 7; i++)
                Add(TrackObjectKind.Snow, (float)System.Math.Sin(i * 0.9f) * LaneSpacing, z + i * 0.9f);
        }

        void RocksWithOpenLane(int openLane, float z)
        {
            for (int lane = 0; lane < LaneCount; lane++)
            {
                if (lane == openLane)
                    SnowLine(lane, z - 1.5f, 4);
                else
                    Add(TrackObjectKind.Rock, LaneX(lane), z);
            }
        }

        void GemsBesideRock(int gemLane, float z)
        {
            Add(TrackObjectKind.Rock, LaneX(1), z);
            for (int i = 0; i < 3; i++)
                Add(TrackObjectKind.Gem, LaneX(gemLane), z - 1.2f + i * 1.2f);
            SnowLine(2 - gemLane, z - 1f, 3);
        }

        void DoubleWallWithGap(int gapLane, float z)
        {
            for (int lane = 0; lane < LaneCount; lane++)
            {
                if (lane == gapLane)
                {
                    Add(TrackObjectKind.Gem, LaneX(lane), z);
                    Add(TrackObjectKind.Snow, LaneX(lane), z + 1.5f);
                }
                else
                {
                    Add(TrackObjectKind.Rock, LaneX(lane), z);
                    Add(TrackObjectKind.Rock, LaneX(lane), z + 1.1f);
                }
            }
        }
    }
}
