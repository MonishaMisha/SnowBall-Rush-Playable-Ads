using UnityEngine;

namespace SnowballRush.UI
{
    /// <summary>
    /// Binds the view prefabs placed under this Canvas to the game, through <see cref="IGameSession"/>.
    /// Draw order = sibling order: HUD, tutorial, then the end card on top.
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public sealed class GameUI : MonoBehaviour
    {
        [SerializeField] GameFlow _flow;
        [SerializeField] HudView _hud;
        [SerializeField] TutorialView _tutorial;
        [SerializeField] EndCardView _endCard;

        void Awake()
        {
            Debug.Assert(_flow != null && _hud != null && _tutorial != null && _endCard != null,
                "GameUI is missing view references. Run Snowball Rush > Create UI Prefabs.", this);

            // Awake runs before GameFlow.Start, so the views are subscribed before TutorialStarted fires.
            // The field stays typed as GameFlow because Unity can't serialize an interface;
            // each view only gets the slice it needs.
            IGameSession session = _flow;
            _hud.Bind(session);
            _tutorial.Bind(session.Events);
            _endCard.Bind(session);
        }
    }
}
