using SnowballRush.Effects;
using UnityEngine;

namespace SnowballRush.Gameplay
{
    // Overlap is a box-vs-circle test on the XZ plane. Cheaper than physics, deterministic,
    // and it lets the build drop the PhysX module entirely.
    // What touching it does is the job of the ContactEffect component on the same prefab.
    public sealed class TrackObject : MonoBehaviour
    {
        // Slightly smaller than the visual radius; grazing a rock shouldn't count.
        const float HitboxScale = 0.85f;

        [Tooltip("Which LevelLayout placements use this prefab (see TrackPrefabs).")]
        [SerializeField] TrackObjectKind _kind;
        [Tooltip("Hitbox half-size on X (across) and Z (along the track), in world units.")]
        [SerializeField] Vector2 _halfExtents = new Vector2(0.3f, 0.3f);
        [Tooltip("Spin and bob in place (gems).")]
        [SerializeField] bool _animate;
        [Tooltip("Max extra yaw in degrees, picked from the Z position so it's the same every run. Breaks up rows of identical rocks.")]
        [SerializeField] float _yawJitter;
        [SerializeField] ContactFeedback _feedback;

        ContactEffect _effect;
        float _bobPhase;
        float _baseY;

        public TrackObjectKind Kind => _kind;
        public float YawJitter => _yawJitter;
        public ContactFeedback Feedback => _feedback;
        public float AutopilotValue => _effect != null ? _effect.AutopilotValue : 0f;
        public float Z { get; private set; }
        public bool Consumed { get; private set; }

        /// <summary>Call once the object is in its final position: Z is cached for the sorted overlap scan.</summary>
        public void Initialize()
        {
            _effect = GetComponent<ContactEffect>();
            Debug.Assert(_effect != null, $"Track object '{name}' has no ContactEffect component, so touching it does nothing.", this);

            Z = transform.position.z;
            _baseY = transform.localPosition.y;
            _bobPhase = Z * 0.37f;
            enabled = _animate;
        }

        public bool Overlaps(Vector3 point, float radius)
        {
            var p = transform.position;
            float r = radius * HitboxScale;
            return Mathf.Abs(p.x - point.x) < _halfExtents.x + r
                && Mathf.Abs(p.z - point.z) < _halfExtents.y + r;
        }

        /// <summary>The ball touched this object: run its effect (which also consumes it).</summary>
        public void Contact(IRunContext run)
        {
            if (_effect != null)
                _effect.Apply(run, this);
            else
                Consume(popOut: false);
        }

        public void Consume(bool popOut)
        {
            Consumed = true;
            enabled = false;
            if (popOut)
                gameObject.AddComponent<PopOut>();
            else
                gameObject.SetActive(false);
        }

        void Update()
        {
            transform.Rotate(0f, 140f * Time.deltaTime, 0f, Space.World);
            var p = transform.localPosition;
            p.y = _baseY + Mathf.Sin(Time.time * 3f + _bobPhase) * 0.12f;
            transform.localPosition = p;
        }

        // Shows the hitbox when the prefab or an instance is selected. Red = avoid, green = collect.
        void OnDrawGizmosSelected()
        {
            var effect = GetComponent<ContactEffect>();
            Gizmos.color = effect != null && effect.AutopilotValue < 0f ? Color.red : Color.green;
            var p = transform.position;
            Gizmos.DrawWireCube(new Vector3(p.x, 0.05f, p.z), new Vector3(_halfExtents.x * 2f, 0.1f, _halfExtents.y * 2f));
        }
    }
}
