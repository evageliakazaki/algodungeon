using UnityEngine;
using UnityEngine.SceneManagement;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class InsertionDescendingLevelSelectController : MonoBehaviour
    {
        [Header("Back Scene")]
        [SerializeField] private string backScene = "SortOrderSelect";

        [Header("Cards")]
        [SerializeField] private LevelCardUI tutorialCard;
        [SerializeField] private LevelCardUI level1Card;
        [SerializeField] private LevelCardUI level2Card;
        [SerializeField] private LevelCardUI level3Card;
        [SerializeField] private LevelCardUI level4Card;

        private void Start()
        {
            SetupCards();
        }

        private void SetupCards()
        {
            if (tutorialCard != null)
                tutorialCard.SetupSceneOnly("Insertion_Desc_Tutorial", true);

            SetupLevelCard(level1Card, "Level 1", "Easy", "Insertion_Desc_Level_01", 1);
            SetupLevelCard(level2Card, "Level 2", "Normal", "Insertion_Desc_Level_02", 2);
            SetupLevelCard(level3Card, "Level 3", "Hard", "Insertion_Desc_Level_03", 3);
            SetupLevelCard(level4Card, "Level 4", "Dungeon", "Insertion_Desc_Level_04", 4);
        }

        private void SetupLevelCard(LevelCardUI card, string levelName, string difficulty, string sceneName, int levelNumber)
        {
            if (card == null)
                return;

            bool unlocked = levelNumber == 1 || GameProgressManager.IsUnlocked(sceneName);
            int stars = GameProgressManager.GetStars(sceneName);

            card.Setup(levelName, difficulty, sceneName, unlocked, stars);
        }

        public void BackToSortOrderSelect()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBack();

            SceneManager.LoadScene(backScene);
        }
    }
}