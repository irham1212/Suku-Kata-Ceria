using System;
using System.Collections.Generic;

namespace SukuKataCeria
{
    [Serializable]
    public sealed class ProgressData
    {
        public List<LevelProgressData> levels = new();
        public List<CardProgressData> cards = new();
    }
}
