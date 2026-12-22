namespace SukuKataCeria
{
    public sealed class GameSession
    {
        public int LevelNumber { get; set; } = 1;
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public bool HasCompletedRound { get; set; }

        public static GameSession Current { get; } = new();

        public void StartLevel(int levelNumber)
        {
            LevelNumber = levelNumber;
            CorrectAnswers = 0;
            WrongAnswers = 0;
            HasCompletedRound = false;
        }
    }
}
