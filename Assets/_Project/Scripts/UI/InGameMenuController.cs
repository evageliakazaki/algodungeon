using UnityEngine;
using UnityEngine.SceneManagement;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class InGameMenuController : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string algorithmSelectScene = "AlgorithmSelect";
        [SerializeField] private string sortOrderSelectScene = "SortOrderSelect";

        [SerializeField] private string selectionLevelSelectScene = "SelectionLevelSelect";
        [SerializeField] private string bubbleLevelSelectScene = "BubbleLevelSelect";
        [SerializeField] private string insertionLevelSelectScene = "InsertionLevelSelect";

        [SerializeField] private string selectionDescendingLevelSelectScene = "SelectionDescendingLevelSelect";
        [SerializeField] private string bubbleDescendingLevelSelectScene = "BubbleDescendingLevelSelect";
        [SerializeField] private string insertionDescendingLevelSelectScene = "InsertionDescendingLevelSelect";

        [Header("Panels")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject backConfirmPanel;

        [Header("Off Slash Visuals")]
        [SerializeField] private GameObject musicOffSlash;
        [SerializeField] private GameObject sfxOffSlash;

        private void Start()
        {
            Time.timeScale = 1f;

            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);

            UpdateAudioVisuals();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        public void ToggleMenu()
        {
            PlayGear();

            if (menuPanel == null)
                return;

            bool newState = !menuPanel.activeSelf;
            menuPanel.SetActive(newState);

            if (!newState && backConfirmPanel != null)
            {
                backConfirmPanel.SetActive(false);
                Time.timeScale = 1f;
            }

            UpdateAudioVisuals();
        }

        public void CloseMenu()
        {
            PlayGear();

            Time.timeScale = 1f;

            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);
        }

        public void ShowBackConfirmation()
        {
            PlayButtonClick();

            Time.timeScale = 0f;

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(true);
        }

        public void CancelBack()
        {
            PlayBack();

            Time.timeScale = 1f;

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);
        }

        public void ConfirmBack()
        {
            PlayBack();

            Time.timeScale = 1f;

            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == bubbleLevelSelectScene ||
                currentScene == bubbleDescendingLevelSelectScene ||
                currentScene == selectionLevelSelectScene ||
                currentScene == selectionDescendingLevelSelectScene ||
                currentScene == insertionLevelSelectScene ||
                currentScene == insertionDescendingLevelSelectScene)
            {
                SceneManager.LoadScene(sortOrderSelectScene);
                return;
            }

            if (currentScene.StartsWith("Selection_Level_") || currentScene == "SelectionTutorial")
            {
                SceneManager.LoadScene(selectionLevelSelectScene);
                return;
            }

            if (currentScene.StartsWith("Bubble_Level_") || currentScene == "Bubble_Tutorial")
            {
                SceneManager.LoadScene(bubbleLevelSelectScene);
                return;
            }

            if (currentScene.StartsWith("Insertion_Level_") || currentScene == "Insertion_Tutorial")
            {
                SceneManager.LoadScene(insertionLevelSelectScene);
                return;
            }

            if (currentScene.StartsWith("Selection_Desc_Level_") || currentScene == "Selection_Desc_Tutorial")
            {
                SceneManager.LoadScene(selectionDescendingLevelSelectScene);
                return;
            }

            if (currentScene.StartsWith("Bubble_Desc_Level_") || currentScene == "Bubble_Desc_Tutorial")
            {
                SceneManager.LoadScene(bubbleDescendingLevelSelectScene);
                return;
            }

            if (currentScene.StartsWith("Insertion_Desc_Level_") || currentScene == "Insertion_Desc_Tutorial")
            {
                SceneManager.LoadScene(insertionDescendingLevelSelectScene);
                return;
            }

            SceneManager.LoadScene(algorithmSelectScene);
        }

        public void ConfirmBackToAlgorithmSelect()
        {
            ConfirmBack();
        }

        public void ToggleMusic()
        {
            PlayButtonClick();

            if (AudioManager.Instance != null)
                AudioManager.Instance.ToggleMusic();

            UpdateAudioVisuals();
        }

        public void ToggleSfx()
        {
            PlayButtonClick();

            if (AudioManager.Instance != null)
                AudioManager.Instance.ToggleSfx();

            UpdateAudioVisuals();
        }

        private void UpdateAudioVisuals()
        {
            bool musicEnabled = true;
            bool sfxEnabled = true;

            if (AudioManager.Instance != null)
            {
                musicEnabled = AudioManager.Instance.MusicEnabled;
                sfxEnabled = AudioManager.Instance.SfxEnabled;
            }

            if (musicOffSlash != null)
                musicOffSlash.SetActive(!musicEnabled);

            if (sfxOffSlash != null)
                sfxOffSlash.SetActive(!sfxEnabled);
        }

        private void PlayButtonClick()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();
        }

        private void PlayBack()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBack();
        }

        private void PlayGear()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGear();
        }
    }
}