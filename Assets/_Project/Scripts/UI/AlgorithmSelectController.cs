using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlgoDungeon.UI
{
    public class AlgorithmSelectController : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string selectionLevelSelectScene = "SelectionLevelSelect";
        [SerializeField] private string bubbleLevelSelectScene = "BubbleLevelSelect";
        [SerializeField] private string insertionLevelSelectScene = "InsertionLevelSelect";

        public void PlaySelectionSort()
        {
            SceneManager.LoadScene(selectionLevelSelectScene);
        }

        public void PlayBubbleSort()
        {
            SceneManager.LoadScene(bubbleLevelSelectScene);
        }

        public void PlayInsertionSort()
        {
            SceneManager.LoadScene(insertionLevelSelectScene);
        }

        public void BackToMainMenu()
        {
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}