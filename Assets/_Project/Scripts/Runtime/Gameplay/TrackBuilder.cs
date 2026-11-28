using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnowballRush.Gameplay
{
    /// <summary>Instantiates the prefabs in <see cref="TrackPrefabs"/> where the <see cref="LevelLayout"/> says.</summary>
    public static class TrackBuilder
    {
        public const float RailSegmentLength = 3f; // must match the rail prefabs' Z length
        const float TreeSpacing = 9f;

        public static Track Build(LevelLayout layout, GameSettings settings)
        {
            var prefabs = settings.TrackPrefabs;
            if (prefabs == null)
                throw new InvalidOperationException("GameSettings.TrackPrefabs is not assigned. Run Snowball Rush > Create Track Prefabs.");

            // Check before creating anything, so a bad setup doesn't leave half a track in the scene.
            foreach (var placement in layout.Placements)
                if (prefabs.For(placement.Kind) == null)
                    throw new InvalidOperationException(
                        $"TrackPrefabs lists no prefab whose TrackObject Kind is {placement.Kind}. " +
                        "Add one to TrackPrefabs > Objects, or run Snowball Rush > Add Contact Effects to Track Objects.");

            var root = new GameObject("Track").transform;
            float w = settings.TrackHalfWidth;
            float startZ = -10f;
            float length = layout.EndZ - startZ + 10f;
            float midZ = startZ + length * 0.5f;

            Stretch(prefabs.Ground, root, new Vector3(0f, -1.2f, midZ), new Vector3(200f, 1f, length + 200f));
            Stretch(prefabs.Road, root, new Vector3(0f, -0.25f, midZ), new Vector3(w * 2f, 0.5f, length));
            BuildRails(prefabs.RailSegments, root, w, startZ, startZ + length);
            BuildTrees(prefabs.Tree, root, w, layout.EndZ + 20f);

            var objects = new List<TrackObject>(layout.Placements.Count);
            foreach (var placement in layout.Placements)
                objects.Add(Spawn(prefabs, root, placement));

            Fit(At(prefabs.FinishArch, root, new Vector3(0f, 0f, layout.FinishZ)), w);

            var walls = new List<SmashWall>(layout.WallZs.Count);
            for (int i = 0; i < layout.WallZs.Count; i++)
            {
                var wall = Object.Instantiate(prefabs.SmashWall, root);
                wall.transform.localPosition = new Vector3(0f, 0f, layout.WallZs[i]);
                Fit(wall.transform, w);
                wall.Setup(i, layout.WallZs.Count);
                walls.Add(wall);
            }

            return new Track(root, layout.FinishZ, objects, walls);
        }

        static TrackObject Spawn(TrackPrefabs prefabs, Transform root, Placement p)
        {
            var prefab = prefabs.For(p.Kind);
            if (prefab == null)
                throw new InvalidOperationException($"TrackPrefabs lists no prefab whose TrackObject Kind is {p.Kind}.");
            var obj = Object.Instantiate(prefab, root);

            // X and Z come from the layout; height, rotation and scale come from the prefab.
            var t = obj.transform;
            t.localPosition = new Vector3(p.X, prefab.transform.localPosition.y, p.Z);
            if (prefab.YawJitter != 0f)
            {
                // Yaw from position so it's stable per seed without another RNG.
                t.localRotation = Quaternion.Euler(0f, Mathf.Sin(p.Z * 12.9898f) * prefab.YawJitter, 0f) * prefab.transform.localRotation;
            }

            obj.Initialize();
            return obj;
        }

        static void BuildRails(GameObject[] segments, Transform root, float w, float fromZ, float toZ)
        {
            if (segments == null || segments.Length == 0) return;
            int i = 0;
            for (float z = fromZ; z < toZ; z += RailSegmentLength, i++)
            {
                var prefab = segments[i % segments.Length];
                At(prefab, root, new Vector3(-w - 0.2f, 0.1f, z + RailSegmentLength * 0.5f));
                At(prefab, root, new Vector3(w + 0.2f, 0.1f, z + RailSegmentLength * 0.5f));
            }
        }

        static void BuildTrees(GameObject prefab, Transform root, float w, float toZ)
        {
            if (prefab == null) return;
            // Decoration only: separate RNG so tweaking trees never changes the gameplay layout.
            var rng = new System.Random(7919);
            for (float z = 0f; z < toZ; z += TreeSpacing)
            {
                Tree(prefab, root, rng, new Vector3(-w - 4f - (float)rng.NextDouble() * 6f, 0f, z + (float)rng.NextDouble() * 4f));
                Tree(prefab, root, rng, new Vector3(w + 4f + (float)rng.NextDouble() * 6f, 0f, z + (float)rng.NextDouble() * 4f));
            }
        }

        static void Tree(GameObject prefab, Transform root, System.Random rng, Vector3 position)
        {
            float s = 0.8f + (float)rng.NextDouble() * 0.8f;
            At(prefab, root, position).localScale = prefab.transform.localScale * s;
        }

        // Instantiates at a position, keeping the prefab's own rotation and scale.
        static Transform At(GameObject prefab, Transform root, Vector3 localPosition)
        {
            var t = Object.Instantiate(prefab, root).transform;
            t.localPosition = localPosition;
            return t;
        }

        static void Stretch(GameObject prefab, Transform root, Vector3 localPosition, Vector3 localScale)
        {
            if (prefab == null) return;
            At(prefab, root, localPosition).localScale = localScale;
        }

        static void Fit(Transform t, float halfWidth)
        {
            foreach (var fit in t.GetComponentsInChildren<FitToTrackWidth>(true))
                fit.Fit(halfWidth);
        }
    }
}
