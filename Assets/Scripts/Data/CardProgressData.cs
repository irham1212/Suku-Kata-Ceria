using System;

namespace SukuKataCeria
{
    [Serializable]
    public sealed class CardProgressData
    {
        public string code;
        public bool scanned;

        public CardProgressData()
        {
        }

        public CardProgressData(string code, bool scanned)
        {
            this.code = code;
            this.scanned = scanned;
        }
    }
}
