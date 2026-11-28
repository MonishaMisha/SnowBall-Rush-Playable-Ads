using SnowballRush.Gameplay;

namespace SnowballRush
{
    /// <summary>
    /// What a <see cref="ContactEffect"/> is allowed to do to the current run. <see cref="RunRules"/>
    /// implements it and keeps the state (gems, combo, hit grace); effects only decide which of these happen.
    /// </summary>
    public interface IRunContext
    {
        GameSettings Settings { get; }

        /// <summary>Grows the snowball.</summary>
        void Grow(float amount);

        /// <summary>Adds one to the pickup combo and restarts its window. Returns the new combo.</summary>
        int AddCombo();

        void AddGems(int amount);

        /// <summary>
        /// Shrinks the snowball unless it was hit within the grace period. Returns whether it took damage.
        /// A hit also ends the combo.
        /// </summary>
        bool TryDamage(float amount);

        /// <summary>Raises GameEvents.Collected so UI, audio and VFX can react.</summary>
        void ReportPickup(TrackObject source);

        /// <summary>Raises GameEvents.ObstacleHit so UI, audio and VFX can react.</summary>
        void ReportObstacle(TrackObject source, bool tookDamage);
    }
}
