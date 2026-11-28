using NUnit.Framework;
using SnowballRush.Ads;
using UnityEngine;

namespace SnowballRush.Tests
{
    public class StoreCtaTests
    {
        GameSettings _settings;

        [SetUp]
        public void SetUp() => _settings = ScriptableObject.CreateInstance<GameSettings>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_settings);

        [Test]
        public void Open_RaisesCtaClicked_ThenOpensBothStoreUrls()
        {
            var events = new GameEvents();
            var ads = new FakeAdBridge();
            string clickedFrom = null;
            int opensWhenClicked = -1;
            events.CtaClicked += source =>
            {
                clickedFrom = source;
                opensWhenClicked = ads.StoreOpens;
            };

            new StoreCta(events, ads, _settings).Open("endcard");

            Assert.AreEqual("endcard", clickedFrom);
            Assert.AreEqual(0, opensWhenClicked, "the click should be reported before the page navigates away");
            Assert.AreEqual(1, ads.StoreOpens);
            Assert.AreEqual(_settings.AndroidStoreUrl, ads.AndroidUrl);
            Assert.AreEqual(_settings.IosStoreUrl, ads.IosUrl);
        }
    }
}
