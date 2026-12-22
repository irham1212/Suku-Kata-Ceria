using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace SukuKataCeria
{
    public sealed class QuizGeneratorEditModeTests
    {
        [Test]
        public void Generator_CreatesFiveUniqueQuestionsWithThreeChoices()
        {
            var repository = CardRepository.LoadFromResources();
            var catalog = new LevelCatalog(repository);
            var generator = new QuizGenerator(123);

            var questions = generator.Generate(catalog.Levels[1]);

            Assert.That(questions.Count, Is.EqualTo(5));
            Assert.That(
                questions.Select(question => question.CorrectSyllable).Distinct().Count(),
                Is.EqualTo(5));

            foreach (var question in questions)
            {
                Assert.That(question.Choices.Count, Is.EqualTo(3));
                Assert.That(
                    new HashSet<string>(question.Choices).Count,
                    Is.EqualTo(3));
                Assert.That(
                    question.Choices.Contains(question.CorrectSyllable),
                    Is.True);
            }
        }

        [Test]
        public void Generator_DoesNotRepeatCorrectSyllables()
        {
            var repository = CardRepository.LoadFromResources();
            var catalog = new LevelCatalog(repository);
            var generator = new QuizGenerator(456);

            var questions = generator.Generate(catalog.Levels[0]);
            var correct = questions
                .Select(question => question.CorrectSyllable)
                .ToArray();

            CollectionAssert.AreEquivalent(
                new[] { "A", "I", "U", "E", "O" },
                correct);
        }
    }
}
