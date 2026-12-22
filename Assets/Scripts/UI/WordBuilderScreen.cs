using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public sealed class WordBuilderScreen : MonoBehaviour
    {
        WordBuilderData currentWord;
        readonly List<string> selectedParts = new();
        bool isCompleted;

        void Start()
        {
            SetupBack();
            SetupCheck();
            LoadWord();
            SetupOptions();
        }

        void LoadWord()
        {
            try
            {
                var generator = WordBuilderGenerator.LoadFromResources();
                var words = generator.Generate(
                    GameSession.Current.LevelNumber,
                    1);
                if (words.Count == 0)
                {
                    SetText("Word", "Tidak ada kata");
                    SetText("Instruction", "Lanjut ke hasil");
                    return;
                }

                currentWord = words[0];
            }
            catch (System.Exception exception)
            {
                Debug.LogError(exception.Message);
                SetText("Word", "Kata belum tersedia");
                return;
            }

            selectedParts.Clear();
            SetText("Word", currentWord.Word);
            SetText("First", "?");
            SetText("Rest", "?");
            SetText("Instruction", "Pilih 2 suku kata untuk menyusun kata");
            AudioService.Instance.PlayWord(currentWord.Word);
        }

        void SetupOptions()
        {
            if (currentWord == null)
            {
                return;
            }

            var distractor = PickDistractor(currentWord.First, currentWord.Rest);
            var options = new List<string> { currentWord.First, currentWord.Rest, distractor };

            // Shuffle options so the answer is not always in the same order.
            var rng = new System.Random(GameSession.Current.LevelNumber * 31 + currentWord.Word.Length);
            for (var i = options.Count - 1; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                (options[i], options[j]) = (options[j], options[i]);
            }

            SetupOption("Option1", options[0]);
            SetupOption("Option2", options[1]);
            SetupOption("Option3", options[2]);
        }

        static string PickDistractor(string first, string rest)
        {
            var candidates = new[] { "BA", "KA", "MA", "SA", "LA", "TA", "NA", "PA" };
            foreach (var candidate in candidates)
            {
                if (!string.Equals(candidate, first, System.StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(candidate, rest, System.StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }

            return "BI";
        }

        void SetupOption(string name, string part)
        {
            var button = FindButton(name);
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            var initialText = button.GetComponentInChildren<TMP_Text>(true);
            if (initialText != null)
            {
                initialText.text = part;
            }

            button.onClick.AddListener(() => SelectPart(part));
        }

        void SelectPart(string part)
        {
            if (isCompleted)
            {
                return;
            }

            if (selectedParts.Count >= 2)
            {
                selectedParts.Clear();
            }

            selectedParts.Add(part);
            SetText("First", selectedParts.Count >= 1 ? selectedParts[0] : "?");
            SetText("Rest", selectedParts.Count >= 2 ? selectedParts[1] : "?");
            SetText("Instruction", string.Join(" + ", selectedParts));
        }

        void SetupCheck()
        {
            var button = FindButton("Check");
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(CheckWord);
        }

        void CheckWord()
        {
            if (isCompleted)
            {
                return;
            }

            if (currentWord == null)
            {
                SceneLoader.LoadScene("Result");
                return;
            }

            if (selectedParts.Count < 2)
            {
                SetText("Instruction", "Pilih 2 suku kata dulu ya!");
                return;
            }

            var combined = selectedParts[0] + selectedParts[1];
            var expected = currentWord.First + currentWord.Rest;
            if (string.Equals(combined, expected, System.StringComparison.OrdinalIgnoreCase))
            {
                isCompleted = true;
                SetText("Instruction", $"Hebat! Kata {currentWord.Word} benar!");
                AudioService.Instance.PlayWord(currentWord.Word);
                StartCoroutine(LoadResultAfterDelay());
            }
            else
            {
                selectedParts.Clear();
                SetText("First", "?");
                SetText("Rest", "?");
                SetText("Instruction", "Belum tepat, coba susun lagi ya!");
            }
        }

        IEnumerator LoadResultAfterDelay()
        {
            yield return new WaitForSeconds(1.0f);
            SceneLoader.LoadScene("Result");
        }

        void SetupBack()
        {
            var button = FindButton("Back");
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SceneLoader.LoadScene("Quiz"));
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
