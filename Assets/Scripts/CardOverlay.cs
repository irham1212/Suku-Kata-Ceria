using TMPro;
using UnityEngine;

namespace SukuKataCeria
{
    public sealed class CardOverlay : MonoBehaviour
    {
        [SerializeField] TMP_Text syllableLabel;
        [SerializeField] TMP_Text wordLabel;
        [SerializeField] GameObject visual;

        string syllable;
        string word;
        bool visible;
        bool played;

        public void Setup(string syllableValue, string wordValue)
        {
            syllable = syllableValue;
            word = wordValue;
            if (syllableLabel != null)
            {
                syllableLabel.text = syllableValue;
            }

            if (wordLabel != null)
            {
                wordLabel.text = wordValue;
            }

            var model = Resources.Load<GameObject>("Models/" + syllableValue);
            if (model != null && visual == null)
            {
                visual = Instantiate(model, transform);
            }
        }

        public void Show(bool on)
        {
            if (on == visible)
            {
                return;
            }

            visible = on;
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(on);
            }

            if (on && !played)
            {
                played = true;
                RepeatSound();
            }

            if (!on)
            {
                played = false;
            }
        }

        public void RepeatSound()
        {
            if (string.IsNullOrEmpty(syllable) && string.IsNullOrEmpty(word))
            {
                return;
            }

            AudioService.Instance.PlaySyllableAndWord(syllable, word);
        }
    }
}
