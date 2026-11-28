// Forwards AdBridge.cs calls to window.PlayableAd (defined in the WebGL template).
// Falls back to plain browser behaviour so a build also works outside an ad container.
mergeInto(LibraryManager.library, {
  SR_NotifyReady: function () {
    if (window.PlayableAd) window.PlayableAd.ready();
  },

  SR_NotifyGameEnd: function (won) {
    if (window.PlayableAd) window.PlayableAd.gameEnd(won === 1);
  },

  SR_Track: function (namePtr) {
    if (window.PlayableAd) window.PlayableAd.track(UTF8ToString(namePtr));
  },

  SR_OpenStore: function (androidPtr, iosPtr) {
    var android = UTF8ToString(androidPtr);
    var ios = UTF8ToString(iosPtr);
    if (window.PlayableAd) {
      window.PlayableAd.openStore(android, ios);
      return;
    }
    window.open(/iPhone|iPad|iPod/i.test(navigator.userAgent) ? ios : android, "_blank");
  }
});
