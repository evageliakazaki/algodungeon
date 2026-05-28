using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class BubbleSortRoom : SortingRoomBase
    {
        [Header("Bubble Sort Settings")]
        [SerializeField] private float swapAnimationDuration = 0.3f;
        [SerializeField] private int maxWrongMoves = 3;

        [Header("Sort Order")]
        [SerializeField] private bool descending = false;

        private MonsterTile firstSelected;
        private int wrongMoves = 0;
        private bool roomEnded = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            firstSelected = null;
            wrongMoves = 0;
            roomEnded = false;

            if (arrayManager != null && IsCorrectlySorted())
            {
                CompleteRoom();
            }
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (roomEnded)
                return;

            if (arrayManager == null)
                return;

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
            }

            if (tile == null)
                return;

            if (firstSelected == null)
            {
                firstSelected = tile;
                tile.SetState(TileState.Selected);
                return;
            }

            if (firstSelected == tile)
            {
                firstSelected.SetState(TileState.Idle);
                firstSelected = null;
                return;
            }

            int idxA = firstSelected.CurrentIndex;
            int idxB = tile.CurrentIndex;

            if (Mathf.Abs(idxA - idxB) != 1)
            {
                GameEvents.TilesCompared(idxA, idxB);

                firstSelected.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                RegisterWrongMove("Λάθος επιλογή! Στο Bubble Sort συγκρίνουμε μόνο γειτονικά στοιχεία.");

                firstSelected = null;
                Invoke(nameof(ResetComparingStates), 0.4f);
                return;
            }

            GameEvents.TilesCompared(idxA, idxB);

            firstSelected.SetState(TileState.Comparing);
            tile.SetState(TileState.Comparing);

            int leftIdx = Mathf.Min(idxA, idxB);
            int rightIdx = Mathf.Max(idxA, idxB);

            int leftValue = arrayManager.Tiles[leftIdx].Value;
            int rightValue = arrayManager.Tiles[rightIdx].Value;

            bool didSwap = false;

            if (ShouldSwap(leftValue, rightValue))
            {
                arrayManager.SwapTiles(leftIdx, rightIdx);
                didSwap = true;
            }
            else
            {
                RegisterWrongMove("Λάθος/περιττή σύγκριση! Αυτά τα στοιχεία είναι ήδη στη σωστή σειρά.");
            }

            firstSelected = null;

            float delay = didSwap ? swapAnimationDuration + 0.05f : 0.4f;
            Invoke(nameof(DelayedCheck), delay);
        }

        private bool ShouldSwap(int leftValue, int rightValue)
        {
            if (descending)
                return leftValue < rightValue;

            return leftValue > rightValue;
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

        private void RegisterWrongMove(string message)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWrongMove();

            wrongMoves++;

            Debug.Log($"{message} Λάθη: {wrongMoves}/{maxWrongMoves}");

            if (wrongMoves >= maxWrongMoves)
            {
                roomEnded = true;
                firstSelected = null;

                ResetComparingStates();

                Debug.Log("Game Over! Έκανες 3 λάθη.");

                GameEvents.RoomCompleted(0);
            }
        }

        private void DelayedCheck()
        {
            if (roomEnded)
                return;

            ResetComparingStates();

            if (IsCorrectlySorted())
            {
                CompleteRoom();
            }
        }

        private void CompleteRoom()
        {
            if (roomEnded)
                return;

            roomEnded = true;
            firstSelected = null;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (var tile in arrayManager.Tiles)
                {
                    tile.SetState(TileState.Sorted);
                }
            }

            Debug.Log("Bubble Sort completed.");

            GameEvents.RoomCompleted(CalculateStars());
        }

        private void ResetComparingStates()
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