using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using BhootScope.Utils;

namespace BhootScope.Player
{
    /// <summary>
    /// Main VR player controller handling movement, rotation, and VR interactions.
    /// Supports multiple locomotion types for comfort and accessibility.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class VRPlayerController : MonoBehaviour
    {
        [Header("VR Components")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private Transform _leftHandController;
        [SerializeField] private Transform _rightHandController;

        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 2f;
        [SerializeField] private float _rotationSpeed = 45f;
        [SerializeField] private bool _enableSmoothLocomotion = true;
        [SerializeField] private bool _enableSnapTurn = true;
        [SerializeField] private float _snapTurnAngle = 45f;

        [Header("Comfort Settings")]
        [SerializeField] private bool _enableVignette = true;
        [SerializeField] private float _vignetteIntensity = 0.5f;
        [SerializeField] private float _maxGroundAngle = 45f;

        [Header("Physics Settings")]
        [SerializeField] private float _gravity = -9.81f;
        [SerializeField] private LayerMask _groundLayer;

        private CharacterController _characterController;
        private InputDevice _leftHandDevice;
        private InputDevice _rightHandDevice;
        private Vector3 _velocity;
        private bool _isGrounded;
        private float _lastSnapTurnTime;
        private const float SNAP_TURN_COOLDOWN = 0.3f;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();

            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }

            ValidateSetup();
        }

        private void Start()
        {
            InitializeVRDevices();
            Logger.LogInfo("VR Player Controller initialized");
        }

        private void Update()
        {
            CheckDevices();
            HandleMovement();
            HandleRotation();
            ApplyGravity();
        }

        /// <summary>
        /// Validates the controller setup and logs warnings for missing components.
        /// </summary>
        private void ValidateSetup()
        {
            if (_mainCamera == null)
            {
                Logger.LogWarning("Main camera not assigned to VR Player Controller");
            }

            if (_leftHandController == null)
            {
                Logger.LogWarning("Left hand controller not assigned");
            }

            if (_rightHandController == null)
            {
                Logger.LogWarning("Right hand controller not assigned");
            }
        }

        /// <summary>
        /// Initializes VR input devices for both hands.
        /// </summary>
        private void InitializeVRDevices()
        {
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller,
                out var leftDevices
            );
            if (leftDevices.Count > 0)
            {
                _leftHandDevice = leftDevices[0];
                Logger.LogDebug($"Left hand device connected: {_leftHandDevice.name}");
            }

            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller,
                out var rightDevices
            );
            if (rightDevices.Count > 0)
            {
                _rightHandDevice = rightDevices[0];
                Logger.LogDebug($"Right hand device connected: {_rightHandDevice.name}");
            }
        }

        /// <summary>
        /// Checks if VR devices are still connected and attempts reconnection if needed.
        /// </summary>
        private void CheckDevices()
        {
            if (!_leftHandDevice.isValid || !_rightHandDevice.isValid)
            {
                InitializeVRDevices();
            }
        }

        /// <summary>
        /// Handles player movement based on VR controller input.
        /// </summary>
        private void HandleMovement()
        {
            if (!_enableSmoothLocomotion)
                return;

            // Get joystick input from left hand controller
            Vector2 inputAxis = Vector2.zero;
            if (_leftHandDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 leftJoystick))
            {
                inputAxis = leftJoystick;
            }

            if (inputAxis.magnitude > 0.1f)
            {
                // Calculate movement direction relative to camera forward
                Vector3 cameraForward = _mainCamera.transform.forward;
                Vector3 cameraRight = _mainCamera.transform.right;

                // Flatten to horizontal plane
                cameraForward.y = 0;
                cameraRight.y = 0;
                cameraForward.Normalize();
                cameraRight.Normalize();

                // Calculate move direction
                Vector3 moveDirection = (cameraForward * inputAxis.y + cameraRight * inputAxis.x);
                moveDirection = ValidateMovementDirection(moveDirection);

                // Move the character controller
                _characterController.Move(moveDirection * _moveSpeed * Time.deltaTime);
            }
        }

        /// <summary>
        /// Validates the movement direction against ground angle.
        /// </summary>
        private Vector3 ValidateMovementDirection(Vector3 direction)
        {
            // Cast ray downward to check ground angle
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 2f, _groundLayer))
            {
                float angle = Vector3.Angle(hit.normal, Vector3.up);
                if (angle > _maxGroundAngle)
                {
                    // Project movement onto slope
                    return Vector3.ProjectOnPlane(direction, hit.normal).normalized;
                }
            }

            return direction;
        }

        /// <summary>
        /// Handles player rotation using snap turn or smooth turn.
        /// </summary>
        private void HandleRotation()
        {
            // Get joystick input from right hand controller
            if (_rightHandDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 rightJoystick))
            {
                if (_enableSnapTurn)
                {
                    HandleSnapTurn(rightJoystick.x);
                }
                else
                {
                    HandleSmoothTurn(rightJoystick.x);
                }
            }
        }

        /// <summary>
        /// Handles snap turning for comfort.
        /// </summary>
        private void HandleSnapTurn(float input)
        {
            if (Mathf.Abs(input) > 0.75f && Time.time - _lastSnapTurnTime > SNAP_TURN_COOLDOWN)
            {
                float angle = input > 0 ? _snapTurnAngle : -_snapTurnAngle;
                transform.Rotate(0, angle, 0);
                _lastSnapTurnTime = Time.time;

                Logger.LogDebug($"Snap turn: {angle} degrees");
            }
        }

        /// <summary>
        /// Handles smooth continuous turning.
        /// </summary>
        private void HandleSmoothTurn(float input)
        {
            if (Mathf.Abs(input) > 0.1f)
            {
                float rotation = input * _rotationSpeed * Time.deltaTime;
                transform.Rotate(0, rotation, 0);
            }
        }

        /// <summary>
        /// Applies gravity to the player.
        /// </summary>
        private void ApplyGravity()
        {
            // Check if grounded
            _isGrounded = _characterController.isGrounded;

            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; // Keep player grounded
            }

            // Apply gravity
            _velocity.y += _gravity * Time.deltaTime;
            _characterController.Move(_velocity * Time.deltaTime);
        }

        /// <summary>
        /// Teleports the player to a specific position.
        /// </summary>
        public void TeleportTo(Vector3 position)
        {
            _characterController.enabled = false;
            transform.position = position;
            _characterController.enabled = true;

            Logger.LogDebug($"Player teleported to {position}");
        }

        /// <summary>
        /// Sets the movement speed.
        /// </summary>
        public void SetMoveSpeed(float speed)
        {
            _moveSpeed = Mathf.Max(0, speed);
            Logger.LogDebug($"Move speed set to {_moveSpeed}");
        }

        /// <summary>
        /// Toggles smooth locomotion on or off.
        /// </summary>
        public void ToggleSmoothLocomotion(bool enabled)
        {
            _enableSmoothLocomotion = enabled;
            Logger.LogInfo($"Smooth locomotion: {(_enableSmoothLocomotion ? "enabled" : "disabled")}");
        }

        /// <summary>
        /// Toggles snap turn on or off.
        /// </summary>
        public void ToggleSnapTurn(bool enabled)
        {
            _enableSnapTurn = enabled;
            Logger.LogInfo($"Snap turn: {(_enableSnapTurn ? "enabled" : "disabled")}");
        }

        /// <summary>
        /// Gets whether the player is currently grounded.
        /// </summary>
        public bool IsGrounded => _isGrounded;

        /// <summary>
        /// Gets the player's current velocity.
        /// </summary>
        public Vector3 Velocity => _characterController.velocity;

        /// <summary>
        /// Gets the main camera transform.
        /// </summary>
        public Transform CameraTransform => _mainCamera != null ? _mainCamera.transform : null;

        private void OnDrawGizmos()
        {
            // Draw movement direction for debugging
            if (Application.isPlaying && _characterController != null)
            {
                Gizmos.color = _isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(transform.position, 0.2f);
            }
        }
    }
}
