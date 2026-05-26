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
            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);

            UpdateAudioVisuals();
        }

        public void ToggleMenu()
        {
            PlayGear();

            if (menuPanel == null)
                return;

            bool newState = !menuPanel.activeSelf;
            menuPanel.SetActive(newState);

            if (!newState && backConfirmPanel != null)
                backConfirmPanel.SetActive(false);

            UpdateAudioVisuals();
        }

        public void CloseMenu()
        {
            PlayGear();

            if (menuPanel != null)
                menuPanel.SetActive(false);

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);
        }

        public void ShowBackConfirmation()
        {
            PlayButtonClick();

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(true);
        }

        public void CancelBack()
        {
            PlayBack();

            if (backConfirmPanel != null)
                backConfirmPanel.SetActive(false);
        }

        public void ConfirmBack()
        {
            PlayBack();

            string currentScene = SceneManager.GetActiveScene().name;

            // Από όλα τα Level Selects γυρνάμε στο SortOrderSelect.
            // Αυτό ισχύει και για ascending και για descending level select scenes.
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

            // Από ascending Selection πίστες/tutorial γυρνάμε στο SelectionLevelSelect.
            if (currentScene.StartsWith("Selection_Level_") || currentScene == "SelectionTutorial")
            {
                SceneManager.LoadScene(selectionLevelSelectScene);
                return;
            }

            // Από ascending Bubble πίστες/tutorial γυρνάμε στο BubbleLevelSelect.
            if (currentScene.StartsWith("Bubble_Level_") || currentScene == "Bubble_Tutorial")
            {
                SceneManager.LoadScene(bubbleLevelSelectScene);
                return;
            }

            // Από ascending Insertion πίστες/tutorial γυρνάμε στο InsertionLevelSelect.
            if (currentScene.StartsWith("Insertion_Level_") || currentScene == "Insertion_Tutorial")
            {
                SceneManager.LoadScene(insertionLevelSelectScene);
                return;
            }

            // Από descending Selection πίστες/tutorial γυρνάμε στο SelectionDescendingLevelSelect.
            if (currentScene.StartsWith("Selection_Desc_Level_") || currentScene == "Selection_Desc_Tutorial")
            {
                SceneManager.LoadScene(selectionDescendingLevelSelectScene);
                return;
            }

            // Από descending Bubble πίστες/tutorial γυρνάμε στο BubbleDescendingLevelSelect.
            if (currentScene.StartsWith("Bubble_Desc_Level_") || currentScene == "Bubble_Desc_Tutorial")
            {
                SceneManager.LoadScene(bubbleDescendingLevelSelectScene);
                return;
            }

            // Από descending Insertion πίστες/tutorial γυρνάμε στο InsertionDescendingLevelSelect.
            if (currentScene.StartsWith("Insertion_Desc_Level_") || currentScene == "Insertion_Desc_Tutorial")
            {
                SceneManager.LoadScene(insertionDescendingLevelSelectScene);
                return;
            }

            // Fallback.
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