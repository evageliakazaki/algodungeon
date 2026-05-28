using UnityEngine;
using UnityEngine.SceneManagement;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class AlgorithmSelectController : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string sortOrderSelectScene = "SortOrderSelect";
        [SerializeField] private string mainMenuScene = "MainMenu";

        private const string SelectedAlgorithmKey = "SelectedAlgorithm";

        public void PlaySelectionSort()
        {
            ChooseAlgorithm("Selection");
        }

        public void PlayBubbleSort()
        {
            ChooseAlgorithm("Bubble");
        }

        public void PlayInsertionSort()
        {
            ChooseAlgorithm("Insertion");
        }

        public void BackToMainMenu()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBack();

            SceneManager.LoadScene(mainMenuScene);
        }

        private void ChooseAlgorithm(string algorithm)
        {
            PlayerPrefs.SetString(SelectedAlgorithmKey, algorithm);
            PlayerPrefs.Save();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTransition();

            SceneManager.LoadScene(sortOrderSelectScene);
        }
    }
}