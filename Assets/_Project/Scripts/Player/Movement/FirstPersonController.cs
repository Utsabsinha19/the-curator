using TheQuietCurator.Perception;
using TheQuietCurator.Player.Input;
using UnityEngine;

namespace TheQuietCurator.Player.Movement
{
    /// <summary>
    /// Calm first-person apartment movement and look controller.
    /// Avoids forced camera snaps; supports sensitivity and invert-Y accessibility settings.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private Transform cameraPivot;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2.6f;
        [SerializeField] private float gravity = -15f;

        [Header("Look")]
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private bool invertY = false;
        [SerializeField] private float minPitch = -75f;
        [SerializeField] private float maxPitch = 75f;

        private CharacterController _characterController;
        private float _verticalVelocity;
        private float _pitch;

        public float LookSensitivity
        {
            get => lookSensitivity;
            set => lookSensitivity = Mathf.Clamp(value, 0.02f, 2f);
        }

        public bool InvertY
        {
            get => invertY;
            set => invertY = value;
        }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.TogglePerceptionPressed += HandleTogglePerception;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.TogglePerceptionPressed -= HandleTogglePerception;
            }
        }

        private void Start()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
#endif
        }

        private void Update()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Cursor.lockState != CursorLockMode.Locked && UnityEngine.InputSystem.Mouse.current != null &&
                UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
#endif
            if (inputReader == null)
            {
                return;
            }

            UpdateLook(inputReader.LookInput);
            UpdateMove(inputReader.MoveInput);
        }

        private void UpdateLook(Vector2 look)
        {
            if (cameraPivot == null)
            {
                return;
            }

            float yawDelta = look.x * lookSensitivity;
            float pitchSign = invertY ? 1f : -1f;
            float pitchDelta = look.y * lookSensitivity * pitchSign;

            transform.Rotate(Vector3.up, yawDelta);
            _pitch = Mathf.Clamp(_pitch + pitchDelta, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void UpdateMove(Vector2 move)
        {
            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y);
            if (horizontal.sqrMagnitude > 1f)
            {
                horizontal.Normalize();
            }

            if (_characterController.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 velocity = horizontal * walkSpeed;
            velocity.y = _verticalVelocity;
            _characterController.Move(velocity * Time.deltaTime);
        }

        private void HandleTogglePerception()
        {
            if (perceptionManager != null)
            {
                perceptionManager.RequestPlayerToggle();
            }
        }
    }
}
