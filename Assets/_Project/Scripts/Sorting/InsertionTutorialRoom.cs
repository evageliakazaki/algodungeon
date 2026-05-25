using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class InsertionTutorialRoom : SortingRoomBase
    {
        [Header("Tutorial UI")]
        [SerializeField] private TMP_Text instructionText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstInsertionLevel = "Insertion_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private MonsterTile activeKey;
        private int tutorialStep;
        private bool tutorialCompleted;
        private bool isBusy;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            activeKey = null;
            tutorialStep = 0;
            tutorialCompleted = false;
            isBusy = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(LoadFirstInsertionLevel);
            }

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                ResetAllStates();

                if (arrayManager.Tiles.Count > 0)
                    arrayManager.Tiles[0].SetState(TileState.Sorted);
            }

            ShowFeedback("");
            SetStep(0);
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (tutorialCompleted || isBusy)
                return;

            if (tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            switch (tutorialStep)
            {
                case 0:
                    SelectKey(tile, 1, 1);
                    break;

                case 1:
                    CompareAndSwapLeft(tile, 3, nameof(AfterFirstSwap));
                    break;

                case 2:
                    SelectKey(tile, 4, 3);
                    break;

                case 3:
                    CompareNoSwap(tile, 3, nameof(AfterFourComparison));
                    break;

                case 4:
                    SelectKey(tile, 2, 5);
                    break;

                case 5:
                    CompareAndSwapLeft(tile, 4, nameof(AfterSecondSwap));
                    break;

                case 6:
                    CompareAndSwapLeft(tile, 3, nameof(AfterThirdSwap));
                    break;
            }
        }

        private void SelectKey(MonsterTile tile, int expectedValue, int nextStep)
        {
            if (tile.Value != expectedValue)
            {
                ShowFeedback($"Move to {expectedValue} and press E.");
                FlashTile(tile);
                return;
            }

            activeKey = tile;
            activeKey.SetState(TileState.Selected);

            SetStep(nextStep);
        }

        private void CompareAndSwapLeft(MonsterTile tile, int expectedLeftValue, string callbackName)
        {
            if (activeKey == null)
            {
                SetStep(0);
                return;
            }

            if (tile.Value != expectedLeftValue || !IsLeftNeighbor(tile))
            {
                ShowFeedback($"Compare {activeKey.Value} with the monster on its left: {expectedLeftValue}.");
                FlashTile(tile);
                return;
            }

            int keyIndex = activeKey.CurrentIndex;
            int leftIndex = keyIndex - 1;

            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            GameEvents.TilesCompared(keyIndex, leftIndex);

            activeKey.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (activeKey.Value < leftTile.Value)
            {
                isBusy = true;

                arrayManager.SwapTiles(leftIndex, keyIndex);

                ShowFeedback("Correct! The key is smaller, so it moves left.");

                Invoke(callbackName, swapAnimationDuration + 0.1f);
            }
            else
            {
                ShowFeedback("This monster does not need to move left.");
                Invoke(nameof(ResetNonSortedStates), 0.4f);
            }
        }

        private void CompareNoSwap(MonsterTile tile, int expectedLeftValue, string callbackName)
        {
            if (activeKey == null)
            {
                SetStep(2);
                return;
            }

            if (tile.Value != expectedLeftValue || !IsLeftNeighbor(tile))
            {
                ShowFeedback($"Compare {activeKey.Value} with the monster on its left: {expectedLeftValue}.");
                FlashTile(tile);
                return;
            }

            int keyIndex = activeKey.CurrentIndex;
            int leftIndex = keyIndex - 1;

            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            GameEvents.TilesCompared(keyIndex, leftIndex);

            activeKey.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (activeKey.Value >= leftTile.Value)
            {
                ShowFeedback("Correct! The key is already in the right position.");
                isBusy = true;
                Invoke(callbackName, 0.5f);
            }
            else
            {
                ShowFeedback("This key should move left.");
                FlashTile(tile);
            }
        }

        private void AfterFirstSwap()
        {
            isBusy = false;
            activeKey = null;

            ResetAllStates();
            MarkSortedUntil(1);

            SetStep(2);
        }

        private void AfterFourComparison()
        {
            isBusy = false;
            activeKey = null;

            ResetAllStates();
            MarkSortedUntil(2);

            SetStep(4);
        }

        private void AfterSecondSwap()
        {
            isBusy = false;

            ResetAllStates();

            if (activeKey != null)
                activeKey.SetState(TileState.Selected);

            SetStep(6);
        }

        private void AfterThirdSwap()
        {
            isBusy = false;
            activeKey = null;

            CompleteTutorial();
        }

        private bool IsLeftNeighbor(MonsterTile tile)
        {
            if (activeKey == null)
                return false;

            return tile.CurrentIndex == activeKey.CurrentIndex - 1;
        }

        private void CompleteTutorial()
        {
            tutorialCompleted = true;
            activeKey = null;
            isBusy = false;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                ResetAllStates();

                foreach (MonsterTile tile in arrayManager.Tiles)
                {
                    tile.SetState(TileState.Sorted);
                }
            }

            SetStep(7);

            if (startButton != null)
                startButton.gameObject.SetActive(true);
        }

        private void SetStep(int step)
        {
            tutorialStep = step;

            switch (tutorialStep)
            {
                case 0:
                    SetInstruction(
                        "Controls:\n" +
                        "Move with W A S D or the Arrow Keys.\n" +
                        "Press E near a monster to select it.\n\n" +
                        "Insertion Sort:\n" +
                        "The first monster is already sorted.\n" +
                        "Select the first unsorted monster as the key."
                    );

                    // Important:
                    // Feedback starts empty, so the yellow text does not appear
                    // before the player's first correct action.
                    ShowFeedback("");
                    break;

                case 1:
                    SetInstruction(
                        "1 is the key.\n" +
                        "Compare it with the monster on its left."
                    );
                    ShowFeedback("Move to 3 and press E.");
                    break;

                case 2:
                    SetInstruction(
                        "Great! 1 moved left.\n" +
                        "Now continue with the next unsorted monster."
                    );
                    ShowFeedback("Move to 4 and press E.");
                    break;

                case 3:
                    SetInstruction(
                        "4 is the key.\n" +
                        "Compare it with the monster on its left."
                    );
                    ShowFeedback("Move to 3 and press E.");
                    break;

                case 4:
                    SetInstruction(
                        "4 is already in the correct position.\n" +
                        "Now the next key is 2."
                    );
                    ShowFeedback("Move to 2 and press E.");
                    break;

                case 5:
                    SetInstruction(
                        "2 is the key.\n" +
                        "Compare it with the monster on its left."
                    );
                    ShowFeedback("Move to 4 and press E.");
                    break;

                case 6:
                    SetInstruction(
                        "Correct! 2 moved left once.\n" +
                        "It is still smaller than the monster on its left."
                    );
                    ShowFeedback("Move to 3 and press E.");
                    break;

                case 7:
                    SetInstruction(
                        "Excellent!\n" +
                        "You sorted the monsters using Insertion Sort:\n" +
                        "1. Pick the first unsorted monster.\n" +
                        "2. Compare it with the monster on its left.\n" +
                        "3. Move it left while it is smaller.\n" +
                        "4. Repeat until the row is sorted."
                    );
                    ShowFeedback("You are ready for the dungeon.");
                    break;
            }
        }

        private void SetInstruction(string message)
        {
            if (instructionText != null)
                instructionText.text = message;
        }

        private void ShowFeedback(string message)
        {
            if (feedbackText != null)
                feedbackText.text = message;
        }

        private void FlashTile(MonsterTile tile)
        {
            if (tile != null)
                tile.SetState(TileState.Comparing);

            isBusy = true;
            Invoke(nameof(AfterWrongTutorialAction), 0.4f);
        }

        private void AfterWrongTutorialAction()
        {
            isBusy = false;

            ResetNonSortedStates();

            if (activeKey != null)
                activeKey.SetState(TileState.Selected);
        }

        private void ResetNonSortedStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (MonsterTile tile in arrayManager.Tiles)
            {
                if (tile.GetState() != TileState.Sorted)
                    tile.SetState(TileState.Idle);
            }
        }

        private void ResetAllStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (MonsterTile tile in arrayManager.Tiles)
            {
                tile.SetState(TileState.Idle);
            }
        }

        private void MarkSortedUntil(int lastIndex)
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            int maxIndex = Mathf.Min(lastIndex, arrayManager.Tiles.Count - 1);

            for (int i = 0; i <= maxIndex; i++)
            {
                arrayManager.Tiles[i].SetState(TileState.Sorted);
            }
        }

        public void LoadFirstInsertionLevel()
        {
            SceneManager.LoadScene(firstInsertionLevel);
        }
    }
}