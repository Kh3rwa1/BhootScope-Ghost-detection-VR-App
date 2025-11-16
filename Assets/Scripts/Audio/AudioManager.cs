using UnityEngine;
using System.Collections.Generic;
using BhootScope.Utils;

namespace BhootScope.Audio
{
    /// <summary>
    /// Audio categories for volume control and organization.
    /// </summary>
    public enum AudioCategory
    {
        Master,
        Music,
        SFX,
        Ambient,
        Voice,
        UI
    }

    /// <summary>
    /// Centralized audio management system with spatial audio support.
    /// Handles music, sound effects, and ambient audio with object pooling.
    /// </summary>
    public class AudioManager : Singleton<AudioManager>
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _ambientSource;
        [SerializeField] private int _sfxSourcePoolSize = 20;

        [Header("Volume Settings")]
        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float _sfxVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _ambientVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _voiceVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _uiVolume = 0.8f;

        [Header("3D Audio Settings")]
        [SerializeField] private float _minDistance = 1f;
        [SerializeField] private float _maxDistance = 50f;
        [SerializeField] private AnimationCurve _rolloffCurve = AnimationCurve.Linear(0, 1, 1, 0);

        [Header("Music Settings")]
        [SerializeField] private bool _loopMusic = true;
        [SerializeField] private float _musicFadeDuration = 2f;

        private ObjectPool<AudioSource> _sfxSourcePool;
        private Dictionary<AudioCategory, float> _categoryVolumes;
        private AudioClip _currentMusic;
        private Coroutine _musicFadeCoroutine;

        protected override void Awake()
        {
            base.Awake();
            InitializeAudioManager();
        }

        /// <summary>
        /// Initializes the audio manager and creates audio source pools.
        /// </summary>
        private void InitializeAudioManager()
        {
            // Initialize category volumes
            _categoryVolumes = new Dictionary<AudioCategory, float>
            {
                { AudioCategory.Master, _masterVolume },
                { AudioCategory.Music, _musicVolume },
                { AudioCategory.SFX, _sfxVolume },
                { AudioCategory.Ambient, _ambientVolume },
                { AudioCategory.Voice, _voiceVolume },
                { AudioCategory.UI, _uiVolume }
            };

            // Create music source if not assigned
            if (_musicSource == null)
            {
                GameObject musicObj = new GameObject("Music Source");
                musicObj.transform.SetParent(transform);
                _musicSource = musicObj.AddComponent<AudioSource>();
                _musicSource.loop = _loopMusic;
                _musicSource.playOnAwake = false;
                _musicSource.spatialBlend = 0f; // 2D audio
            }

            // Create ambient source if not assigned
            if (_ambientSource == null)
            {
                GameObject ambientObj = new GameObject("Ambient Source");
                ambientObj.transform.SetParent(transform);
                _ambientSource = ambientObj.AddComponent<AudioSource>();
                _ambientSource.loop = true;
                _ambientSource.playOnAwake = false;
                _ambientSource.spatialBlend = 0f; // 2D audio
            }

            // Create SFX source pool
            CreateSFXSourcePool();

            // Load saved volume settings
            LoadVolumeSettings();

            Logger.LogInfo("Audio Manager initialized");
        }

        /// <summary>
        /// Creates a pool of audio sources for sound effects.
        /// </summary>
        private void CreateSFXSourcePool()
        {
            GameObject poolParent = new GameObject("SFX Pool");
            poolParent.transform.SetParent(transform);

            GameObject sfxSourcePrefab = new GameObject("SFX Source");
            sfxSourcePrefab.transform.SetParent(poolParent.transform);
            AudioSource source = sfxSourcePrefab.AddComponent<AudioSource>();
            source.playOnAwake = false;

            _sfxSourcePool = new ObjectPool<AudioSource>(
                source,
                _sfxSourcePoolSize,
                _sfxSourcePoolSize * 2,
                true,
                poolParent.transform
            );

            Destroy(sfxSourcePrefab);
        }

        #region Music Control

        /// <summary>
        /// Plays background music with optional fade in.
        /// </summary>
        public void PlayMusic(AudioClip clip, bool fadeIn = true)
        {
            if (clip == null)
            {
                Logger.LogWarning("Attempted to play null music clip");
                return;
            }

            if (_currentMusic == clip && _musicSource.isPlaying)
            {
                Logger.LogDebug($"Music {clip.name} is already playing");
                return;
            }

            if (fadeIn && _musicSource.isPlaying)
            {
                // Fade out current, then fade in new
                if (_musicFadeCoroutine != null)
                {
                    StopCoroutine(_musicFadeCoroutine);
                }
                _musicFadeCoroutine = StartCoroutine(CrossfadeMusic(clip));
            }
            else
            {
                _currentMusic = clip;
                _musicSource.clip = clip;
                _musicSource.volume = GetCategoryVolume(AudioCategory.Music);
                _musicSource.Play();
            }

            Logger.LogInfo($"Playing music: {clip.name}");
        }

        /// <summary>
        /// Stops the current music with optional fade out.
        /// </summary>
        public void StopMusic(bool fadeOut = true)
        {
            if (fadeOut)
            {
                if (_musicFadeCoroutine != null)
                {
                    StopCoroutine(_musicFadeCoroutine);
                }
                _musicFadeCoroutine = StartCoroutine(FadeOutMusic());
            }
            else
            {
                _musicSource.Stop();
                _currentMusic = null;
            }
        }

        /// <summary>
        /// Pauses the music.
        /// </summary>
        public void PauseMusic()
        {
            _musicSource.Pause();
        }

        /// <summary>
        /// Resumes the music.
        /// </summary>
        public void ResumeMusic()
        {
            _musicSource.UnPause();
        }

        private System.Collections.IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            float startVolume = _musicSource.volume;

            // Fade out
            float elapsed = 0f;
            while (elapsed < _musicFadeDuration / 2)
            {
                elapsed += Time.deltaTime;
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (_musicFadeDuration / 2));
                yield return null;
            }

            // Switch clips
            _musicSource.Stop();
            _currentMusic = newClip;
            _musicSource.clip = newClip;
            _musicSource.Play();

            // Fade in
            elapsed = 0f;
            float targetVolume = GetCategoryVolume(AudioCategory.Music);
            while (elapsed < _musicFadeDuration / 2)
            {
                elapsed += Time.deltaTime;
                _musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / (_musicFadeDuration / 2));
                yield return null;
            }

            _musicSource.volume = targetVolume;
        }

        private System.Collections.IEnumerator FadeOutMusic()
        {
            float startVolume = _musicSource.volume;
            float elapsed = 0f;

            while (elapsed < _musicFadeDuration)
            {
                elapsed += Time.deltaTime;
                _musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / _musicFadeDuration);
                yield return null;
            }

            _musicSource.Stop();
            _currentMusic = null;
            _musicSource.volume = GetCategoryVolume(AudioCategory.Music);
        }

        #endregion

        #region Sound Effects

        /// <summary>
        /// Plays a 2D sound effect (non-spatial).
        /// </summary>
        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
            {
                Logger.LogWarning("Attempted to play null SFX clip");
                return;
            }

            AudioSource source = _sfxSourcePool.Get();
            if (source != null)
            {
                source.spatialBlend = 0f; // 2D
                source.clip = clip;
                source.volume = volume * GetCategoryVolume(AudioCategory.SFX);
                source.Play();

                StartCoroutine(ReturnSourceWhenFinished(source, clip.length));
            }
        }

        /// <summary>
        /// Plays a 3D spatial sound effect at a specific position.
        /// </summary>
        public void PlaySFX3D(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (clip == null)
            {
                Logger.LogWarning("Attempted to play null 3D SFX clip");
                return;
            }

            AudioSource source = _sfxSourcePool.Get(position);
            if (source != null)
            {
                Configure3DAudioSource(source);
                source.clip = clip;
                source.volume = volume * GetCategoryVolume(AudioCategory.SFX);
                source.Play();

                StartCoroutine(ReturnSourceWhenFinished(source, clip.length));
            }
        }

        /// <summary>
        /// Plays a one-shot UI sound.
        /// </summary>
        public void PlayUISound(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
                return;

            AudioSource source = _sfxSourcePool.Get();
            if (source != null)
            {
                source.spatialBlend = 0f;
                source.clip = clip;
                source.volume = volume * GetCategoryVolume(AudioCategory.UI);
                source.Play();

                StartCoroutine(ReturnSourceWhenFinished(source, clip.length));
            }
        }

        /// <summary>
        /// Returns an audio source to the pool after playback finishes.
        /// </summary>
        private System.Collections.IEnumerator ReturnSourceWhenFinished(AudioSource source, float duration)
        {
            yield return new WaitForSeconds(duration);

            if (source != null)
            {
                _sfxSourcePool.Return(source);
            }
        }

        #endregion

        #region Ambient Audio

        /// <summary>
        /// Plays ambient background audio.
        /// </summary>
        public void PlayAmbient(AudioClip clip)
        {
            if (clip == null)
                return;

            _ambientSource.clip = clip;
            _ambientSource.volume = GetCategoryVolume(AudioCategory.Ambient);
            _ambientSource.Play();

            Logger.LogInfo($"Playing ambient: {clip.name}");
        }

        /// <summary>
        /// Stops ambient audio.
        /// </summary>
        public void StopAmbient()
        {
            _ambientSource.Stop();
        }

        #endregion

        #region Volume Control

        /// <summary>
        /// Sets the volume for a specific audio category.
        /// </summary>
        public void SetVolume(AudioCategory category, float volume)
        {
            volume = Mathf.Clamp01(volume);
            _categoryVolumes[category] = volume;

            // Update active sources
            UpdateVolumes();

            // Save settings
            SaveVolumeSettings();

            Logger.LogDebug($"Volume set: {category} = {volume:P0}");
        }

        /// <summary>
        /// Gets the volume for a specific audio category.
        /// </summary>
        public float GetVolume(AudioCategory category)
        {
            return _categoryVolumes.ContainsKey(category) ? _categoryVolumes[category] : 1f;
        }

        /// <summary>
        /// Gets the final volume for a category including master volume.
        /// </summary>
        private float GetCategoryVolume(AudioCategory category)
        {
            if (category == AudioCategory.Master)
                return _categoryVolumes[AudioCategory.Master];

            return _categoryVolumes[AudioCategory.Master] * _categoryVolumes[category];
        }

        /// <summary>
        /// Updates all active audio source volumes.
        /// </summary>
        private void UpdateVolumes()
        {
            if (_musicSource != null)
            {
                _musicSource.volume = GetCategoryVolume(AudioCategory.Music);
            }

            if (_ambientSource != null)
            {
                _ambientSource.volume = GetCategoryVolume(AudioCategory.Ambient);
            }
        }

        #endregion

        #region 3D Audio Configuration

        /// <summary>
        /// Configures an audio source for 3D spatial audio.
        /// </summary>
        private void Configure3DAudioSource(AudioSource source)
        {
            source.spatialBlend = 1f; // Full 3D
            source.minDistance = _minDistance;
            source.maxDistance = _maxDistance;
            source.rolloffMode = AudioRolloffMode.Custom;
            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, _rolloffCurve);
            source.dopplerLevel = 0.5f;
        }

        #endregion

        #region Settings Persistence

        /// <summary>
        /// Saves volume settings to PlayerPrefs.
        /// </summary>
        private void SaveVolumeSettings()
        {
            foreach (var kvp in _categoryVolumes)
            {
                PlayerPrefs.SetFloat($"Volume_{kvp.Key}", kvp.Value);
            }
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Loads volume settings from PlayerPrefs.
        /// </summary>
        private void LoadVolumeSettings()
        {
            var categories = new List<AudioCategory>(_categoryVolumes.Keys);
            foreach (var category in categories)
            {
                if (PlayerPrefs.HasKey($"Volume_{category}"))
                {
                    _categoryVolumes[category] = PlayerPrefs.GetFloat($"Volume_{category}");
                }
            }

            UpdateVolumes();
        }

        #endregion
    }
}
