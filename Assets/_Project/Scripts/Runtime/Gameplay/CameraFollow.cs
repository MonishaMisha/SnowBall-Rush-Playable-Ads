using UnityEngine;

namespace SnowballRush.Gameplay
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [Header("Framing")]
        [SerializeField] float _height = 4.8f;
        [SerializeField] float _heightPerSize = 1.6f;
        [SerializeField] float _distance = 7.5f;
        [SerializeField] float _distancePerSize = 1.4f;
        [SerializeField] float _lookAhead = 6f;
        [SerializeField, Range(0f, 1f)] float _lateralFollow = 0.55f;
        [SerializeField] float _sharpness = 6f;

        [Header("Field of view")]
        [Tooltip("Playables run in both orientations; portrait needs a wider FOV to show the road.")]
        [SerializeField] float _portraitFov = 68f;
        [SerializeField] float _landscapeFov = 50f;

        Camera _camera;
        Vector3 _position;
        float _shakeTime;
        float _shakeAmplitude;

        public Snowball Target { get; set; }

        void Awake() => _camera = GetComponent<Camera>();

        public void Shake(float amplitude, float duration)
        {
            _shakeAmplitude = Mathf.Max(_shakeAmplitude, amplitude);
            _shakeTime = Mathf.Max(_shakeTime, duration);
        }

        public void Snap()
        {
            _position = DesiredPosition();
            Apply(0f);
        }

        void LateUpdate()
        {
            if (Target == null) return;
            _position = Vector3.Lerp(_position, DesiredPosition(), 1f - Mathf.Exp(-_sharpness * Time.deltaTime));
            Apply(Time.deltaTime);
        }

        Vector3 DesiredPosition()
        {
            var p = Target.transform.position;
            float s = Target.VisualSize;
            return new Vector3(p.x * _lateralFollow, _height + s * _heightPerSize, p.z - _distance - s * _distancePerSize);
        }

        void Apply(float dt)
        {
            _camera.fieldOfView = Screen.height > Screen.width ? _portraitFov : _landscapeFov;

            var target = Target.transform.position;
            transform.position = _position;
            transform.LookAt(new Vector3(target.x * 0.8f, Target.VisualSize * 0.4f, target.z + _lookAhead));

            if (_shakeTime <= 0f) return;
            _shakeTime -= dt;
            transform.position += Random.insideUnitSphere * _shakeAmplitude;
            if (_shakeTime <= 0f) _shakeAmplitude = 0f;
        }
    }
}
