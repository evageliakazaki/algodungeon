using TMPro;
using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LocalizedText : MonoBehaviour
    {
        [TextArea(2, 12)]
        [SerializeField] private string englishText;

        [TextArea(2, 12)]
        [SerializeField] private string greekText;

        private TextMeshProUGUI textComponent;

        private void Awake()
        {
            textComponent = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            LanguageManager.OnLanguageChanged += RefreshText;
            RefreshText();
        }

        private void OnDisable()
        {
            LanguageManager.OnLanguageChanged -= RefreshText;
        }

        public void RefreshText()
        {
            if (textComponent == null)
                textComponent = GetComponent<TextMeshProUGUI>();

            if (textComponent == null)
                return;

            if (LanguageManager.Instance == null)
            {
                textComponent.text = englishText;
                return;
            }

            textComponent.text = LanguageManager.Instance.GetText(englishText, greekText);
        }

        public void SetTexts(string english, string greek)
        {
            englishText = english;
            greekText = greek;
            RefreshText();
        }
    }
}
