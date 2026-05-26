using UnityEngine;
using UnityEngine.SceneManagement;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class SortOrderSelectController : MonoBehaviour
    {
        [Header("Ascending Level Selects")]
        [SerializeField] private string bubbleAscendingLevelSelect = "BubbleLevelSelect";
        [SerializeField] private string selectionAscendingLevelSelect = "SelectionLevelSelect";
        [SerializeField] private string insertionAscendingLevelSelect = "InsertionLevelSelect";

        [Header("Descending Level Selects")]
        [SerializeField] private string bubbleDescendingLevelSelect = "BubbleDescendingLevelSelect";
        [SerializeField] private string selectionDescendingLevelSelect = "SelectionDescendingLevelSelect";
        [SerializeField] private string insertionDescendingLevelSelect = "InsertionDescendingLevelSelect";

        [Header("Back Scene")]
        [SerializeField] private string algorithmSelectScene = "AlgorithmSelect";

        private const string SelectedAlgorithmKey = "SelectedAlgorithm";
        private const string SortOrderKey = "SortOrder";

        public void ChooseAscending()
        {
            PlayerPrefs.SetString(SortOrderKey, "Ascending");
            PlayerPrefs.Save();

            PlayTransition();
            LoadLevelSelect(false);
        }

        public void ChooseDescending()
        {
            PlayerPrefs.SetString(SortOrderKey, "Descending");
            PlayerPrefs.Save();

            PlayTransition();
            LoadLevelSelect(true);
        }

        public void BackToAlgorithmSelect()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBack();

            SceneManager.LoadScene(algorithmSelectScene);
        }

        private void LoadLevelSelect(bool descending)
        {
            string algorithm = PlayerPrefs.GetString(SelectedAlgorithmKey, "");

            if (algorithm == "Bubble")
            {
                SceneManager.LoadScene(descending ? bubbleDescendingLevelSelect : bubbleAscendingLevelSelect);
                return;
            }

            if (algorithm == "Selection")
            {
                SceneManager.LoadScene(descending ? selectionDescendingLevelSelect : selectionAscendingLevelSelect);
                return;
            }

            if (algorithm == "Insertion")
            {
                SceneManager.LoadScene(descending ? insertionDescendingLevelSelect : insertionAscendingLevelSelect);
                return;
            }

            SceneManager.LoadScene(algorithmSelectScene);
        }

        private void PlayTransition()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTransition();
        }
    }
}