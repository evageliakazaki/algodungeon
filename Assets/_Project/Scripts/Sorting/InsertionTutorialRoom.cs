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
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstInsertionLevel = "Insertion_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private MonsterTile activeKey;
        private int tutorialStep = 0;
        private bool waiting = false;
        private bool tutorialCompleted = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            activeKey = null;
            tutorialStep = 0;
            waiting = false;
            tutorialCompleted = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(StartDungeon);
            }

            ResetStates();

            if (arrayManager != null && arrayManager.Tiles != null && arrayManager.Tiles.Count > 0)
                arrayManager.Tiles[0].SetState(TileState.Sorted);

            SetStep(0);
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (waiting || tutorialCompleted || tile == null || arrayManager == null)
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
                    CompareFourWithThree(tile);
                    break;

                case 4:
                    SelectThirdKey(tile);
                    break;

                case 5:
                    CompareTwoWithFour(tile);
                    break;

                case 6:
                    CompareTwoWithThree(tile);
                    break;
            }
        }

        private void SelectFirstKey(MonsterTile tile)
        {
            // Initial array: 3, 1, 4, 2, 5
            // First unsorted monster is 1.
            if (tile.Value == 1)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(1);
                SetFeedback("Correct! 1 is the first unsorted monster, so it becomes the key.");
            }
            else
            {
                SetFeedback("Not yet. The first unsorted monster is 1.");
            }
        }

        private void CompareOneWithThree(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(0);
                return;
            }

            if (tile.Value == 3 && IsLeftNeighbor(tile))
            {
                GameEvents.TilesCompared(activeKey.CurrentIndex, tile.CurrentIndex);

                activeKey.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback("Correct! 1 is smaller than 3, so it moves left.");

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterFirstSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback("Not yet. Compare 1 with the monster directly on its left: 3.");
            }
        }

        private void AfterFirstSwap()
        {
            waiting = false;
            ResetStates();

            // Array is now: 1, 3, 4, 2, 5
            MarkSortedUntil(1);

            SetStep(2);
        }

        private void SelectSecondKey(MonsterTile tile)
        {
            // Sorted part: 1, 3
            // Next first unsorted monster is 4.
            if (tile.Value == 4 && tile.CurrentIndex == 2)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(3);
                SetFeedback("Correct! 4 is now the first unsorted monster, so it becomes the key.");
            }
            else
            {
                SetFeedback("The first two monsters are sorted. Now select the next first unsorted monster: 4.");
            }
        }

        private void CompareFourWithThree(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(2);
                return;
            }

            if (tile.Value == 3 && IsLeftNeighbor(tile))
            {
                GameEvents.TilesCompared(activeKey.CurrentIndex, tile.CurrentIndex);

                activeKey.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback("Correct! 4 is bigger than 3, so it stays where it is.");

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterFourComparison), 0.6f);
            }
            else
            {
                SetFeedback("Not yet. Compare 4 with the monster directly on its left: 3.");
            }
        }

        private void AfterFourComparison()
        {
            waiting = false;
            ResetStates();

            // Array is still: 1, 3, 4, 2, 5
            MarkSortedUntil(2);

            SetStep(4);
        }

        private void SelectThirdKey(MonsterTile tile)
        {
            // Sorted part: 1, 3, 4
            // Next first unsorted monster is 2.
            if (tile.Value == 2)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(5);
                SetFeedback("Correct! 2 is now the first unsorted monster, so it becomes the key.");
            }
            else
            {
                SetFeedback("The first three monsters are sorted. Now select the next first unsorted monster: 2.");
            }
        }

        private void CompareTwoWithFour(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(4);
                return;
            }

            if (tile.Value == 4 && IsLeftNeighbor(tile))
            {
                GameEvents.TilesCompared(activeKey.CurrentIndex, tile.CurrentIndex);

                activeKey.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback("Correct! 2 is smaller than 4, so it moves left.");

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                waiting = true;

                Invoke(nameof(AfterSecondSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback("Not yet. Compare 2 with the monster directly on its left: 4.");
            }
        }

        private void AfterSecondSwap()
        {
            waiting = false;
            ResetStates();

            // Array is now: 1, 3, 2, 4, 5
            if (activeKey != null)
                activeKey.SetState(TileState.Selected);

            SetStep(6);
        }

        private void CompareTwoWithThree(MonsterTile tile)
        {
            if (activeKey == null)
            {
                SetStep(4);
                return;
            }

            if (tile.Value == 3 && IsLeftNeighbor(tile))
            {
                GameEvents.TilesCompared(activeKey.CurrentIndex, tile.CurrentIndex);

                activeKey.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback("Correct! 2 is smaller than 3, so it moves left again.");

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterThirdSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback("Not yet. 2 must keep moving left. Compare it with 3.");
            }
        }

        private void AfterThirdSwap()
        {
            waiting = false;
            ResetStates();

            // Array is now: 1, 2, 3, 4, 5
            foreach (var tile in arrayManager.Tiles)
                tile.SetState(TileState.Sorted);

            SetStep(7);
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
                        "Select the first unsorted monster as the key.\n" +
                        "Then compare the key with the monster on its left.\n\n" +
                        "Move to 1 and press E."
                    );
                    SetFeedback("");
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
                        "Great! 1 moved left and the first two monsters are sorted.\n\n" +
                        "Now select the next first unsorted monster.\n\n" +
                        "Move to 4 and press E."
                    );
                    break;

                case 3:
                    SetInstruction(
                        "Good!\n\n" +
                        "4 is the key.\n" +
                        "Compare it with the monster on its left.\n\n" +
                        "Move to 3 and press E."
                    );
                    break;

                case 4:
                    SetInstruction(
                        "Nice! 4 is already in the correct position.\n\n" +
                        "Now select the next first unsorted monster.\n\n" +
                        "Move to 2 and press E."
                    );
                    break;

                case 5:
                    SetInstruction(
                        "Good!\n\n" +
                        "2 is the key.\n" +
                        "Compare it with the monster on its left.\n\n" +
                        "Move to 4 and press E."
                    );
                    break;

                case 6:
                    SetInstruction(
                        "Great! 2 moved left once.\n\n" +
                        "But 2 is still smaller than the monster on its left.\n" +
                        "Compare it again.\n\n" +
                        "Move to 3 and press E."
                    );
                    break;

                case 7:
                    tutorialCompleted = true;

                    SetInstruction(
                        "Excellent!\n\n" +
                        "You sorted the monsters using Insertion Sort:\n" +
                        "1. Select the first unsorted monster as the key.\n" +
                        "2. Compare the key with the monster on its left.\n" +
                        "3. Move it left while it is smaller.\n" +
                        "4. Repeat until the row is sorted.\n\n" +
                        "3 mistakes in a dungeon means Game Over."
                    );

                    SetFeedback("You are ready!");

                    if (startButton != null)
                        startButton.gameObject.SetActive(true);
                    else
                        Debug.LogError("Start Button is not assigned in InsertionTutorialRoom.");

                    break;
            }
        }

        private bool IsLeftNeighbor(MonsterTile tile)
        {
            if (activeKey == null)
                return false;

            return tile.CurrentIndex == activeKey.CurrentIndex - 1;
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

        public void StartDungeon()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            SceneManager.LoadScene(firstInsertionLevel);
        }

        public void LoadFirstInsertionLevel()
        {
            StartDungeon();
        }
    }
}
