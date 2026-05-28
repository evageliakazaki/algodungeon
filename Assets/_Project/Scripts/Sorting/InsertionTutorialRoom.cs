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
            if (tile.Value == 1)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(1);
                SetFeedback(
                    T(
                        "Correct! 1 is the first unsorted monster, so it becomes the key.",
                        "Σωστά! Το 1 είναι το πρώτο μη ταξινομημένο τέρας, άρα γίνεται το κλειδί."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. The first unsorted monster is 1.",
                        "Όχι ακόμα. Το πρώτο μη ταξινομημένο τέρας είναι το 1."
                    )
                );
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

                SetFeedback(
                    T(
                        "Correct! 1 is smaller than 3, so it moves left.",
                        "Σωστά! Το 1 είναι μικρότερο από το 3, άρα μετακινείται αριστερά."
                    )
                );

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterFirstSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. Compare 1 with the monster directly on its left: 3.",
                        "Όχι ακόμα. Σύγκρινε το 1 με το τέρας ακριβώς στα αριστερά του: το 3."
                    )
                );
            }
        }

        private void AfterFirstSwap()
        {
            waiting = false;
            ResetStates();

            MarkSortedUntil(1);

            SetStep(2);
        }

        private void SelectSecondKey(MonsterTile tile)
        {
            if (tile.Value == 4 && tile.CurrentIndex == 2)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(3);
                SetFeedback(
                    T(
                        "Correct! 4 is now the first unsorted monster, so it becomes the key.",
                        "Σωστά! Το 4 είναι τώρα το πρώτο μη ταξινομημένο τέρας, άρα γίνεται το κλειδί."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "The first two monsters are sorted. Now select the next first unsorted monster: 4.",
                        "Τα δύο πρώτα τέρατα είναι ταξινομημένα. Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας: το 4."
                    )
                );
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

                SetFeedback(
                    T(
                        "Correct! 4 is bigger than 3, so it stays where it is.",
                        "Σωστά! Το 4 είναι μεγαλύτερο από το 3, άρα μένει στη θέση του."
                    )
                );

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterFourComparison), 0.6f);
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. Compare 4 with the monster directly on its left: 3.",
                        "Όχι ακόμα. Σύγκρινε το 4 με το τέρας ακριβώς στα αριστερά του: το 3."
                    )
                );
            }
        }

        private void AfterFourComparison()
        {
            waiting = false;
            ResetStates();

            MarkSortedUntil(2);

            SetStep(4);
        }

        private void SelectThirdKey(MonsterTile tile)
        {
            if (tile.Value == 2)
            {
                activeKey = tile;
                tile.SetState(TileState.Selected);

                SetStep(5);
                SetFeedback(
                    T(
                        "Correct! 2 is now the first unsorted monster, so it becomes the key.",
                        "Σωστά! Το 2 είναι τώρα το πρώτο μη ταξινομημένο τέρας, άρα γίνεται το κλειδί."
                    )
                );
            }
            else
            {
                SetFeedback(
                    T(
                        "The first three monsters are sorted. Now select the next first unsorted monster: 2.",
                        "Τα τρία πρώτα τέρατα είναι ταξινομημένα. Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας: το 2."
                    )
                );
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

                SetFeedback(
                    T(
                        "Correct! 2 is smaller than 4, so it moves left.",
                        "Σωστά! Το 2 είναι μικρότερο από το 4, άρα μετακινείται αριστερά."
                    )
                );

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                waiting = true;

                Invoke(nameof(AfterSecondSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. Compare 2 with the monster directly on its left: 4.",
                        "Όχι ακόμα. Σύγκρινε το 2 με το τέρας ακριβώς στα αριστερά του: το 4."
                    )
                );
            }
        }

        private void AfterSecondSwap()
        {
            waiting = false;
            ResetStates();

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

                SetFeedback(
                    T(
                        "Correct! 2 is smaller than 3, so it moves left again.",
                        "Σωστά! Το 2 είναι μικρότερο από το 3, άρα μετακινείται ξανά αριστερά."
                    )
                );

                arrayManager.SwapTiles(tile.CurrentIndex, activeKey.CurrentIndex);

                activeKey = null;
                waiting = true;

                Invoke(nameof(AfterThirdSwap), swapAnimationDuration + 0.35f);
            }
            else
            {
                SetFeedback(
                    T(
                        "Not yet. 2 must keep moving left. Compare it with 3.",
                        "Όχι ακόμα. Το 2 πρέπει να συνεχίσει να μετακινείται αριστερά. Σύγκρινέ το με το 3."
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

            SetStep(7);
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
                            "Insertion Sort rule:\n" +
                            "The first monster is already sorted.\n" +
                            "Select the first unsorted monster as the key.\n" +
                            "Then compare the key with the monster on its left.\n\n" +
                            "Move to 1 and press E.",

                            "Χειρισμός:\n" +
                            "Μετακινήσου με W A S D ή με τα βελάκια.\n" +
                            "Πάτησε E κοντά σε ένα τέρας για να το επιλέξεις.\n\n" +
                            "Κανόνας Insertion Sort:\n" +
                            "Το πρώτο τέρας θεωρείται ήδη ταξινομημένο.\n" +
                            "Επίλεξε το πρώτο μη ταξινομημένο τέρας ως κλειδί.\n" +
                            "Μετά σύγκρινε το κλειδί με το τέρας στα αριστερά του.\n\n" +
                            "Πήγαινε στο 1 και πάτησε E."
                        )
                    );
                    SetFeedback("");
                    break;

                case 1:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "1 is the key.\n" +
                            "Now compare it with the monster on its left.\n\n" +
                            "Move to 3 and press E.",

                            "Ωραία!\n\n" +
                            "Το 1 είναι το κλειδί.\n" +
                            "Τώρα σύγκρινέ το με το τέρας στα αριστερά του.\n\n" +
                            "Πήγαινε στο 3 και πάτησε E."
                        )
                    );
                    break;

                case 2:
                    SetInstruction(
                        T(
                            "Great! 1 moved left and the first two monsters are sorted.\n\n" +
                            "Now select the next first unsorted monster.\n\n" +
                            "Move to 4 and press E.",

                            "Τέλεια! Το 1 μετακινήθηκε αριστερά και τα δύο πρώτα τέρατα είναι ταξινομημένα.\n\n" +
                            "Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας.\n\n" +
                            "Πήγαινε στο 4 και πάτησε E."
                        )
                    );
                    break;

                case 3:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "4 is the key.\n" +
                            "Compare it with the monster on its left.\n\n" +
                            "Move to 3 and press E.",

                            "Ωραία!\n\n" +
                            "Το 4 είναι το κλειδί.\n" +
                            "Σύγκρινέ το με το τέρας στα αριστερά του.\n\n" +
                            "Πήγαινε στο 3 και πάτησε E."
                        )
                    );
                    break;

                case 4:
                    SetInstruction(
                        T(
                            "Nice! 4 is already in the correct position.\n\n" +
                            "Now select the next first unsorted monster.\n\n" +
                            "Move to 2 and press E.",

                            "Πολύ καλά! Το 4 βρίσκεται ήδη στη σωστή θέση.\n\n" +
                            "Τώρα επίλεξε το επόμενο πρώτο μη ταξινομημένο τέρας.\n\n" +
                            "Πήγαινε στο 2 και πάτησε E."
                        )
                    );
                    break;

                case 5:
                    SetInstruction(
                        T(
                            "Good!\n\n" +
                            "2 is the key.\n" +
                            "Compare it with the monster on its left.\n\n" +
                            "Move to 4 and press E.",

                            "Ωραία!\n\n" +
                            "Το 2 είναι το κλειδί.\n" +
                            "Σύγκρινέ το με το τέρας στα αριστερά του.\n\n" +
                            "Πήγαινε στο 4 και πάτησε E."
                        )
                    );
                    break;

                case 6:
                    SetInstruction(
                        T(
                            "Great! 2 moved left once.\n\n" +
                            "But 2 is still smaller than the monster on its left.\n" +
                            "Compare it again.\n\n" +
                            "Move to 3 and press E.",

                            "Τέλεια! Το 2 μετακινήθηκε μία φορά αριστερά.\n\n" +
                            "Όμως το 2 είναι ακόμα μικρότερο από το τέρας στα αριστερά του.\n" +
                            "Σύγκρινέ το ξανά.\n\n" +
                            "Πήγαινε στο 3 και πάτησε E."
                        )
                    );
                    break;

                case 7:
                    tutorialCompleted = true;

                    SetInstruction(
                        T(
                            "Excellent!\n\n" +
                            "You sorted the monsters using Insertion Sort:\n" +
                            "1. Select the first unsorted monster as the key.\n" +
                            "2. Compare the key with the monster on its left.\n" +
                            "3. Move it left while it is smaller.\n" +
                            "4. Repeat until the row is sorted.\n\n" +
                            "3 mistakes in a dungeon means Game Over.",

                            "Εξαιρετικά!\n\n" +
                            "Ταξινόμησες τα τέρατα με Insertion Sort:\n" +
                            "1. Επίλεξε το πρώτο μη ταξινομημένο τέρας ως κλειδί.\n" +
                            "2. Σύγκρινε το κλειδί με το τέρας στα αριστερά του.\n" +
                            "3. Μετακίνησέ το αριστερά όσο είναι μικρότερο.\n" +
                            "4. Επανάλαβε μέχρι να ταξινομηθεί η σειρά.\n\n" +
                            "3 λάθη σε ένα dungeon σημαίνουν Game Over."
                        )
                    );

                    SetFeedback(T("You are ready!", "Είσαι έτοιμος/η!"));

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

            SceneManager.LoadScene(firstInsertionLevel);
        }

        public void LoadFirstInsertionLevel()
        {
            StartDungeon();
        }
    }
}