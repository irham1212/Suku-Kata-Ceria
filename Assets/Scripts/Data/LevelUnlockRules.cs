using System;

namespace SukuKataCeria
{
    public static class LevelUnlockRules
    {
        public static bool IsLevelUnlocked(int levelNumber, int previousCorrectAnswers)
        {
            if (levelNumber < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber),
                    "Nomor level harus minimal 1.");
            }

            if (previousCorrectAnswers < 0 || previousCorrectAnswers > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(previousCorrectAnswers),
                    "Jumlah benar sebelumnya harus antara 0 dan 5.");
            }

            return levelNumber == 1 || previousCorrectAnswers >= 4;
        }
    }
}
