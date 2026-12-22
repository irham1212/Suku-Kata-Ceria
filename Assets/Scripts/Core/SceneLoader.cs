using UnityEngine;
using UnityEngine.SceneManagement;

namespace SukuKataCeria
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public void LoadMenu()
        {
            LoadScene("Menu");
        }

        public void LoadLevelMap()
        {
            LoadScene("LevelMap");
        }

        public void LoadArScan()
        {
            LoadScene("ArScan");
        }

        public void LoadQuiz()
        {
            LoadScene("Quiz");
        }

        public void LoadWordBuilder()
        {
            LoadScene("WordBuilder");
        }

        public void LoadResult()
        {
            LoadScene("Result");
        }

        public static void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                throw new System.ArgumentException(
                    "Nama scene tidak boleh kosong.",
                    nameof(sceneName));
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
