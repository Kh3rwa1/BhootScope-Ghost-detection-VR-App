using UnityEngine;
using BhootScope.Utils;
using BhootScope.Ghost;

namespace BhootScope.Detection
{
    /// <summary>
    /// Base class for all ghost detection equipment.
    /// Provides common functionality for scanning and detecting paranormal activity.
    /// </summary>
    public abstract class DetectionDevice : MonoBehaviour
    {
        [Header("Device Settings")]
        [SerializeField] protected string _deviceName = "Detection Device";
        [SerializeField] protected float _detectionRange = 10f;
        [SerializeField] protected float _scanInterval = 1f;
        [SerializeField] protected LayerMask _ghostLayer;
        [SerializeField] protected bool _requiresLineOfSight = true;

        [Header("Power Settings")]
        [SerializeField] protected bool _requiresPower = true;
        [SerializeField] protected float _batteryLife = 300f; // seconds
        [SerializeField] protected float _batteryDrainRate = 1f;

        [Header("Audio Feedback")]
        [SerializeField] protected AudioSource _audioSource;
        [SerializeField] protected AudioClip _detectionSound;
        [SerializeField] protected AudioClip _activationSound;

        protected bool _isActive;
        protected bool _hasDetection;
        protected float _currentBattery;
        protected float _lastScanTime;
        protected GhostAI _detectedGhost;

        /// <summary>
        /// Gets whether the device currently has a detection.
        /// </summary>
        public bool HasDetection => _hasDetection;

        /// <summary>
        /// Gets whether the device is currently active.
        /// </summary>
        public bool IsActive => _isActive;

        /// <summary>
        /// Gets the current battery percentage (0-1).
        /// </summary>
        public float BatteryPercentage => _requiresPower ? _currentBattery / _batteryLife : 1f;

        /// <summary>
        /// Gets the detected ghost, if any.
        /// </summary>
        public GhostAI DetectedGhost => _detectedGhost;

        protected virtual void Awake()
        {
            _currentBattery = _batteryLife;

            if (_audioSource == null)
            {
                _audioSource = gameObject.GetOrAddComponent<AudioSource>();
            }

            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1f; // Full 3D audio
        }

        protected virtual void Update()
        {
            if (!_isActive)
                return;

            // Drain battery
            if (_requiresPower)
            {
                _currentBattery -= _batteryDrainRate * Time.deltaTime;

                if (_currentBattery <= 0)
                {
                    _currentBattery = 0;
                    Deactivate();
                    OnBatteryDepleted();
                    return;
                }
            }

            // Periodic scanning
            if (Time.time - _lastScanTime >= _scanInterval)
            {
                PerformScan();
                _lastScanTime = Time.time;
            }
        }

        /// <summary>
        /// Activates the detection device.
        /// </summary>
        public virtual void Activate()
        {
            if (_requiresPower && _currentBattery <= 0)
            {
                Logger.LogWarning($"{_deviceName}: Cannot activate, battery depleted");
                return;
            }

            _isActive = true;
            OnActivate();

            if (_activationSound != null)
            {
                _audioSource.PlayOneShot(_activationSound);
            }

            Logger.LogInfo($"{_deviceName} activated");
        }

        /// <summary>
        /// Deactivates the detection device.
        /// </summary>
        public virtual void Deactivate()
        {
            _isActive = false;
            _hasDetection = false;
            _detectedGhost = null;
            OnDeactivate();

            Logger.LogInfo($"{_deviceName} deactivated");
        }

        /// <summary>
        /// Toggles the device on/off.
        /// </summary>
        public void Toggle()
        {
            if (_isActive)
            {
                Deactivate();
            }
            else
            {
                Activate();
            }
        }

        /// <summary>
        /// Performs a detection scan for ghosts in range.
        /// </summary>
        protected virtual void PerformScan()
        {
            _hasDetection = false;
            _detectedGhost = null;

            // Find all ghosts in range
            Collider[] colliders = Physics.OverlapSphere(transform.position, _detectionRange, _ghostLayer);

            foreach (var collider in colliders)
            {
                GhostAI ghost = collider.GetComponent<GhostAI>();
                if (ghost != null)
                {
                    // Check line of sight if required
                    if (_requiresLineOfSight)
                    {
                        if (HasLineOfSightToGhost(ghost.transform))
                        {
                            OnGhostDetected(ghost);
                            return;
                        }
                    }
                    else
                    {
                        OnGhostDetected(ghost);
                        return;
                    }
                }
            }

            OnNoDetection();
        }

        /// <summary>
        /// Checks if there's a clear line of sight to the ghost.
        /// </summary>
        protected bool HasLineOfSightToGhost(Transform ghostTransform)
        {
            Vector3 directionToGhost = (ghostTransform.position - transform.position).normalized;
            float distanceToGhost = Vector3.Distance(transform.position, ghostTransform.position);

            if (Physics.Raycast(transform.position, directionToGhost, out RaycastHit hit, distanceToGhost))
            {
                return hit.transform == ghostTransform;
            }

            return false;
        }

        /// <summary>
        /// Called when a ghost is detected.
        /// </summary>
        protected virtual void OnGhostDetected(GhostAI ghost)
        {
            _hasDetection = true;
            _detectedGhost = ghost;

            if (_detectionSound != null && !_audioSource.isPlaying)
            {
                _audioSource.PlayOneShot(_detectionSound);
            }

            Logger.LogDebug($"{_deviceName} detected {ghost.GhostData.DisplayName}");
        }

        /// <summary>
        /// Called when no ghost is detected during scan.
        /// </summary>
        protected virtual void OnNoDetection()
        {
            _hasDetection = false;
            _detectedGhost = null;
        }

        /// <summary>
        /// Called when the device is activated. Override for custom behavior.
        /// </summary>
        protected virtual void OnActivate() { }

        /// <summary>
        /// Called when the device is deactivated. Override for custom behavior.
        /// </summary>
        protected virtual void OnDeactivate() { }

        /// <summary>
        /// Called when battery is depleted.
        /// </summary>
        protected virtual void OnBatteryDepleted()
        {
            Logger.LogWarning($"{_deviceName} battery depleted");
        }

        /// <summary>
        /// Recharges the device battery.
        /// </summary>
        /// <param name="amount">Amount to recharge (0-1 for percentage, >1 for seconds)</param>
        public void RechargeBattery(float amount)
        {
            if (!_requiresPower)
                return;

            if (amount <= 1f)
            {
                // Percentage-based recharge
                _currentBattery = Mathf.Min(_batteryLife, _currentBattery + (_batteryLife * amount));
            }
            else
            {
                // Time-based recharge
                _currentBattery = Mathf.Min(_batteryLife, _currentBattery + amount);
            }

            Logger.LogInfo($"{_deviceName} recharged to {BatteryPercentage:P0}");
        }

        /// <summary>
        /// Fully recharges the battery.
        /// </summary>
        public void FullyRecharge()
        {
            _currentBattery = _batteryLife;
            Logger.LogInfo($"{_deviceName} fully recharged");
        }

        protected virtual void OnDrawGizmosSelected()
        {
            // Draw detection range
            Gizmos.color = _hasDetection ? Color.red : Color.green;
            Gizmos.DrawWireSphere(transform.position, _detectionRange);

            // Draw line to detected ghost
            if (_hasDetection && _detectedGhost != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, _detectedGhost.transform.position);
            }
        }
    }
}
