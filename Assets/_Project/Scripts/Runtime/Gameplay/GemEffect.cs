using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>Gem: adds to the score. Doesn't touch the ball's size or the combo.</summary>
    public sealed class GemEffect : ContactEffect
    {
        [SerializeField, Min(1)] int _gems = 1;

        void Reset() => _autopilotValue = 2f;

        protected override void OnContact(IRunContext run, TrackObject source)
        {
            run.AddGems(_gems);
            run.ReportPickup(source);
        }
    }
}
