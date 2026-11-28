namespace SnowballRush.Ads
{
    /// <summary>
    /// Calls from the game out to the ad container. The real one is <see cref="AdBridge"/>;
    /// tests pass a fake that records the calls.
    /// </summary>
    public interface IAdBridge
    {
        /// <summary>The first frame is up; the network can hide its loader.</summary>
        void NotifyReady();

        void NotifyGameEnd(bool won);

        void Track(string eventName);

        void OpenStore(string androidUrl, string iosUrl);
    }
}
