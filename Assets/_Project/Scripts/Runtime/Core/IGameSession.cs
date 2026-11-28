namespace SnowballRush
{
    /// <summary>
    /// What presentation code is allowed to see of the game: events to listen to, run progress for
    /// the bar, and the two things a player can ask for (retry, store). Implemented by
    /// <see cref="GameFlow"/>; views, audio and effects never get the whole state machine.
    /// </summary>
    public interface IGameSession
    {
        GameEvents Events { get; }

        /// <summary>0 at the start line, 1 at the finish.</summary>
        float Progress { get; }

        /// <summary>Ignored unless the run has ended and a retry is left.</summary>
        void Retry();

        /// <param name="source">Where the tap came from ("hud", "endcard"), for analytics.</param>
        void OpenStore(string source);
    }
}
