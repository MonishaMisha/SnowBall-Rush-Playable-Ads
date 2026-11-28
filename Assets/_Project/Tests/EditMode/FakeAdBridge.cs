using System.Collections.Generic;
using SnowballRush.Ads;

namespace SnowballRush.Tests
{
    sealed class FakeAdBridge : IAdBridge
    {
        public readonly List<string> Tracked = new List<string>();
        public readonly List<bool> GameEnds = new List<bool>();
        public int ReadyCalls;
        public string AndroidUrl;
        public string IosUrl;
        public int StoreOpens;

        public void NotifyReady() => ReadyCalls++;

        public void NotifyGameEnd(bool won) => GameEnds.Add(won);

        public void Track(string eventName) => Tracked.Add(eventName);

        public void OpenStore(string androidUrl, string iosUrl)
        {
            StoreOpens++;
            AndroidUrl = androidUrl;
            IosUrl = iosUrl;
        }
    }
}
