#if UNITY_EDITOR
using System;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SukuKataCeria
{
    public static class WordCsvGenerator
    {
        const string OutputPath = "Assets/Resources/words.csv";

        [MenuItem("Tools/Suku Kata Ceria/Generate words.csv")]
        public static void Generate()
        {
            var repository = CardRepository.LoadFromResources();
            var csv = BuildCsv(repository);
            System.IO.File.WriteAllText(OutputPath, csv, new UTF8Encoding(false));
            AssetDatabase.Refresh();
            Debug.Log($"Berhasil membuat {OutputPath}.");
        }

        static string BuildCsv(CardRepository repository)
        {
            var csv = new StringBuilder();
            csv.AppendLine("word,first,rest,susun");

            foreach (var card in repository.Cards)
            {
                if (!card.Word.StartsWith(card.Syllable, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Kata {card.Word} tidak diawali suku kata {card.Syllable}.");
                }

                var rest = card.Word.Substring(card.Syllable.Length);
                var canArrange = rest.Length <= 4 && !StartsWithConsonantCluster(rest);
                csv.Append(EscapeCsv(card.Word));
                csv.Append(',');
                csv.Append(EscapeCsv(card.Syllable));
                csv.Append(',');
                csv.Append(EscapeCsv(rest));
                csv.Append(',');
                csv.AppendLine(canArrange ? "true" : "false");
            }

            return csv.ToString();
        }

        static bool StartsWithConsonantCluster(string text)
        {
            return text.Length >= 2 && IsConsonant(text[0]) && IsConsonant(text[1]);
        }

        static bool IsConsonant(char value)
        {
            var letter = char.ToUpperInvariant(value);
            return letter >= 'A' && letter <= 'Z'
                && letter != 'A' && letter != 'I' && letter != 'U'
                && letter != 'E' && letter != 'O';
        }

        static string EscapeCsv(string value)
        {
            if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
#endif
