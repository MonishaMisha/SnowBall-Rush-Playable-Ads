using UnityEngine;

namespace SnowballRush.UI
{
    /// <summary>Gentle scale pulse for buttons and titles. Runs on unscaled time so it keeps going while paused.</summary>
    public sealed class UIPulse : MonoBehaviour
    {
        [SerializeField] float _amount = 0.07f;
        [SerializeField] float _speed = 5f;

        void Update()
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * _speed) * _amount;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
