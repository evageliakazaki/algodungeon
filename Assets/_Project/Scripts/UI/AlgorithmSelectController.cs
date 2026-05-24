using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlgoDungeon.UI
{
    public class AlgorithmSelectController : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string selectionTutorialScene = "SelectionTutorial";
        [SerializeField] private string bubbleFirstLevel = "Bubble_Level_01";
        [SerializeField] private string insertionLevelSelectScene = "InsertionLevelSelect";

        public void PlaySelectionSort()
        {
            SceneManager.LoadScene(selectionTutorialScene);
        }

        public void PlayBubbleSort()
        {
            SceneManager.LoadScene(bubbleFirstLevel);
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