using UnityEngine;
using BhootScope.Ghost;
using BhootScope.Utils;

namespace BhootScope.Detection
{
    /// <summary>
    /// EMF (Electromagnetic Field) Meter for detecting ghost electromagnetic emissions.
    /// Shows different levels of EMF readings based on ghost proximity and type.
    /// </summary>
    public class EMFMeter : DetectionDevice
    {
        [Header("EMF Specific Settings")]
        [SerializeField] private float _emfLevel = 0f; // 0-5
        [SerializeField] private float _levelUpdateSpeed = 2f;
        [SerializeField] private Renderer[] _levelIndicators; // LED lights or display
        [SerializeField] private Material _inactiveLED;
        [SerializeField] private Material _level1LED;
        [SerializeField] private Material _level2LED;
        [SerializeField] private Material _level3LED;
        [SerializeField] private Material _level4LED;
        [SerializeField] private Material _level5LED;

        [Header("Audio")]
        [SerializeField] private AudioClip _emfLevel1Sound;
        [SerializeField] private AudioClip _emfLevel2Sound;
        [SerializeField] private AudioClip _emfLevel3Sound;
        [SerializeField] private AudioClip _emfLevel4Sound;
        [SerializeField] private AudioClip _emfLevel5Sound;

        private float _targetEMFLevel;
        private int _lastLevel;

        protected override void Awake()
        {
            base.Awake();
            _deviceName = "EMF Meter";
        }

        protected override void Update()
        {
            base.Update();

            if (_isActive)
            {
                // Smoothly interpolate to target EMF level
                _emfLevel = Mathf.Lerp(_emfLevel, _targetEMFLevel, Time.deltaTime * _levelUpdateSpeed);

                UpdateVisualIndicators();
                CheckLevelChange();
            }
        }

        protected override void OnGhostDetected(GhostAI ghost)
        {
            base.OnGhostDetected(ghost);

            if (ghost.GhostData.EmitsEMF)
            {
                float distanceToGhost = Vector3.Distance(transform.position, ghost.transform.position);
                _targetEMFLevel = CalculateEMFLevel(distanceToGhost, ghost);
            }
            else
            {
                _targetEMFLevel = 0f;
            }
        }

        protected override void OnNoDetection()
        {
            base.OnNoDetection();
            _targetEMFLevel = 0f;
        }

        /// <summary>
        /// Calculates EMF level based on distance and ghost properties.
        /// </summary>
        private float CalculateEMFLevel(float distance, GhostAI ghost)
        {
            // EMF weakens with distance
            float normalizedDistance = Mathf.Clamp01(distance / _detectionRange);
            float baseLevel = Mathf.Lerp(5f, 0f, normalizedDistance);

            // Modify based on ghost state
            switch (ghost.CurrentState)
            {
                case GhostState.Hunting:
                    baseLevel = Mathf.Min(5f, baseLevel + 1f); // Spike to level 5
                    break;
                case GhostState.Manifesting:
                    baseLevel = Mathf.Min(5f, baseLevel + 0.5f);
                    break;
                case GhostState.Idle:
                    baseLevel *= 0.5f; // Weaker when idle
                    break;
            }

            // Add some random fluctuation
            baseLevel += Random.Range(-0.2f, 0.2f);

            return Mathf.Clamp(baseLevel, 0f, 5f);
        }

        /// <summary>
        /// Updates the visual LED indicators based on EMF level.
        /// </summary>
        private void UpdateVisualIndicators()
        {
            if (_levelIndicators == null || _levelIndicators.Length == 0)
                return;

            int currentLevel = Mathf.FloorToInt(_emfLevel);

            for (int i = 0; i < _levelIndicators.Length && i < 5; i++)
            {
                if (_levelIndicators[i] != null)
                {
                    _levelIndicators[i].material = GetLEDMaterialForLevel(i < currentLevel ? i + 1 : 0);
                }
            }
        }

        /// <summary>
        /// Gets the appropriate LED material for a specific level.
        /// </summary>
        private Material GetLEDMaterialForLevel(int level)
        {
            switch (level)
            {
                case 1: return _level1LED ?? _inactiveLED;
                case 2: return _level2LED ?? _inactiveLED;
                case 3: return _level3LED ?? _inactiveLED;
                case 4: return _level4LED ?? _inactiveLED;
                case 5: return _level5LED ?? _inactiveLED;
                default: return _inactiveLED;
            }
        }

        /// <summary>
        /// Checks if the EMF level has changed and triggers appropriate feedback.
        /// </summary>
        private void CheckLevelChange()
        {
            int currentLevel = Mathf.FloorToInt(_emfLevel);

            if (currentLevel != _lastLevel)
            {
                OnLevelChanged(currentLevel);
                _lastLevel = currentLevel;
            }
        }

        /// <summary>
        /// Called when the EMF level changes.
        /// </summary>
        private void OnLevelChanged(int newLevel)
        {
            Logger.LogDebug($"EMF Level changed to: {newLevel}");

            // Play appropriate sound
            AudioClip levelSound = GetSoundForLevel(newLevel);
            if (levelSound != null)
            {
                _audioSource.PlayOneShot(levelSound);
            }

            // Special handling for level 5 (very rare, indicates ghost ability use)
            if (newLevel == 5)
            {
                Logger.LogWarning("EMF Level 5 detected! Ghost is using an ability!");
            }
        }

        /// <summary>
        /// Gets the audio clip for a specific EMF level.
        /// </summary>
        private AudioClip GetSoundForLevel(int level)
        {
            switch (level)
            {
                case 1: return _emfLevel1Sound;
                case 2: return _emfLevel2Sound;
                case 3: return _emfLevel3Sound;
                case 4: return _emfLevel4Sound;
                case 5: return _emfLevel5Sound;
                default: return null;
            }
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            _emfLevel = 0f;
            _targetEMFLevel = 0f;
            _lastLevel = 0;
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            _emfLevel = 0f;
            _targetEMFLevel = 0f;
            UpdateVisualIndicators();
        }

        /// <summary>
        /// Gets the current EMF level (0-5).
        /// </summary>
        public float CurrentEMFLevel => _emfLevel;

        /// <summary>
        /// Gets the integer EMF level for evidence logging.
        /// </summary>
        public int GetEMFLevelForEvidence()
        {
            return Mathf.FloorToInt(_emfLevel);
        }
    }
}
