using SnowballRush.Rendering;
using UnityEngine;
using UnityEngine.UI;

namespace SnowballRush.UI
{
    /// <summary>
    /// The root's full-screen dim image is a raycast target on purpose: it swallows taps
    /// so the game can't be steered behind the card.
    /// </summary>
    public sealed class EndCardView : MonoBehaviour
    {
        [SerializeField] RectTransform _card;
        [SerializeField] Text _title;
        [SerializeField] Text _subtitle;
        [SerializeField] Text _score;
        [SerializeField] Button _playNow;
        [SerializeField] Button _retry;

        IGameSession _session;

        public void Bind(IGameSession session)
        {
            _session = session;
            session.Events.RunEnded += Show;
            session.Events.RunStarted += Hide;
            _playNow.onClick.AddListener(OnPlayNowClicked);
            _retry.onClick.AddListener(OnRetryClicked);
            gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (_session == null) return;
            _session.Events.RunEnded -= Show;
            _session.Events.RunStarted -= Hide;
            _playNow.onClick.RemoveListener(OnPlayNowClicked);
            _retry.onClick.RemoveListener(OnRetryClicked);
        }

        void OnPlayNowClicked() => _session.OpenStore("endcard");

        void OnRetryClicked() => _session.Retry();

        void Show(RunResult result)
        {
            switch (result.Outcome)
            {
                case RunOutcome.Won:
                    _title.text = "LEVEL COMPLETE!";
                    _subtitle.text = result.Multiplier > 1
                        ? $"Smashed to x{result.Multiplier}  -  {result.Gems} gems"
                        : $"Made it to the finish  -  {result.Gems} gems";
                    break;
                case RunOutcome.Melted:
                    _title.text = "OUT OF SNOW!";
                    _subtitle.text = "Your snowball melted away";
                    break;
                default:
                    _title.text = "TIME'S UP!";
                    _subtitle.text = "Keep rolling in the full game";
                    break;
            }

            _title.color = result.Won ? Palette.Finish : Palette.Danger;
            _score.text = result.Score > 0 ? result.Score.ToString("N0") : string.Empty;
            _retry.gameObject.SetActive(result.CanRetry);
            _card.localScale = Vector3.one * 0.6f;
            gameObject.SetActive(true);
        }

        void Hide(bool isRetry) => gameObject.SetActive(false);

        void Update() =>
            _card.localScale = Vector3.Lerp(_card.localScale, Vector3.one, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
    }
}
