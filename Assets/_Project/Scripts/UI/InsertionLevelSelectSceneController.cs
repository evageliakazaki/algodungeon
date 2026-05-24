using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InsertionLevelSelectSceneController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;
    [SerializeField] private Button level4Button;

    [Header("Lock Overlays")]
    [SerializeField] private GameObject level2LockOverlay;
    [SerializeField] private GameObject level3LockOverlay;
    [SerializeField] private GameObject level4LockOverlay;

    [Header("Scene Names")]
    [SerializeField] private string tutorialSceneName = "Insertion_Tutorial";
    [SerializeField] private string level1SceneName = "Insertion_Level_01";
    [SerializeField] private string level2SceneName = "Insertion_Level_02";
    [SerializeField] private string level3SceneName = "Insertion_Level_03";
    [SerializeField] private string level4SceneName = "Insertion_Level_04";

    private const string ProgressKey = "InsertionUnlockedLevel";

    private Color unlockedButtonColor;

    private void Start()
    {
        SaveUnlockedColorFromLevel1();

        if (!PlayerPrefs.HasKey(ProgressKey))
        {
            PlayerPrefs.SetInt(ProgressKey, 1);
            PlayerPrefs.Save();
        }

        SetupButtonClicks();
        RefreshButtons();
    }

    private void OnEnable()
    {
        RefreshButtons();
    }

    private void SaveUnlockedColorFromLevel1()
    {
        Image level1Image = level1Button.GetComponent<Image>();

        if (level1Image != null)
        {
            unlockedButtonColor = level1Image.color;
        }
        else
        {
            unlockedButtonColor = Color.white;
        }
    }

    private void SetupButtonClicks()
    {
        tutorialButton.onClick.RemoveAllListeners();
        level1Button.onClick.RemoveAllListeners();
        level2Button.onClick.RemoveAllListeners();
        level3Button.onClick.RemoveAllListeners();
        level4Button.onClick.RemoveAllListeners();

        tutorialButton.onClick.AddListener(() => LoadScene(tutorialSceneName));
        level1Button.onClick.AddListener(() => LoadScene(level1SceneName));
        level2Button.onClick.AddListener(() => LoadScene(level2SceneName));
        level3Button.onClick.AddListener(() => LoadScene(level3SceneName));
        level4Button.onClick.AddListener(() => LoadScene(level4SceneName));
    }

    private void RefreshButtons()
    {
        int unlockedLevel = PlayerPrefs.GetInt(ProgressKey, 1);

        tutorialButton.interactable = true;
        level1Button.interactable = true;

        SetLevelState(level2Button, level2LockOverlay, unlockedLevel >= 2);
        SetLevelState(level3Button, level3LockOverlay, unlockedLevel >= 3);
        SetLevelState(level4Button, level4LockOverlay, unlockedLevel >= 4);

        Debug.Log("Insertion unlocked level = " + unlockedLevel);
    }

    private void SetLevelState(Button button, GameObject lockOverlay, bool unlocked)
    {
        if (button == null)
            return;

        button.interactable = unlocked;

        if (unlocked)
        {
            Image buttonImage = button.GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color = unlockedButtonColor;
            }
        }

        if (lockOverlay != null)
        {
            lockOverlay.SetActive(!unlocked);
        }
    }

    private void LoadScene(string sceneName)
    {
        Debug.Log("Loading scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public static void UnlockNextLevel(int completedLevel)
    {
        int currentUnlocked = PlayerPrefs.GetInt(ProgressKey, 1);
        int nextLevel = completedLevel + 1;

        Debug.Log("Completed Level = " + completedLevel);
        Debug.Log("Before Unlock = " + currentUnlocked);
        Debug.Log("Next Level = " + nextLevel);

        if (nextLevel > currentUnlocked)
        {
            PlayerPrefs.SetInt(ProgressKey, nextLevel);
            PlayerPrefs.Save();

            Debug.Log("Saved InsertionUnlockedLevel = " + nextLevel);
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt(ProgressKey, 1);
        PlayerPrefs.Save();

        RefreshButtons();
    }
}