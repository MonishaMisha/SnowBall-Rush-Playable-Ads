using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace SnowballRush.Ads
{
    /// <summary>
    /// C# side of the ad-container bridge. In WebGL these go through AdBridge.jslib to
    /// window.PlayableAd in the HTML template, which knows the network-specific APIs.
    /// Everywhere else they just log, so the game runs unchanged in the editor.
    /// Stateless, so it doesn't matter how many instances exist.
    /// </summary>
    public sealed class AdBridge : IAdBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void SR_NotifyReady();
        [DllImport("__Internal")] static extern void SR_NotifyGameEnd(int won);
        [DllImport("__Internal")] static extern void SR_Track(string eventName);
        [DllImport("__Internal")] static extern void SR_OpenStore(string androidUrl, string iosUrl);
#endif

        public void NotifyReady()
        {
            Log("ready");
#if UNITY_WEBGL && !UNITY_EDITOR
            SR_NotifyReady();
#endif
        }

        public void NotifyGameEnd(bool won)
        {
            Log(won ? "game_end (won)" : "game_end (lost)");
#if UNITY_WEBGL && !UNITY_EDITOR
            SR_NotifyGameEnd(won ? 1 : 0);
#endif
        }

        public void Track(string eventName)
        {
            Log(eventName);
#if UNITY_WEBGL && !UNITY_EDITOR
            SR_Track(eventName);
#endif
        }

        public void OpenStore(string androidUrl, string iosUrl)
        {
            Log("open_store");
#if UNITY_WEBGL && !UNITY_EDITOR
            SR_OpenStore(androidUrl, iosUrl);
#elif UNITY_IOS
            Application.OpenURL(iosUrl);
#else
            Application.OpenURL(androidUrl);
#endif
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        static void Log(string message) => Debug.Log("[AdBridge] " + message);
    }
}
