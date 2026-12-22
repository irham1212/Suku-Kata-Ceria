using System;
using System.Collections.Generic;
using UnityEngine;

namespace SukuKataCeria
{
    public sealed class CardRepository
    {
        const string SeriesLetters = "BCDFGHJKLMNPRSTVWYZ";

        public IReadOnlyList<CardData> Cards { get; }

        public CardRepository(IReadOnlyList<CardData> cards)
        {
            Cards = cards ?? throw new ArgumentNullException(nameof(cards));
        }

        public static CardRepository LoadFromResources()
        {
            var csv = Resources.Load<TextAsset>("cards");
            if (csv == null)
            {
                throw new InvalidOperationException("Assets/Resources/cards.csv tidak ditemukan.");
            }

            return FromCsv(csv.text);
        }

        public static CardRepository FromCsv(string csvText)
        {
            if (string.IsNullOrWhiteSpace(csvText))
            {
                throw new ArgumentException("Isi cards.csv kosong.", nameof(csvText));
            }

            var lines = csvText.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var cards = new List<CardData>();

            for (var i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                var columns = line.Split(',');
                if (columns.Length != 3)
                {
                    throw new FormatException($"Baris {i + 1} cards.csv harus memiliki 3 kolom.");
                }

                var syllable = columns[0].Trim();
                var word = columns[1].Trim();
                var code = columns[2].Trim();
                var isVowel = code.StartsWith("VK-", StringComparison.Ordinal);
                var seriesIndex = GetSeriesIndex(code, isVowel);
                cards.Add(new CardData(syllable, word, code, seriesIndex, isVowel));
            }

            return new CardRepository(cards);
        }

        static int GetSeriesIndex(string code, bool isVowel)
        {
            if (isVowel)
            {
                return 0;
            }

            if (code.Length < 3)
            {
                throw new FormatException($"Kode kartu tidak valid: {code}");
            }

            var seriesPosition = SeriesLetters.IndexOf(code[0]);
            if (seriesPosition < 0)
            {
                throw new FormatException($"Seri kartu tidak dikenal: {code}");
            }

            return seriesPosition + 1;
        }
    }
}
