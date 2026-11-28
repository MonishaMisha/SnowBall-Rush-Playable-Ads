using UnityEngine;

namespace SnowballRush.Effects
{
    /// <summary>Ballistic motion for particles and wall blocks. No Rigidbody, so no physics module.</summary>
    public sealed class Debris : MonoBehaviour
    {
        static readonly Vector3 Gravity = new Vector3(0f, -9.81f, 0f);

        Vector3 _velocity;
        Vector3 _angularVelocity;
        Vector3 _startScale;
        float _life;
        float _lifetime;

        public void Launch(Vector3 velocity, Vector3 angularVelocity, float lifetime)
        {
            _velocity = velocity;
            _angularVelocity = angularVelocity;
            _life = _lifetime = lifetime;
            _startScale = transform.localScale;
            enabled = true;
            gameObject.SetActive(true);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _velocity += Gravity * dt;
            transform.position += _velocity * dt;
            transform.Rotate(_angularVelocity * dt, Space.World);

            _life -= dt;
            transform.localScale = _startScale * Mathf.Clamp01(_life / _lifetime);
            if (_life <= 0f)
                gameObject.SetActive(false);
        }
    }
}
