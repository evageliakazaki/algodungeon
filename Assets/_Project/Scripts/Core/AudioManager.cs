using UnityEngine;
using AlgoDungeon.Core;

namespace AlgoDungeon.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music")]
        [SerializeField] private AudioClip mainMusic;

        [Header("SFX")]
        [SerializeField] private AudioClip buttonClickSfx;
        [SerializeField] private AudioClip compareSfx;
        [SerializeField] private AudioClip swapSfx;
        [SerializeField] private AudioClip victorySfx;
        [SerializeField] private AudioClip gameOverSfx;

        [Header("Volumes")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.45f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.75f;

        private const string MusicEnabledKey = "MusicEnabled";
        private const string SfxEnabledKey = "SfxEnabled";

        public bool MusicEnabled { get; private set; } = true;
        public bool SfxEnabled { get; private set; } = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
            SetupAudioSources();
            ApplySettings();
            PlayMusic();
        }

        private void OnEnable()
        {
            GameEvents.OnTilesCompared += HandleTilesCompared;
            GameEvents.OnTilesSwapped += HandleTilesSwapped;
            GameEvents.OnRoomCompleted += HandleRoomCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnTilesCompared -= HandleTilesCompared;
            GameEvents.OnTilesSwapped -= HandleTilesSwapped;
            GameEvents.OnRoomCompleted -= HandleRoomCompleted;
        }

        private void SetupAudioSources()
        {
            if (musicSource != null)
            {
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.volume = musicVolume;
            }

            if (sfxSource != null)
            {
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.volume = sfxVolume;
            }
        }

        private void LoadSettings()
        {
            MusicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) == 1;
            SfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) == 1;
        }

        private void SaveSettings()
        {
            PlayerPrefs.SetInt(MusicEnabledKey, MusicEnabled ? 1 : 0);
            PlayerPrefs.SetInt(SfxEnabledKey, SfxEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void ApplySettings()
        {
            if (musicSource != null)
                musicSource.mute = !MusicEnabled;

            if (sfxSource != null)
                sfxSource.mute = !SfxEnabled;
        }

        private void PlayMusic()
        {
            if (musicSource == null || mainMusic == null)
                return;

            if (musicSource.clip == mainMusic && musicSource.isPlaying)
                return;

            musicSource.clip = mainMusic;
            musicSource.volume = musicVolume;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void SetMusicEnabled(bool enabled)
        {
            MusicEnabled = enabled;
            ApplySettings();
            SaveSettings();
        }

        public void SetSfxEnabled(bool enabled)
        {
            SfxEnabled = enabled;
            ApplySettings();
            SaveSettings();
        }

        public void ToggleMusic()
        {
            SetMusicEnabled(!MusicEnabled);
        }

        public void ToggleSfx()
        {
            SetSfxEnabled(!SfxEnabled);
        }

        public void PlayButtonClick()
        {
            PlaySfx(buttonClickSfx);
        }

        public void PlayCompare()
        {
            PlaySfx(compareSfx);
        }

        public void PlaySwap()
        {
            PlaySfx(swapSfx);
        }

        public void PlayVictory()
        {
            PlaySfx(victorySfx);
        }

        public void PlayGameOver()
        {
            PlaySfx(gameOverSfx);
        }

        private void PlaySfx(AudioClip clip)
        {
            if (!SfxEnabled)
                return;

            if (sfxSource == null || clip == null)
                return;

            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        private void HandleTilesCompared(int a, int b)
        {
            PlayCompare();
        }

        private void HandleTilesSwapped(int a, int b)
        {
            PlaySwap();
        }

        private void HandleRoomCompleted(int stars)
        {
            if (stars <= 0)
                PlayGameOver();
            else
                PlayVictory();
        }
    }
}