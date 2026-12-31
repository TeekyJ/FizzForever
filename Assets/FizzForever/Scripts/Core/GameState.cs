namespace FizzForever.Core
{
    /// <summary>The high level state of a run.</summary>
    public enum GameState
    {
        Booting,
        Playing,
        LevelUp,
        Paused,
        GameOver,
        Victory
    }

    /// <summary>Summary of a finished run, shown on the end screen.</summary>
    public struct RunSummary
    {
        public float Time;
        public int Kills;
        public int Level;
        public int Gold;
        public int BestStreak;
        public int Coins;
        public bool Victory;
    }
}
