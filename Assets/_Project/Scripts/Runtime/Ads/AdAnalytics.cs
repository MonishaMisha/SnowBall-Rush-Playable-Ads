using UnityEngine;

namespace SnowballRush.Ads
{
    /// <summary>Scene hook for <see cref="AdFunnel"/>, which holds the actual event mapping.</summary>
    [RequireComponent(typeof(GameFlow))]
    public sealed class AdAnalytics : MonoBehaviour
    {
        AdFunnel _funnel;

        // GameFlow creates Events and Ads lazily, so this works whichever Awake runs first.
        void Awake()
        {
            var flow = GetComponent<GameFlow>();
            _funnel = new AdFunnel(flow.Events, flow.Ads);
        }

        void OnEnable() => _funnel.Subscribe();

        void OnDisable() => _funnel.Unsubscribe();
    }
}
