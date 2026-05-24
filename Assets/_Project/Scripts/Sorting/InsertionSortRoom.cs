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
        private MonsterTile activeKey;
        private int keyCurrentIndex;

        private int wrongMoves;
        private bool isBusy;
        private bool roomEnded;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            sortedBoundary = 1;
            activeKey = null;
            keyCurrentIndex = 0;

            wrongMoves = 0;
            isBusy = false;
            roomEnded = false;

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

            ResetStates();

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            // Στο Insertion Sort το πρώτο στοιχείο θεωρείται ήδη ταξινομημένο.
            MarkSortedPrefix();

            Debug.Log("Insertion Sort ξεκίνησε. Επίλεξε το πρώτο unsorted tile.");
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

            if (activeKey == null)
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

            if (tile.CurrentIndex != sortedBoundary)
            {
                GameEvents.TilesCompared(sortedBoundary, tile.CurrentIndex);

                tile.SetState(TileState.Comparing);

                RegisterWrongMove(
                    $"Λάθος επιλογή! Πρέπει πρώτα να επιλέξεις το tile στη θέση {sortedBoundary}."
                );

                isBusy = true;
                Invoke(nameof(AfterWrongMove), 0.4f);
                return;
            }

            activeKey = tile;
            keyCurrentIndex = tile.CurrentIndex;

            activeKey.SetState(TileState.Selected);

            Debug.Log($"Επέλεξες key: {activeKey.Value}. Τώρα επίλεξε τον αριστερό γείτονα.");
        }

        private void TryCompareWithLeftNeighbor(MonsterTile tile)
        {
            if (activeKey == null)
                return;

            keyCurrentIndex = activeKey.CurrentIndex;

            int leftIndex = keyCurrentIndex - 1;

            if (leftIndex < 0)
            {
                FinishPass();
                return;
            }

            MonsterTile leftTile = arrayManager.Tiles[leftIndex];

            if (tile != leftTile)
            {
                GameEvents.TilesCompared(keyCurrentIndex, tile.CurrentIndex);

                tile.SetState(TileState.Comparing);
                activeKey.SetState(TileState.Selected);

                RegisterWrongMove(
                    "Λάθος επιλογή! Πρέπει να επιλέξεις τον αριστερό γείτονα του key."
                );

                isBusy = true;
                Invoke(nameof(AfterWrongMove), 0.4f);
                return;
            }

            GameEvents.TilesCompared(keyCurrentIndex, leftIndex);

            activeKey.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (activeKey.Value < leftTile.Value)
            {
                SwapKeyLeft(leftIndex);
            }
            else
            {
                Debug.Log("Το key είναι στη σωστή θέση. Το pass ολοκληρώνεται.");

                isBusy = true;
                Invoke(nameof(FinishPass), 0.4f);
            }
        }

        private void SwapKeyLeft(int leftIndex)
        {
            if (roomEnded || activeKey == null)
                return;

            isBusy = true;

            int currentIndex = activeKey.CurrentIndex;

            arrayManager.SwapTiles(leftIndex, currentIndex);

            keyCurrentIndex = leftIndex;

            Debug.Log("Σωστό swap. Το key μετακινήθηκε αριστερά.");

            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.05f);
        }

        private void AfterSwap()
        {
            if (roomEnded)
                return;

            isBusy = false;

            if (arrayManager == null || activeKey == null)
                return;

            keyCurrentIndex = activeKey.CurrentIndex;

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            ResetStates();
            MarkSortedPrefix();

            activeKey.SetState(TileState.Selected);

            if (keyCurrentIndex <= 0)
            {
                FinishPass();
            }
            else
            {
                Debug.Log("Συνέχισε: επίλεξε ξανά τον αριστερό γείτονα του key.");
            }
        }

        private void FinishPass()
        {
            if (roomEnded)
                return;

            isBusy = false;

            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            activeKey = null;

            sortedBoundary++;

            ResetStates();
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

            Debug.Log($"Pass τέλος. Τώρα επίλεξε το tile στη θέση {sortedBoundary}.");
        }

        private void RegisterWrongMove(string message)
        {
            wrongMoves++;

            Debug.Log($"{message} Λάθη: {wrongMoves}/{maxWrongMoves}");

            if (wrongMoves >= maxWrongMoves)
            {
                roomEnded = true;
                activeKey = null;
                isBusy = false;

                ResetStates();

                Debug.Log("Game Over! Έκανες 3 λάθη.");

                GameEvents.RoomCompleted(0);
            }
        }

        private void AfterWrongMove()
        {
            if (roomEnded)
                return;

            isBusy = false;

            ResetStates();
            MarkSortedPrefix();

            if (activeKey != null)
                activeKey.SetState(TileState.Selected);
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

            Debug.Log("Insertion Sort ολοκληρώθηκε.");

            CheckCompletion();
        }

        private void ResetStates()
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