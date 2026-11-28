using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// What happens when the snowball touches a track object. Put one subclass on each
    /// TrackObject prefab. A new object type is a new prefab (plus a new subclass only if no
    /// existing effect fits); GameFlow and the feedback systems don't change.
    /// </summary>
    [RequireComponent(typeof(TrackObject))]
    public abstract class ContactEffect : MonoBehaviour
    {
        [Tooltip("How much AutoPilot wants to drive into this. Negative means avoid it.")]
        [SerializeField] protected float _autopilotValue = 1f;
        [Tooltip("On: quick grow-and-vanish when touched. Off: disappears instantly.")]
        [SerializeField] protected bool _popOut = true;

        public float AutopilotValue => _autopilotValue;

        public void Apply(IRunContext run, TrackObject source)
        {
            OnContact(run, source);
            source.Consume(_popOut);
        }

        protected abstract void OnContact(IRunContext run, TrackObject source);
    }
}
