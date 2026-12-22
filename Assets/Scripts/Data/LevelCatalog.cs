using System;
using System.Collections.Generic;

namespace SukuKataCeria
{
    public sealed class LevelCatalog
    {
        public const int LevelCount = 20;
        public const int CardsPerLevel = 5;

        public IReadOnlyList<LevelDefinition> Levels { get; }

        public LevelCatalog(CardRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            if (repository.Cards.Count != LevelCount * CardsPerLevel)
            {
                throw new InvalidOperationException(
                    $"Katalog level membutuhkan {LevelCount * CardsPerLevel} kartu.");
            }

            var levels = new LevelDefinition[LevelCount];
            for (var levelIndex = 0; levelIndex < LevelCount; levelIndex++)
            {
                var cards = new CardData[CardsPerLevel];
                for (var cardIndex = 0; cardIndex < CardsPerLevel; cardIndex++)
                {
                    var card = repository.Cards[levelIndex * CardsPerLevel + cardIndex];
                    if (card.SeriesIndex != levelIndex)
                    {
                        throw new InvalidOperationException(
                            $"Urutan seri kartu tidak sesuai pada level {levelIndex + 1}.");
                    }

                    cards[cardIndex] = card;
                }

                var isVowel = levelIndex == 0;
                var seriesName = isVowel ? "Vokal" : cards[0].Syllable.Substring(0, 1);
                levels[levelIndex] = new LevelDefinition(
                    levelIndex + 1,
                    seriesName,
                    levelIndex,
                    isVowel,
                    cards);
            }

            Levels = Array.AsReadOnly(levels);
        }
    }
}
