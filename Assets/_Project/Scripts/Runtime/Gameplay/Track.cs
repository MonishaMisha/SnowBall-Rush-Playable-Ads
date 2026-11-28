using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnowballRush.Gameplay
{
    /// <summary>Runtime instance of a <see cref="LevelLayout"/>. Owns the spawned GameObjects.</summary>
    public sealed class Track : IDisposable
    {
        // Objects are only checked inside this window around the ball.
        const float BehindMargin = 3f;
        const float AheadMargin = 3f;

        readonly List<TrackObject> _objects;
        readonly List<SmashWall> _walls;
        int _cursor;

        public Transform Root { get; }
        public float FinishZ { get; }
        public IReadOnlyList<TrackObject> Objects => _objects;
        public IReadOnlyList<SmashWall> Walls => _walls;

        public Track(Transform root, float finishZ, List<TrackObject> objectsSortedByZ, List<SmashWall> walls)
        {
            Root = root;
            FinishZ = finishZ;
            _objects = objectsSortedByZ;
            _walls = walls;
        }

        /// <summary>
        /// The ball only moves forward, so a cursor skips everything already behind it
        /// and each frame touches a handful of objects instead of the whole track.
        /// </summary>
        public void CollectOverlaps(Vector3 position, float radius, List<TrackObject> results)
        {
            results.Clear();
            while (_cursor < _objects.Count && _objects[_cursor].Z < position.z - BehindMargin)
                _cursor++;

            for (int i = _cursor; i < _objects.Count; i++)
            {
                var obj = _objects[i];
                if (obj.Z > position.z + radius + AheadMargin)
                    break;
                if (!obj.Consumed && obj.Overlaps(position, radius))
                    results.Add(obj);
            }
        }

        public int FirstIndexAtOrAfter(float z)
        {
            int lo = 0, hi = _objects.Count;
            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                if (_objects[mid].Z < z) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        public void Dispose()
        {
            if (Root != null)
                Object.Destroy(Root.gameObject);
        }
    }
}
