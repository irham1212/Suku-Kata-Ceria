using System;
using System.Collections.Generic;

namespace SukuKataCeria
{
    public sealed class LevelDefinition
    {
        public int LevelNumber { get; }
        public string SeriesName { get; }
        public int SeriesIndex { get; }
        public bool IsVowel { get; }
        public IReadOnlyList<CardData> Cards { get; }

        public LevelDefinition(
            int levelNumber,
            string seriesName,
            int seriesIndex,
            bool isVowel,
            IReadOnlyList<CardData> cards)
        {
            LevelNumber = levelNumber;
            SeriesName = seriesName;
            SeriesIndex = seriesIndex;
            IsVowel = isVowel;
            Cards = cards ?? throw new ArgumentNullException(nameof(cards));
        }
    }
}
