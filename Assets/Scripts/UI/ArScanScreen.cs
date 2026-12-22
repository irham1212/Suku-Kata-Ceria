using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public sealed class ArScanScreen : MonoBehaviour
    {
        CardOverlay overlay;
        TMP_Text syllableText;
        TMP_Text wordText;
        TMP_Text cameraStatusText;
        GameObject cameraPanel;
        GameObject backgroundObject;
        Button repeatButton;

        void Awake()
        {
            repeatButton = FindButton("Repeat");
            if (repeatButton != null)
            {
                repeatButton.onClick.RemoveAllListeners();
                repeatButton.onClick.AddListener(RepeatSound);
                repeatButton.interactable = false;
            }

            var backButton = FindButton("Back");
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(LoadMenu);
            }

            syllableText = FindText("Syllable");
            wordText = FindText("Word");
            cameraStatusText = FindText("CameraLabel");
            cameraPanel = FindChildObject("CameraPanel");
            backgroundObject = FindChildObject("Background");

            if (syllableText != null)
            {
                syllableText.text = "-";
            }

            if (wordText != null)
            {
                wordText.text = "Arahkan kamera ke kartu";
            }
        }

        public void SetCameraActive(bool active)
        {
            if (backgroundObject != null)
            {
                backgroundObject.SetActive(!active);
            }

            if (cameraPanel != null)
            {
                cameraPanel.SetActive(!active);
            }
        }

        public void SetCameraStatus(string message, bool showPanel)
        {
            if (cameraStatusText != null)
            {
                cameraStatusText.text = message;
            }

            if (cameraPanel != null)
            {
                cameraPanel.SetActive(showPanel);
            }
        }

        public void SetOverlay(CardOverlay value)
        {
            overlay = value;
        }

        public void ShowDetectedCard(string syllable, string word)
        {
            if (syllableText != null)
            {
                syllableText.text = string.IsNullOrEmpty(syllable) ? "-" : syllable;
            }

            if (wordText != null)
            {
                wordText.text = string.IsNullOrEmpty(word) ? "Kartu terbaca" : word;
            }

            if (repeatButton != null)
            {
                repeatButton.interactable = true;
            }
        }

        public void RepeatSound()
        {
            if (overlay == null)
            {
                overlay = FindAnyObjectByType<CardOverlay>();
            }

            if (overlay != null)
            {
                overlay.RepeatSound();
            }
        }

        public void LoadMenu()
        {
            SceneLoader.LoadScene("Menu");
        }

        Button FindButton(string objectName)
        {
            foreach (var child in GetComponentsInChildren<Transform>(true))
            {
                if (child.name == objectName)
                {
                    return child.GetComponent<Button>();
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

        GameObject FindChildObject(string objectName)
        {
            foreach (var child in GetComponentsInChildren<Transform>(true))
            {
                if (child.name == objectName)
                {
                    return child.gameObject;
                }
            }

            return null;
        }
    }
}
