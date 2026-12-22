using System;
using System.IO;
using UnityEngine;

namespace SukuKataCeria
{
    public sealed class ProgressService
    {
        const string FileName = "progress.json";

        readonly string filePath;
        ProgressData data;

        public ProgressService()
            : this(Path.Combine(Application.persistentDataPath, FileName))
        {
        }

        public ProgressService(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Path file progres tidak boleh kosong.", nameof(filePath));
            }

            this.filePath = filePath;
            data = LoadOrCreate();
        }

        public LevelProgressData GetLevelProgress(int levelNumber)
        {
            ValidateLevelNumber(levelNumber);
            var progress = data.levels.Find(item => item.levelNumber == levelNumber);
            if (progress == null)
            {
                throw new InvalidOperationException(
                    $"Progres level {levelNumber} tidak ditemukan.");
            }

            return new LevelProgressData(
                progress.levelNumber,
                progress.stars,
                progress.correct,
                progress.wrong);
        }

        public bool IsCardScanned(string code)
        {
            ValidateCardCode(code);
            var card = data.cards.Find(item =>
                string.Equals(item.code, code, StringComparison.Ordinal));
            return card != null && card.scanned;
        }

        public void RecordLevelResult(int levelNumber, int correct, int wrong)
        {
            ValidateLevelNumber(levelNumber);
            if (correct < 0 || correct > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(correct),
                    "Jumlah benar harus antara 0 dan 5.");
            }

            if (wrong < 0 || wrong > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(wrong),
                    "Jumlah salah harus antara 0 dan 5.");
            }

            if (correct + wrong != 5)
            {
                throw new ArgumentException(
                    "Jumlah benar dan salah harus sama dengan 5.",
                    nameof(correct));
            }

            var progress = data.levels.Find(item => item.levelNumber == levelNumber);
            if (progress == null)
            {
                throw new InvalidOperationException(
                    $"Progres level {levelNumber} tidak ditemukan.");
            }

            progress.correct = correct;
            progress.wrong = wrong;
            progress.stars = ProgressRules.CalculateStars(correct);
            Save();
        }

        public void MarkCardScanned(string code)
        {
            ValidateCardCode(code);
            var card = data.cards.Find(item =>
                string.Equals(item.code, code, StringComparison.Ordinal));

            if (card == null)
            {
                data.cards.Add(new CardProgressData(code, true));
            }
            else
            {
                card.scanned = true;
            }

            Save();
        }

        ProgressData LoadOrCreate()
        {
            if (!File.Exists(filePath))
            {
                var initialData = CreateInitialData();
                data = initialData;
                Save();
                return initialData;
            }

            var json = File.ReadAllText(filePath);
            var loadedData = JsonUtility.FromJson<ProgressData>(json);
            if (loadedData == null)
            {
                throw new InvalidDataException("File progres JSON tidak valid.");
            }

            ValidateData(loadedData);
            return loadedData;
        }

        static ProgressData CreateInitialData()
        {
            var initialData = new ProgressData();
            for (var levelNumber = 1; levelNumber <= LevelCatalog.LevelCount; levelNumber++)
            {
                initialData.levels.Add(
                    new LevelProgressData(levelNumber, 0, 0, 0));
            }

            return initialData;
        }

        static void ValidateData(ProgressData loadedData)
        {
            if (loadedData.levels == null || loadedData.cards == null)
            {
                throw new InvalidDataException("Struktur progres JSON tidak lengkap.");
            }

            for (var levelNumber = 1; levelNumber <= LevelCatalog.LevelCount; levelNumber++)
            {
                var count = 0;
                foreach (var level in loadedData.levels)
                {
                    if (level.levelNumber == levelNumber)
                    {
                        count++;
                    }
                }

                if (count != 1)
                {
                    throw new InvalidDataException(
                        $"Progres level {levelNumber} harus muncul tepat satu kali.");
                }
            }
        }

        void Save()
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(filePath, json);
        }

        static void ValidateLevelNumber(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > LevelCatalog.LevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber),
                    $"Nomor level harus antara 1 dan {LevelCatalog.LevelCount}.");
            }
        }

        static void ValidateCardCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Kode kartu tidak boleh kosong.", nameof(code));
            }
        }
    }
}
