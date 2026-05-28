using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AlgoDungeon.Core;

namespace AlgoDungeon.Sorting
{
    public class InsertionDescendingTutorialRoom : SortingRoomBase
    {
        [Header("Tutorial UI")]
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string firstInsertionLevel = "Insertion_Desc_Level_01";

        [Header("Timing")]
        [SerializeField] private float swapAnimationDuration = 0.3f;

        private int sortedBoundary = 1;
        private MonsterTile activeKey;

        private bool waiting = false;
        private bool tutorialEnded = false;

        public override void Initialize(ArrayManager manager)
        {
            base.Initialize(manager);

            sortedBoundary = 1;
            activeKey = null;
            waiting = false;
            tutorialEnded = false;

            if (startButton != null)
            {
                startButton.gameObject.SetActive(false);
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(StartDungeon);
            }

            ResetAllStates();
            MarkSortedPrefix();
            SetNextKeyInstruction();
        }

        public override void HandleTileInteraction(MonsterTile tile)
        {
            if (waiting || tutorialEnded || tile == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            if (activeKey == null)
                TrySelectKey(tile);
            else
                TryCompareWithLeft(tile);
        }

        private void TrySelectKey(MonsterTile tile)
        {
            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                FinishTutorial();
                return;
            }

            MonsterTile expectedKey = arrayManager.Tiles[sortedBoundary];

            if (tile != expectedKey)
            {
                SetFeedback(
                    T(
                        $"Select {expectedKey.Value}.",
                        $"Επίλεξε το {expectedKey.Value}."
                    )
                );
                return;
            }

            activeKey = tile;

            ResetAllStates();
            MarkSortedPrefix();

            activeKey.SetState(TileState.Selected);

            SetInstruction(
                T(
                    "Good!\n\n" +
                    "In Descending Insertion Sort, the selected key moves left\n" +
                    "while it is bigger than the monster on its left.\n\n" +
                    $"Now compare {activeKey.Value} with the monster on its left.",

                    "Ωραία!\n\n" +
                    "Στη φθίνουσα Insertion Sort, το επιλεγμένο κλειδί μετακινείται αριστερά\n" +
                    "όσο είναι μεγαλύτερο από το τέρας στα αριστερά του.\n\n" +
                    $"Τώρα σύγκρινε το {activeKey.Value} με το τέρας στα αριστερά του."
                )
            );

            SetFeedback(T("Correct!", "Σωστά!"));
        }

        private void TryCompareWithLeft(MonsterTile tile)
        {
            if (activeKey == null)
                return;

            if (tile == activeKey)
            {
                SetFeedback(
                    T(
                        "Select the monster on the left.",
                        "Επίλεξε το τέρας στα αριστερά."
                    )
                );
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
                SetFeedback(
                    T(
                        $"Select {leftTile.Value}.",
                        $"Επίλεξε το {leftTile.Value}."
                    )
                );
                return;
            }

            GameEvents.TilesCompared(keyIndex, leftIndex);

            activeKey.SetState(TileState.Comparing);
            leftTile.SetState(TileState.Comparing);

            if (activeKey.Value > leftTile.Value)
            {
                SetFeedback(T("Correct swap!", "Σωστή ανταλλαγή!"));
                SwapKeyLeft(leftIndex, keyIndex);
            }
            else
            {
                SetFeedback(T("No swap needed.", "Δεν χρειάζεται ανταλλαγή."));
                waiting = true;
                Invoke(nameof(FinishPass), 0.5f);
            }
        }

        private void SwapKeyLeft(int leftIndex, int keyIndex)
        {
            waiting = true;

            arrayManager.SwapTiles(leftIndex, keyIndex);

            Invoke(nameof(AfterSwap), swapAnimationDuration + 0.35f);
        }

        private void AfterSwap()
        {
            waiting = false;

            if (activeKey == null || arrayManager == null || arrayManager.Tiles == null)
                return;

            ResetAllStates();

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            int keyIndex = activeKey.CurrentIndex;

            if (keyIndex <= 0)
            {
                FinishPass();
                return;
            }

            MonsterTile leftTile = arrayManager.Tiles[keyIndex - 1];

            if (activeKey.Value > leftTile.Value)
            {
                MarkSortedUntil(keyIndex - 1);
                activeKey.SetState(TileState.Selected);

                SetInstruction(
                    T(
                        "Great! The key moved left.\n\n" +
                        "It may still need to move further left.\n\n" +
                        $"Now compare {activeKey.Value} with {leftTile.Value}.",

                        "Τέλεια! Το κλειδί μετακινήθηκε αριστερά.\n\n" +
                        "Ίσως χρειάζεται να μετακινηθεί ακόμα πιο αριστερά.\n\n" +
                        $"Τώρα σύγκρινε το {activeKey.Value} με το {leftTile.Value}."
                    )
                );

                SetFeedback("");
                return;
            }

            FinishPass();
        }

        private void FinishPass()
        {
            if (tutorialEnded)
                return;

            waiting = false;
            activeKey = null;

            sortedBoundary++;

            ResetAllStates();
            MarkSortedPrefix();

            if (IsDescendingSorted())
            {
                FinishTutorial();
                return;
            }

            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                FinishTutorial();
                return;
            }

            SetNextKeyInstruction();
        }

        private void SetNextKeyInstruction()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            if (sortedBoundary >= arrayManager.Tiles.Count)
            {
                FinishTutorial();
                return;
            }

            MonsterTile nextKey = arrayManager.Tiles[sortedBoundary];

            SetInstruction(
                T(
                    "Descending Insertion Sort:\n\n" +
                    "1. The left part is already sorted.\n" +
                    "2. Select the first unsorted monster as the key.\n" +
                    "3. Move it left while it is bigger than its left neighbor.\n\n" +
                    $"Move to {nextKey.Value} and press E.",

                    "Φθίνουσα Insertion Sort:\n\n" +
                    "1. Το αριστερό τμήμα είναι ήδη ταξινομημένο.\n" +
                    "2. Επίλεξε το πρώτο μη ταξινομημένο τέρας ως κλειδί.\n" +
                    "3. Μετακίνησέ το αριστερά όσο είναι μεγαλύτερο από τον αριστερό γείτονά του.\n\n" +
                    $"Πήγαινε στο {nextKey.Value} και πάτησε E."
                )
            );

            SetFeedback("");
        }

        private bool IsDescendingSorted()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return false;

            for (int i = 0; i < arrayManager.Tiles.Count - 1; i++)
            {
                if (arrayManager.Tiles[i].Value < arrayManager.Tiles[i + 1].Value)
                    return false;
            }

            return true;
        }

        private void FinishTutorial()
        {
            tutorialEnded = true;
            waiting = false;
            activeKey = null;

            if (arrayManager != null && arrayManager.Tiles != null)
            {
                foreach (MonsterTile tile in arrayManager.Tiles)
                    tile.SetState(TileState.Sorted);
            }

            SetInstruction(
                T(
                    "Excellent!\n\n" +
                    "You sorted the monsters using Descending Insertion Sort:\n\n" +
                    "1. Select the first unsorted monster.\n" +
                    "2. Compare it with the monster on its left.\n" +
                    "3. Move it left while it is bigger.",

                    "Εξαιρετικά!\n\n" +
                    "Ταξινόμησες τα τέρατα με φθίνουσα Insertion Sort:\n\n" +
                    "1. Επίλεξε το πρώτο μη ταξινομημένο τέρας.\n" +
                    "2. Σύγκρινέ το με το τέρας στα αριστερά του.\n" +
                    "3. Μετακίνησέ το αριστερά όσο είναι μεγαλύτερο."
                )
            );

            SetFeedback(T("You are ready!", "Είσαι έτοιμος/η!"));

            if (startButton != null)
                startButton.gameObject.SetActive(true);
        }

        private void ResetAllStates()
        {
            if (arrayManager == null || arrayManager.Tiles == null)
                return;

            foreach (MonsterTile tile in arrayManager.Tiles)
                tile.SetState(TileState.Idle);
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
    }
}