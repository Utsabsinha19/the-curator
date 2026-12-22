using System;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Player.Input;
using TheQuietCurator.World;
using UnityEngine;

namespace TheQuietCurator.Player.Interaction
{
    /// <summary>
    /// Central focus ray interactor. Fires InteractionStarted / prompt updates and measures hesitation cleanly.
    /// Must not own AI personality logic.
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float maxRayDistance = 2.8f;
        [SerializeField] private LayerMask interactableMask = ~0;

        private RealityInteractable _focusedInteractable;
        private float _focusStartTime;
        private bool _hasFocused;

        public RealityInteractable FocusedInteractable => _focusedInteractable;

        public event Action<RealityInteractable> FocusChanged;

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.InteractPressed += HandleInteractPressed;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.InteractPressed -= HandleInteractPressed;
            }
        }

        private void Update()
        {
            UpdateFocus();
        }

        private void UpdateFocus()
        {
            if (playerCamera == null)
            {
                return;
            }

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            RealityInteractable next = null;

            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, interactableMask, QueryTriggerInteraction.Collide))
            {
                if (hit.collider.TryGetComponent(out RealityInteractable candidate) && candidate.CanInteract(hit.distance))
                {
                    next = candidate;
                }
            }

            if (next != _focusedInteractable)
            {
                _focusedInteractable = next;
                _hasFocused = _focusedInteractable != null;
                _focusStartTime = Time.time;
                FocusChanged?.Invoke(_focusedInteractable);
            }
        }

        private void HandleInteractPressed()
        {
            if (_focusedInteractable == null)
            {
                return;
            }

            double hesitation = _hasFocused ? Math.Max(0.0, Time.time - _focusStartTime) : 0.0;
            GameEvents.RaiseInteractionStarted(_focusedInteractable.InteractionId, Time.timeAsDouble);
            _focusedInteractable.Interact(hesitation);
            _focusStartTime = Time.time;
        }
    }
}
