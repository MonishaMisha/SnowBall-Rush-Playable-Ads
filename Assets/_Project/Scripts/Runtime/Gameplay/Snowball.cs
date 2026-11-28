using UnityEngine;

namespace SnowballRush.Gameplay
{
    /// <summary>
    /// The root only moves along the track. <see cref="_visual"/> (a unit sphere, 1 unit across,
    /// plus its specks) rolls, grows and squashes, so restyle the ball inside that child.
    /// </summary>
    public sealed class Snowball : MonoBehaviour, IRunBall
    {
        [Tooltip("Child that rolls, grows and squashes. Modelled at size 1 (a 1-unit-wide sphere).")]
        [SerializeField] Transform _visual;
        [SerializeField] float _steerSharpness = 16f;
        [SerializeField] float _growSharpness = 10f;
        [SerializeField, Range(0f, 0.5f)] float _squashAmount = 0.18f;

        GameSettings _settings;
        SnowballSize _size;
        float _visualSize;
        float _squash;

        public float Size => _size.Value;
        public float VisualSize => _visualSize;
        public float Radius => _visualSize * 0.5f;
        public bool IsMelted => _size.IsMelted;
        public float TargetX { get; set; }
        public float SpeedScale { get; set; } = 1f;

        public void Initialize(GameSettings settings)
        {
            Debug.Assert(_visual != null, "Snowball has no Visual assigned.", this);
            _settings = settings;
        }

        public void ResetRun()
        {
            _size = new SnowballSize(_settings.StartSize, _settings.MinSize, _settings.MaxSize);
            _visualSize = _size.Value;
            _squash = 0f;
            TargetX = 0f;
            SpeedScale = 1f;
            transform.position = new Vector3(0f, Radius, 0f);
            _visual.localRotation = Quaternion.identity;
            _visual.localScale = Vector3.one * _visualSize;
            gameObject.SetActive(true);
        }

        public void Grow(float amount) => _size.Grow(amount);

        public void TakeHit(float amount)
        {
            _size.Shrink(amount);
            _squash = 1f;
        }

        public bool CanAfford(float cost) => _size.CanAfford(cost);

        public void Tick(float dt)
        {
            _visualSize = Mathf.Lerp(_visualSize, _size.Value, 1f - Mathf.Exp(-_growSharpness * dt));

            float limit = Mathf.Max(0f, _settings.TrackHalfWidth - Radius);
            TargetX = Mathf.Clamp(TargetX, -limit, limit);

            var pos = transform.position;
            float oldX = pos.x;
            pos.x = Mathf.Lerp(pos.x, TargetX, 1f - Mathf.Exp(-_steerSharpness * dt));
            float forward = _settings.ForwardSpeed * SpeedScale * dt;
            pos.z += forward;
            pos.y = Radius;
            transform.position = pos;

            Roll(new Vector3(pos.x - oldX, 0f, forward));

            _squash = Mathf.MoveTowards(_squash, 0f, dt * 4f);
            float s = Mathf.Sin(_squash * Mathf.PI) * _squashAmount;
            _visual.localScale = new Vector3(_visualSize * (1f + s), _visualSize * (1f - s), _visualSize * (1f + s));
        }

        void Roll(Vector3 delta)
        {
            float distance = delta.magnitude;
            if (distance < 1e-5f || Radius < 0.01f)
                return;
            var axis = Vector3.Cross(Vector3.up, delta / distance);
            _visual.Rotate(axis, distance / Radius * Mathf.Rad2Deg, Space.World);
        }
    }
}
