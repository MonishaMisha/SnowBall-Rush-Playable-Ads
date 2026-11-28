# Snowball Rush

Hypercasual playable ad prototype. Unity 6000.3.9f1, WebGL, portrait.

Drag to steer a snowball downhill. Snow makes it bigger, rocks make it smaller, and at the
finish it smashes through x2–x6 walls depending on its size. About 20 seconds of play, then
an end card with the store button. Add `?autoplay=1` to the URL to watch it play itself.

## Run

Open `Assets/_Project/Scenes/Main.unity` and press Play with the Game view at 1080×1920.
Tuning is in `Assets/_Project/Settings/GameSettings.asset`.

## Build

Build for WebGL, then pack it into a single HTML file for ad networks:

```bash
python Tools/pack_playable.py Builds/WebGL           # -> Builds/playable.html
python Tools/pack_playable.py Builds/WebGL --mraid   # MRAID networks
```

Keep the project at a short path on Windows; deep paths break the WebGL linker.

## Tests

`Window > General > Test Runner > EditMode > Run All`. Covers level generation, snowball
size, scoring, run rules, ad tracking and the store button.

## Code

- `GameFlow` runs the game (tutorial, run, finale, end). `RunRules` holds the per-attempt rules.
- UI, audio, effects and analytics only listen to `GameEvents`, so they can't change the game.
- `LevelLayout` makes the same seeded level for every player; `TrackBuilder` places prefabs from it.
- What an object does on contact is a component on its prefab (`GrowEffect`, `GemEffect`, `DamageEffect`).
- `AdBridge` talks to the ad page through `IAdBridge`, so it can be faked in tests.

To keep the download small: no physics, no particle system, no audio files (sounds are
generated in code), a custom toon shader and the built-in render pipeline.

## Known issues

- The build is ~13.5 MB, over the usual 5 MB network limit. Most of that is the Unity runtime.
- The end-card app icon is a placeholder.
- Tracking events are only logged on the web side.
