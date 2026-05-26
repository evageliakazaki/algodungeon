using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlgoDungeon.UI
{
    [ExecuteAlways]
    public class LevelTitleController : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelTitleText;

        private void Awake()
        {
            SetLevelTitle();
        }

        private void Start()
        {
            SetLevelTitle();
        }

        private void OnValidate()
        {
            SetLevelTitle();
        }

        private void OnEnable()
        {
            SetLevelTitle();
        }

        private void SetLevelTitle()
        {
            if (levelTitleText == null)
                levelTitleText = GetComponent<TMP_Text>();

            if (levelTitleText == null)
                return;

            string sceneName = SceneManager.GetActiveScene().name;

            if (sceneName.Contains("_Level_01"))
            {
                levelTitleText.text = "Level 1";
            }
            else if (sceneName.Contains("_Level_02"))
            {
                levelTitleText.text = "Level 2";
            }
            else if (sceneName.Contains("_Level_03"))
            {
                levelTitleText.text = "Level 3";
            }
            else if (sceneName.Contains("_Level_04"))
            {
                levelTitleText.text = "Level 4";
            }
            else
            {
                levelTitleText.text = "";
            }
        }
    }
}
