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

        [Header("Gameplay Reset")]
        [SerializeField] private Button gameplayResetButton;
        [SerializeField] private GameObject resetConfirmPanel;
        [SerializeField] private Button confirmResetButton;
        [SerializeField] private Button cancelResetButton;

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
        private bool resetConfirmationOpen;
        private bool isChangingScene;

        private void OnEnable()
        {
            GameEvents.OnTilesCompared += HandleCompared;
            GameEvents.OnTilesSwapped += HandleSwapped;
            GameEvents.OnRoomCompleted += HandleRoomCompleted;
            GameEvents.OnAlgorithmStarted += HandleAlgorithmStarted;

            LanguageManager.OnLanguageChanged += RefreshLanguageTexts;
        }

        private void OnDisable()
        {
            GameEvents.OnTilesCompared -= HandleCompared;
            GameEvents.OnTilesSwapped -= HandleSwapped;
            GameEvents.OnRoomCompleted -= HandleRoomCompleted;
            GameEvents.OnAlgorithmStarted -= HandleAlgorithmStarted;

            LanguageManager.OnLanguageChanged -= RefreshLanguageTexts;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Start()
        {
            Time.timeScale = 1f;

            comparisons = 0;
            swaps = 0;
            resultShown = false;
            resetConfirmationOpen = false;
            isChangingScene = false;

            if (winPanel != null)
                winPanel.SetActive(false);

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);

            if (gameplayResetButton != null)
            {
                gameplayResetButton.gameObject.SetActive(true);
                gameplayResetButton.interactable = true;
                gameplayResetButton.onClick.RemoveAllListeners();
                gameplayResetButton.onClick.AddListener(ShowResetConfirmation);
            }

            if (confirmResetButton != null)
            {
                confirmResetButton.interactable = true;
                confirmResetButton.onClick.RemoveAllListeners();
                confirmResetButton.onClick.AddListener(ConfirmResetLevel);
            }

            if (cancelResetButton != null)
            {
                cancelResetButton.interactable = true;
                cancelResetButton.onClick.RemoveAllListeners();
                cancelResetButton.onClick.AddListener(CancelResetLevel);
            }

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
                algorithmSelectButtonText.text = T("Algorithm Select", "Επιλογή αλγορίθμου");

            SetStars(0);
            UpdateUI();
        }

        private void HandleCompared(int a, int b)
        {
            if (isChangingScene)
                return;

            comparisons++;
            UpdateUI();
        }

        private void HandleSwapped(int a, int b)
        {
            if (isChangingScene)
                return;

            swaps++;
            UpdateUI();
        }

        private void HandleAlgorithmStarted(string name)
        {
            if (isChangingScene)
                return;

            if (algorithmNameText != null)
                algorithmNameText.text = name;
        }

        private void HandleRoomCompleted(int stars)
        {
            if (isChangingScene || resultShown)
                return;

            Time.timeScale = 1f;

            resultShown = true;
            resetConfirmationOpen = false;

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);

            if (gameplayResetButton != null)
                gameplayResetButton.gameObject.SetActive(false);

            if (winPanel != null)
                winPanel.SetActive(true);

            if (stars <= 0)
                ShowGameOver();
            else
                ShowVictory(stars);
        }

        private void ShowResetConfirmation()
        {
            if (resultShown || resetConfirmationOpen || isChangingScene)
                return;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            resetConfirmationOpen = true;
            Time.timeScale = 0f;

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(true);
            else
                Debug.LogError("Reset Confirm Panel is not assigned in HUDController.");
        }

        private void CancelResetLevel()
        {
            if (isChangingScene)
                return;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBack();

            resetConfirmationOpen = false;
            Time.timeScale = 1f;

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);
        }

        private void ConfirmResetLevel()
        {
            if (!resetConfirmationOpen || isChangingScene)
                return;

            isChangingScene = true;
            resetConfirmationOpen = false;
            Time.timeScale = 1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayReset();

            if (gameplayResetButton != null)
                gameplayResetButton.interactable = false;

            if (confirmResetButton != null)
                confirmResetButton.interactable = false;

            if (cancelResetButton != null)
                cancelResetButton.interactable = false;

            StopAllCoroutines();
            CancelInvoke();

            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }

        private void ShowVictory(int stars)
        {
            if (isChangingScene)
                return;

            if (resultText != null)
                resultText.text = T("Dungeon Cleared!", "Το dungeon καθαρίστηκε!");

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
            if (isChangingScene)
                return;

            if (resultText != null)
                resultText.text = T("Game Over!\nTry Again", "Game Over!\nΠροσπάθησε ξανά");

            SetStars(0);

            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = T("Restart", "Επανεκκίνηση");

            ConfigurePrimaryButton(RestartLevel);
            ConfigureAlgorithmSelectButton();
        }

        private void ShowNormalVictoryButtons()
        {
            if (isChangingScene)
                return;

            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = T("Next", "Επόμενο");

            ConfigurePrimaryButton(LoadNextLevelByName);
            ConfigureAlgorithmSelectButton();
        }

        private void ShowFinalVictoryButtons()
        {
            if (isChangingScene)
                return;

            if (resultButton != null)
                resultButton.gameObject.SetActive(true);

            if (resultButtonText != null)
                resultButtonText.text = T("Play Again", "Παίξε ξανά");

            ConfigurePrimaryButton(RestartLevel);
            ConfigureAlgorithmSelectButton();
        }

        private void ConfigurePrimaryButton(UnityEngine.Events.UnityAction action)
        {
            if (resultButton == null || isChangingScene)
                return;

            resultButton.onClick.RemoveAllListeners();
            resultButton.onClick.AddListener(action);
        }

        private void ConfigureAlgorithmSelectButton()
        {
            if (algorithmSelectButton == null || isChangingScene)
                return;

            algorithmSelectButton.gameObject.SetActive(true);
            algorithmSelectButton.onClick.RemoveAllListeners();
            algorithmSelectButton.onClick.AddListener(GoToAlgorithmSelect);

            if (algorithmSelectButtonText != null)
                algorithmSelectButtonText.text = T("Algorithm Select", "Επιλογή αλγορίθμου");
        }

        private void RestartLevel()
        {
            if (isChangingScene)
                return;

            isChangingScene = true;
            Time.timeScale = 1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayReset();

            StopAllCoroutines();
            CancelInvoke();

            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }

        private void LoadNextLevelByName()
        {
            if (isChangingScene)
                return;

            isChangingScene = true;
            Time.timeScale = 1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            string currentSceneName = SceneManager.GetActiveScene().name;
            string nextSceneName = GetNextLevelName(currentSceneName);

            if (string.IsNullOrWhiteSpace(nextSceneName))
            {
                GoToAlgorithmSelectImmediate();
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(nextSceneName))
                StartCoroutine(LoadSceneAfterSound(nextSceneName));
            else
            {
                Debug.LogWarning($"Δεν βρέθηκε η επόμενη σκηνή: {nextSceneName}. Πηγαίνω στο AlgorithmSelect.");
                GoToAlgorithmSelectImmediate();
            }
        }

        private void GoToAlgorithmSelect()
        {
            if (isChangingScene)
                return;

            isChangingScene = true;
            Time.timeScale = 1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTransition();

            GoToAlgorithmSelectImmediate();
        }

        private void GoToAlgorithmSelectImmediate()
        {
            if (Application.CanStreamedLevelBeLoaded(algorithmSelectSceneName))
                StartCoroutine(LoadSceneAfterSound(algorithmSelectSceneName));
            else
                Debug.LogError($"Η σκηνή '{algorithmSelectSceneName}' δεν υπάρχει στα Build Profiles / Build Settings ή έχει λάθος όνομα.");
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
            if (isChangingScene)
                return;

            if (comparisonsText != null)
                comparisonsText.text = T($"Comparisons: {comparisons}", $"Συγκρίσεις: {comparisons}");

            if (swapsText != null)
                swapsText.text = T($"Swaps: {swaps}", $"Ανταλλαγές: {swaps}");
        }

        private void RefreshLanguageTexts()
        {
            if (isChangingScene)
                return;

            UpdateUI();

            if (algorithmSelectButtonText != null)
                algorithmSelectButtonText.text = T("Algorithm Select", "Επιλογή αλγορίθμου");

            if (!resultShown)
                return;

            // Αν το result panel είναι ήδη ανοιχτό και αλλάξει η γλώσσα,
            // ανανεώνουμε τα ορατά texts όσο γίνεται χωρίς να αλλάξουμε το state.
            if (resultText != null)
            {
                if (resultText.text.Contains("Game Over"))
                    resultText.text = T("Game Over!\nTry Again", "Game Over!\nΠροσπάθησε ξανά");
                else
                    resultText.text = T("Dungeon Cleared!", "Το dungeon καθαρίστηκε!");
            }
        }

        private bool IsGreek()
        {
            return LanguageManager.Instance != null && LanguageManager.Instance.IsGreek();
        }

        private string T(string english, string greek)
        {
            return IsGreek() ? greek : english;
        }

        private void SetStars(int stars)
        {
            if (starImages == null)
                return;

            for (int i = 0; i < starImages.Length; i++)
            {
                Image star = starImages[i];

                if (star == null)
                    continue;

                star.gameObject.SetActive(i < stars);
            }
        }

        private IEnumerator LoadSceneAfterSound(string sceneName, float delay = 0.18f)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (!string.IsNullOrWhiteSpace(sceneName))
                SceneManager.LoadScene(sceneName);
        }
    }
}