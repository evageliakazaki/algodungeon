using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class InsertionSortRoom : SortingRoomBase
    {
        [SerializeField] private float swapAnimationDuration = 0.3f;
        [SerializeField] private int maxWrongMoves = 3;

        [Header("Level Progress")]
        [SerializeField] private int currentLevelNumber = 1;

        private int sortedBoundary = 1;
        private MonsterTile activeKey;
        private int keyCurrentIndex;

        private int wrongMoves = 0;
        private bool isBusy = false;
        private bool roomEnded = false;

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

            if (arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            arrayManager.Tiles[0].SetState(TileState.Sorted);

            Debug.Log("Insertion Sort ξεκίνησε. Πρώτα επίλεξε το tile στη θέση 1.");
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (roomEnded)
                return;

            if (isBusy)
                return;

            if (tile == null)
                return;

            if (arrayManager == null)
                return;

            if (arrayManager.IsSorted())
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
                    $"Λάθος επιλογή! Πρέπει πρώτα να επιλέξεις τη θέση {sortedBoundary}."
                );

                Invoke(nameof(ResetStates), 0.4f);
                return;
            }

            activeKey = tile;
            keyCurrentIndex = sortedBoundary;

            activeKey.SetState(TileState.Selected);

            Debug.Log($"Επέλεξες key: {activeKey.Value}. Τώρα επίλεξε τον αριστερό γείτονα.");
        }

        private void TryCompareWithLeftNeighbor(MonsterTile tile)
        {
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

                RegisterWrongMove(
                    "Λάθος επιλογή! Πρέπει να επιλέξεις τον αριστερό γείτονα του key."
                );

                Invoke(nameof(ResetStates), 0.4f);
                return;
            }

            GameEvents.TilesCompared(keyCurrentIndex, leftIndex);

            MonsterTile currentKeyTile = arrayManager.Tiles[keyCurrentIndex];

            currentKeyTile.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (currentKeyTile.Value < leftTile.Value)
            {
                SwapKeyLeft(leftIndex);
            }
            else
            {
                Debug.Log("Το key είναι στη σωστή θέση.");
                Invoke(nameof(FinishPass), 0.4f);
            }
        }

        private void SwapKeyLeft(int leftIndex)
        {
            if (roomEnded)
                return;

            isBusy = true;

            arrayManager.SwapTiles(leftIndex, keyCurrentIndex);
            keyCurrentIndex = leftIndex;

            Debug.Log("Σωστό swap. Το key μετακινήθηκε αριστερά.");

            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.05f);
        }

        private void AfterSwap()
        {
            isBusy = false;

            if (roomEnded)
                return;

            if (arrayManager != null && arrayManager.IsSorted())
            {
                CompleteRoom();
                return;
            }

            ResetStates();

            if (activeKey != null)
                activeKey.SetState(TileState.Selected);

            if (keyCurrentIndex <= 0)
            {
                FinishPass();
            }
            else
            {
                Debug.Log("Συνέχισε με τον επόμενο αριστερό γείτονα.");
            }
        }

        private void FinishPass()
        {
            if (roomEnded)
                return;

            isBusy = false;

            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            int maxIndexToMark = Mathf.Min(sortedBoundary, arrayManager.Tiles.Count - 1);

            for (int i = 0; i <= maxIndexToMark; i++)
            {
                arrayManager.Tiles[i].SetState(TileState.Sorted);
            }

            activeKey = null;
            sortedBoundary++;

            ResetStates();

            for (int i = 0; i < sortedBoundary && i < arrayManager.Tiles.Count; i++)
            {
                arrayManager.Tiles[i].SetState(TileState.Sorted);
            }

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

            Debug.Log($"Pass τέλος. Τώρα επίλεξε τη θέση {sortedBoundary}.");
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

                Debug.Log("Game Over! Έκανες 3 λάθη.");

                GameEvents.RoomCompleted(0);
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
                for (int i = 0; i < arrayManager.Tiles.Count; i++)
                {
                    arrayManager.Tiles[i].SetState(TileState.Sorted);
                }
            }

            Debug.Log("Insertion Sort ολοκληρώθηκε.");

            global::InsertionLevelSelectSceneController.UnlockNextLevel(currentLevelNumber);

            CheckCompletion();
        }

        private void ResetStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (var t in arrayManager.Tiles)
            {
                if (t.GetState() != TileState.Sorted)
                    t.SetState(TileState.Idle);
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