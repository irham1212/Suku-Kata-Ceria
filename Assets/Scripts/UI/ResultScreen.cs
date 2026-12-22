using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public sealed class ResultScreen : MonoBehaviour
    {
        void Start()
        {
            var progress = new ProgressService();

            if (GameSession.Current.HasCompletedRound)
            {
                ShowRoundResult(progress);
            }
            else
            {
                ShowRewardsSummary(progress);
            }

            SetupButton("Next", () => SceneLoader.LoadScene("LevelMap"));
        }

        void ShowRoundResult(ProgressService progress)
        {
            var correct = Mathf.Clamp(GameSession.Current.CorrectAnswers, 0, 5);
            var wrong = 5 - correct;
            var stars = ProgressRules.CalculateStars(correct);

            progress.RecordLevelResult(
                GameSession.Current.LevelNumber,
                correct,
                wrong);
            GameSession.Current.HasCompletedRound = false;

            SetText("Stars", $"{stars} BINTANG");
            var praise = GetPraise(stars);
            SetText("Praise", praise);
            AudioService.Instance.PlayWord(praise);
            SetupButton("Repeat", () =>
            {
                GameSession.Current.StartLevel(GameSession.Current.LevelNumber);
                SceneLoader.LoadScene("Quiz");
            });
        }

        void ShowRewardsSummary(ProgressService progress)
        {
            var totalStars = 0;
            var unlockedLevels = 1;

            for (var levelNumber = 1; levelNumber <= LevelCatalog.LevelCount; levelNumber++)
            {
                var levelProgress = progress.GetLevelProgress(levelNumber);
                totalStars += levelProgress.stars;

                if (levelNumber > 1)
                {
                    var prevCorrect = progress.GetLevelProgress(levelNumber - 1).correct;
                    if (LevelUnlockRules.IsLevelUnlocked(levelNumber, prevCorrect))
                    {
                        unlockedLevels++;
                    }
                }
            }

            SetText("Stars", $"{totalStars}/{LevelCatalog.LevelCount * 3} BINTANG");
            SetText("Praise", $"Level terbuka: {unlockedLevels}/{LevelCatalog.LevelCount}");
            SetupButton("Repeat", () => SceneLoader.LoadScene("Menu"));
            SetButtonText("Repeat", "Menu Utama");
        }

        static string GetPraise(int stars)
        {
            if (stars == 3)
            {
                return "Hebat! Kamu luar biasa!";
            }

            if (stars == 2)
            {
                return "Bagus! Terus berlatih!";
            }

            if (stars == 1)
            {
                return "Lumayan! Ayo coba lagi!";
            }

            return "Ayo belajar lagi!";
        }

        void SetupButton(string name, System.Action action)
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == name)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() => action());
                    return;
                }
            }
        }

        void SetButtonText(string buttonName, string text)
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == buttonName)
                {
                    var label = button.GetComponentInChildren<TMP_Text>(true);
                    if (label != null)
                    {
                        label.text = text;
                    }

                    return;
                }
            }
        }

        void SetText(string objectName, string text)
        {
            foreach (var label in GetComponentsInChildren<TMP_Text>(true))
            {
                if (label.name == objectName)
                {
                    label.text = text;
                    return;
                }
            }
        }
    }
}
