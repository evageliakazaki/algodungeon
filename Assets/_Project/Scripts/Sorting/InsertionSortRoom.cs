using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class InsertionSortRoom : SortingRoomBase
    {
        [Header("Insertion Sort Settings")]
        [SerializeField] private float swapAnimationDuration = 0.3f;
        [SerializeField] private int maxWrongMoves = 3;

        private int sortedBoundary = 1;
        private int keyIndex = -1;

        private int wrongMoves = 0;
        private bool isBusy = false;
        private bool roomEnded = false;
        private bool keySelected = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            sortedBoundary = 1;
            keyIndex = -1;

            wrongMoves = 0;
            isBusy = false;
            roomEnded = false;
            keySelected = false;

            if (arrayManager == null || arrayManager.Tiles == null)
            {
                Debug.LogError("InsertionSortRoom: Δεν υπάρχει ArrayManager ή Tiles.");
                return;
            }

            if (arrayManager.Tiles.Count == 0)
            {
                Debug.LogWarning("InsertionSortRoom: Δεν υπάρχουν tiles.");
                return;
            }

            ResetAllStates();
            MarkSortedPrefix();

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            Debug.Log($"Insertion Sort ξεκίνησε. Επίλεξε το key στη θέση {sortedBoundary}.");
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (roomEnded || isBusy)
                return;

            if (tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            if (!keySelected)
            {
                TrySelectKey(tile);
                return;
            }

            TryCompareWithLeftNeighbor(tile);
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
                RegisterWrongMove(
                    $"Λάθος επιλογή! Πρέπει να επιλέξεις το πρώτο μη ταξινομημένο τέρας: {expectedKey.Value}."
                );

                FlashWrong(tile);
                return;
            }

            keySelected = true;
            keyIndex = sortedBoundary;

            ResetAllStates();
            MarkSortedPrefix();

            arrayManager.Tiles[keyIndex].SetState(TileState.Selected);

            Debug.Log($"Key επιλέχθηκε: {arrayManager.Tiles[keyIndex].Value}. Τώρα επίλεξε τον αριστερό γείτονα.");
        }

        private void TryCompareWithLeftNeighbor(MonsterTile tile)
        {
            if (keyIndex < 0 || keyIndex >= arrayManager.Tiles.Count)
            {
                ResetCurrentPass();
                return;
            }

            int leftIndex = keyIndex - 1;

            if (leftIndex < 0)
            {
                FinishPass();
                return;
            }

            MonsterTile keyTile = arrayManager.Tiles[keyIndex];
            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            if (tile != leftTile)
            {
                RegisterWrongMove(
                    $"Λάθος επιλογή! Πρέπει να επιλέξεις τον αριστερό γείτονα του key: {leftTile.Value}."
                );

                FlashWrong(tile);
                return;
            }

            GameEvents.TilesCompared(keyIndex, leftIndex);

            keyTile.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (keyTile.Value < leftTile.Value)
            {
                SwapKeyLeft();
            }
            else
            {
                Debug.Log("Το key είναι στη σωστή θέση. Το pass ολοκληρώθηκε.");

                isBusy = true;
                Invoke(nameof(FinishPass), 0.4f);
            }
        }

        private void SwapKeyLeft()
        {
            if (roomEnded)
                return;

            int leftIndex = keyIndex - 1;

            if (leftIndex < 0)
            {
                FinishPass();
                return;
            }

            isBusy = true;

            arrayManager.SwapTiles(leftIndex, keyIndex);

            keyIndex = leftIndex;

            Debug.Log("Σωστό swap. Το key μετακινήθηκε αριστερά.");

            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.1f);
        }

        private void AfterSwap()
        {
            if (roomEnded)
                return;

            isBusy = false;

            ResetAllStates();
            MarkSortedPrefix();

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            if (keyIndex <= 0)
            {
                FinishPass();
                return;
            }

            if (keyIndex >= 0 && keyIndex < arrayManager.Tiles.Count)
            {
                arrayManager.Tiles[keyIndex].SetState(TileState.Selected);
            }

            Debug.Log($"Συνέχισε. Επίλεξε τον αριστερό γείτονα του key: {arrayManager.Tiles[keyIndex - 1].Value}.");
        }

        private void FinishPass()
        {
            if (roomEnded)
                return;

            isBusy = false;
            keySelected = false;
            keyIndex = -1;

            sortedBoundary++;

            ResetAllStates();
            MarkSortedPrefix();

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                CompleteRoom();
                return;
            }

            Debug.Log($"Pass τέλος. Τώρα επίλεξε το επόμενο key: {arrayManager.Tiles[sortedBoundary].Value}.");
        }

        private void ResetCurrentPass()
        {
            isBusy = false;
            keySelected = false;
            keyIndex = -1;

            ResetAllStates();
            MarkSortedPrefix();
        }

        private void RegisterWrongMove(string message)
        {
            wrongMoves++;

            Debug.Log($"{message} Λάθη: {wrongMoves}/{maxWrongMoves}");

            if (wrongMoves >= maxWrongMoves)
            {
                roomEnded = true;
                isBusy = false;
                keySelected = false;
                keyIndex = -1;

                ResetAllStates();

                Debug.Log("Game Over! Έκανες 3 λάθη.");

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
            MarkSortedPrefix();

            if (keySelected && keyIndex >= 0 && keyIndex < arrayManager.Tiles.Count)
            {
                arrayManager.Tiles[keyIndex].SetState(TileState.Selected);
            }
        }

        private void CompleteRoom()
        {
            if (roomEnded)
                return;

            roomEnded = true;
            isBusy = false;
            keySelected = false;
            keyIndex = -1;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (MonsterTile tile in arrayManager.Tiles)
                {
                    tile.SetState(TileState.Sorted);
                }
            }

            Debug.Log("Insertion Sort ολοκληρώθηκε.");

            CheckCompletion();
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
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            int lastSortedIndex = Mathf.Min(sortedBoundary - 1, arrayManager.Tiles.Count - 1);

            for (int i = 0; i <= lastSortedIndex; i++)
            {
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