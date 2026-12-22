#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public static class EditModeBatchRunner
    {
        [MenuItem("Tools/Suku Kata Ceria/Run All EditMode Tests")]
        public static void RunAll()
        {
            var passed = 0;
            var failed = 0;

            Run("CardRepository_Reads100Cards", () =>
            {
                var repository = CardRepository.LoadFromResources();
                if (repository.Cards.Count != 100)
                {
                    throw new Exception("Jumlah kartu bukan 100.");
                }
            }, ref passed, ref failed);

            Run("LevelCatalog_Has20LevelsWithFiveCards", () =>
            {
                var repository = CardRepository.LoadFromResources();
                var catalog = new LevelCatalog(repository);
                if (catalog.Levels.Count != 20 ||
                    catalog.Levels.Any(level => level.Cards.Count != 5))
                {
                    throw new Exception("Katalog level bukan 20 x 5.");
                }
            }, ref passed, ref failed);

            Run("VowelLevel_UsesA_I_U_E_OOrder", () =>
            {
                var repository = CardRepository.LoadFromResources();
                var catalog = new LevelCatalog(repository);
                var vowels = catalog.Levels[0].Cards
                    .Select(card => card.Syllable)
                    .ToArray();
                if (!vowels.SequenceEqual(new[] { "A", "I", "U", "E", "O" }))
                {
                    throw new Exception("Urutan vokal salah.");
                }
            }, ref passed, ref failed);

            Run("CardRepository_HasNoDuplicateSyllables", () =>
            {
                var repository = CardRepository.LoadFromResources();
                var syllables = repository.Cards
                    .Select(card => card.Syllable)
                    .ToList();
                if (new HashSet<string>(syllables).Count != syllables.Count)
                {
                    throw new Exception("Ada suku kata ganda.");
                }
            }, ref passed, ref failed);

            Run("ProgressRules_Stars", () =>
            {
                var expected = new Dictionary<int, int>
                {
                    { 5, 3 },
                    { 4, 2 },
                    { 3, 1 },
                    { 2, 0 },
                    { 0, 0 }
                };

                foreach (var item in expected)
                {
                    if (ProgressRules.CalculateStars(item.Key) != item.Value)
                    {
                        throw new Exception(
                            $"Ambang bintang salah untuk benar={item.Key}.");
                    }
                }
            }, ref passed, ref failed);

            Run("LevelUnlockRules_AllCases", () =>
            {
                if (!LevelUnlockRules.IsLevelUnlocked(1, 0) ||
                    !LevelUnlockRules.IsLevelUnlocked(2, 4) ||
                    LevelUnlockRules.IsLevelUnlocked(2, 3) ||
                    !LevelUnlockRules.IsLevelUnlocked(20, 4) ||
                    LevelUnlockRules.IsLevelUnlocked(20, 3))
                {
                    throw new Exception("Aturan pembukaan level salah.");
                }
            }, ref passed, ref failed);

            Run("QuizGenerator_FiveUniqueQuestions", () =>
            {
                var repository = CardRepository.LoadFromResources();
                var catalog = new LevelCatalog(repository);
                var questions = new QuizGenerator(123)
                    .Generate(catalog.Levels[1]);

                if (questions.Count != 5 ||
                    questions.Select(question => question.CorrectSyllable)
                        .Distinct()
                        .Count() != 5)
                {
                    throw new Exception("Generator kuis tidak menghasilkan 5 soal unik.");
                }

                foreach (var question in questions)
                {
                    if (question.Choices.Count != 3 ||
                        new HashSet<string>(question.Choices).Count != 3 ||
                        !question.Choices.Contains(
                            question.CorrectSyllable))
                    {
                        throw new Exception("Pilihan kuis tidak valid.");
                    }
                }
            }, ref passed, ref failed);

            Run("WordBuilderGenerator_SusunTrue", () =>
            {
                const string csv =
                    "word,first,rest,susun\n" +
                    "Balon,BA,lon,true\n" +
                    "Biji,BI,ji,true\n" +
                    "Coklat,CO,klat,false\n" +
                    "Bebek,BE,bek,true";
                var generator = WordBuilderGenerator.FromCsv(csv);

                if (generator.Words.Count != 3 ||
                    generator.Words.Any(word => !word.CanArrange))
                {
                    throw new Exception("Generator susun kata menyertakan kata susun=false.");
                }
            }, ref passed, ref failed);

            Run("WordBuilderGenerator_LevelMatch", () =>
            {
                var cardsCsv =
                    "syllable,word,code\n" +
                    "A,Apel,VK-01\n" +
                    "I,Ikan,VK-02\n" +
                    "U,Ular,VK-03\n" +
                    "E,Ember,VK-04\n" +
                    "O,Obat,VK-05\n" +
                    "BA,Balon,B-01\n" +
                    "BI,Biji,B-02\n" +
                    "BU,Buku,B-03\n" +
                    "BE,Bebek,B-04\n" +
                    "BO,Bola,B-05";
                var cardRepository = CardRepository.FromCsv(cardsCsv);
                const string wordsCsv =
                    "word,first,rest,susun\n" +
                    "Balon,BA,lon,true\n" +
                    "Biji,BI,ji,true\n" +
                    "Coklat,CO,klat,false\n" +
                    "Bebek,BE,bek,true";
                var wordGenerator = WordBuilderGenerator.FromCsv(wordsCsv);
                var words = wordGenerator.Generate(
                    2,
                    10,
                    cardRepository);

                if (words.Count == 0 ||
                    words.Any(word =>
                        word.First != "BA" &&
                        word.First != "BI" &&
                        word.First != "BU" &&
                        word.First != "BE" &&
                        word.First != "BO"))
                {
                    throw new Exception("Generator susun kata tidak cocok dengan level.");
                }
            }, ref passed, ref failed);

            Run("UIButtons_Minimum64DesignUnits", () =>
            {
                var sceneNames = new[]
                {
                    "Menu",
                    "LevelMap",
                    "ArScan",
                    "Quiz",
                    "WordBuilder",
                    "Result"
                };

                foreach (var sceneName in sceneNames)
                {
                    var scene = EditorSceneManager.OpenScene(
                        $"Assets/Scenes/{sceneName}.unity",
                        OpenSceneMode.Single);
                    var buttons = scene.GetRootGameObjects()
                        .SelectMany(root => root.GetComponentsInChildren<Button>(true))
                        .ToArray();

                    foreach (var button in buttons)
                    {
                        var rect = button.GetComponent<RectTransform>();
                        if (rect == null)
                        {
                            continue;
                        }

                        if (rect.rect.width < 64f || rect.rect.height < 64f)
                        {
                            throw new Exception(
                                $"Tombol {button.name} di scene {sceneName} lebih kecil dari 64 unit.");
                        }
                    }
                }
            }, ref passed, ref failed);

            Run("PortraitAndAndroidSettings", () =>
            {
                if (PlayerSettings.defaultInterfaceOrientation !=
                    UIOrientation.Portrait ||
                    !PlayerSettings.allowedAutorotateToPortrait ||
                    PlayerSettings.allowedAutorotateToPortraitUpsideDown ||
                    PlayerSettings.allowedAutorotateToLandscapeRight ||
                    PlayerSettings.allowedAutorotateToLandscapeLeft)
                {
                    throw new Exception("Orientasi Android belum portrait-only.");
                }

                if (PlayerSettings.GetScriptingBackend(
                        BuildTargetGroup.Android) !=
                    ScriptingImplementation.IL2CPP)
                {
                    throw new Exception("Scripting backend Android bukan IL2CPP.");
                }

                if (PlayerSettings.Android.targetArchitectures !=
                    AndroidArchitecture.ARM64)
                {
                    throw new Exception("Target Android bukan ARM64.");
                }

                var projectSettings = File.ReadAllText(
                    "ProjectSettings/ProjectSettings.asset");
                if (!projectSettings.Contains(
                    "AndroidMinSdkVersion: 24",
                    StringComparison.Ordinal))
                {
                    throw new Exception("Minimum API Android bukan 24.");
                }
            }, ref passed, ref failed);

            Debug.Log(
                $"[EditModeBatchRunner] Lulus: {passed}; Gagal: {failed}; Total: {passed + failed}");

            if (failed > 0)
            {
                throw new Exception(
                    $"Ada {failed} test EditMode yang gagal.");
            }
        }

        static void Run(
            string name,
            Action test,
            ref int passed,
            ref int failed)
        {
            try
            {
                test();
                passed++;
                Debug.Log($"[PASS] {name}");
            }
            catch (Exception exception)
            {
                failed++;
                Debug.LogError($"[FAIL] {name}: {exception.Message}");
            }
        }
    }
}
#endif
