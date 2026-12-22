using System;
using UnityEngine;

namespace SukuKataCeria
{
    public static class UiTheme
    {
        public const string CreamBackgroundHex = "#FBF6EA";
        public const string LightCreamHex = "#FFF6DC";
        public const string ConsonantBlueHex = "#1E5BB8";
        public const string VowelRedHex = "#C8202F";
        public const string AHex = "#F28B82";
        public const string IHex = "#6DB5F2";
        public const string UHex = "#B397EC";
        public const string EHex = "#F5A25D";
        public const string OHex = "#EE82B5";
        public const string YellowHex = "#F5C542";
        public const string PurpleHex = "#B397EC";
        public const string OrangeHex = "#F5A25D";
        public const string GreenHex = "#5CC48F";
        public const string BlueHex = "#6DB5F2";

        public static readonly Color CreamBackground = Parse(CreamBackgroundHex);
        public static readonly Color LightCream = Parse(LightCreamHex);
        public static readonly Color ConsonantBlue = Parse(ConsonantBlueHex);
        public static readonly Color VowelRed = Parse(VowelRedHex);
        public static readonly Color A = Parse(AHex);
        public static readonly Color I = Parse(IHex);
        public static readonly Color U = Parse(UHex);
        public static readonly Color E = Parse(EHex);
        public static readonly Color O = Parse(OHex);
        public static readonly Color Yellow = Parse(YellowHex);
        public static readonly Color Purple = Parse(PurpleHex);
        public static readonly Color Orange = Parse(OrangeHex);
        public static readonly Color Green = Parse(GreenHex);
        public static readonly Color Blue = Parse(BlueHex);

        static readonly Color[] ConsonantColors =
        {
            Yellow,
            Purple,
            Orange,
            Green,
            Blue
        };

        public static Color GetLevelColor(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > LevelCatalog.LevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber),
                    $"Nomor level harus antara 1 dan {LevelCatalog.LevelCount}.");
            }

            if (levelNumber == 1)
            {
                return VowelRed;
            }

            return ConsonantColors[(levelNumber - 2) % ConsonantColors.Length];
        }

        static Color Parse(string hex)
        {
            if (!ColorUtility.TryParseHtmlString(hex, out var color))
            {
                throw new ArgumentException($"Warna tidak valid: {hex}", nameof(hex));
            }

            return color;
        }
    }
}
