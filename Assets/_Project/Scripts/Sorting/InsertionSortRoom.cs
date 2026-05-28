using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class InsertionSortRoom : SortingRoomBase
    {
        [Header("Insertion Sort Settings")]
        [SerializeField] private float swapAnimationDuration = 0.3f;
        [SerializeField] private int maxWrongMoves = 3;

        [Header("Sort Order")]
        [SerializeField] private bool descending = false;

        private int sortedBoundary = 1;
        private MonsterTile activeKey;

        private int wrongMoves = 0;
        private bool isBusy = false;
        private bool roomEnded = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            sortedBoundary = 1;
            activeKey = null;

            wrongMoves = 0;
            isBusy = false;
            roomEnded = false;

            if (arrayManager == null || arrayManager.Tiles == null)
            {
                Debug.LogError("InsertionSortRoom: Missing ArrayManager or Tiles.");
                return;
            }

            if (arrayManager.Tiles.Count == 0)
            {
                Debug.LogWarning("InsertionSortRoom: No tiles found.");
                return;
            }

            ResetAllStates();
            MarkSortedPrefix();

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
            }

            Debug.Log($"Insertion Sort started. Select the first unsorted monster: {arrayManager.Tiles[sortedBoundary].Value}");
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (roomEnded || isBusy)
                return;

            if (tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
            }

            if (activeKey == null)
            {
                TrySelectKey(tile);
            }
            else
            {
                TryCompareWithLeftNeighbor(tile);
            }
        }

        private void TrySelectKey(MonsterTile tile)
        {
            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                CompleteRoom();
                return;
            }

            MonsterTile expectedKey = arrayManager.Tiles[sortedBoundary];

            if (tile != expectedKey)
            {
                RegisterWrongMove($"Wrong move! Select the first unsorted monster: {expectedKey.Value}.");
                FlashWrong(tile);
                return;
            }

            activeKey = tile;

            ResetAllStates();
            MarkSortedPrefix();

            activeKey.SetState(TileState.Selected);

            Debug.Log($"Correct key selected: {activeKey.Value}. Now compare it with the monster on its left.");
        }

        private void TryCompareWithLeftNeighbor(MonsterTile tile)
        {
            if (activeKey == null)
                return;

            if (tile == activeKey)
            {
                activeKey.SetState(TileState.Selected);
                Debug.Log("Key is already selected. Now select the monster directly on its left.");
                return;
            }

            int keyIndex = activeKey.CurrentIndex;
            int leftIndex = keyIndex - 1;

            if (leftIndex < 0)
            {
                FinishPass();
                return;
            }

            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            if (tile != leftTile)
            {
                RegisterWrongMove($"Wrong move! Compare the key with the monster directly on its left: {leftTile.Value}.");
                FlashWrong(tile);
                return;
            }

            GameEvents.TilesCompared(keyIndex, leftIndex);

            activeKey.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (ShouldMoveLeft(activeKey.Value, leftTile.Value))
            {
                SwapKeyLeft(leftIndex, keyIndex);
            }
            else
            {
                Debug.Log($"Correct comparison. {activeKey.Value} stays in place.");

                isBusy = true;
                Invoke(nameof(FinishPass), 0.35f);
            }
        }

        private bool ShouldMoveLeft(int keyValue, int leftValue)
        {
            if (descending)
                return keyValue > leftValue;

            return keyValue < leftValue;
        }

        private bool IsCorrectlySorted()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return false;

            for (int i = 0; i < arrayManager.Tiles.Count - 1; i++)
            {
                int leftValue = arrayManager.Tiles[i].Value;
                int rightValue = arrayManager.Tiles[i + 1].Value;

                if (descending)
                {
                    if (leftValue < rightValue)
                        return false;
                }
                else
                {
                    if (leftValue > rightValue)
                        return false;
                }
            }

            return true;
        }

        private void SwapKeyLeft(int leftIndex, int keyIndex)
        {
            if (roomEnded || activeKey == null)
                return;

            isBusy = true;

            arrayManager.SwapTiles(leftIndex, keyIndex);

            Debug.Log("Correct swap. The key moved left.");

            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.1f);
        }

        private void AfterSwap()
        {
            if (roomEnded)
                return;

            isBusy = false;

            if (arrayManager == null || arrayManager.Tiles == null || activeKey == null)
                return;

            ResetAllStates();

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
            }

            int keyIndex = activeKey.CurrentIndex;

            if (keyIndex <= 0)
            {
                FinishPass();
                return;
            }

            MarkSortedUntil(keyIndex - 1);

            activeKey.SetState(TileState.Selected);

            MonsterTile leftTile = arrayManager.Tiles[keyIndex - 1];
            Debug.Log($"Continue with the same key: {activeKey.Value}. Compare it with {leftTile.Value}.");
        }

        private void FinishPass()
        {
            if (roomEnded)
                return;

            isBusy = false;
            activeKey = null;

            sortedBoundary++;

            ResetAllStates();
            MarkSortedPrefix();

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
            }

            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                CompleteRoom();
                return;
            }

            Debug.Log($"Pass complete. Now select the next first unsorted monster: {arrayManager.Tiles[sortedBoundary].Value}.");
        }

        private void RegisterWrongMove(string message)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWrongMove();

            wrongMoves++;

            Debug.Log($"{message} Mistakes: {wrongMoves}/{maxWrongMoves}");

            if (wrongMoves >= maxWrongMoves)
            {
                roomEnded = true;
                isBusy = false;
                activeKey = null;

                ResetAllStates();

                Debug.Log("Game Over! Too many mistakes.");

                GameEvents.RoomCompleted(0);
            }
        }

        private void FlashWrong(MonsterTile tile)
        {
            if (roomEnded)
                return;

            if (tile != null)
                tile.SetState(TileState.Comparing);

            isBusy = true;
            Invoke(nameof(AfterWrongMove), 0.4f);
        }

        private void AfterWrongMove()
        {
            if (roomEnded)
                return;

            isBusy = false;

            ResetAllStates();

            if (activeKey == null)
            {
                MarkSortedPrefix();
            }
            else
            {
                int keyIndex = activeKey.CurrentIndex;

                if (keyIndex > 0)
                    MarkSortedUntil(keyIndex - 1);

                activeKey.SetState(TileState.Selected);
            }
        }

        private void CompleteRoom()
        {
            if (roomEnded)
                return;

            roomEnded = true;
            isBusy = false;
            activeKey = null;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (MonsterTile tile in arrayManager.Tiles)
                {
                    tile.SetState(TileState.Sorted);
                }
            }

            Debug.Log("Insertion Sort completed.");

            GameEvents.RoomCompleted(CalculateStars());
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

        private void MarkSortedPrefix()
        {
            MarkSortedUntil(sortedBoundary - 1);
        }

        private void MarkSortedUntil(int lastIndex)
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            int maxIndex = Mathf.Min(lastIndex, arrayManager.Tiles.Count - 1);

            for (int i = 0; i <= maxIndex; i++)
            {
                if (i >= 0)
                    arrayManager.Tiles[i].SetState(TileState.Sorted);
            }
        }

        protected override int CalculateStars()
        {
            if (wrongMoves == 0)
                return 3;

            if (wrongMoves == 1)
                return 2;

            return 1;
        }
    }
}