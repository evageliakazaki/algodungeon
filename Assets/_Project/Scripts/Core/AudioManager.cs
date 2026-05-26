using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlgoDungeon.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip levelMusic;

        [Header("UI SFX")]
        [SerializeField] private AudioClip buttonClickSfx;
        [SerializeField] private AudioClip playStartSfx;
        [SerializeField] private AudioClip backSfx;
        [SerializeField] private AudioClip transitionSfx;
        [SerializeField] private AudioClip gearSfx;

        [Header("Gameplay SFX")]
        [SerializeField] private AudioClip selectMonsterSfx;
        [SerializeField] private AudioClip wrongMoveSfx;
        [SerializeField] private AudioClip compareSfx;
        [SerializeField] private AudioClip swapSfx;
        [SerializeField] private AudioClip lockedSfx;
        [SerializeField] private AudioClip victorySfx;
        [SerializeField] private AudioClip gameOverSfx;
        [SerializeField] private AudioClip resetSfx;

        [Header("Book SFX")]
        [SerializeField] private AudioClip bookOpenSfx;
        [SerializeField] private AudioClip bookCloseSfx;
        [SerializeField] private AudioClip pageTurnSfx;

        [Header("Footsteps")]
        [SerializeField] private AudioClip[] footstepSfx;

        [Header("Volumes")]
        [Range(0f, 1f)] [SerializeField] private float menuMusicVolume = 0.28f;
        [Range(0f, 1f)] [SerializeField] private float levelMusicVolume = 0.20f;
        [Range(0f, 1f)] [SerializeField] private float resultMusicVolumeMultiplier = 0.35f;

        [Range(0f, 1f)] [SerializeField] private float uiVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float gameplayVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float footstepVolume = 0.18f;
        [Range(0f, 1f)] [SerializeField] private float resultVolume = 1.00f;

        private const string MusicEnabledKey = "MusicEnabled";
        private const string SfxEnabledKey = "SfxEnabled";

        public bool MusicEnabled { get; private set; } = true;
        public bool SfxEnabled { get; private set; } = true;

        private float currentBaseMusicVolume;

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
            SetupSources();
            ApplySettings();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;

            GameEvents.OnTilesCompared += HandleCompared;
            GameEvents.OnTilesSwapped += HandleSwapped;
            GameEvents.OnRoomCompleted += HandleRoomCompleted;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;

            GameEvents.OnTilesCompared -= HandleCompared;
            GameEvents.OnTilesSwapped -= HandleSwapped;
            GameEvents.OnRoomCompleted -= HandleRoomCompleted;
        }

        private void Start()
        {
            UpdateMusicForCurrentScene();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            UpdateMusicForCurrentScene();
        }

        private void SetupSources()
        {
            if (musicSource != null)
            {
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource != null)
            {
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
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

        private void UpdateMusicForCurrentScene()
        {
            string sceneName = SceneManager.GetActiveScene().name;

            AudioClip targetClip;
            float targetVolume;

            if (IsMenuScene(sceneName))
            {
                targetClip = menuMusic;
                targetVolume = menuMusicVolume;
            }
            else
            {
                targetClip = levelMusic;
                targetVolume = levelMusicVolume;
            }

            PlayMusic(targetClip, targetVolume);
        }

        private bool IsMenuScene(string sceneName)
        {
            return sceneName == "MainMenu"
                || sceneName == "AlgorithmSelect"
                || sceneName == "SelectionLevelSelect"
                || sceneName == "BubbleLevelSelect"
                || sceneName == "InsertionLevelSelect";
        }

        private void PlayMusic(AudioClip clip, float volume)
        {
            if (musicSource == null || clip == null)
                return;

            currentBaseMusicVolume = volume;

            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                musicSource.volume = currentBaseMusicVolume;
                return;
            }

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.volume = currentBaseMusicVolume;
            musicSource.Play();
        }

        private void LowerMusicForResult()
        {
            if (musicSource != null)
                musicSource.volume = currentBaseMusicVolume * resultMusicVolumeMultiplier;
        }

        public void ToggleMusic()
        {
            MusicEnabled = !MusicEnabled;
            ApplySettings();
            SaveSettings();
        }

        public void ToggleSfx()
        {
            SfxEnabled = !SfxEnabled;
            ApplySettings();
            SaveSettings();
        }

        public void PlayButtonClick() => PlaySfx(buttonClickSfx, uiVolume);
        public void PlayPlayStart() => PlaySfx(playStartSfx, uiVolume);
        public void PlayBack() => PlaySfx(backSfx, uiVolume);
        public void PlayTransition() => PlaySfx(transitionSfx, uiVolume);
        public void PlayGear() => PlaySfx(gearSfx, uiVolume);

        public void PlaySelectMonster() => PlaySfx(selectMonsterSfx, gameplayVolume);
        public void PlayWrongMove() => PlaySfx(wrongMoveSfx, gameplayVolume);
        public void PlayCompare() => PlaySfx(compareSfx, gameplayVolume * 0.65f);
        public void PlaySwap() => PlaySfx(swapSfx, gameplayVolume);
        public void PlayLocked() => PlaySfx(lockedSfx, gameplayVolume);
        public void PlayVictory() => PlaySfx(victorySfx, resultVolume);
        public void PlayGameOver() => PlaySfx(gameOverSfx, resultVolume);
        public void PlayReset() => PlaySfx(resetSfx, uiVolume);

        public void PlayBookOpen() => PlaySfx(bookOpenSfx, uiVolume);
        public void PlayBookClose() => PlaySfx(bookCloseSfx, uiVolume);
        public void PlayPageTurn() => PlaySfx(pageTurnSfx, uiVolume * 0.65f);

        public void PlayFootstep()
        {
            if (!SfxEnabled)
                return;

            if (sfxSource == null || footstepSfx == null || footstepSfx.Length == 0)
                return;

            AudioClip clip = footstepSfx[Random.Range(0, footstepSfx.Length)];

            if (clip == null)
                return;

            float oldPitch = sfxSource.pitch;
            sfxSource.pitch = Random.Range(0.92f, 1.08f);
            sfxSource.PlayOneShot(clip, footstepVolume);
            sfxSource.pitch = oldPitch;
        }

        private void PlaySfx(AudioClip clip, float volume)
        {
            if (!SfxEnabled)
                return;

            if (sfxSource == null || clip == null)
                return;

            sfxSource.PlayOneShot(clip, volume);
        }

        private void HandleCompared(int a, int b)
        {
            PlayCompare();
        }

        private void HandleSwapped(int a, int b)
        {
            PlaySwap();
        }

        private void HandleRoomCompleted(int stars)
        {
            LowerMusicForResult();

            if (stars <= 0)
                PlayGameOver();
            else
                PlayVictory();
        }
    }
}