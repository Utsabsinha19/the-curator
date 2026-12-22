using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using TheQuietCurator.Player.Interaction;
using TheQuietCurator.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheQuietCurator.UI
{
    /// <summary>
    /// Minimalist UI Toolkit HUD controller.
    /// Displays perception state, interaction prompt, and compact AI message surface with accessibility support.
    /// </summary>
    public sealed class HUDController : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private PlayerInteractor playerInteractor;

        [Header("Accessibility")]
        [SerializeField] private bool highContrast = false;
        [SerializeField, Range(0.8f, 1.5f)] private float textScale = 1f;

        private VisualElement _root;
        private Label _perceptionIndicator;
        private Label _interactionPrompt;
        private Label _aiMessageSurface;

        private void OnEnable()
        {
            if (uiDocument != null)
            {
                _root = uiDocument.rootVisualElement;
                _perceptionIndicator = _root.Q<Label>("perception-indicator");
                _interactionPrompt = _root.Q<Label>("interaction-prompt");
                _aiMessageSurface = _root.Q<Label>("ai-message-surface");
                ApplyAccessibility();
            }

            if (perceptionManager != null)
            {
                perceptionManager.PerceptionModeChanged += HandlePerceptionChanged;
                HandlePerceptionChanged(perceptionManager.TargetMode);
            }

            if (playerInteractor != null)
            {
                playerInteractor.FocusChanged += HandleFocusChanged;
                HandleFocusChanged(playerInteractor.FocusedInteractable);
            }
        }

        private void OnDisable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.PerceptionModeChanged -= HandlePerceptionChanged;
            }

            if (playerInteractor != null)
            {
                playerInteractor.FocusChanged -= HandleFocusChanged;
            }
        }

        public void ShowAIMessage(string message)
        {
            if (_aiMessageSurface == null)
            {
                return;
            }

            _aiMessageSurface.text = message ?? string.Empty;
            _aiMessageSurface.style.display = string.IsNullOrEmpty(message)
                ? DisplayStyle.None
                : DisplayStyle.Flex;
        }

        public void SetAccessibility(bool enableHighContrast, float scale)
        {
            highContrast = enableHighContrast;
            textScale = Mathf.Clamp(scale, 0.8f, 1.5f);
            ApplyAccessibility();
        }

        private void ApplyAccessibility()
        {
            if (_root == null)
            {
                return;
            }

            if (highContrast)
            {
                _root.AddToClassList("high-contrast");
            }
            else
            {
                _root.RemoveFromClassList("high-contrast");
            }

            if (_interactionPrompt != null)
            {
                _interactionPrompt.style.fontSize = 16f * textScale;
            }

            if (_aiMessageSurface != null)
            {
                _aiMessageSurface.style.fontSize = 15f * textScale;
            }
        }

        private void HandlePerceptionChanged(PerceptionMode mode)
        {
            if (_perceptionIndicator == null)
            {
                return;
            }

            _perceptionIndicator.text = mode == PerceptionMode.AICurated
                ? "PERCEPTION: AI-CURATED"
                : "PERCEPTION: RAW REALITY";
        }

        private void HandleFocusChanged(RealityInteractable interactable)
        {
            if (_interactionPrompt == null)
            {
                return;
            }

            if (interactable == null)
            {
                _interactionPrompt.text = string.Empty;
                _interactionPrompt.style.display = DisplayStyle.None;
                return;
            }

            _interactionPrompt.text = $"[E] {interactable.PromptLabel}";
            _interactionPrompt.style.display = DisplayStyle.Flex;
        }
    }
}
