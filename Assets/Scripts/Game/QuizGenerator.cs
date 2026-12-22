using System;
using System.Collections.Generic;

namespace SukuKataCeria
{
    public sealed class QuizGenerator
    {
        readonly int randomSeed;

        public QuizGenerator(int randomSeed)
        {
            this.randomSeed = randomSeed;
        }

        public IReadOnlyList<QuizQuestion> Generate(LevelDefinition level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (level.Cards.Count != LevelCatalog.CardsPerLevel)
            {
                throw new ArgumentException(
                    "Level harus memiliki tepat 5 kartu.",
                    nameof(level));
            }

            var random = new System.Random(
                randomSeed + level.LevelNumber * 1000);
            var questions = new List<QuizQuestion>();

            foreach (var card in level.Cards)
            {
                var distractors = new List<string>();
                foreach (var candidate in level.Cards)
                {
                    if (candidate.Syllable != card.Syllable)
                    {
                        distractors.Add(candidate.Syllable);
                    }
                }

                Shuffle(distractors, random);
                if (distractors.Count < 2)
                {
                    throw new InvalidOperationException(
                        "Setiap level membutuhkan minimal dua pengecoh.");
                }

                var choices = new List<string>
                {
                    card.Syllable,
                    distractors[0],
                    distractors[1]
                };
                Shuffle(choices, random);
                questions.Add(new QuizQuestion(card, choices));
            }

            var used = new HashSet<string>();
            foreach (var question in questions)
            {
                if (!used.Add(question.CorrectSyllable))
                {
                    throw new InvalidOperationException(
                        "Generator membuat soal suku kata ganda.");
                }
            }

            return questions;
        }

        static void Shuffle<T>(IList<T> values, System.Random random)
        {
            for (var i = values.Count - 1; i > 0; i--)
            {
                var swapIndex = random.Next(i + 1);
                var value = values[i];
                values[i] = values[swapIndex];
                values[swapIndex] = value;
            }
        }
    }
}
