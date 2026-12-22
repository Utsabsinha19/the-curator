using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheQuietCurator.Player.Input
{
    /// <summary>
    /// Wraps the New Input System InputActionAsset and separates Player and UI action maps.
    /// Supports explicit, reversible input locking for authored transitions.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputActionMap _playerMap;
        private InputActionMap _uiMap;

        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _interactAction;
        private InputAction _togglePerceptionAction;
        private InputAction _pauseAction;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool IsGameplayLocked { get; private set; }

        public event Action InteractPressed;
        public event Action TogglePerceptionPressed;
        public event Action PausePressed;

        private void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogWarning("[PlayerInputReader] InputActionAsset is not assigned.", this);
                return;
            }

            _playerMap = inputActions.FindActionMap("Player", true);
            _uiMap = inputActions.FindActionMap("UI", false);

            _moveAction = _playerMap.FindAction("Move", true);
            _lookAction = _playerMap.FindAction("Look", true);
            _interactAction = _playerMap.FindAction("Interact", true);
            _togglePerceptionAction = _playerMap.FindAction("TogglePerception", true);
            _pauseAction = _playerMap.FindAction("Pause", true);
        }

        private void OnEnable()
        {
            if (_playerMap == null)
            {
                return;
            }

            _interactAction.performed += OnInteractPerformed;
            _togglePerceptionAction.performed += OnTogglePerceptionPerformed;
            _pauseAction.performed += OnPausePerformed;

            EnableGameplayMap();
        }

        private void OnDisable()
        {
            if (_playerMap == null)
            {
                return;
            }

            _interactAction.performed -= OnInteractPerformed;
            _togglePerceptionAction.performed -= OnTogglePerceptionPerformed;
            _pauseAction.performed -= OnPausePerformed;

            _playerMap.Disable();
            _uiMap?.Disable();
        }

        private void Update()
        {
            if (_playerMap == null || IsGameplayLocked || !_playerMap.enabled)
            {
                MoveInput = Vector2.zero;
                LookInput = Vector2.zero;
                return;
            }

            MoveInput = _moveAction.ReadValue<Vector2>();
            LookInput = _lookAction.ReadValue<Vector2>();
        }

        public void SetGameplayLock(bool locked)
        {
            IsGameplayLocked = locked;
            if (locked)
            {
                MoveInput = Vector2.zero;
                LookInput = Vector2.zero;
            }
        }

        public void EnableGameplayMap()
        {
            _uiMap?.Disable();
            _playerMap?.Enable();
        }

        public void EnableUIMap()
        {
            _playerMap?.Disable();
            _uiMap?.Enable();
        }

        private void OnInteractPerformed(InputAction.CallbackContext _)
        {
            if (!IsGameplayLocked)
            {
                InteractPressed?.Invoke();
            }
        }

        private void OnTogglePerceptionPerformed(InputAction.CallbackContext _)
        {
            if (!IsGameplayLocked)
            {
                TogglePerceptionPressed?.Invoke();
            }
        }

        private void OnPausePerformed(InputAction.CallbackContext _)
        {
            PausePressed?.Invoke();
        }
    }
}
