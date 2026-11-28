using SnowballRush.Gameplay;
using SnowballRush.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace SnowballRush.UI
{
    public sealed class HudView : MonoBehaviour
    {
        const int ComboToastAt = 5;

        [Tooltip("Left-anchored fill inside the progress bar. Its width is driven from IGameSession.Progress.")]
        [SerializeField] RectTransform _progressFill;
        [SerializeField] Text _gems;
        [SerializeField] Text _toast;
        [SerializeField] Image _flash;
        [Tooltip("Most networks require the store link to be reachable at all times, not just on the end card.")]
        [SerializeField] Button _install;

        IGameSession _session;
        float _gemPunch;
        float _toastTime;
        float _flashAlpha;

        public void Bind(IGameSession session)
        {
            _session = session;
            var e = session.Events;
            e.RunStarted += OnRunStarted;
            e.GemsChanged += OnGemsChanged;
            e.ComboIncreased += OnComboIncreased;
            e.ObstacleHit += OnObstacleHit;
            e.WallSmashed += OnWallSmashed;
            _install.onClick.AddListener(OnInstallClicked);

            _gems.text = "0";
            _toast.text = string.Empty;
            _flash.color = Color.clear;
        }

        void OnDestroy()
        {
            if (_session == null) return;
            var e = _session.Events;
            e.RunStarted -= OnRunStarted;
            e.GemsChanged -= OnGemsChanged;
            e.ComboIncreased -= OnComboIncreased;
            e.ObstacleHit -= OnObstacleHit;
            e.WallSmashed -= OnWallSmashed;
            _install.onClick.RemoveListener(OnInstallClicked);
        }

        void OnInstallClicked() => _session.OpenStore("hud");

        void OnRunStarted(bool isRetry) => _gems.text = "0";

        void OnGemsChanged(int total)
        {
            _gems.text = total.ToString();
            _gemPunch = 1f;
        }

        void OnComboIncreased(int combo)
        {
            if (combo == ComboToastAt)
                Toast("GREAT!", Color.white, 0.6f);
        }

        void OnObstacleHit(TrackObject source, Vector3 position, bool tookDamage)
        {
            if (!tookDamage) return;
            _flashAlpha = 0.35f;
            Toast("OUCH!", Palette.Danger, 0.6f);
        }

        void OnWallSmashed(SmashWall wall, Vector3 hitPoint) => Toast($"x{wall.Multiplier}!", wall.Color, 0.7f);

        void Toast(string text, Color color, float seconds)
        {
            _toast.text = text;
            _toast.color = color;
            _toastTime = seconds;
            _toast.rectTransform.localScale = Vector3.one * 1.6f;
        }

        void Update()
        {
            if (_session == null) return;
            float dt = Time.unscaledDeltaTime;

            // Fill keeps the same inset on both ends, so its max width follows the bar's size in the prefab.
            var bar = (RectTransform)_progressFill.parent;
            float maxWidth = bar.rect.width - 2f * _progressFill.anchoredPosition.x;
            _progressFill.sizeDelta = new Vector2(_session.Progress * maxWidth, _progressFill.sizeDelta.y);

            _gemPunch = Mathf.MoveTowards(_gemPunch, 0f, dt * 5f);
            _gems.rectTransform.localScale = Vector3.one * (1f + _gemPunch * 0.4f);

            if (_toastTime > 0f)
            {
                _toastTime -= dt;
                _toast.rectTransform.localScale = Vector3.Lerp(_toast.rectTransform.localScale, Vector3.one, 1f - Mathf.Exp(-14f * dt));
                var c = _toast.color;
                c.a = Mathf.Clamp01(_toastTime * 4f);
                _toast.color = c;
            }

            _flashAlpha = Mathf.MoveTowards(_flashAlpha, 0f, dt * 1.5f);
            var flash = Palette.Danger;
            flash.a = _flashAlpha;
            _flash.color = flash;
        }
    }
}
