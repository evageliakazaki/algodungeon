using TMPro;
using UnityEngine;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class LanguageButtonController : MonoBehaviour
    {
        [SerializeField] private Button languageButton;
        [SerializeField] private TextMeshProUGUI buttonText;

        private void Awake()
        {
            if (languageButton == null)
                languageButton = GetComponent<Button>();

            if (buttonText == null)
                buttonText = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            LanguageManager.OnLanguageChanged += RefreshVisual;

            if (languageButton != null)
            {
                languageButton.onClick.RemoveAllListeners();
                languageButton.onClick.AddListener(ToggleLanguage);
            }

            RefreshVisual();
        }

        private void OnDisable()
        {
            LanguageManager.OnLanguageChanged -= RefreshVisual;
        }

        private void ToggleLanguage()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayButtonClick();

            if (LanguageManager.Instance != null)
                LanguageManager.Instance.ToggleLanguage();

            RefreshVisual();
        }

        private void RefreshVisual()
        {
            if (buttonText == null)
                return;

            if (LanguageManager.Instance == null)
            {
                buttonText.text = "EN";
                return;
            }

            buttonText.text = LanguageManager.Instance.IsGreek() ? "GR" : "EN";
        }
    }
}