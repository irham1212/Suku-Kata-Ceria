namespace SukuKataCeria
{
    public sealed class CardData
    {
        public string Syllable { get; }
        public string Word { get; }
        public string Code { get; }
        public int SeriesIndex { get; }
        public bool IsVowel { get; }

        public CardData(string syllable, string word, string code, int seriesIndex, bool isVowel)
        {
            Syllable = syllable;
            Word = word;
            Code = code;
            SeriesIndex = seriesIndex;
            IsVowel = isVowel;
        }
    }
}
