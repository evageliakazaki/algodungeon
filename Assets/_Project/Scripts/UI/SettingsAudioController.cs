using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.UI
{
    public class SettingsAudioController : MonoBehaviour
    {
        [Header("Off Slash Visuals")]
        [SerializeField] private GameObject musicOffSlash;
        [SerializeField] private GameObject sfxOffSlash;

        private void Start()
        {
            UpdateAudioVisuals();
        }

        private void OnEnable()
        {
            UpdateAudioVisuals();
        }

        public void ToggleMusic()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
                AudioManager.Instance.ToggleMusic();
            }

            UpdateAudioVisuals();
        }

        public void ToggleSfx()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
                AudioManager.Instance.ToggleSfx();
            }

            UpdateAudioVisuals();
        }

        private void UpdateAudioVisuals()
        {
            bool musicEnabled = true;
            bool sfxEnabled = true;

            if (AudioManager.Instance != null)
            {
                musicEnabled = AudioManager.Instance.MusicEnabled;
                sfxEnabled = AudioManager.Instance.SfxEnabled;
            }

            if (musicOffSlash != null)
                musicOffSlash.SetActive(!musicEnabled);

            if (sfxOffSlash != null)
                sfxOffSlash.SetActive(!sfxEnabled);
        }
    }
}
