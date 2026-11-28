using System.Collections.Generic;
using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// Finale: the ball rolls into the walls and pays snow for each one it breaks.
    /// The multiplier is the last wall broken, so a bigger ball means a better score.
    /// </summary>
    public sealed class SmashSequence
    {
        const float FinaleSpeedScale = 1.25f;
        const float SettleTime = 0.8f;
        const float ContactOffset = 0.4f;

        readonly Snowball _ball;
        readonly IReadOnlyList<SmashWall> _walls;
        readonly float _wallCost;
        readonly GameEvents _events;

        int _nextWall;
        bool _settling;
        float _settleTimer;

        public int Multiplier { get; private set; } = 1;
        public bool IsDone { get; private set; }

        public SmashSequence(Snowball ball, IReadOnlyList<SmashWall> walls, float wallCost, GameEvents events)
        {
            _ball = ball;
            _walls = walls;
            _wallCost = wallCost;
            _events = events;

            _ball.SpeedScale = FinaleSpeedScale;
            _ball.TargetX = 0f;
        }

        public void Tick(float dt)
        {
            if (_settling)
            {
                _ball.SpeedScale = Mathf.MoveTowards(_ball.SpeedScale, 0f, dt * 4f);
                _ball.Tick(dt);
                _settleTimer -= dt;
                IsDone = _settleTimer <= 0f;
                return;
            }

            _ball.Tick(dt);

            if (_nextWall >= _walls.Count)
            {
                Settle();
                return;
            }

            var wall = _walls[_nextWall];
            var pos = _ball.transform.position;
            if (pos.z + _ball.Radius < wall.Z - ContactOffset)
                return;

            // Reaching the finish always earns the first wall: ending on "x1" after making it all the
            // way reads as a loss. A ball too small to pay for it breaks it for free.
            bool canPay = _ball.CanAfford(_wallCost);
            if (canPay || _nextWall == 0)
            {
                wall.Break(pos);
                _ball.TakeHit(canPay ? _wallCost : 0f);
                Multiplier = wall.Multiplier;
                _nextWall++;
                _events.RaiseWallSmashed(wall, pos);
            }
            else
            {
                // Bounce back off the wall the ball couldn't break.
                pos.z = wall.Z - ContactOffset - _ball.Radius - 0.3f;
                _ball.transform.position = pos;
                _ball.SpeedScale = 0f;
                _events.RaiseWallBlocked();
                Settle();
            }
        }

        void Settle()
        {
            _settling = true;
            _settleTimer = SettleTime;
        }
    }
}
