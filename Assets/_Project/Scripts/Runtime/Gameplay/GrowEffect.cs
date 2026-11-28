using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>Snow: grows the ball and builds the pickup combo.</summary>
    public sealed class GrowEffect : ContactEffect
    {
        [Tooltip("Multiplies GameSettings.GrowPerPickup, e.g. 2 for a big snow pile.")]
        [SerializeField, Min(0f)] float _growScale = 1f;

        protected override void OnContact(IRunContext run, TrackObject source)
        {
            run.Grow(run.Settings.GrowPerPickup * _growScale);
            run.AddCombo();
            run.ReportPickup(source);
        }
    }
}
