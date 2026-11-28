using UnityEngine;

namespace SnowballRush.Gameplay
{
    public interface ISteering
    {
        void Reset();
        void Tick(Snowball ball, Track track, float dt);
    }

    /// <summary>
    /// Relative drag: the finger can start anywhere and the ball follows the delta.
    /// Absolute "ball under finger" control feels bad when the finger covers the ball.
    /// </summary>
    public sealed class DragSteering : ISteering
    {
        readonly float _rangePerScreenWidth;
        bool _dragging;
        float _lastX;

        public DragSteering(float rangePerScreenWidth) => _rangePerScreenWidth = rangePerScreenWidth;

        public void Reset() => _dragging = false;

        public void Tick(Snowball ball, Track track, float dt)
        {
            if (!PointerInput.TryGetPosition(out var pointer))
            {
                _dragging = false;
                return;
            }

            if (_dragging)
                ball.TargetX += (pointer.x - _lastX) / Mathf.Max(1, Screen.width) * _rangePerScreenWidth;

            _dragging = true;
            _lastX = pointer.x;
        }
    }

    /// <summary>
    /// Plays the level by itself (?autoplay=1). Used for recording store/README footage
    /// and as a smoke test that every row in the layout is passable. How much it wants each
    /// object comes from the object's ContactEffect (AutopilotValue).
    /// </summary>
    public sealed class AutoPilot : ISteering
    {
        const float LookAhead = 9f;
        const float UrgentDistance = 4f;
        const float LaneTolerance = 0.9f;

        readonly float _laneSpacing;

        public AutoPilot(float laneSpacing) => _laneSpacing = laneSpacing;

        public void Reset() { }

        public void Tick(Snowball ball, Track track, float dt)
        {
            var pos = ball.transform.position;
            float bestScore = float.MinValue;
            float bestX = 0f;

            for (int lane = -1; lane <= 1; lane++)
            {
                float x = lane * _laneSpacing;
                float score = -Mathf.Abs(x - pos.x) * 0.1f; // prefer staying put on ties
                var objects = track.Objects;
                for (int i = track.FirstIndexAtOrAfter(pos.z - 0.5f); i < objects.Count; i++)
                {
                    var obj = objects[i];
                    float dz = obj.Z - pos.z;
                    if (dz > LookAhead) break;
                    if (obj.Consumed || Mathf.Abs(obj.transform.position.x - x) > LaneTolerance) continue;

                    float weight = dz < UrgentDistance ? 2f : 1f;
                    score += weight * obj.AutopilotValue;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestX = x;
                }
            }

            ball.TargetX = bestX;
        }
    }
}
