using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// Rock: shrinks the ball and ends the combo. Within the hit grace period it's smashed for
    /// free, so a double-rock row can't end a run in one frame.
    /// </summary>
    public sealed class DamageEffect : ContactEffect
    {
        [Tooltip("Multiplies GameSettings.ShrinkPerHit.")]
        [SerializeField, Min(0f)] float _damageScale = 1f;

        void Reset()
        {
            _autopilotValue = -10f;
            _popOut = false;
        }

        protected override void OnContact(IRunContext run, TrackObject source)
        {
            bool tookDamage = run.TryDamage(run.Settings.ShrinkPerHit * _damageScale);
            run.ReportObstacle(source, tookDamage);
        }
    }
}
