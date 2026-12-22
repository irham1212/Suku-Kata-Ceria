using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public sealed class LevelMapScreen : MonoBehaviour
    {
        void Start()
        {
            var progress = new ProgressService();
            var totalStars = 0;

            for (var levelNumber = 1; levelNumber <= LevelCatalog.LevelCount; levelNumber++)
            {
                var levelProgress = progress.GetLevelProgress(levelNumber);
                totalStars += levelProgress.stars;

                var prevCorrect = levelNumber == 1
                    ? 0
                    : progress.GetLevelProgress(levelNumber - 1).correct;
                var unlocked = LevelUnlockRules.IsLevelUnlocked(levelNumber, prevCorrect);

                ConfigureLevelTile(levelNumber, levelProgress.stars, unlocked);
            }

            var title = FindText("Title");
            if (title != null)
            {
                var maxStars = LevelCatalog.LevelCount * 3;
                title.text = $"Peta Level ({totalStars}/{maxStars} Bintang)";
            }
        }

        void ConfigureLevelTile(int levelNumber, int stars, bool unlocked)
        {
            var button = FindButton($"Level {levelNumber}");
            if (button == null)
            {
                return;
            }

            button.interactable = unlocked;
            button.onClick.RemoveAllListeners();

            if (unlocked)
            {
                var targetLevel = levelNumber;
                button.onClick.AddListener(() => SelectLevel(targetLevel));
            }

            var starsLabel = FindChildText(button.transform, "Stars");
            if (starsLabel != null)
            {
                starsLabel.text = unlocked ? $"{stars}/3" : "Terkunci";
            }

            var lockTransform = button.transform.Find("Lock");
            if (lockTransform != null)
            {
                lockTransform.gameObject.SetActive(!unlocked);
            }
        }

        void SelectLevel(int levelNumber)
        {
            GameSession.Current.StartLevel(levelNumber);
            SceneLoader.LoadScene("ArScan");
        }

        Button FindButton(string objectName)
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == objectName)
                {
                    return button;
                }
            }

            return null;
        }

        TMP_Text FindText(string objectName)
        {
            foreach (var label in GetComponentsInChildren<TMP_Text>(true))
            {
                if (label.name == objectName)
                {
                    return label;
                }
            }

            return null;
        }

        static TMP_Text FindChildText(Transform parent, string objectName)
        {
            foreach (var label in parent.GetComponentsInChildren<TMP_Text>(true))
            {
                if (label.name == objectName)
                {
                    return label;
                }
            }

            return null;
        }
    }
}
