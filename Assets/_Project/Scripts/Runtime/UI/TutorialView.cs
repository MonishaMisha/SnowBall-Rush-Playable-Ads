using UnityEngine;

namespace SnowballRush.UI
{
    public sealed class TutorialView : MonoBehaviour
    {
        [SerializeField] RectTransform _finger;
        [Tooltip("How far the finger swipes left and right of its resting position.")]
        [SerializeField] float _swipeHalfWidth = 260f;
        [SerializeField] float _swipeSpeed = 2.4f;

        GameEvents _events;
        Vector2 _fingerHome;

        public void Bind(GameEvents events)
        {
            _events = events;
            _fingerHome = _finger.anchoredPosition;
            events.TutorialStarted += Show;
            events.RunStarted += Hide;
            gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (_events == null) return;
            _events.TutorialStarted -= Show;
            _events.RunStarted -= Hide;
        }

        void Show() => gameObject.SetActive(true);

        void Hide(bool isRetry) => gameObject.SetActive(false);

        void Update()
        {
            float t = Time.unscaledTime * _swipeSpeed;
            _finger.anchoredPosition = _fingerHome + new Vector2(Mathf.Sin(t) * _swipeHalfWidth, Mathf.Abs(Mathf.Cos(t)) * -20f);
        }
    }
}
