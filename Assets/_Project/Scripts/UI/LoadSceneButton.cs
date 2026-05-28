using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSceneButton : MonoBehaviour
{
    [SerializeField] private string sceneName = "InsertionComplete";

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        StartCoroutine(SetupButtonAfterOneFrame());
    }

    private IEnumerator SetupButtonAfterOneFrame()
    {
        yield return null;

        if (button == null)
        {
            Debug.LogError("LoadSceneButton: Δεν υπάρχει Button component πάνω στο " + gameObject.name);
            yield break;
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(LoadTargetScene);

        Debug.Log("LoadSceneButton READY on " + gameObject.name + " → " + sceneName);
    }

    public void LoadTargetScene()
    {
        Debug.Log("LoadSceneButton CLICKED. Current scene: " + SceneManager.GetActiveScene().name);
        Debug.Log("Trying to load scene: " + sceneName);

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene δεν υπάρχει στο Build Profiles ή έχει λάθος όνομα: " + sceneName);
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}