using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class BubbleDescendingTutorialRoom : SortingRoomBase
    {
        [Header("Tutorial UI")]
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstBubbleLevel = "Bubble_Desc_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private MonsterTile firstSelected;
        private int expectedLeftIndex = -1;
        private int expectedRightIndex = -1;

        private bool waiting = false;
        private bool tutorialEnded = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            firstSelected = null;
            expectedLeftIndex = -1;
            expectedRightIndex = -1;
            waiting = false;
            tutorialEnded = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(StartDungeon);
            }

            StartNextComparison();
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

            if (expectedLeftIndex < 0 || expectedRightIndex < 0)
            {
                StartNextComparison();
                return;
            }

            MonsterTile expectedLeftTile = arrayManager.Tiles[expectedLeftIndex];
            MonsterTile expectedRightTile = arrayManager.Tiles[expectedRightIndex];

            if (firstSelected == null)
            {
                if (tile != expectedLeftTile)
                {
                    SetFeedback($"Select {expectedLeftTile.Value} first.");
                    return;
                }

                firstSelected = tile;
                tile.SetState(TileState.Selected);

                SetInstruction(
                    "Good!\n\n" +
                    "In Bubble Sort, we compare neighboring monsters.\n" +
                    "For descending order, the bigger monster moves left.\n\n" +
                    $"Now move to {expectedRightTile.Value} and press E."
                );

                SetFeedback("Correct!");
                return;
            }

            if (tile == firstSelected)
            {
                SetFeedback($"Now select {expectedRightTile.Value}.");
                return;
            }

            if (tile != expectedRightTile)
            {
                SetFeedback($"Select {expectedRightTile.Value}.");
                return;
            }

            if (!AreAdjacent(firstSelected, tile))
            {
                SetFeedback("They must be neighbors.");
                return;
            }

            GameEvents.TilesCompared(firstSelected.CurrentIndex, tile.CurrentIndex);

            firstSelected.SetState(TileState.Comparing);
            tile.SetState(TileState.Comparing);

            if (firstSelected.Value < tile.Value)
            {
                SetFeedback("Correct swap!");
                SwapSelectedPair(tile);
            }
            else
            {
                SetFeedback("No swap needed.");
                waiting = true;
                Invoke(nameof(AfterNoSwap), 0.45f);
            }
        }

        private void StartNextComparison()
        {
            ResetStates();
            firstSelected = null;

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            FindNextDescendingBubbleSwap();

            if (expectedLeftIndex < 0 || expectedRightIndex < 0)
            {
                FinishTutorial();
                return;
            }

            MonsterTile leftTile = arrayManager.Tiles[expectedLeftIndex];
            MonsterTile rightTile = arrayManager.Tiles[expectedRightIndex];

            SetInstruction(
                "Descending Bubble Sort:\n\n" +
                "Compare two neighboring monsters.\n" +
                "If the left monster is smaller than the right one,\n" +
                "they swap positions.\n\n" +
                $"Move to {leftTile.Value} and press E."
            );

            SetFeedback("");
        }

        private void FindNextDescendingBubbleSwap()
        {
            expectedLeftIndex = -1;
            expectedRightIndex = -1;

            for (int i = 0; i < arrayManager.Tiles.Count - 1; i++)
            {
                int leftValue = arrayManager.Tiles[i].Value;
                int rightValue = arrayManager.Tiles[i + 1].Value;

                if (leftValue < rightValue)
                {
                    expectedLeftIndex = i;
                    expectedRightIndex = i + 1;
                    return;
                }
            }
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

        private bool AreAdjacent(MonsterTile a, MonsterTile b)
        {
            return Mathf.Abs(a.CurrentIndex - b.CurrentIndex) == 1;
        }

        private void SwapSelectedPair(MonsterTile secondTile)
        {
            int idxA = firstSelected.CurrentIndex;
            int idxB = secondTile.CurrentIndex;

            int leftIdx = Mathf.Min(idxA, idxB);
            int rightIdx = Mathf.Max(idxA, idxB);

            arrayManager.SwapTiles(leftIdx, rightIdx);

            waiting = true;
            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.35f);
        }

        private void AfterSwap()
        {
            waiting = false;
            firstSelected = null;

            StartNextComparison();
        }

        private void AfterNoSwap()
        {
            waiting = false;
            firstSelected = null;

            StartNextComparison();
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
                "You sorted the monsters using Descending Bubble Sort:\n\n" +
                "1. Compare neighboring monsters.\n" +
                "2. If the left one is smaller, swap them.\n" +
                "3. Repeat until the row is sorted from largest to smallest."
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

            SceneManager.LoadScene(firstBubbleLevel);
        }
    }
}