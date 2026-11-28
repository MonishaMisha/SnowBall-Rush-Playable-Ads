using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// Stretches a prefab part on X so it spans the track when GameSettings.TrackHalfWidth
    /// differs from the width the prefab was modelled at. Keep labels outside this transform
    /// so text isn't stretched.
    /// </summary>
    public sealed class FitToTrackWidth : MonoBehaviour
    {
        [Tooltip("Track half-width this part was modelled for.")]
        [SerializeField, Min(0.01f)] float _designHalfWidth = 3.2f;

        public void Fit(float halfWidth)
        {
            float ratio = halfWidth / _designHalfWidth;
            if (Mathf.Approximately(ratio, 1f)) return;
            transform.localScale = Vector3.Scale(transform.localScale, new Vector3(ratio, 1f, 1f));
        }
    }
}
