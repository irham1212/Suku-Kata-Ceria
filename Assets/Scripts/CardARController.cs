using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace SukuKataCeria
{
    [RequireComponent(typeof(ARTrackedImageManager))]
    public sealed class CardARController : MonoBehaviour
    {
        [Tooltip("Prefab yang memiliki komponen CardOverlay")]
        [SerializeField] CardOverlay overlayPrefab;

        ARTrackedImageManager manager;
        ARSession arSession;
        ARCameraManager cameraManager;
        ArScanScreen scanScreen;

        readonly Dictionary<TrackableId, CardOverlay> overlays = new();
        readonly Dictionary<string, (string word, string code)> info = new();
        ProgressService progressService;
        bool arReady;

        void Awake()
        {
            manager = GetComponent<ARTrackedImageManager>();
            arSession = FindAnyObjectByType<ARSession>();
            cameraManager = FindAnyObjectByType<ARCameraManager>();
            scanScreen = FindAnyObjectByType<ArScanScreen>();
            progressService = new ProgressService();

            var csv = Resources.Load<TextAsset>("cards");
            if (csv == null)
            {
                Debug.LogError("cards.csv tidak ditemukan di Resources.");
                return;
            }

            var lines = csv.text.Split('\n');
            for (var i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Trim().Split(',');
                if (parts.Length >= 3)
                {
                    info[parts[0]] = (parts[1], parts[2]);
                }
            }
        }

        void OnEnable()
        {
            if (manager != null)
            {
                manager.trackablesChanged.AddListener(OnChanged);
            }

            StartCoroutine(EnsureCameraPermissionAndStartAr());
        }

        void OnDisable()
        {
            if (manager != null)
            {
                manager.trackablesChanged.RemoveListener(OnChanged);
            }
        }

        IEnumerator EnsureCameraPermissionAndStartAr()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                scanScreen?.SetCameraStatus("Meminta izin kamera...", true);
                Permission.RequestUserPermission(Permission.Camera);

                // Wait briefly for the user to respond to the Android permission dialog.
                var elapsed = 0f;
                while (!Permission.HasUserAuthorizedPermission(Permission.Camera) && elapsed < 15f)
                {
                    elapsed += 0.2f;
                    yield return new WaitForSeconds(0.2f);
                }
            }

            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                scanScreen?.SetCameraStatus(
                    "Izin kamera ditolak. Aktifkan izin kamera di Pengaturan HP.",
                    true);
                yield break;
            }
#endif
            ActivateArSession();
            yield break;
        }

        void ActivateArSession()
        {
            if (arReady)
            {
                return;
            }

            arReady = true;
            ARSession.stateChanged += OnArSessionStateChanged;

            if (arSession != null)
            {
                arSession.enabled = true;
            }

            if (cameraManager != null)
            {
                cameraManager.enabled = true;
            }

            if (manager != null)
            {
                manager.enabled = true;
            }

            scanScreen?.SetCameraActive(true);
        }

        void OnDestroy()
        {
            ARSession.stateChanged -= OnArSessionStateChanged;
        }

        void OnArSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            if (args.state == ARSessionState.Unsupported)
            {
                scanScreen?.SetCameraStatus(
                    "HP ini belum mendukung ARCore untuk pindai kartu.",
                    true);
            }
            else if (args.state == ARSessionState.NeedsInstall)
            {
                scanScreen?.SetCameraStatus(
                    "Update 'Layanan Google Play untuk AR' di Play Store.",
                    true);
            }
            else if (args.state == ARSessionState.SessionTracking)
            {
                scanScreen?.SetCameraActive(true);
            }
        }

        void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
        {
            foreach (var image in args.added)
            {
                Spawn(image);
            }

            foreach (var image in args.updated)
            {
                Refresh(image);
            }

            foreach (var removed in args.removed)
            {
                if (overlays.TryGetValue(removed.Key, out var overlay))
                {
                    Destroy(overlay.gameObject);
                    overlays.Remove(removed.Key);
                }
            }
        }

        void Spawn(ARTrackedImage image)
        {
            if (overlayPrefab == null)
            {
                Debug.LogError("overlayPrefab belum dipasang pada CardARController.");
                return;
            }

            var syllable = image.referenceImage.name;
            var overlay = Instantiate(overlayPrefab, image.transform);
            overlay.transform.localPosition = new Vector3(0f, 0.01f, 0f);

            info.TryGetValue(syllable, out var cardInfo);
            overlay.Setup(syllable, cardInfo.word);
            overlays[image.trackableId] = overlay;

            var isTracking = image.trackingState == TrackingState.Tracking;
            overlay.Show(isTracking);

            if (isTracking)
            {
                scanScreen?.SetOverlay(overlay);
                scanScreen?.ShowDetectedCard(syllable, cardInfo.word);
            }

            if (!string.IsNullOrEmpty(cardInfo.code))
            {
                progressService.MarkCardScanned(cardInfo.code);
            }
        }

        void Refresh(ARTrackedImage image)
        {
            if (overlays.TryGetValue(image.trackableId, out var overlay))
            {
                var isTracking = image.trackingState == TrackingState.Tracking;
                overlay.Show(isTracking);
                if (isTracking)
                {
                    var syllable = image.referenceImage.name;
                    info.TryGetValue(syllable, out var cardInfo);
                    scanScreen?.SetOverlay(overlay);
                    scanScreen?.ShowDetectedCard(syllable, cardInfo.word);
                }
            }
        }
    }
}
