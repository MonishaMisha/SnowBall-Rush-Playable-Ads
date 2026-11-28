namespace SnowballRush.Ads
{
    /// <summary>
    /// Every INSTALL / PLAY NOW tap: announce it (analytics listens), then hand both store URLs
    /// to the container, which picks the right one for the device.
    /// </summary>
    public sealed class StoreCta
    {
        readonly GameEvents _events;
        readonly IAdBridge _ads;
        readonly GameSettings _settings;

        public StoreCta(GameEvents events, IAdBridge ads, GameSettings settings)
        {
            _events = events;
            _ads = ads;
            _settings = settings;
        }

        public void Open(string source)
        {
            _events.RaiseCtaClicked(source);
            _ads.OpenStore(_settings.AndroidStoreUrl, _settings.IosStoreUrl);
        }
    }
}
