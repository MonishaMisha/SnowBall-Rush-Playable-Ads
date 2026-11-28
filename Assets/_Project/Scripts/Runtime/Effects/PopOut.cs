using UnityEngine;

namespace SnowballRush.Effects
{
    /// <summary>Quick overshoot-then-vanish used when a pickup is collected.</summary>
    public sealed class PopOut : MonoBehaviour
    {
        const float Duration = 0.125f;
        const float Overshoot = 1.3f;

        Vector3 _startScale;
        float _t;

        void OnEnable()
        {
            _startScale = transform.localScale;
            _t = 0f;
        }

        void Update()
        {
            _t += Time.deltaTime / Duration;
            float scale = _t < 0.3f
                ? Mathf.Lerp(1f, Overshoot, _t / 0.3f)
                : Mathf.Lerp(Overshoot, 0f, (_t - 0.3f) / 0.7f);
            transform.localScale = _startScale * scale;

            if (_t >= 1f)
                gameObject.SetActive(false);
        }
    }
}
