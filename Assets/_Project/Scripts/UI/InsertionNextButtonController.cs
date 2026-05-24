using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InsertionNextButtonController : MonoBehaviour
{
    [Header("Insertion Level Scenes")]
    [SerializeField] private string level1SceneName = "Insertion_Level_01";
    [SerializeField] private string level2SceneName = "Insertion_Level_02";
    [SerializeField] private string level3SceneName = "Insertion_Level_03";
    [SerializeField] private string level4SceneName = "Insertion_Level_04";

    [Header("After Final Level")]
    [SerializeField] private string afterLevel4SceneName = "InsertionComplete";

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError("InsertionNextButtonController needs a Button component.");
            return;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(LoadNextInsertionLevel);
    }

    public void LoadNextInsertionLevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;

        if (currentSceneName == level1SceneName)
        {
            SceneManager.LoadScene(level2SceneName);
            return;
        }

        if (currentSceneName == level2SceneName)
        {
            SceneManager.LoadScene(level3SceneName);
            return;
        }

        if (currentSceneName == level3SceneName)
        {
            SceneManager.LoadScene(level4SceneName);
            return;
        }

        if (currentSceneName == level4SceneName)
        {
            SceneManager.LoadScene(afterLevel4SceneName);
            return;
        }

        Debug.LogWarning("Current scene is not an insertion level: " + currentSceneName);
        SceneManager.LoadScene(afterLevel4SceneName);
    }
}