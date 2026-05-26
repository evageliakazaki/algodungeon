using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string algorithmSelectScene = "AlgorithmSelect";

        [Header("Main Menu")]
        [SerializeField] private GameObject mainPanel;

        [Header("Quit Panel")]
        [SerializeField] private GameObject quitConfirmPanel;

        [Header("Settings Panel")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject resetConfirmPanel;

        [Header("Settings Buttons")]
        [SerializeField] private Button settingsGearButton;
        [SerializeField] private Button closeSettingsButton;
        [SerializeField] private Button musicButton;
        [SerializeField] private Button sfxButton;
        [SerializeField] private Button resetProgressButton;
        [SerializeField] private Button confirmResetButton;
        [SerializeField] private Button cancelResetButton;

        [Header("Settings Texts - Optional")]
        [SerializeField] private TextMeshProUGUI musicButtonText;
        [SerializeField] private TextMeshProUGUI sfxButtonText;

        [Header("Settings Visuals")]
        [SerializeField] private GameObject musicOffSlash;
        [SerializeField] private GameObject sfxOffSlash;

        [Header("Help Panel")]
        [SerializeField] private GameObject helpPanel;
        [SerializeField] private Button helpBookButton;
        [SerializeField] private Button closeHelpButton;

        [Header("Help Scroll - Optional")]
        [SerializeField] private ScrollRect helpScrollRect;
        [SerializeField] private float pageTurnCooldown = 0.35f;

        private float lastPageTurnTime;
        private float lastHelpScrollY;

        private void Start()
        {
            ShowMainOnly();

            if (settingsGearButton != null)
                settingsGearButton.onClick.AddListener(OpenSettings);

            if (closeSettingsButton != null)
                closeSettingsButton.onClick.AddListener(CloseSettings);

            if (musicButton != null)
                musicButton.onClick.AddListener(ToggleMusic);

            if (sfxButton != null)
                sfxButton.onClick.AddListener(ToggleSfx);

            if (resetProgressButton != null)
                resetProgressButton.onClick.AddListener(OpenResetConfirmation);

            if (confirmResetButton != null)
                confirmResetButton.onClick.AddListener(ConfirmResetProgress);

            if (cancelResetButton != null)
                cancelResetButton.onClick.AddListener(HideResetConfirmation);

            if (helpBookButton != null)
                helpBookButton.onClick.AddListener(OpenHelp);

            if (closeHelpButton != null)
                closeHelpButton.onClick.AddListener(CloseHelp);

            if (helpScrollRect != null)
            {
                lastHelpScrollY = helpScrollRect.verticalNormalizedPosition;
                helpScrollRect.onValueChanged.AddListener(OnHelpScrolled);
            }

            RefreshSettingsVisuals();
        }

        public void Play()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            SceneManager.LoadScene(algorithmSelectScene);
        }

        public void ShowQuitConfirmation()
        {
            PlayButtonClick();

            if (quitConfirmPanel != null)
                quitConfirmPanel.SetActive(true);
        }

        public void HideQuitConfirmation()
        {
            PlayBack();

            if (quitConfirmPanel != null)
                quitConfirmPanel.SetActive(false);
        }

        public void ConfirmQuitGame()
        {
            PlayBack();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OpenSettings()
        {
            PlayGear();

            if (mainPanel != null)
                mainPanel.SetActive(false);

            if (quitConfirmPanel != null)
                quitConfirmPanel.SetActive(false);

            if (helpPanel != null)
                helpPanel.SetActive(false);

            if (settingsPanel != null)
                settingsPanel.SetActive(true);

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);

            RefreshSettingsVisuals();
        }

        private void CloseSettings()
        {
            PlayGear();
            ShowMainOnly();
        }

        private void OpenHelp()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBookOpen();

            if (mainPanel != null)
                mainPanel.SetActive(false);

            if (quitConfirmPanel != null)
                quitConfirmPanel.SetActive(false);

            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);

            if (helpPanel != null)
                helpPanel.SetActive(true);

            if (helpScrollRect != null)
            {
                helpScrollRect.verticalNormalizedPosition = 1f;
                lastHelpScrollY = helpScrollRect.verticalNormalizedPosition;
            }
        }

        private void CloseHelp()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBookClose();

            ShowMainOnly();
        }

        private void ShowMainOnly()
        {
            if (mainPanel != null)
                mainPanel.SetActive(true);

            if (quitConfirmPanel != null)
                quitConfirmPanel.SetActive(false);

            if (settingsPanel != null)
                settingsPanel.SetActive(false);

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);

            if (helpPanel != null)
                helpPanel.SetActive(false);
        }

        private void ToggleMusic()
        {
            PlayButtonClick();

            if (AudioManager.Instance != null)
                AudioManager.Instance.ToggleMusic();

            RefreshSettingsVisuals();
        }

        private void ToggleSfx()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.ToggleSfx();

            RefreshSettingsVisuals();
        }

        private void OpenResetConfirmation()
        {
            PlayButtonClick();

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(true);
        }

        private void HideResetConfirmation()
        {
            PlayBack();

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);
        }

        private void ConfirmResetProgress()
        {
            PlayButtonClick();

            GameProgressManager.ResetProgress();

            if (resetConfirmPanel != null)
                resetConfirmPanel.SetActive(false);
        }

        private void RefreshSettingsVisuals()
        {
            bool musicEnabled = true;
            bool sfxEnabled = true;

            if (AudioManager.Instance != null)
            {
                musicEnabled = AudioManager.Instance.MusicEnabled;
                sfxEnabled = AudioManager.Instance.SfxEnabled;
            }

            if (musicButtonText != null)
                musicButtonText.text = musicEnabled ? "Music: ON" : "Music: OFF";

            if (sfxButtonText != null)
                sfxButtonText.text = sfxEnabled ? "SFX: ON" : "SFX: OFF";

            if (musicOffSlash != null)
                musicOffSlash.SetActive(!musicEnabled);

            if (sfxOffSlash != null)
                sfxOffSlash.SetActive(!sfxEnabled);
        }

        private void OnHelpScrolled(Vector2 scrollPosition)
        {
            if (helpPanel == null || !helpPanel.activeInHierarchy)
                return;

            if (Time.time - lastPageTurnTime < pageTurnCooldown)
                return;

            float currentY = scrollPosition.y;

            if (Mathf.Abs(currentY - lastHelpScrollY) > 0.08f)
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayPageTurn();

                lastPageTurnTime = Time.time;
                lastHelpScrollY = currentY;
            }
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