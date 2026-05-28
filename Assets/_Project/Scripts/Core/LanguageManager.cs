using System;
using UnityEngine;

namespace AlgoDungeon.Core
{
    public enum GameLanguage
    {
        English,
        Greek
    }

    public class LanguageManager : MonoBehaviour
    {
        public static LanguageManager Instance { get; private set; }

        public static event Action OnLanguageChanged;

        private const string LanguageKey = "AlgoDungeon_Language";

        [SerializeField] private GameLanguage defaultLanguage = GameLanguage.English;

        public GameLanguage CurrentLanguage { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            int savedLanguage = PlayerPrefs.GetInt(LanguageKey, (int)defaultLanguage);
            CurrentLanguage = (GameLanguage)savedLanguage;
        }

        public void ToggleLanguage()
        {
            if (CurrentLanguage == GameLanguage.English)
                SetLanguage(GameLanguage.Greek);
            else
                SetLanguage(GameLanguage.English);
        }

        public void SetLanguage(GameLanguage language)
        {
            if (CurrentLanguage == language)
                return;

            CurrentLanguage = language;

            PlayerPrefs.SetInt(LanguageKey, (int)CurrentLanguage);
            PlayerPrefs.Save();

            OnLanguageChanged?.Invoke();
        }

        public bool IsGreek()
        {
            return CurrentLanguage == GameLanguage.Greek;
        }

        public bool IsEnglish()
        {
            return CurrentLanguage == GameLanguage.English;
        }

        public string GetText(string englishText, string greekText)
        {
            return IsGreek() ? greekText : englishText;
        }
    }
}
