using System;

namespace SukuKataCeria
{
    public static class ProgressRules
    {
        public static int CalculateStars(int correctAnswers)
        {
            if (correctAnswers < 0 || correctAnswers > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(correctAnswers),
                    "Jumlah benar harus antara 0 dan 5.");
            }

            if (correctAnswers == 5)
            {
                return 3;
            }

            if (correctAnswers == 4)
            {
                return 2;
            }

            if (correctAnswers == 3)
            {
                return 1;
            }

            return 0;
        }
    }
}
