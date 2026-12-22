using System;

namespace SukuKataCeria
{
    [Serializable]
    public sealed class LevelProgressData
    {
        public int levelNumber;
        public int stars;
        public int correct;
        public int wrong;

        public LevelProgressData()
        {
        }

        public LevelProgressData(int levelNumber, int stars, int correct, int wrong)
        {
            this.levelNumber = levelNumber;
            this.stars = stars;
            this.correct = correct;
            this.wrong = wrong;
        }
    }
}
