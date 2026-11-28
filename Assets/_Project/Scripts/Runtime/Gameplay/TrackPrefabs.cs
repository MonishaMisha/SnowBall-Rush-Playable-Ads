using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// The prefabs TrackBuilder places. Where they go still comes from the seeded
    /// <see cref="LevelLayout"/>; these only decide what each piece looks like and does.
    /// </summary>
    [CreateAssetMenu(menuName = "Snowball Rush/Track Prefabs", fileName = "TrackPrefabs")]
    public sealed class TrackPrefabs : ScriptableObject
    {
        [Header("Pickups and obstacles")]
        [Tooltip("One prefab per TrackObjectKind the layout places, matched by the prefab's Kind. " +
                 "Each needs a TrackObject and a ContactEffect.")]
        [SerializeField] TrackObject[] _objects;

        [Header("Finale")]
        [SerializeField] GameObject _finishArch;
        [SerializeField] SmashWall _smashWall;

        [Header("Scenery")]
        [Tooltip("Unit cube. TrackBuilder sizes it to cover the whole level.")]
        [SerializeField] GameObject _ground;
        [Tooltip("Unit cube. TrackBuilder sizes it to the track's width and length.")]
        [SerializeField] GameObject _road;
        [Tooltip("Placed along both edges in this order, repeating. Each segment should be 3 units long (TrackBuilder.RailSegmentLength).")]
        [SerializeField] GameObject[] _railSegments;
        [Tooltip("Placed beside the track at a random size between 0.8x and 1.6x.")]
        [SerializeField] GameObject _tree;

        public GameObject FinishArch => _finishArch;
        public SmashWall SmashWall => _smashWall;
        public GameObject Ground => _ground;
        public GameObject Road => _road;
        public GameObject[] RailSegments => _railSegments;
        public GameObject Tree => _tree;

        /// <summary>The prefab whose TrackObject.Kind matches, or null if none is listed.</summary>
        public TrackObject For(TrackObjectKind kind)
        {
            if (_objects == null) return null;
            foreach (var prefab in _objects)
                if (prefab != null && prefab.Kind == kind)
                    return prefab;
            return null;
        }
    }
}
