using UnityEngine;
using UnityEngine.SceneManagement;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class LevelResetButton : MonoBehaviour
    {
        public void RestartCurrentLevel()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayReset();

            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }
    }
}
