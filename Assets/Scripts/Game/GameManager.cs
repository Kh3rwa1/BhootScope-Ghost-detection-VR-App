using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using BhootScope.Utils;
using BhootScope.Ghost;
using BhootScope.Player;

namespace BhootScope.Game
{
    /// <summary>
    /// Game states for the main game loop.
    /// </summary>
    public enum GameState
    {
        MainMenu,
        Loading,
        Setup,
        Investigation,
        Hunting,
        GameOver,
        Victory,
        Paused
    }

    /// <summary>
    /// Main game manager handling game state, level management, and game loop.
    /// Singleton pattern ensures only one instance exists throughout the game.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("Game State")]
        [SerializeField] private GameState _currentState = GameState.MainMenu;
        [SerializeField] private float _investigationTimeLimit = 300f; // 5 minutes
        [SerializeField] private float _setupTime = 60f; // 1 minute setup time

        [Header("Player Management")]
        [SerializeField] private VRPlayerController _playerController;
        [SerializeField] private float _startingSanity = 100f;

        [Header("Ghost Management")]
        [SerializeField] private GhostAI _activeGhost;
        [SerializeField] private Transform[] _ghostSpawnPoints;

        [Header("Evidence Tracking")]
        [SerializeField] private List<string> _collectedEvidence = new List<string>();
        [SerializeField] private int _requiredEvidenceCount = 3;

        [Header("Difficulty Settings")]
        [SerializeField] private float _difficultyMultiplier = 1f;
        [SerializeField] private bool _friendlyFire = false;

        private float _currentSanity;
        private float _gameTime;
        private float _setupTimer;
        private bool _isPaused;
        private GhostType _currentGhostType;

        // Events
        public event Action<GameState> OnGameStateChanged;
        public event Action<float> OnSanityChanged;
        public event Action<string> OnEvidenceCollected;
        public event Action OnGameOver;
        public event Action OnVictory;

        protected override void Awake()
        {
            base.Awake();
            _currentSanity = _startingSanity;
        }

        private void Start()
        {
            Logger.LogInfo("Game Manager initialized");
            InitializeGame();
        }

        private void Update()
        {
            if (_isPaused)
                return;

            _gameTime += Time.deltaTime;

            UpdateCurrentState();
        }

        /// <summary>
        /// Initializes the game to default state.
        /// </summary>
        private void InitializeGame()
        {
            _currentSanity = _startingSanity;
            _collectedEvidence.Clear();
            _gameTime = 0f;

            FindPlayerController();
        }

        /// <summary>
        /// Finds the player controller in the scene.
        /// </summary>
        private void FindPlayerController()
        {
            if (_playerController == null)
            {
                _playerController = FindObjectOfType<VRPlayerController>();

                if (_playerController == null)
                {
                    Logger.LogWarning("GameManager: Player controller not found in scene");
                }
            }
        }

        /// <summary>
        /// Updates the current game state logic.
        /// </summary>
        private void UpdateCurrentState()
        {
            switch (_currentState)
            {
                case GameState.Setup:
                    UpdateSetupState();
                    break;

                case GameState.Investigation:
                    UpdateInvestigationState();
                    break;

                case GameState.Hunting:
                    UpdateHuntingState();
                    break;
            }
        }

        /// <summary>
        /// Updates the setup state (preparation time before investigation).
        /// </summary>
        private void UpdateSetupState()
        {
            _setupTimer += Time.deltaTime;

            if (_setupTimer >= _setupTime)
            {
                ChangeGameState(GameState.Investigation);
            }
        }

        /// <summary>
        /// Updates the investigation state.
        /// </summary>
        private void UpdateInvestigationState()
        {
            // Check time limit
            if (_gameTime >= _investigationTimeLimit)
            {
                TriggerGameOver("Time limit exceeded");
                return;
            }

            // Check if player has collected enough evidence
            if (_collectedEvidence.Count >= _requiredEvidenceCount)
            {
                TriggerVictory();
                return;
            }

            // Passive sanity drain
            ModifySanity(-Time.deltaTime * 0.1f);

            // Check if ghost should start hunting
            if (_activeGhost != null && _currentSanity <= 50f)
            {
                if (UnityEngine.Random.value < 0.01f) // 1% chance per frame
                {
                    StartHuntingPhase();
                }
            }
        }

        /// <summary>
        /// Updates the hunting state.
        /// </summary>
        private void UpdateHuntingState()
        {
            // Faster sanity drain during hunt
            ModifySanity(-Time.deltaTime * 0.5f);

            // Check if hunt should end
            if (_activeGhost != null && _activeGhost.CurrentState != GhostState.Hunting)
            {
                EndHuntingPhase();
            }
        }

        /// <summary>
        /// Changes the current game state.
        /// </summary>
        public void ChangeGameState(GameState newState)
        {
            if (_currentState == newState)
                return;

            GameState previousState = _currentState;
            _currentState = newState;

            OnExitState(previousState);
            OnEnterState(newState);

            OnGameStateChanged?.Invoke(newState);

            Logger.LogInfo($"Game state changed: {previousState} -> {newState}");
        }

        /// <summary>
        /// Handles state entry logic.
        /// </summary>
        private void OnEnterState(GameState state)
        {
            switch (state)
            {
                case GameState.Setup:
                    _setupTimer = 0f;
                    SpawnGhost();
                    break;

                case GameState.Investigation:
                    if (_activeGhost != null)
                    {
                        _activeGhost.ForceState(GhostState.Wandering);
                    }
                    break;

                case GameState.Hunting:
                    if (_activeGhost != null)
                    {
                        _activeGhost.ForceState(GhostState.Hunting);
                    }
                    break;

                case GameState.GameOver:
                    HandleGameOver();
                    break;

                case GameState.Victory:
                    HandleVictory();
                    break;
            }
        }

        /// <summary>
        /// Handles state exit logic.
        /// </summary>
        private void OnExitState(GameState state)
        {
            // Cleanup logic if needed
        }

        /// <summary>
        /// Spawns a ghost at a random spawn point.
        /// </summary>
        private void SpawnGhost()
        {
            if (_ghostSpawnPoints == null || _ghostSpawnPoints.Length == 0)
            {
                Logger.LogWarning("No ghost spawn points configured");
                return;
            }

            // Select random ghost type
            Array ghostTypes = Enum.GetValues(typeof(GhostType));
            _currentGhostType = (GhostType)ghostTypes.GetValue(UnityEngine.Random.Range(0, ghostTypes.Length));

            // Select random spawn point
            Transform spawnPoint = _ghostSpawnPoints[UnityEngine.Random.Range(0, _ghostSpawnPoints.Length)];

            Logger.LogInfo($"Spawning {_currentGhostType} at {spawnPoint.position}");

            // In a real implementation, you would instantiate a ghost prefab here
            // For now, we'll just find existing ghost in scene
            _activeGhost = FindObjectOfType<GhostAI>();
            if (_activeGhost != null)
            {
                _activeGhost.transform.position = spawnPoint.position;
            }
        }

        /// <summary>
        /// Modifies the player's sanity level.
        /// </summary>
        public void ModifySanity(float amount)
        {
            _currentSanity = Mathf.Clamp(_currentSanity + amount, 0f, _startingSanity);

            if (_activeGhost != null)
            {
                _activeGhost.SetPlayerSanity(_currentSanity / _startingSanity);
            }

            OnSanityChanged?.Invoke(_currentSanity);

            // Check for sanity-based events
            if (_currentSanity <= 0f)
            {
                TriggerGameOver("Sanity depleted");
            }
        }

        /// <summary>
        /// Collects a piece of evidence.
        /// </summary>
        public void CollectEvidence(string evidenceType)
        {
            if (string.IsNullOrEmpty(evidenceType))
            {
                Logger.LogWarning("Attempted to collect null or empty evidence");
                return;
            }

            if (_collectedEvidence.Contains(evidenceType))
            {
                Logger.LogDebug($"Evidence {evidenceType} already collected");
                return;
            }

            _collectedEvidence.Add(evidenceType);
            OnEvidenceCollected?.Invoke(evidenceType);

            Logger.LogInfo($"Evidence collected: {evidenceType} ({_collectedEvidence.Count}/{_requiredEvidenceCount})");
        }

        /// <summary>
        /// Starts the hunting phase.
        /// </summary>
        private void StartHuntingPhase()
        {
            ChangeGameState(GameState.Hunting);
            Logger.LogWarning("Ghost has started hunting!");
        }

        /// <summary>
        /// Ends the hunting phase and returns to investigation.
        /// </summary>
        private void EndHuntingPhase()
        {
            ChangeGameState(GameState.Investigation);
            Logger.LogInfo("Hunt ended, returning to investigation");
        }

        /// <summary>
        /// Triggers game over with a reason.
        /// </summary>
        private void TriggerGameOver(string reason)
        {
            Logger.LogWarning($"Game Over: {reason}");
            ChangeGameState(GameState.GameOver);
        }

        /// <summary>
        /// Triggers victory condition.
        /// </summary>
        private void TriggerVictory()
        {
            Logger.LogInfo($"Victory! Ghost identified as: {_currentGhostType}");
            ChangeGameState(GameState.Victory);
        }

        /// <summary>
        /// Handles game over state.
        /// </summary>
        private void HandleGameOver()
        {
            OnGameOver?.Invoke();
            // Show game over UI, statistics, etc.
        }

        /// <summary>
        /// Handles victory state.
        /// </summary>
        private void HandleVictory()
        {
            OnVictory?.Invoke();
            // Show victory UI, statistics, rewards, etc.
        }

        /// <summary>
        /// Starts a new game.
        /// </summary>
        public void StartNewGame()
        {
            InitializeGame();
            ChangeGameState(GameState.Setup);
        }

        /// <summary>
        /// Pauses the game.
        /// </summary>
        public void PauseGame()
        {
            _isPaused = true;
            Time.timeScale = 0f;
            Logger.LogInfo("Game paused");
        }

        /// <summary>
        /// Resumes the game.
        /// </summary>
        public void ResumeGame()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            Logger.LogInfo("Game resumed");
        }

        /// <summary>
        /// Restarts the current level.
        /// </summary>
        public void RestartLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Returns to main menu.
        /// </summary>
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0); // Assuming main menu is scene 0
        }

        #region Public Getters

        public GameState CurrentState => _currentState;
        public float CurrentSanity => _currentSanity;
        public float SanityPercentage => _currentSanity / _startingSanity;
        public GhostAI ActiveGhost => _activeGhost;
        public GhostType CurrentGhostType => _currentGhostType;
        public int EvidenceCount => _collectedEvidence.Count;
        public bool IsPaused => _isPaused;
        public float GameTime => _gameTime;

        #endregion
    }
}
