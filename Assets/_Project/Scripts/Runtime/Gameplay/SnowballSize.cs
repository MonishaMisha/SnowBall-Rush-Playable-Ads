using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>Size is the only resource in the game, so its rules live in one testable place.</summary>
    public struct SnowballSize
    {
        // Walls may push the ball a little under the melt line: finishing tiny still feels like a win.
        public const float WallFloorFactor = 0.6f;

        readonly float _min;
        readonly float _max;

        public float Value { get; private set; }

        public SnowballSize(float start, float min, float max)
        {
            _min = min;
            _max = max;
            Value = Mathf.Clamp(start, 0f, max);
        }

        public bool IsMelted => Value < _min;

        public void Grow(float amount) => Value = Mathf.Min(_max, Value + amount);

        public void Shrink(float amount) => Value = Mathf.Max(0f, Value - amount);

        public bool CanAfford(float cost) => Value - cost >= _min * WallFloorFactor;
    }
}
