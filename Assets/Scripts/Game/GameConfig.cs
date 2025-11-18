using UnityEngine;
using System;

namespace BhootScope.Game
{
    /// <summary>
    /// Central game configuration using ScriptableObject for easy editing and runtime modification.
    /// All magic numbers and configurable values should be defined here.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "BhootScope/Game Configuration", order = 1)]
    public class GameConfig : ScriptableObject
    {
        private static GameConfig _instance;

        /// <summary>
        /// Gets the singleton instance of GameConfig.
        /// </summary>
        public static GameConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<GameConfig>("GameConfig");
                    if (_instance == null)
                    {
                        Debug.LogWarning("GameConfig not found in Resources folder. Using default values.");
                        _instance = CreateInstance<GameConfig>();
                    }
                }
                return _instance;
            }
        }

        [Header("Game Settings")]
        [Tooltip("Time limit for investigation phase in seconds")]
        public float InvestigationTimeLimit = 300f;

        [Tooltip("Setup time before investigation starts")]
        public float SetupTime = 60f;

        [Tooltip("Number of evidence pieces required to identify ghost")]
        [Range(1, 5)]
        public int RequiredEvidenceCount = 3;

        [Header("Player Settings")]
        [Tooltip("Starting sanity level")]
        [Range(0f, 100f)]
        public float StartingSanity = 100f;

        [Tooltip("Passive sanity drain rate per second during investigation")]
        public float PassiveSanityDrainRate = 0.1f;

        [Tooltip("Sanity drain rate during hunting phase")]
        public float HuntingSanityDrainRate = 0.5f;

        [Tooltip("Sanity threshold to trigger ghost hunting")]
        [Range(0f, 100f)]
        public float HuntingTriggerSanity = 50f;

        [Tooltip("Chance per frame for ghost to start hunting when sanity is low")]
        [Range(0f, 0.1f)]
        public float HuntingChancePerFrame = 0.01f;

        [Header("Ghost AI Settings")]
        [Tooltip("Default wander radius for ghosts")]
        public float DefaultWanderRadius = 20f;

        [Tooltip("Time ghost waits at wander points")]
        public float WanderWaitTime = 5f;

        [Tooltip("Speed multiplier during hunting")]
        public float HuntingSpeedMultiplier = 1.5f;

        [Tooltip("Time before ghost loses player during hunt")]
        public float LosePlayerTime = 10f;

        [Tooltip("Interval for line of sight checks")]
        public float LineOfSightCheckInterval = 0.5f;

        [Tooltip("Distance at which ghost catches player")]
        public float CatchDistance = 2f;

        [Header("Detection Device Settings")]
        [Tooltip("Default battery life for devices in seconds")]
        public float DefaultBatteryLife = 300f;

        [Tooltip("Default detection range in meters")]
        public float DefaultDetectionRange = 10f;

        [Tooltip("Default scan interval in seconds")]
        public float DefaultScanInterval = 1f;

        [Header("Audio Settings")]
        [Tooltip("Default music volume")]
        [Range(0f, 1f)]
        public float DefaultMusicVolume = 0.7f;

        [Tooltip("Default SFX volume")]
        [Range(0f, 1f)]
        public float DefaultSFXVolume = 1f;

        [Tooltip("Default ambient volume")]
        [Range(0f, 1f)]
        public float DefaultAmbientVolume = 0.5f;

        [Tooltip("Music fade duration in seconds")]
        public float MusicFadeDuration = 2f;

        [Header("VR Settings")]
        [Tooltip("Default player movement speed")]
        public float DefaultMoveSpeed = 2f;

        [Tooltip("Rotation speed for smooth turn")]
        public float RotationSpeed = 45f;

        [Tooltip("Snap turn angle")]
        public float SnapTurnAngle = 45f;

        [Tooltip("Snap turn cooldown")]
        public float SnapTurnCooldown = 0.3f;

        [Tooltip("Gravity value")]
        public float Gravity = -9.81f;

        [Tooltip("Maximum ground angle for walking")]
        public float MaxGroundAngle = 45f;

        [Header("Network Settings")]
        [Tooltip("Maximum players per session")]
        [Range(1, 8)]
        public int MaxPlayersPerSession = 4;

        [Tooltip("Network tick rate")]
        public int NetworkTickRate = 60;

        [Tooltip("Connection timeout in seconds")]
        public float ConnectionTimeout = 30f;

        [Tooltip("Reconnection attempts")]
        public int ReconnectionAttempts = 3;

        [Header("Performance Settings")]
        [Tooltip("Target frame rate (0 for unlimited)")]
        public int TargetFrameRate = 90;

        [Tooltip("Object pool initial size")]
        public int ObjectPoolInitialSize = 10;

        [Tooltip("Object pool maximum size")]
        public int ObjectPoolMaxSize = 100;

        [Header("Difficulty Modifiers")]
        [Tooltip("Easy difficulty multiplier")]
        public DifficultySettings EasyDifficulty = new DifficultySettings
        {
            SanityDrainMultiplier = 0.5f,
            GhostAggressionMultiplier = 0.7f,
            EvidenceSpawnMultiplier = 1.5f,
            TimeMultiplier = 1.5f
        };

        [Tooltip("Normal difficulty multiplier")]
        public DifficultySettings NormalDifficulty = new DifficultySettings
        {
            SanityDrainMultiplier = 1f,
            GhostAggressionMultiplier = 1f,
            EvidenceSpawnMultiplier = 1f,
            TimeMultiplier = 1f
        };

        [Tooltip("Hard difficulty multiplier")]
        public DifficultySettings HardDifficulty = new DifficultySettings
        {
            SanityDrainMultiplier = 1.5f,
            GhostAggressionMultiplier = 1.3f,
            EvidenceSpawnMultiplier = 0.7f,
            TimeMultiplier = 0.75f
        };

        [Tooltip("Nightmare difficulty multiplier")]
        public DifficultySettings NightmareDifficulty = new DifficultySettings
        {
            SanityDrainMultiplier = 2f,
            GhostAggressionMultiplier = 2f,
            EvidenceSpawnMultiplier = 0.5f,
            TimeMultiplier = 0.5f
        };

        /// <summary>
        /// Gets the difficulty settings for a specific difficulty level.
        /// </summary>
        public DifficultySettings GetDifficultySettings(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.Easy:
                    return EasyDifficulty;
                case DifficultyLevel.Normal:
                    return NormalDifficulty;
                case DifficultyLevel.Hard:
                    return HardDifficulty;
                case DifficultyLevel.Nightmare:
                    return NightmareDifficulty;
                default:
                    return NormalDifficulty;
            }
        }

        /// <summary>
        /// Validates configuration values and logs warnings for invalid settings.
        /// </summary>
        public void Validate()
        {
            if (InvestigationTimeLimit <= 0)
            {
                Debug.LogWarning("GameConfig: InvestigationTimeLimit must be positive");
                InvestigationTimeLimit = 300f;
            }

            if (StartingSanity <= 0)
            {
                Debug.LogWarning("GameConfig: StartingSanity must be positive");
                StartingSanity = 100f;
            }

            if (TargetFrameRate < 0)
            {
                Debug.LogWarning("GameConfig: TargetFrameRate cannot be negative");
                TargetFrameRate = 0;
            }
        }

        private void OnValidate()
        {
            Validate();
        }
    }

    /// <summary>
    /// Difficulty levels for the game.
    /// </summary>
    public enum DifficultyLevel
    {
        Easy,
        Normal,
        Hard,
        Nightmare
    }

    /// <summary>
    /// Difficulty settings that modify various game parameters.
    /// </summary>
    [Serializable]
    public class DifficultySettings
    {
        [Tooltip("Multiplier for sanity drain rate")]
        public float SanityDrainMultiplier = 1f;

        [Tooltip("Multiplier for ghost aggression")]
        public float GhostAggressionMultiplier = 1f;

        [Tooltip("Multiplier for evidence spawn rate")]
        public float EvidenceSpawnMultiplier = 1f;

        [Tooltip("Multiplier for time limit")]
        public float TimeMultiplier = 1f;
    }
}
