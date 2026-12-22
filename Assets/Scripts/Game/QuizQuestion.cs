using System;
using System.Collections.Generic;

namespace SukuKataCeria
{
    public sealed class QuizQuestion
    {
        public CardData CorrectCard { get; }
        public IReadOnlyList<string> Choices { get; }
        public string CorrectSyllable { get; }

        public QuizQuestion(
            CardData correctCard,
            IReadOnlyList<string> choices)
        {
            CorrectCard = correctCard ?? throw new ArgumentNullException(
                nameof(correctCard));
            Choices = choices ?? throw new ArgumentNullException(
                nameof(choices));
            CorrectSyllable = correctCard.Syllable;
        }
    }
}
