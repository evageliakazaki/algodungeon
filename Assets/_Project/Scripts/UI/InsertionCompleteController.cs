using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InsertionCompleteController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button continueBubbleButton;
    [SerializeField] private Button continueSelectionButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Scene Names")]
    [SerializeField] private string bubbleSceneName = "Bubble_Level_01";
    [SerializeField] private string selectionLevelSelectSceneName = "SelectionLevelSelect";
    [SerializeField] private string mainMenuSceneName = "AlgorithmSelect";

    private void Start()
    {
        if (continueBubbleButton != null)
        {
            continueBubbleButton.onClick.RemoveAllListeners();
            continueBubbleButton.onClick.AddListener(ContinueWithBubble);
        }

        if (continueSelectionButton != null)
        {
            continueSelectionButton.onClick.RemoveAllListeners();
            continueSelectionButton.onClick.AddListener(ContinueWithSelection);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }
    }

    private void ContinueWithBubble()
    {
        SceneManager.LoadScene(bubbleSceneName);
    }

    private void ContinueWithSelection()
    {
        SceneManager.LoadScene(selectionLevelSelectSceneName);
    }

    private void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}