using System.Collections.Generic;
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

        RawImage fallbackCameraImage;
        WebCamTexture webCamTexture;
        bool fallbackModeActive;
        IReadOnlyList<CardData> levelCards;
        int currentCardIndex;
        string currentSyllable;
        string currentWord;
        ProgressService progressService;

        void Awake()
        {
            progressService = new ProgressService();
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

        void Update()
        {
            if (webCamTexture == null || !webCamTexture.isPlaying || fallbackCameraImage == null)
            {
                return;
            }

            if (webCamTexture.width < 100)
            {
                return;
            }

            var angle = -webCamTexture.videoRotationAngle;
            fallbackCameraImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);

            var scaleY = webCamTexture.videoVerticallyMirrored ? -1f : 1f;
            fallbackCameraImage.rectTransform.localScale = new Vector3(1f, scaleY, 1f);
        }

        void OnDestroy()
        {
            StopFallbackCamera();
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

        public void EnableFallbackCameraMode()
        {
            if (fallbackModeActive)
            {
                return;
            }

            fallbackModeActive = true;
            StartFallbackCamera();
            SetupFallbackCardSelector();
        }

        void StartFallbackCamera()
        {
            var devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
            {
                SetCameraStatus("Kamera tidak ditemukan di perangkat ini.", true);
                return;
            }

            var selectedDevice = devices[0].name;
            foreach (var device in devices)
            {
                if (!device.isFrontFacing)
                {
                    selectedDevice = device.name;
                    break;
                }
            }

            if (fallbackCameraImage == null)
            {
                var camObj = new GameObject("FallbackCameraView", typeof(RectTransform), typeof(RawImage));
                camObj.transform.SetParent(transform, false);
                camObj.transform.SetAsFirstSibling();

                var rect = camObj.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(1920f, 1920f);
                rect.anchoredPosition = Vector2.zero;

                fallbackCameraImage = camObj.GetComponent<RawImage>();
                fallbackCameraImage.color = Color.white;
                fallbackCameraImage.raycastTarget = false;
            }

            webCamTexture = new WebCamTexture(selectedDevice, 1280, 720, 30);
            fallbackCameraImage.texture = webCamTexture;
            webCamTexture.Play();

            SetCameraActive(true);
        }

        void StopFallbackCamera()
        {
            if (webCamTexture != null)
            {
                if (webCamTexture.isPlaying)
                {
                    webCamTexture.Stop();
                }

                Destroy(webCamTexture);
                webCamTexture = null;
            }
        }

        void SetupFallbackCardSelector()
        {
            try
            {
                var repository = CardRepository.LoadFromResources();
                var catalog = new LevelCatalog(repository);
                var levelIndex = Mathf.Clamp(GameSession.Current.LevelNumber - 1, 0, catalog.Levels.Count - 1);
                levelCards = catalog.Levels[levelIndex].Cards;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"Gagal memuat kartu level: {ex.Message}");
                return;
            }

            if (levelCards == null || levelCards.Count == 0)
            {
                return;
            }

            CreateFallbackNavButton("PrevCardBtn", "<", new Vector2(-340f, -350f), () => ChangeFallbackCard(-1));
            CreateFallbackNavButton("NextCardBtn", ">", new Vector2(340f, -350f), () => ChangeFallbackCard(1));

            currentCardIndex = 0;
            ShowFallbackCard(0, false);
        }

        void CreateFallbackNavButton(string objName, string labelText, Vector2 anchoredPos, UnityEngine.Events.UnityAction onClick)
        {
            if (FindButton(objName) != null)
            {
                return;
            }

            var btnObj = new GameObject(objName, typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(transform, false);

            var rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(110f, 110f);
            rect.anchoredPosition = anchoredPos;

            var image = btnObj.GetComponent<Image>();
            image.color = UiTheme.ConsonantBlue;

            var button = btnObj.GetComponent<Button>();
            button.onClick.AddListener(onClick);

            var textObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObj.transform.SetParent(btnObj.transform, false);
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var tmp = textObj.GetComponent<TextMeshProUGUI>();
            tmp.text = labelText;
            tmp.fontSize = 56f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
        }

        void ChangeFallbackCard(int delta)
        {
            if (levelCards == null || levelCards.Count == 0)
            {
                return;
            }

            currentCardIndex = (currentCardIndex + delta + levelCards.Count) % levelCards.Count;
            ShowFallbackCard(currentCardIndex, true);
        }

        void ShowFallbackCard(int index, bool playAudio)
        {
            var card = levelCards[index];
            ShowDetectedCard(card.Syllable, card.Word);
            if (!string.IsNullOrEmpty(card.Code))
            {
                progressService.MarkCardScanned(card.Code);
            }

            if (playAudio)
            {
                AudioService.Instance.PlaySyllableAndWord(card.Syllable, card.Word);
            }
        }

        public void SetOverlay(CardOverlay value)
        {
            overlay = value;
        }

        public void ShowDetectedCard(string syllable, string word)
        {
            currentSyllable = syllable;
            currentWord = word;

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
                return;
            }

            if (!string.IsNullOrEmpty(currentSyllable) || !string.IsNullOrEmpty(currentWord))
            {
                AudioService.Instance.PlaySyllableAndWord(currentSyllable, currentWord);
            }
        }

        public void LoadMenu()
        {
            StopFallbackCamera();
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
