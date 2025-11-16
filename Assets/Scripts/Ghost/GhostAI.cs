using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using BhootScope.Utils;
using BhootScope.Player;

namespace BhootScope.Ghost
{
    /// <summary>
    /// Ghost AI states for behavior state machine.
    /// </summary>
    public enum GhostState
    {
        Idle,
        Wandering,
        Investigating,
        Hunting,
        Fleeing,
        Manifesting
    }

    /// <summary>
    /// Main AI controller for ghost entities with state machine behavior.
    /// Handles navigation, player detection, and ghost-specific behaviors.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class GhostAI : MonoBehaviour
    {
        [Header("Ghost Configuration")]
        [SerializeField] private GhostType _ghostType = GhostType.Spirit;
        [SerializeField] private Transform _playerTransform;

        [Header("Detection Settings")]
        [SerializeField] private LayerMask _playerLayer;
        [SerializeField] private LayerMask _obstacleLayer;
        [SerializeField] private float _lineOfSightCheckInterval = 0.5f;

        [Header("Wandering Behavior")]
        [SerializeField] private float _wanderRadius = 20f;
        [SerializeField] private float _wanderWaitTime = 5f;

        [Header("Hunting Behavior")]
        [SerializeField] private float _huntingSpeed Multiplier = 1.5f;
        [SerializeField] private float _losePlayerTime = 10f;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _manifestSound;
        [SerializeField] private AudioClip _huntingSound;

        private NavMeshAgent _navAgent;
        private GhostState _currentState = GhostState.Idle;
        private GhostTypeData _ghostData;
        private float _stateTimer;
        private Vector3 _lastKnownPlayerPosition;
        private bool _hasLineOfSight;
        private Coroutine _stateCoroutine;

        // Player sanity tracking (for hunting trigger)
        private float _playerSanity = 1f;

        private void Awake()
        {
            _navAgent = GetComponent<NavMeshAgent>();
            _ghostData = GhostTypeData.GetDefaultData(_ghostType);

            if (_audioSource == null)
            {
                _audioSource = gameObject.GetOrAddComponent<AudioSource>();
            }

            ValidateSetup();
        }

        private void Start()
        {
            InitializeGhost();
            ChangeState(GhostState.Idle);
        }

        private void Update()
        {
            _stateTimer += Time.deltaTime;
            UpdateCurrentState();
        }

        /// <summary>
        /// Validates the AI setup and logs warnings.
        /// </summary>
        private void ValidateSetup()
        {
            if (_playerTransform == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _playerTransform = player.transform;
                }
                else
                {
                    Logger.LogWarning("Ghost AI: Player transform not assigned and no Player tag found");
                }
            }
        }

        /// <summary>
        /// Initializes ghost properties based on type.
        /// </summary>
        private void InitializeGhost()
        {
            _navAgent.speed = _ghostData.MovementSpeed;
            gameObject.name = $"{_ghostData.DisplayName}_Ghost";

            Logger.LogInfo($"Ghost AI initialized: {_ghostData.DisplayName}");
        }

        /// <summary>
        /// Changes the ghost's current state.
        /// </summary>
        private void ChangeState(GhostState newState)
        {
            // Exit current state
            ExitState(_currentState);

            // Change state
            GhostState previousState = _currentState;
            _currentState = newState;
            _stateTimer = 0f;

            // Enter new state
            EnterState(newState);

            Logger.LogDebug($"Ghost state changed: {previousState} -> {newState}");
        }

        /// <summary>
        /// Handles state entry logic.
        /// </summary>
        private void EnterState(GhostState state)
        {
            // Stop any running state coroutine
            if (_stateCoroutine != null)
            {
                StopCoroutine(_stateCoroutine);
            }

            switch (state)
            {
                case GhostState.Idle:
                    _navAgent.isStopped = true;
                    break;

                case GhostState.Wandering:
                    _stateCoroutine = StartCoroutine(WanderBehavior());
                    break;

                case GhostState.Investigating:
                    InvestigateLastKnownPosition();
                    break;

                case GhostState.Hunting:
                    EnterHuntingMode();
                    break;

                case GhostState.Fleeing:
                    FleeFromPlayer();
                    break;

                case GhostState.Manifesting:
                    _stateCoroutine = StartCoroutine(ManifestBehavior());
                    break;
            }
        }

        /// <summary>
        /// Handles state exit logic.
        /// </summary>
        private void ExitState(GhostState state)
        {
            switch (state)
            {
                case GhostState.Hunting:
                    ExitHuntingMode();
                    break;
            }
        }

        /// <summary>
        /// Updates the current state logic.
        /// </summary>
        private void UpdateCurrentState()
        {
            // Check line of sight periodically
            if (_stateTimer % _lineOfSightCheckInterval < Time.deltaTime)
            {
                CheckLineOfSight();
            }

            // State-specific updates
            switch (_currentState)
            {
                case GhostState.Idle:
                    UpdateIdleState();
                    break;

                case GhostState.Wandering:
                    UpdateWanderingState();
                    break;

                case GhostState.Investigating:
                    UpdateInvestigatingState();
                    break;

                case GhostState.Hunting:
                    UpdateHuntingState();
                    break;

                case GhostState.Fleeing:
                    UpdateFleeingState();
                    break;
            }
        }

        #region State Updates

        private void UpdateIdleState()
        {
            if (_stateTimer > Random.Range(3f, 8f))
            {
                ChangeState(GhostState.Wandering);
            }

            CheckForPlayerDetection();
        }

        private void UpdateWanderingState()
        {
            CheckForPlayerDetection();
        }

        private void UpdateInvestigatingState()
        {
            if (Vector3.Distance(transform.position, _lastKnownPlayerPosition) < 2f)
            {
                if (_hasLineOfSight)
                {
                    TriggerHunt();
                }
                else
                {
                    ChangeState(GhostState.Wandering);
                }
            }

            CheckForPlayerDetection();
        }

        private void UpdateHuntingState()
        {
            if (_playerTransform == null)
            {
                ChangeState(GhostState.Wandering);
                return;
            }

            // Update destination to player's current position
            if (_hasLineOfSight)
            {
                _lastKnownPlayerPosition = _playerTransform.position;
                _navAgent.SetDestination(_lastKnownPlayerPosition);
            }
            else if (_stateTimer > _losePlayerTime)
            {
                // Lost the player
                ChangeState(GhostState.Investigating);
            }

            // Check if caught player
            if (Vector3.Distance(transform.position, _playerTransform.position) < 2f)
            {
                OnCatchPlayer();
            }
        }

        private void UpdateFleeingState()
        {
            if (_stateTimer > 10f || !_hasLineOfSight)
            {
                ChangeState(GhostState.Wandering);
            }
        }

        #endregion

        #region State Behaviors

        private IEnumerator WanderBehavior()
        {
            while (_currentState == GhostState.Wandering)
            {
                Vector3 randomPoint = GetRandomWanderPoint();
                _navAgent.SetDestination(randomPoint);
                _navAgent.isStopped = false;

                // Wait until reaching destination or timeout
                float timeout = 30f;
                while (_navAgent.pathPending || _navAgent.remainingDistance > 0.5f)
                {
                    timeout -= Time.deltaTime;
                    if (timeout <= 0)
                        break;

                    yield return null;
                }

                // Wait at destination
                yield return new WaitForSeconds(_wanderWaitTime);
            }
        }

        private IEnumerator ManifestBehavior()
        {
            Logger.LogInfo($"{_ghostData.DisplayName} is manifesting");

            if (_manifestSound != null)
            {
                _audioSource.PlayOneShot(_manifestSound);
            }

            // Visual manifestation effects would go here
            yield return new WaitForSeconds(3f);

            ChangeState(GhostState.Wandering);
        }

        #endregion

        #region Helper Methods

        private void CheckLineOfSight()
        {
            if (_playerTransform == null)
            {
                _hasLineOfSight = false;
                return;
            }

            float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);

            if (distanceToPlayer <= _ghostData.DetectionRange)
            {
                Vector3 directionToPlayer = (_playerTransform.position - transform.position).normalized;

                if (Physics.Raycast(transform.position, directionToPlayer, out RaycastHit hit, distanceToPlayer, _obstacleLayer | _playerLayer))
                {
                    _hasLineOfSight = hit.transform == _playerTransform;
                }
                else
                {
                    _hasLineOfSight = false;
                }
            }
            else
            {
                _hasLineOfSight = false;
            }
        }

        private void CheckForPlayerDetection()
        {
            if (_hasLineOfSight && _currentState != GhostState.Hunting)
            {
                _lastKnownPlayerPosition = _playerTransform.position;

                // Decide action based on ghost type and aggression
                if (_playerSanity <= _ghostData.HuntingThreshold && Random.value < _ghostData.AggressionLevel)
                {
                    TriggerHunt();
                }
                else
                {
                    ChangeState(GhostState.Investigating);
                }
            }
        }

        private void TriggerHunt()
        {
            if (_currentState != GhostState.Hunting)
            {
                ChangeState(GhostState.Hunting);
            }
        }

        private void EnterHuntingMode()
        {
            _navAgent.speed = _ghostData.MovementSpeed * _huntingSpeedMultiplier;
            _navAgent.isStopped = false;

            if (_huntingSound != null)
            {
                _audioSource.clip = _huntingSound;
                _audioSource.loop = true;
                _audioSource.Play();
            }

            Logger.LogWarning($"{_ghostData.DisplayName} has started hunting!");
        }

        private void ExitHuntingMode()
        {
            _navAgent.speed = _ghostData.MovementSpeed;

            if (_audioSource.isPlaying)
            {
                _audioSource.Stop();
                _audioSource.loop = false;
            }
        }

        private void InvestigateLastKnownPosition()
        {
            _navAgent.SetDestination(_lastKnownPlayerPosition);
            _navAgent.isStopped = false;
        }

        private void FleeFromPlayer()
        {
            if (_playerTransform == null)
                return;

            Vector3 fleeDirection = (transform.position - _playerTransform.position).normalized;
            Vector3 fleePosition = transform.position + fleeDirection * 10f;

            if (NavMesh.SamplePosition(fleePosition, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                _navAgent.SetDestination(hit.position);
                _navAgent.isStopped = false;
            }
        }

        private Vector3 GetRandomWanderPoint()
        {
            Vector3 randomDirection = Random.insideUnitSphere * _wanderRadius;
            randomDirection += transform.position;

            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, _wanderRadius, NavMesh.AllAreas))
            {
                return hit.position;
            }

            return transform.position;
        }

        private void OnCatchPlayer()
        {
            Logger.LogWarning($"Player caught by {_ghostData.DisplayName}!");
            // Trigger game over or damage player
            ChangeState(GhostState.Idle);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Sets the player's current sanity level (0-1).
        /// </summary>
        public void SetPlayerSanity(float sanity)
        {
            _playerSanity = Mathf.Clamp01(sanity);
        }

        /// <summary>
        /// Gets the ghost's current state.
        /// </summary>
        public GhostState CurrentState => _currentState;

        /// <summary>
        /// Gets the ghost type data.
        /// </summary>
        public GhostTypeData GhostData => _ghostData;

        /// <summary>
        /// Forces the ghost to enter a specific state.
        /// </summary>
        public void ForceState(GhostState state)
        {
            ChangeState(state);
        }

        #endregion

        private void OnDrawGizmosSelected()
        {
            if (_ghostData != null)
            {
                // Draw detection range
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, _ghostData.DetectionRange);

                // Draw wander radius
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, _wanderRadius);

                // Draw line of sight
                if (_hasLineOfSight && _playerTransform != null)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawLine(transform.position, _playerTransform.position);
                }
            }
        }
    }
}
