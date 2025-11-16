using UnityEngine;
using UnityEngine.XR;
using BhootScope.Utils;

namespace BhootScope.Player
{
    /// <summary>
    /// Handles VR hand visualization and animations based on controller input.
    /// Supports both hand models and controller models with smooth transitions.
    /// </summary>
    public class HandPresence : MonoBehaviour
    {
        [Header("Hand Models")]
        [SerializeField] private GameObject _handModelPrefab;
        [SerializeField] private GameObject _controllerModelPrefab;
        [SerializeField] private InputDeviceCharacteristics _controllerCharacteristics;

        [Header("Animation")]
        [SerializeField] private Animator _handAnimator;
        [SerializeField] private bool _showController = false;

        [Header("Haptic Feedback")]
        [SerializeField] private float _hapticAmplitude = 0.5f;
        [SerializeField] private float _hapticDuration = 0.1f;

        private InputDevice _targetDevice;
        private GameObject _spawnedHandModel;
        private GameObject _spawnedControllerModel;

        // Animation parameter hashes for performance
        private readonly int _gripHash = Animator.StringToHash("Grip");
        private readonly int _triggerHash = Animator.StringToHash("Trigger");

        private void Start()
        {
            InitializeHand();
        }

        private void Update()
        {
            // Reconnect device if disconnected
            if (!_targetDevice.isValid)
            {
                TryInitializeDevice();
            }
            else
            {
                UpdateHandAnimation();
            }
        }

        /// <summary>
        /// Initializes the hand presence by spawning models and finding the device.
        /// </summary>
        private void InitializeHand()
        {
            TryInitializeDevice();
            SpawnHandModels();
        }

        /// <summary>
        /// Attempts to find and initialize the appropriate VR input device.
        /// </summary>
        private void TryInitializeDevice()
        {
            InputDevices.GetDevicesWithCharacteristics(_controllerCharacteristics, out var devices);

            if (devices.Count > 0)
            {
                _targetDevice = devices[0];
                Logger.LogDebug($"Hand presence device initialized: {_targetDevice.name}");
            }
        }

        /// <summary>
        /// Spawns hand and controller models.
        /// </summary>
        private void SpawnHandModels()
        {
            if (_handModelPrefab != null)
            {
                _spawnedHandModel = Instantiate(_handModelPrefab, transform);
                _handAnimator = _spawnedHandModel.GetComponent<Animator>();
            }

            if (_controllerModelPrefab != null)
            {
                _spawnedControllerModel = Instantiate(_controllerModelPrefab, transform);
            }

            UpdateModelVisibility();
        }

        /// <summary>
        /// Updates hand animation based on controller input.
        /// </summary>
        private void UpdateHandAnimation()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.grip, out float gripValue))
            {
                UpdateAnimatorParameter(_gripHash, gripValue);
            }

            if (_targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
            {
                UpdateAnimatorParameter(_triggerHash, triggerValue);
            }
        }

        /// <summary>
        /// Updates animator parameter if animator exists.
        /// </summary>
        private void UpdateAnimatorParameter(int hash, float value)
        {
            if (_handAnimator != null)
            {
                _handAnimator.SetFloat(hash, value);
            }
        }

        /// <summary>
        /// Updates the visibility of hand vs controller models.
        /// </summary>
        private void UpdateModelVisibility()
        {
            if (_spawnedHandModel != null)
            {
                _spawnedHandModel.SetActive(!_showController);
            }

            if (_spawnedControllerModel != null)
            {
                _spawnedControllerModel.SetActive(_showController);
            }
        }

        /// <summary>
        /// Toggles between hand and controller visualization.
        /// </summary>
        public void ToggleControllerModel(bool showController)
        {
            _showController = showController;
            UpdateModelVisibility();
            Logger.LogDebug($"Hand presence showing {(_showController ? "controller" : "hand")} model");
        }

        /// <summary>
        /// Triggers haptic feedback on this controller.
        /// </summary>
        /// <param name="amplitude">Vibration strength (0-1)</param>
        /// <param name="duration">Duration in seconds</param>
        public void TriggerHaptic(float amplitude = -1, float duration = -1)
        {
            if (!_targetDevice.isValid)
                return;

            float finalAmplitude = amplitude < 0 ? _hapticAmplitude : Mathf.Clamp01(amplitude);
            float finalDuration = duration < 0 ? _hapticDuration : duration;

            HapticCapabilities capabilities;
            if (_targetDevice.TryGetHapticCapabilities(out capabilities))
            {
                if (capabilities.supportsImpulse)
                {
                    _targetDevice.SendHapticImpulse(0, finalAmplitude, finalDuration);
                    Logger.LogDebug($"Haptic feedback triggered: amplitude={finalAmplitude}, duration={finalDuration}");
                }
            }
        }

        /// <summary>
        /// Gets the current grip button value (0-1).
        /// </summary>
        public float GetGripValue()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.grip, out float value))
            {
                return value;
            }
            return 0f;
        }

        /// <summary>
        /// Gets the current trigger button value (0-1).
        /// </summary>
        public float GetTriggerValue()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float value))
            {
                return value;
            }
            return 0f;
        }

        /// <summary>
        /// Gets whether the primary button is currently pressed.
        /// </summary>
        public bool GetPrimaryButtonPressed()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.primaryButton, out bool value))
            {
                return value;
            }
            return false;
        }

        /// <summary>
        /// Gets whether the secondary button is currently pressed.
        /// </summary>
        public bool GetSecondaryButtonPressed()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.secondaryButton, out bool value))
            {
                return value;
            }
            return false;
        }

        /// <summary>
        /// Gets the 2D axis value (joystick/touchpad).
        /// </summary>
        public Vector2 Get2DAxisValue()
        {
            if (_targetDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 value))
            {
                return value;
            }
            return Vector2.zero;
        }
    }
}
