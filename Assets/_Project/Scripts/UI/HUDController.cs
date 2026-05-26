using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using AlgoDungeon.Core;
using System.Collections;

namespace AlgoDungeon.UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("HUD References")]
        [SerializeField] private TextMeshProUGUI comparisonsText;
        [SerializeField] private TextMeshProUGUI swapsText;
        [SerializeField] private TextMeshProUGUI algorithmNameText;

        [Header("Gameplay Buttons")]
        [SerializeField] private Button gameplayResetButton;

        [Header("Result Panel")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TextMeshProUGUI resultText;
        [SerializeField] private Image[] starImages;

        [Header("Primary Result Button")]
        [SerializeField] private Button resultButton;
        [SerializeField] private TextMeshProUGUI resultButtonText;

        [Header("Secondary Result Button")]
        [SerializeField] private Button algorithmSelectButton;
        [SerializeField] private TextMeshProUGUI algorithmSelectButtonText;

        [Header("Level Flow")]
        [SerializeField] private string algorithmSelectSceneName = "AlgorithmSelect";

        private int comparisons;
        private int swaps;
        private bool resultShown;

        private void OnEnable()
        {
            GameEvents.OnTilesCompared += HandleCompared;
            GameEvents.OnTilesSwapped += HandleSwapped;
            GameEvents.OnRoomCompleted += HandleRoomCompleted;
            GameEvents.OnAlgorithmStarted += HandleAlgorithmStarted;
        }

        private void OnDisable()
        {
            GameEvents.OnTilesCompared -= HandleCompared;
            GameEvents.OnTilesSwapped -= HandleSwapped;
            GameEvents.OnRoomCompleted -= HandleRoomCompleted;
            GameEvents.OnAlgorithmStarted -= HandleAlgorithmStarted;
        }

        private void Start()
        {
            comparisons = 0;
            swaps = 0;
            resultShown = false;

            if (winPanel != null)
                winPanel.SetActive(false);

            if (gameplayResetButton != null)
                gameplayResetButton.gameObject.SetActive(true);

            if (algorithmSelectButton != null)
            {
                algorithmSelectButton.gameObject.SetActive(false);
                algorithmSelectButton.onClick.RemoveAllListeners();
            }

            if (resultButton != null)
            {
                resultButton.gameObject.SetActive(true);
                resultButton.onClick.RemoveAllListeners();
            }

            if (resultButtonText != null)
                resultButtonText.text = "";

            if (algorithmSelectButtonText != null)
                algorithmSelectButtonText.text = "Algorithm Select";

            SetStars(0);
            UpdateUI();
        }

        private void HandleCompared(int a, int b)
        {
            comparisons++;
            UpdateUI();
        }

        private void HandleSwapped(int a, int b)
        {
            swaps++;
            UpdateUI();
        }

        private void HandleAlgorithmStarted(string name)
        {
            if (algorithmNameText != null)
                algorithmNameText.text = name;
        }

        private void HandleRoomCompleted(int stars)
        {
            if (resultShown)
                return;

            resultShown = true;

            if (gameplayResetButton != null)
                gameplayResetButton.gameObject.SetActive(false);

            if (winPanel != null)
                winPanel.SetActive(true);

            if (stars <= 0)
                ShowGameOver();
            else
                ShowVictory(stars);
        }

        private void ShowVictory(int stars)
        {
            if (resultText != null)
                resultText.text = "Dungeon Cleared!";

            SetStars(stars);

            string currentSceneName = SceneManager.GetActiveScene().name;
            GameProgressManager.CompleteLevel(currentSceneName, stars);

            if (IsLastLevel(currentSceneName))
                ShowFinalVictoryButtons();
            else
                ShowNormalVictoryButtons();
        }

        private void ShowGameOver()
        {
            if (resultText != null)
                resultText.text = "Game Over!\nTry Again";

            SetStars(0);

            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = "Restart";

            ConfigurePrimaryButton(RestartLevel);
            ConfigureAlgorithmSelectButton();
        }

        private void ShowNormalVictoryButtons()
        {
            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = "Next";

            ConfigurePrimaryButton(LoadNextLevelByName);
            ConfigureAlgorithmSelectButton();
        }

        private void ShowFinalVictoryButtons()
        {
            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = "Play Again";

            ConfigurePrimaryButton(RestartLevel);
            ConfigureAlgorithmSelectButton();
        }

        private void ConfigurePrimaryButton(UnityEngine.Events.UnityAction action)
        {
            if (resultButton == null)
                return;

            resultButton.onClick.RemoveAllListeners();
            resultButton.onClick.AddListener(action);
        }

        private void ConfigureAlgorithmSelectButton()
        {
            if (algorithmSelectButton == null)
                return;

            algorithmSelectButton.gameObject.SetActive(true);
            algorithmSelectButton.onClick.RemoveAllListeners();
            algorithmSelectButton.onClick.AddListener(GoToAlgorithmSelect);

            if (algorithmSelectButtonText != null)
                algorithmSelectButtonText.text = "Algorithm Select";
        }

        private void RestartLevel()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayReset();

            string currentSceneName = SceneManager.GetActiveScene().name;
            StartCoroutine(LoadSceneAfterSound(currentSceneName));
        }

       private void LoadNextLevelByName()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            string currentSceneName = SceneManager.GetActiveScene().name;
            string nextSceneName = GetNextLevelName(currentSceneName);

            if (string.IsNullOrWhiteSpace(nextSceneName))
            {
                GoToAlgorithmSelect();
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(nextSceneName))
            {
                StartCoroutine(LoadSceneAfterSound(nextSceneName));            }
            else
            {
                Debug.LogWarning($"Δεν βρέθηκε η επόμενη σκηνή: {nextSceneName}. Πηγαίνω στο AlgorithmSelect.");
                GoToAlgorithmSelect();
            }
        }

        private void GoToAlgorithmSelect()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTransition();

            if (Application.CanStreamedLevelBeLoaded(algorithmSelectSceneName))
            {
                StartCoroutine(LoadSceneAfterSound(algorithmSelectSceneName));
            }
            else
            {
                Debug.LogError($"Η σκηνή '{algorithmSelectSceneName}' δεν υπάρχει στα Build Profiles / Build Settings ή έχει λάθος όνομα.");
            }
        }

        private bool IsLastLevel(string sceneName)
        {
            return sceneName.EndsWith("_Level_04");
        }

        private string GetNextLevelName(string currentSceneName)
        {
            const string marker = "_Level_";

            int markerIndex = currentSceneName.LastIndexOf(marker);

            if (markerIndex < 0)
                return null;

            string prefix = currentSceneName.Substring(0, markerIndex);
            string numberText = currentSceneName.Substring(markerIndex + marker.Length);

            if (!int.TryParse(numberText, out int currentNumber))
                return null;

            int nextNumber = currentNumber + 1;

            if (nextNumber > 4)
                return null;

            return $"{prefix}_Level_{nextNumber:00}";
        }

        private void UpdateUI()
        {
            if (comparisonsText != null)
                comparisonsText.text = $"Συγκρίσεις: {comparisons}";

            if (swapsText != null)
                swapsText.text = $"Ανταλλαγές: {swaps}";
        }

        private void SetStars(int stars)
        {
            if (starImages == null)
                return;

            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                    starImages[i].gameObject.SetActive(i < stars);
            }
        }
        private IEnumerator LoadSceneAfterSound(string sceneName, float delay = 0.18f)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(sceneName);
        }
    }
}