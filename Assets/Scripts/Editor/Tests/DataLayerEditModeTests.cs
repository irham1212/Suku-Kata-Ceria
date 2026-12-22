using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace SukuKataCeria
{
    public sealed class DataLayerEditModeTests
    {
        [Test]
        public void CardRepository_Reads100CardsInSourceOrder()
        {
            var repository = CardRepository.LoadFromResources();

            Assert.That(repository.Cards.Count, Is.EqualTo(100));
            Assert.That(repository.Cards[0].Syllable, Is.EqualTo("A"));
            Assert.That(repository.Cards[99].Syllable, Is.EqualTo("ZO"));
        }

        [Test]
        public void LevelCatalog_Has20LevelsWithFiveCards()
        {
            var repository = CardRepository.LoadFromResources();
            var catalog = new LevelCatalog(repository);

            Assert.That(catalog.Levels.Count, Is.EqualTo(20));
            Assert.That(catalog.Levels.All(level => level.Cards.Count == 5), Is.True);
        }

        [Test]
        public void VowelLevel_UsesA_I_U_E_OOrder()
        {
            var repository = CardRepository.LoadFromResources();
            var catalog = new LevelCatalog(repository);

            CollectionAssert.AreEqual(
                new[] { "A", "I", "U", "E", "O" },
                catalog.Levels[0].Cards.Select(card => card.Syllable).ToArray());
        }

        [Test]
        public void CardRepository_HasNoDuplicateSyllables()
        {
            var repository = CardRepository.LoadFromResources();
            var syllables = repository.Cards.Select(card => card.Syllable).ToList();

            Assert.That(new HashSet<string>(syllables).Count, Is.EqualTo(syllables.Count));
        }
    }
}
