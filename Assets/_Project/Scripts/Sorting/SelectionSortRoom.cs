using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class SelectionSortRoom : SortingRoomBase
    {
        [Header("Selection Sort Settings")]
        [SerializeField] private float swapAnimationDuration = 0.3f;
        [SerializeField] private int maxWrongMoves = 3;

        [Header("Sort Order")]
        [SerializeField] private bool descending = false;

        private MonsterTile firstSelected;
        private int currentPosition = 0;
        private int wrongMoves = 0;
        private bool roomEnded = false;

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (roomEnded)
                return;

            if (arrayManager == null || arrayManager.Tiles == null)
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
                if (tile.CurrentIndex != currentPosition)
                {
                    GameEvents.TilesCompared(currentPosition, tile.CurrentIndex);

                    tile.SetState(TileState.Comparing);

                    RegisterWrongMove(
                        $"Λάθος επιλογή! Πρέπει πρώτα να επιλέξεις τη θέση {currentPosition}."
                    );

                    Invoke(nameof(ResetStates), 0.4f);
                    return;
                }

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

            int selectedIndex = firstSelected.CurrentIndex;
            int chosenIndex = tile.CurrentIndex;

            GameEvents.TilesCompared(selectedIndex, chosenIndex);

            firstSelected.SetState(TileState.Comparing);
            tile.SetState(TileState.Comparing);

            int targetIndex = FindTargetIndexFrom(currentPosition);

            if (chosenIndex == targetIndex)
            {
                Debug.Log(descending ? "Σωστή επιλογή maximum!" : "Σωστή επιλογή minimum!");

                if (currentPosition != targetIndex)
                {
                    arrayManager.SwapTiles(currentPosition, targetIndex);
                }

                currentPosition++;
            }
            else
            {
                string targetWord = descending ? "μεγαλύτερο" : "μικρότερο";

                RegisterWrongMove(
                    $"Λάθος επιλογή! Το {targetWord} στοιχείο είναι στη θέση {targetIndex}, όχι στη θέση {chosenIndex}."
                );
            }

            firstSelected = null;

            Invoke(nameof(DelayedCheck), swapAnimationDuration + 0.05f);
        }

        private int FindTargetIndexFrom(int startIndex)
        {
            int targetIndex = startIndex;

            for (int i = startIndex + 1; i < arrayManager.Tiles.Count; i++)
            {
                int candidateValue = arrayManager.Tiles[i].Value;
                int targetValue = arrayManager.Tiles[targetIndex].Value;

                if (descending)
                {
                    if (candidateValue > targetValue)
                        targetIndex = i;
                }
                else
                {
                    if (candidateValue < targetValue)
                        targetIndex = i;
                }
            }

            return targetIndex;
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

                Debug.Log("Game Over! Έκανες 3 λάθη.");

                GameEvents.RoomCompleted(0);
            }
        }

        private void DelayedCheck()
        {
            if (roomEnded)
                return;

            ResetStates();

            if (IsCorrectlySorted())
            {
                CompleteRoom();
                return;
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
                    tile.SetState(TileState.Sorted);
            }

            Debug.Log("Selection Sort completed.");

            GameEvents.RoomCompleted(CalculateStars());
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