using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public sealed class QuizScreen : MonoBehaviour
    {
        System.Collections.Generic.IReadOnlyList<QuizQuestion> questions;
        int questionIndex;
        int correctAnswers;
        int wrongAnswers;
        bool isAdvancing;

        void Start()
        {
            var repository = CardRepository.LoadFromResources();
            var catalog = new LevelCatalog(repository);
            var levelNumber = GameSession.Current.LevelNumber;
            var levelIndex = Mathf.Clamp(levelNumber - 1, 0, catalog.Levels.Count - 1);
            var generator = new QuizGenerator(levelNumber);
            questions = generator.Generate(catalog.Levels[levelIndex]);
            correctAnswers = 0;
            wrongAnswers = 0;
            isAdvancing = false;

            SetupContinueAsReplayAudio();
            SetupBack();
            ShowQuestion();
        }

        void ShowQuestion()
        {
            if (questions.Count == 0)
            {
                FinishQuiz();
                return;
            }

            isAdvancing = false;
            var question = questions[questionIndex];
            SetText("Question", $"Soal {questionIndex + 1} dari {questions.Count}");
            SetChoice("Choice1", question.Choices[0], question);
            SetChoice("Choice2", question.Choices[1], question);
            SetChoice("Choice3", question.Choices[2], question);
            AudioService.Instance.PlaySyllable(question.CorrectSyllable);
        }

        void SetChoice(string name, string syllable, QuizQuestion question)
        {
            var button = FindButton(name);
            if (button == null)
            {
                return;
            }

            SetButtonText(button, syllable);
            button.interactable = true;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => Answer(syllable, question));
        }

        void Answer(string selected, QuizQuestion question)
        {
            if (isAdvancing)
            {
                return;
            }

            isAdvancing = true;
            SetChoicesInteractable(false);

            var isCorrect = selected == question.CorrectSyllable;
            if (isCorrect)
            {
                correctAnswers++;
                SetText("Question", $"Benar! \"{question.CorrectSyllable}\"");
            }
            else
            {
                wrongAnswers++;
                SetText("Question", $"Kurang tepat! Jawabannya \"{question.CorrectSyllable}\"");
            }

            StartCoroutine(AdvanceAfterFeedback());
        }

        IEnumerator AdvanceAfterFeedback()
        {
            yield return new WaitForSeconds(0.9f);
            questionIndex++;
            if (questionIndex >= questions.Count)
            {
                FinishQuiz();
                yield break;
            }

            ShowQuestion();
        }

        void SetChoicesInteractable(bool interactable)
        {
            for (var i = 1; i <= 3; i++)
            {
                var button = FindButton($"Choice{i}");
                if (button != null)
                {
                    button.interactable = interactable;
                }
            }
        }

        void FinishQuiz()
        {
            GameSession.Current.CorrectAnswers = correctAnswers;
            GameSession.Current.WrongAnswers = wrongAnswers;
            GameSession.Current.HasCompletedRound = true;
            SceneLoader.LoadScene("WordBuilder");
        }

        void SetupContinueAsReplayAudio()
        {
            var button = FindButton("Continue");
            if (button != null)
            {
                SetButtonText(button, "Dengar lagi");
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(ReplayQuestionAudio);
            }
        }

        void ReplayQuestionAudio()
        {
            if (questions != null && questionIndex >= 0 && questionIndex < questions.Count)
            {
                AudioService.Instance.PlaySyllable(questions[questionIndex].CorrectSyllable);
            }
        }

        void SetupBack()
        {
            var button = FindButton("Back");
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => SceneLoader.LoadScene("LevelMap"));
            }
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

        void SetButtonText(Button button, string text)
        {
            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = text;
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
