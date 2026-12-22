using System.Collections;
using UnityEngine;

namespace SukuKataCeria
{
    public sealed class AudioService : MonoBehaviour
    {
        static AudioService instance;

        AudioSource audioSource;
        Coroutine playbackCoroutine;

#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject textToSpeech;
        AndroidJavaObject locale;
        AndroidJavaObject activity;
        bool ttsReady;
        string pendingText;
#endif

        public static AudioService Instance
        {
            get
            {
                if (instance == null)
                {
                    var existing = FindAnyObjectByType<AudioService>();
                    if (existing != null)
                    {
                        instance = existing;
                    }
                    else
                    {
                        var go = new GameObject("AudioService");
                        instance = go.AddComponent<AudioService>();
                    }
                }

                return instance;
            }
        }

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = gameObject.GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.playOnAwake = false;
            audioSource.loop = false;

#if UNITY_ANDROID && !UNITY_EDITOR
            InitializeTts();
#endif
        }

        void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (textToSpeech != null)
            {
                textToSpeech.Call<int>("stop");
                textToSpeech.Call("shutdown");
                textToSpeech.Dispose();
                textToSpeech = null;
            }

            if (locale != null)
            {
                locale.Dispose();
                locale = null;
            }

            if (activity != null)
            {
                activity.Dispose();
                activity = null;
            }
#endif

            if (instance == this)
            {
                instance = null;
            }
        }

        public void PlaySyllableAndWord(string syllable, string word)
        {
            Stop();
            playbackCoroutine = StartCoroutine(
                PlaySequence(syllable, word));
        }

        public void PlaySyllable(string syllable)
        {
            Stop();
            playbackCoroutine = StartCoroutine(
                PlayOne(syllable));
        }

        public void PlayWord(string word)
        {
            Stop();
            playbackCoroutine = StartCoroutine(
                PlayOne(word));
        }

        public void Stop()
        {
            if (playbackCoroutine != null)
            {
                StopCoroutine(playbackCoroutine);
                playbackCoroutine = null;
            }

            if (audioSource != null)
            {
                audioSource.Stop();
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            if (textToSpeech != null)
            {
                textToSpeech.Call<int>("stop");
            }
#endif
        }

        IEnumerator PlaySequence(string syllable, string word)
        {
            yield return PlayOneInternal(syllable);
            yield return new WaitForSeconds(0.2f);
            yield return PlayOneInternal(word);
            playbackCoroutine = null;
        }

        IEnumerator PlayOne(string text)
        {
            yield return PlayOneInternal(text);
            playbackCoroutine = null;
        }

        IEnumerator PlayOneInternal(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                yield break;
            }

            var clip = Resources.Load<AudioClip>("Audio/" + text);
            if (clip != null)
            {
                audioSource.PlayOneShot(clip);
                yield return new WaitForSeconds(clip.length);
                yield break;
            }

            SpeakWithFallback(text);
            yield return null;
        }

        void SpeakWithFallback(string text)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (textToSpeech == null)
            {
                InitializeTts();
            }

            if (ttsReady)
            {
                textToSpeech.Call<int>(
                    "speak",
                    text,
                    0,
                    null,
                    null);
            }
            else
            {
                pendingText = text;
            }
#else
            Debug.Log($"[AudioService] Suara teks: {text}");
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        void InitializeTts()
        {
            if (textToSpeech != null)
            {
                return;
            }

            var unityPlayer = new AndroidJavaClass(
                "com.unity3d.player.UnityPlayer");
            activity = unityPlayer.GetStatic<AndroidJavaObject>(
                "currentActivity");
            var listener = new TtsInitListener(this);
            textToSpeech = new AndroidJavaObject(
                "android.speech.tts.TextToSpeech",
                activity,
                listener);
        }

        void OnTtsInitialized(int status)
        {
            ttsReady = status == 0;
            if (!ttsReady)
            {
                return;
            }

            if (locale == null)
            {
                locale = new AndroidJavaObject(
                    "java.util.Locale",
                    "id",
                    "ID");
            }

            textToSpeech.Call<int>("setLanguage", locale);
            if (!string.IsNullOrEmpty(pendingText))
            {
                textToSpeech.Call<int>(
                    "speak",
                    pendingText,
                    0,
                    null,
                    null);
                pendingText = null;
            }
        }

        sealed class TtsInitListener : AndroidJavaProxy
        {
            readonly AudioService owner;

            public TtsInitListener(AudioService owner)
                : base("android.speech.tts.TextToSpeech$OnInitListener")
            {
                this.owner = owner;
            }

            public void onInit(int status)
            {
                owner.OnTtsInitialized(status);
            }
        }
#endif
    }
}
