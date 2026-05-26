using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class SelectionDescendingTutorialRoom : SortingRoomBase
    {
        [Header("Tutorial UI")]
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstSelectionLevel = "Selection_Desc_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private MonsterTile firstSelected;
        private int currentPosition = 0;
        private bool waiting = false;
        private bool tutorialEnded = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            firstSelected = null;
            currentPosition = 0;
            waiting = false;
            tutorialEnded = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(StartDungeon);
            }

            SetNextInstruction();
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (waiting || tutorialEnded || tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            if (currentPosition >= arrayManager.Tiles.Count - 1)
            {
                FinishTutorial();
                return;
            }

            int maxIndex = FindMaxIndexFrom(currentPosition);
            MonsterTile currentTile = arrayManager.Tiles[currentPosition];
            MonsterTile maxTile = arrayManager.Tiles[maxIndex];

            if (firstSelected == null)
            {
                if (tile != currentTile)
                {
                    SetFeedback($"Select {currentTile.Value} first.");
                    return;
                }

                firstSelected = tile;
                tile.SetState(TileState.Selected);

                // Σημαντικό fix:
                // Αν το μεγαλύτερο είναι ήδη στη θέση currentPosition,
                // δεν ζητάμε να ξαναπατήσει το ίδιο τέρας.
                if (maxIndex == currentPosition)
                {
                    SetInstruction(
                        "Good!\n\n" +
                        $"{currentTile.Value} is already the largest monster\n" +
                        "in the unsorted part.\n\n" +
                        "No swap is needed."
                    );

                    SetFeedback("No swap needed.");

                    waiting = true;
                    Invoke(nameof(AfterNoSwap), 0.6f);
                    return;
                }

                SetInstruction(
                    "Good!\n\n" +
                    "In Descending Selection Sort, we search for the largest monster\n" +
                    "in the unsorted part.\n\n" +
                    $"Now select {maxTile.Value}."
                );

                SetFeedback("Correct!");
                return;
            }

            if (tile == firstSelected)
            {
                SetFeedback($"Now select {maxTile.Value}.");
                return;
            }

            if (tile != maxTile)
            {
                SetFeedback($"Select the largest monster: {maxTile.Value}.");
                return;
            }

            GameEvents.TilesCompared(firstSelected.CurrentIndex, tile.CurrentIndex);

            firstSelected.SetState(TileState.Comparing);
            tile.SetState(TileState.Comparing);

            SetFeedback("Correct choice!");

            arrayManager.SwapTiles(currentPosition, maxIndex);

            waiting = true;
            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.35f);
        }

        private void AfterSwap()
        {
            currentPosition++;
            firstSelected = null;
            waiting = false;

            ResetStates();

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            SetNextInstruction();
        }

        private void AfterNoSwap()
        {
            currentPosition++;
            firstSelected = null;
            waiting = false;

            ResetStates();

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            SetNextInstruction();
        }

        private void SetNextInstruction()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            if (currentPosition >= arrayManager.Tiles.Count - 1)
            {
                FinishTutorial();
                return;
            }

            MonsterTile currentTile = arrayManager.Tiles[currentPosition];

            SetInstruction(
                "Descending Selection Sort:\n\n" +
                "1. Select the first unsorted monster.\n" +
                "2. Find the largest monster in the unsorted part.\n" +
                "3. Swap them into position.\n\n" +
                $"Move to {currentTile.Value} and press E."
            );

            SetFeedback("");
        }

        private int FindMaxIndexFrom(int startIndex)
        {
            int maxIndex = startIndex;

            for (int i = startIndex + 1; i < arrayManager.Tiles.Count; i++)
            {
                if (arrayManager.Tiles[i].Value > arrayManager.Tiles[maxIndex].Value)
                    maxIndex = i;
            }

            return maxIndex;
        }

        private bool IsDescendingSorted()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return false;

            for (int i = 0; i < arrayManager.Tiles.Count - 1; i++)
            {
                if (arrayManager.Tiles[i].Value < arrayManager.Tiles[i + 1].Value)
                    return false;
            }

            return true;
        }

        private void FinishTutorial()
        {
            tutorialEnded = true;
            waiting = false;
            firstSelected = null;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (var tile in arrayManager.Tiles)
                    tile.SetState(TileState.Sorted);
            }

            SetInstruction(
                "Excellent!\n\n" +
                "You sorted the monsters using Descending Selection Sort:\n\n" +
                "1. Select the first unsorted monster.\n" +
                "2. Find the largest monster in the unsorted part.\n" +
                "3. Swap it into position."
            );

            SetFeedback("You are ready!");

            if (startButton != null)
                startButton.gameObject.SetActive(true);
        }

        private void SetInstruction(string message)
        {
            if (instructionText != null)
                instructionText.text = message;
        }

        private void SetFeedback(string message)
        {
            if (feedbackText != null)
                feedbackText.text = message;
        }

        private void ResetStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (var tile in arrayManager.Tiles)
            {
                if (tile.GetState() != TileState.Sorted)
                    tile.SetState(TileState.Idle);
            }
        }

        public void StartDungeon()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            SceneManager.LoadScene(firstSelectionLevel);
        }
    }
}