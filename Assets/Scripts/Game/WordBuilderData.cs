using System;

namespace SukuKataCeria
{
    public sealed class WordBuilderData
    {
        public string Word { get; }
        public string First { get; }
        public string Rest { get; }
        public bool CanArrange { get; }

        public WordBuilderData(
            string word,
            string first,
            string rest,
            bool canArrange)
        {
            if (string.IsNullOrWhiteSpace(word))
            {
                throw new ArgumentException(
                    "Kata tidak boleh kosong.",
                    nameof(word));
            }

            Word = word;
            First = first;
            Rest = rest;
            CanArrange = canArrange;
        }
    }
}
