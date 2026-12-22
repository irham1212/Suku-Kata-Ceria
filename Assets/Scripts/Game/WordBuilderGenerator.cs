using System;
using System.Collections.Generic;
using UnityEngine;

namespace SukuKataCeria
{
    public sealed class WordBuilderGenerator
    {
        public IReadOnlyList<WordBuilderData> Words { get; }

        public static WordBuilderGenerator LoadFromResources()
        {
            var csv = Resources.Load<TextAsset>("words");
            if (csv == null)
            {
                throw new InvalidOperationException(
                    "Assets/Resources/words.csv tidak ditemukan.");
            }

            return FromCsv(csv.text);
        }

        public static WordBuilderGenerator FromCsv(string csvText)
        {
            if (string.IsNullOrWhiteSpace(csvText))
            {
                throw new ArgumentException(
                    "Isi words.csv kosong.",
                    nameof(csvText));
            }

            var lines = csvText
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n');
            var words = new List<WordBuilderData>();

            for (var i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                var columns = line.Split(',');
                if (columns.Length != 4)
                {
                    throw new FormatException(
                        $"Baris {i + 1} words.csv harus memiliki 4 kolom.");
                }

                if (!bool.TryParse(columns[3].Trim(), out var canArrange))
                {
                    throw new FormatException(
                        $"Nilai susun tidak valid pada baris {i + 1}.");
                }

                if (canArrange)
                {
                    words.Add(new WordBuilderData(
                        columns[0].Trim(),
                        columns[1].Trim(),
                        columns[2].Trim(),
                        true));
                }
            }

            return new WordBuilderGenerator(words);
        }

        WordBuilderGenerator(IReadOnlyList<WordBuilderData> words)
        {
            Words = words ?? throw new ArgumentNullException(nameof(words));
        }

        public IReadOnlyList<WordBuilderData> Generate(
            int levelNumber,
            int count)
        {
            if (levelNumber < 1 || levelNumber > LevelCatalog.LevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber));
            }

            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Jumlah kata harus minimal 1.");
            }

            var cards = CardRepository.LoadFromResources().Cards;
            var levelCards = new HashSet<string>();
            var firstCardIndex = (levelNumber - 1) * LevelCatalog.CardsPerLevel;
            for (var i = 0; i < LevelCatalog.CardsPerLevel; i++)
            {
                levelCards.Add(cards[firstCardIndex + i].Syllable);
            }

            var matching = new List<WordBuilderData>();
            foreach (var word in Words)
            {
                if (levelCards.Contains(word.First))
                {
                    matching.Add(word);
                }
            }

            if (matching.Count == 0)
            {
                return Array.Empty<WordBuilderData>();
            }

            matching.Sort((left, right) =>
                StringComparer.Ordinal.Compare(left.Word, right.Word));

            var result = new List<WordBuilderData>();
            for (var i = 0; i < count && i < matching.Count; i++)
            {
                result.Add(matching[i]);
            }

            return result;
        }

        public IReadOnlyList<WordBuilderData> Generate(
            int levelNumber,
            int count,
            CardRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            if (levelNumber < 1 || levelNumber > LevelCatalog.LevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber));
            }

            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Jumlah kata harus minimal 1.");
            }

            var levelCards = new HashSet<string>();
            var firstCardIndex = (levelNumber - 1) * LevelCatalog.CardsPerLevel;
            for (var i = 0; i < LevelCatalog.CardsPerLevel; i++)
            {
                levelCards.Add(repository.Cards[firstCardIndex + i].Syllable);
            }

            var matching = new List<WordBuilderData>();
            foreach (var word in Words)
            {
                if (levelCards.Contains(word.First))
                {
                    matching.Add(word);
                }
            }

            matching.Sort((left, right) =>
                StringComparer.Ordinal.Compare(left.Word, right.Word));

            var result = new List<WordBuilderData>();
            for (var i = 0; i < count && i < matching.Count; i++)
            {
                result.Add(matching[i]);
            }

            return result;
        }
    }
}
