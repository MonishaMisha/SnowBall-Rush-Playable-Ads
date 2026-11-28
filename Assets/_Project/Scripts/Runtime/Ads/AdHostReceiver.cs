using UnityEngine;

namespace SnowballRush.Ads
{
    /// <summary>
    /// Receives commands from the ad page. index.html calls
    /// <c>unityInstance.SendMessage("PlayableGame", method, value)</c>, so this component must sit on
    /// the GameObject named <see cref="ReceiverName"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameFlow))]
    public sealed class AdHostReceiver : MonoBehaviour
    {
        /// <summary>Name of the GameObject the page sends to. Must match RECEIVER in index.html.</summary>
        public const string ReceiverName = "PlayableGame";

        GameFlow _flow;

        void Awake()
        {
            _flow = GetComponent<GameFlow>();
            if (gameObject.name != ReceiverName)
                Debug.LogWarning($"AdHostReceiver is on '{gameObject.name}', but the ad page sends to '{ReceiverName}'. Pause, mute and autoplay won't arrive.", this);
        }

        /// <summary>"1" while the ad is hidden or backgrounded.</summary>
        public void SetPaused(string value)
        {
            bool paused = IsTrue(value);
            _flow.SetPaused(paused);
            AudioListener.pause = paused;
        }

        public void SetMuted(string value) => AudioListener.volume = IsTrue(value) ? 0f : 1f;

        /// <summary>Sent for <c>?autoplay=1</c>: the level plays itself.</summary>
        public void SetAutoplay(string value) => _flow.UseAutopilot(IsTrue(value));

        static bool IsTrue(string value) => value == "1" || value == "true";
    }
}
