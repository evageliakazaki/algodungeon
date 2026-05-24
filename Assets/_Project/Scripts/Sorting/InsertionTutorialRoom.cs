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
        private bool tutorialCompleted;
        private bool isBusy;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            activeKey = null;
            keyCurrentIndex = 1;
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
                arrayManager.Tiles[0].SetState(TileState.Sorted);
            }

            SetInstructionText();

            if (feedbackText != null)
            {
                feedbackText.text = "Move to 1 and press E.";
            }
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (tutorialCompleted || isBusy)
                return;

            if (tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            if (activeKey == null)
            {
                TrySelectKey(tile);
                return;
            }

            TryCompareWithLeftNeighbor(tile);
        }

        private void TrySelectKey(MonsterTile tile)
        {
            // Για το tutorial array 3, 1, 4, 2, 5
            // το πρώτο unsorted στοιχείο είναι το 1 στη θέση 1.
            if (tile.CurrentIndex != 1)
            {
                ShowFeedback("First select the first unsorted monster: 1.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            activeKey = tile;
            keyCurrentIndex = tile.CurrentIndex;

            activeKey.SetState(TileState.Selected);

            ShowFeedback("Good! Now move to the monster on its left: 3.");
        }

        private void TryCompareWithLeftNeighbor(MonsterTile tile)
        {
            int leftIndex = keyCurrentIndex - 1;

            if (leftIndex < 0)
            {
                CompleteTutorial();
                return;
            }

            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            if (tile != leftTile)
            {
                ShowFeedback("Compare with the monster directly on the left.");
                tile.SetState(TileState.Comparing);
                Invoke(nameof(ResetNonSortedStates), 0.4f);
                return;
            }

            GameEvents.TilesCompared(keyCurrentIndex, leftIndex);

            MonsterTile currentKeyTile = arrayManager.Tiles[keyCurrentIndex];

            currentKeyTile.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (currentKeyTile.Value < leftTile.Value)
            {
                isBusy = true;

                arrayManager.SwapTiles(leftIndex, keyCurrentIndex);
                keyCurrentIndex = leftIndex;

                ShowFeedback("Correct! 1 is smaller than 3, so it moves left.");

                Invoke(nameof(AfterSuccessfulSwap), swapAnimationDuration + 0.1f);
            }
            else
            {
                CompleteTutorial();
            }
        }

        private void AfterSuccessfulSwap()
        {
            isBusy = false;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (MonsterTile tile in arrayManager.Tiles)
                {
                    tile.SetState(TileState.Idle);
                }

                arrayManager.Tiles[0].SetState(TileState.Sorted);
                arrayManager.Tiles[1].SetState(TileState.Sorted);
            }

            CompleteTutorial();
        }

        private void CompleteTutorial()
        {
            tutorialCompleted = true;
            activeKey = null;
            isBusy = false;

            ShowFeedback("Great! This is the basic idea of Insertion Sort.");

            if (startButton != null)
            {
                startButton.gameObject.SetActive(true);
            }
        }

        private void ResetNonSortedStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (MonsterTile tile in arrayManager.Tiles)
            {
                if (tile.GetState() != TileState.Sorted)
                {
                    tile.SetState(TileState.Idle);
                }
            }

            if (activeKey != null)
            {
                activeKey.SetState(TileState.Selected);
            }
        }

        private void SetInstructionText()
        {
            if (instructionText == null)
                return;

            instructionText.text =
                "Controls:\n" +
                "Move with W A S D or the Arrow Keys.\n" +
                "Press E near a monster to select it.\n\n" +
                "Insertion Sort rule:\n" +
                "The first monster is already sorted.\n" +
                "Select the first unsorted monster.\n" +
                "Then compare it with the monster on its left.\n" +
                "If it is smaller, it moves left with a swap.\n" +
                "Repeat until all monsters are sorted.\n\n" +
                "Move to 1 and press E.\n" +
                "Then move to 3 and press E.";
        }

        private void ShowFeedback(string message)
        {
            if (feedbackText != null)
            {
                feedbackText.text = message;
            }

            Debug.Log(message);
        }

        public void LoadFirstInsertionLevel()
        {
            SceneManager.LoadScene(firstInsertionLevel);
        }
    }
}