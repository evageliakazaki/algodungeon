using UnityEngine;

namespace AlgoDungeon.Core
{
    public static class GameProgressManager
    {
        private const string StarsKeyPrefix = "LevelStars_";
        private const string CompletedKeyPrefix = "LevelCompleted_";
        private const string UnlockedKeyPrefix = "LevelUnlocked_";

        public static void CompleteLevel(string levelName, int stars)
        {
            if (string.IsNullOrWhiteSpace(levelName))
                return;

            if (stars <= 0)
                return;

            int previousStars = GetStars(levelName);

            if (stars > previousStars)
            {
                PlayerPrefs.SetInt(StarsKeyPrefix + levelName, stars);
            }

            PlayerPrefs.SetInt(CompletedKeyPrefix + levelName, 1);

            UnlockNextLevel(levelName);

            PlayerPrefs.Save();

            Debug.Log($"Progress Saved: {levelName} completed with {stars} stars.");
        }

        public static int GetStars(string levelName)
        {
            return PlayerPrefs.GetInt(StarsKeyPrefix + levelName, 0);
        }

        public static bool IsCompleted(string levelName)
        {
            return PlayerPrefs.GetInt(CompletedKeyPrefix + levelName, 0) == 1;
        }

        public static bool IsUnlocked(string levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
                return false;

            if (levelName == "Bubble_Level_01")
                return true;

            if (levelName == "Selection_Level_01")
                return true;

            if (levelName == "Insertion_Level_01")
                return true;
            
            if (levelName == "Bubble_Desc_Level_01")
                return true;

            if (levelName == "Selection_Desc_Level_01")
                return true;

            if (levelName == "Insertion_Desc_Level_01")
                return true;

            return PlayerPrefs.GetInt(UnlockedKeyPrefix + levelName, 0) == 1;
        }

        public static void UnlockLevel(string levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
                return;

            PlayerPrefs.SetInt(UnlockedKeyPrefix + levelName, 1);
            PlayerPrefs.Save();

            Debug.Log($"Unlocked level: {levelName}");
        }

        private static void UnlockNextLevel(string currentLevelName)
        {
            string nextLevelName = GetNextLevelName(currentLevelName);

            if (string.IsNullOrWhiteSpace(nextLevelName))
                return;

            UnlockLevel(nextLevelName);
        }

        private static string GetNextLevelName(string currentLevelName)
        {
            const string marker = "_Level_";

            int markerIndex = currentLevelName.LastIndexOf(marker);

            if (markerIndex < 0)
                return null;

            string algorithmPrefix = currentLevelName.Substring(0, markerIndex);
            string levelNumberText = currentLevelName.Substring(markerIndex + marker.Length);

            if (!int.TryParse(levelNumberText, out int currentLevelNumber))
                return null;

            int nextLevelNumber = currentLevelNumber + 1;

            if (nextLevelNumber > 4)
                return null;

            return $"{algorithmPrefix}_Level_{nextLevelNumber:00}";
        }

        public static void ResetProgress()
        {
            PlayerPrefs.DeleteAll();

            UnlockLevel("Bubble_Level_01");
            UnlockLevel("Selection_Level_01");
            UnlockLevel("Insertion_Level_01");
            UnlockLevel("Bubble_Desc_Level_01");
            UnlockLevel("Selection_Desc_Level_01");
            UnlockLevel("Insertion_Desc_Level_01");

            PlayerPrefs.Save();

            Debug.Log("Progress reset.");
        }
    }
}