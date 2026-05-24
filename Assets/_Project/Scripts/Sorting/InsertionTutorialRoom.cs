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
        private int keyCurrentIndex;
        private int tutorialStep;
        private bool tutorialCompleted;
        private bool isBusy;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            activeKey = null;
            keyCurrentIndex = 0;
            tutorialStep = 0;
            tutorialCompleted = false;
            isBusy = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(LoadFirstInsertionLevel);
            }

            if (arrayManager != null && arrayManager.Tiles != null && arrayManager.Tiles.Count > 0)
            {
                ResetAllStates();
                arrayManager.Tiles[0].SetState(TileState.Sorted);
            }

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
                    SelectFirstKey(tile);
                    break;

                case 1:
                    CompareOneWithThree(tile);
                    break;

                case 2:
                    SelectSecondKey(tile);
                    break;

                case 3:
                    CompareTwoWithFour(tile);
                    break;

                case 4:
                    CompareTwoWithThree(tile);
                    break;
            }
        }

        private void SelectFirstKey(MonsterTile tile)
        {
            // Initial array should be: 3, 1, 4, 2, 5
            // First unsorted monster is 1.
            if (tile.Value != 1)
            {
                ShowFeedback("First select 1, the first unsorted monster.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            activeKey = tile;
            keyCurrentIndex = tile.CurrentIndex;
            activeKey.SetState(TileState.Selected);

            SetStep(1);
            ShowFeedback("Good! Now compare 1 with the monster on its left: 3.");
        }

        private void CompareOneWithThree(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(0);
                return;
            }

            if (tile.Value != 3 || !IsLeftNeighbor(tile))
            {
                ShowFeedback("Select the left neighbor of 1, which is 3.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            CompareAndSwapLeft(tile, nameof(AfterFirstSwap));
        }

        private void AfterFirstSwap()
        {
            // Array becomes: 1, 3, 4, 2, 5
            isBusy = false;
            activeKey = null;

            ResetAllStates();

            arrayManager.Tiles[0].SetState(TileState.Sorted);
            arrayManager.Tiles[1].SetState(TileState.Sorted);

            SetStep(2);
        }

        private void SelectSecondKey(MonsterTile tile)
        {
            // Now the next important unsorted monster is 2.
            if (tile.Value != 2)
            {
                ShowFeedback("Now select 2, the next monster that must move left.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            activeKey = tile;
            keyCurrentIndex = tile.CurrentIndex;
            activeKey.SetState(TileState.Selected);

            SetStep(3);
            ShowFeedback("Good! Now compare 2 with the monster on its left: 4.");
        }

        private void CompareTwoWithFour(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(2);
                return;
            }

            if (tile.Value != 4 || !IsLeftNeighbor(tile))
            {
                ShowFeedback("Select the left neighbor of 2, which is 4.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            CompareAndSwapLeft(tile, nameof(AfterSecondSwap));
        }

        private void AfterSecondSwap()
        {
            // Array becomes: 1, 3, 2, 4, 5
            isBusy = false;

            ResetNonSortedStates();

            if (activeKey != null)
            {
                keyCurrentIndex = activeKey.CurrentIndex;
                activeKey.SetState(TileState.Selected);
            }

            SetStep(4);
        }

        private void CompareTwoWithThree(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(2);
                return;
            }

            if (tile.Value != 3 || !IsLeftNeighbor(tile))
            {
                ShowFeedback("2 must keep moving left. Select its left neighbor: 3.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            CompareAndSwapLeft(tile, nameof(AfterThirdSwap));
        }

        private void AfterThirdSwap()
        {
            // Array becomes: 1, 2, 3, 4, 5
            isBusy = false;
            activeKey = null;

            CompleteTutorial();
        }

        private void CompareAndSwapLeft(MonsterTile leftTile, string callbackName)
        {
            int leftIndex = activeKey.CurrentIndex - 1;

            if (leftIndex < 0)
                return;

            MonsterTile currentKeyTile = arrayManager.Tiles[activeKey.CurrentIndex];

            GameEvents.TilesCompared(currentKeyTile.CurrentIndex, leftTile.CurrentIndex);

            currentKeyTile.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (currentKeyTile.Value < leftTile.Value)
            {
                isBusy = true;

                arrayManager.SwapTiles(leftIndex, currentKeyTile.CurrentIndex);
                keyCurrentIndex = leftIndex;

                ShowFeedback("Correct! The key is smaller, so it moves left.");

                Invoke(callbackName, swapAnimationDuration + 0.1f);
            }
            else
            {
                ShowFeedback("This monster does not need to move left.");
                Invoke(nameof(ResetNonSortedStates), 0.4f);
            }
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

            SetStep(5);
            ShowFeedback("Great! The monsters are now sorted using Insertion Sort.");

            if (startButton != null)
            {
                startButton.gameObject.SetActive(true);
            }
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
                        "Insertion Sort rule:\n" +
                        "The first monster is already sorted.\n" +
                        "Select the first unsorted monster.\n" +
                        "Compare it with the monster on its left.\n" +
                        "If it is smaller, swap it left.\n\n" +
                        "Move to 1 and press E."
                    );
                    ShowFeedback("Move to 1 and press E.");
                    break;

                case 1:
                    SetInstruction(
                        "Good!\n\n" +
                        "1 is the key.\n" +
                        "Now compare it with the monster on its left.\n\n" +
                        "Move to 3 and press E."
                    );
                    break;

                case 2:
                    SetInstruction(
                        "Great! 1 moved left.\n\n" +
                        "Now the next important monster is 2.\n" +
                        "It must move left until it reaches the correct position.\n\n" +
                        "Move to 2 and press E."
                    );
                    ShowFeedback("Move to 2 and press E.");
                    break;

                case 3:
                    SetInstruction(
                        "Good!\n\n" +
                        "2 is the key.\n" +
                        "Compare it with the monster on its left.\n\n" +
                        "Move to 4 and press E."
                    );
                    break;

                case 4:
                    SetInstruction(
                        "Correct! 2 moved left once.\n\n" +
                        "But 2 is still smaller than the monster on its left.\n" +
                        "Compare it again.\n\n" +
                        "Move to 3 and press E."
                    );
                    ShowFeedback("Move to 3 and press E.");
                    break;

                case 5:
                    SetInstruction(
                        "Excellent!\n\n" +
                        "You sorted the monsters using Insertion Sort:\n" +
                        "1. Pick the first unsorted monster.\n" +
                        "2. Compare it with the monster on its left.\n" +
                        "3. Move it left while it is smaller.\n" +
                        "4. Repeat until the row is sorted.\n\n" +
                        "You are ready for the dungeon."
                    );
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

            Debug.Log(message);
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

            if (activeKey != null)
                activeKey.SetState(TileState.Selected);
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

        public void LoadFirstInsertionLevel()
        {
            SceneManager.LoadScene(firstInsertionLevel);
        }
    }
}