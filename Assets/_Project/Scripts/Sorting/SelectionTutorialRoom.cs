using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class SelectionTutorialRoom : SortingRoomBase
    {
        [Header("Tutorial UI")]
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstSelectionLevel = "Selection_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private MonsterTile firstSelected;
        private int tutorialStep = 0;
        private bool waiting = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            firstSelected = null;
            tutorialStep = 0;
            waiting = false;

            if (startButton != null)
                startButton.gameObject.SetActive(false);

            SetStep(0);
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (waiting || tile == null || arrayManager == null)
                return;

            switch (tutorialStep)
            {
                case 0:
                    SelectFirstCurrent(tile);
                    break;

                case 1:
                    SelectFirstMinimum(tile);
                    break;

                case 2:
                    SelectSecondCurrent(tile);
                    break;

                case 3:
                    SelectSecondMinimum(tile);
                    break;

                case 4:
                    SelectThirdCurrent(tile);
                    break;

                case 5:
                    SelectThirdMinimum(tile);
                    break;
            }
        }

        private void SelectFirstCurrent(MonsterTile tile)
        {
            if (tile.CurrentIndex == 0 && tile.Value == 4)
            {
                firstSelected = tile;
                tile.SetState(TileState.Selected);

                SetStep(1);
                SetFeedback(
                    T(
                        "Correct! 4 is the first unsorted monster.",
                        "Σωστά! Το 4 είναι το πρώτο μη ταξινομημένο τέρας."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. First select the first unsorted monster: 4.",
                        "Όχι ακόμα. Πρώτα επίλεξε το πρώτο μη ταξινομημένο τέρας: το 4."
                    )
                );
            }
        }

        private void SelectFirstMinimum(MonsterTile tile)
        {
            if (firstSelected == null)
            {
                SetStep(0);
                return;
            }

            if (tile.Value == 1)
            {
                GameEvents.TilesCompared(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback(
                    T(
                        "Correct! 1 is the smallest monster. Swapping 4 and 1...",
                        "Σωστά! Το 1 είναι το μικρότερο τέρας. Το 4 και το 1 αλλάζουν θέση..."
                    )
                );

                arrayManager.SwapTiles(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected = null;
                waiting = true;

                Invoke(nameof(AfterFirstSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "Look for the smallest monster in the unsorted row. It is 1.",
                        "Βρες το μικρότερο τέρας στη μη ταξινομημένη σειρά. Είναι το 1."
                    )
                );
            }
        }

        private void AfterFirstSwap()
        {
            waiting = false;
            ResetStates();

            if (arrayManager.Tiles.Count > 0)
                arrayManager.Tiles[0].SetState(TileState.Sorted);

            SetStep(2);
        }

        private void SelectSecondCurrent(MonsterTile tile)
        {
            if (tile.CurrentIndex == 1 && tile.Value == 3)
            {
                firstSelected = tile;
                tile.SetState(TileState.Selected);

                SetStep(3);
                SetFeedback(
                    T(
                        "Correct! 3 is now the first unsorted monster.",
                        "Σωστά! Το 3 είναι τώρα το πρώτο μη ταξινομημένο τέρας."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "The first position is sorted. Now select the next first unsorted monster: 3.",
                        "Η πρώτη θέση είναι ταξινομημένη. Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας: το 3."
                    )
                );
            }
        }

        private void SelectSecondMinimum(MonsterTile tile)
        {
            if (firstSelected == null)
            {
                SetStep(2);
                return;
            }

            if (tile.Value == 2)
            {
                GameEvents.TilesCompared(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback(
                    T(
                        "Correct! 2 is the smallest remaining monster. Swapping 3 and 2...",
                        "Σωστά! Το 2 είναι το μικρότερο τέρας που απομένει. Το 3 και το 2 αλλάζουν θέση..."
                    )
                );

                arrayManager.SwapTiles(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected = null;
                waiting = true;

                Invoke(nameof(AfterSecondSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "From the remaining unsorted part, the smallest monster is 2.",
                        "Από το υπόλοιπο μη ταξινομημένο τμήμα, το μικρότερο τέρας είναι το 2."
                    )
                );
            }
        }

        private void AfterSecondSwap()
        {
            waiting = false;
            ResetStates();

            if (arrayManager.Tiles.Count > 0)
                arrayManager.Tiles[0].SetState(TileState.Sorted);

            if (arrayManager.Tiles.Count > 1)
                arrayManager.Tiles[1].SetState(TileState.Sorted);

            SetStep(4);
        }

        private void SelectThirdCurrent(MonsterTile tile)
        {
            if (tile.CurrentIndex == 2 && tile.Value == 5)
            {
                firstSelected = tile;
                tile.SetState(TileState.Selected);

                SetStep(5);
                SetFeedback(
                    T(
                        "Correct! 5 is now the first unsorted monster.",
                        "Σωστά! Το 5 είναι τώρα το πρώτο μη ταξινομημένο τέρας."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "The first two positions are sorted. Now select the next first unsorted monster: 5.",
                        "Οι δύο πρώτες θέσεις είναι ταξινομημένες. Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας: το 5."
                    )
                );
            }
        }

        private void SelectThirdMinimum(MonsterTile tile)
        {
            if (firstSelected == null)
            {
                SetStep(4);
                return;
            }

            if (tile.Value == 3)
            {
                GameEvents.TilesCompared(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected.SetState(TileState.Comparing);
                tile.SetState(TileState.Comparing);

                SetFeedback(
                    T(
                        "Correct! 3 is the smallest remaining monster. Swapping 5 and 3...",
                        "Σωστά! Το 3 είναι το μικρότερο τέρας που απομένει. Το 5 και το 3 αλλάζουν θέση..."
                    )
                );

                arrayManager.SwapTiles(firstSelected.CurrentIndex, tile.CurrentIndex);

                firstSelected = null;
                waiting = true;

                Invoke(nameof(AfterThirdSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "From the remaining unsorted part, the smallest monster is 3.",
                        "Από το υπόλοιπο μη ταξινομημένο τμήμα, το μικρότερο τέρας είναι το 3."
                    )
                );
            }
        }

        private void AfterThirdSwap()
        {
            waiting = false;
            ResetStates();

            foreach (var tile in arrayManager.Tiles)
                tile.SetState(TileState.Sorted);

            SetStep(6);
        }

        private void SetStep(int step)
        {
            tutorialStep = step;

            switch (tutorialStep)
            {
                case 0:
                    SetInstruction(
                        T(
                            "Controls:\n" +
                            "Move with W A S D or the Arrow Keys.\n" +
                            "Press E near a monster to select it.\n\n" +
                            "Selection Sort rule:\n" +
                            "First select the first unsorted monster.\n" +
                            "Then select the smallest monster in the unsorted part.\n\n" +
                            "Move to 4 and press E.",

                            "Χειρισμός:\n" +
                            "Μετακινήσου με W A S D ή με τα βελάκια.\n" +
                            "Πάτησε E κοντά σε ένα τέρας για να το επιλέξεις.\n\n" +
                            "Κανόνας Selection Sort:\n" +
                            "Πρώτα επίλεξε το πρώτο μη ταξινομημένο τέρας.\n" +
                            "Μετά επίλεξε το μικρότερο τέρας στο μη ταξινομημένο τμήμα.\n\n" +
                            "Πήγαινε στο 4 και πάτησε E."
                        )
                    );
                    SetFeedback("");
                    break;

                case 1:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "Now find the smallest monster in the unsorted row.\n" +
                            "Move to 1 and press E.",

                            "Ωραία!\n\n" +
                            "Τώρα βρες το μικρότερο τέρας στη μη ταξινομημένη σειρά.\n" +
                            "Πήγαινε στο 1 και πάτησε E."
                        )
                    );
                    break;

                case 2:
                    SetInstruction(
                        T(
                            "Great! The first position is now sorted.\n\n" +
                            "Now select the next first unsorted monster.\n" +
                            "Move to 3 and press E.",

                            "Τέλεια! Η πρώτη θέση είναι πλέον ταξινομημένη.\n\n" +
                            "Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας.\n" +
                            "Πήγαινε στο 3 και πάτησε E."
                        )
                    );
                    break;

                case 3:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "Now select the smallest monster in the remaining unsorted part.\n" +
                            "Move to 2 and press E.",

                            "Ωραία!\n\n" +
                            "Τώρα επίλεξε το μικρότερο τέρας στο υπόλοιπο μη ταξινομημένο τμήμα.\n" +
                            "Πήγαινε στο 2 και πάτησε E."
                        )
                    );
                    break;

                case 4:
                    SetInstruction(
                        T(
                            "Nice! The first two positions are sorted.\n\n" +
                            "Now select the next first unsorted monster.\n" +
                            "Move to 5 and press E.",

                            "Πολύ καλά! Οι δύο πρώτες θέσεις είναι ταξινομημένες.\n\n" +
                            "Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας.\n" +
                            "Πήγαινε στο 5 και πάτησε E."
                        )
                    );
                    break;

                case 5:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "Now select the smallest monster in the remaining unsorted part.\n" +
                            "Move to 3 and press E.",

                            "Ωραία!\n\n" +
                            "Τώρα επίλεξε το μικρότερο τέρας στο υπόλοιπο μη ταξινομημένο τμήμα.\n" +
                            "Πήγαινε στο 3 και πάτησε E."
                        )
                    );
                    break;

                case 6:
                    SetInstruction(
                        T(
                            "Excellent!\n\n" +
                            "You sorted the monsters using Selection Sort:\n" +
                            "1. Select the first unsorted monster.\n" +
                            "2. Select the smallest monster in the unsorted part.\n" +
                            "3. Swap them.\n\n" +
                            "3 mistakes in a dungeon means Game Over.",

                            "Εξαιρετικά!\n\n" +
                            "Ταξινόμησες τα τέρατα με Selection Sort:\n" +
                            "1. Επίλεξε το πρώτο μη ταξινομημένο τέρας.\n" +
                            "2. Επίλεξε το μικρότερο τέρας στο μη ταξινομημένο τμήμα.\n" +
                            "3. Αντάλλαξέ τα.\n\n" +
                            "3 λάθη σε ένα dungeon σημαίνουν Game Over."
                        )
                    );

                    SetFeedback(T("You are ready!", "Είσαι έτοιμος/η!"));

                    if (startButton != null)
                        startButton.gameObject.SetActive(true);
                    else
                        Debug.LogError("Start Button is not assigned in SelectionTutorialRoom.");
                    break;
            }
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
            foreach (var tile in arrayManager.Tiles)
            {
                if (tile.GetState() != TileState.Sorted)
                    tile.SetState(TileState.Idle);
            }
        }

        private bool IsGreek()
        {
            return LanguageManager.Instance != null && LanguageManager.Instance.IsGreek();
        }

        private string T(string english, string greek)
        {
            return IsGreek() ? greek : english;
        }

        public void StartDungeon()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPlayStart();

            SceneManager.LoadScene(firstSelectionLevel);
        }
    }
}