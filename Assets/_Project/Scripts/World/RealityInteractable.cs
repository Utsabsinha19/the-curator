using System;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using UnityEngine;

namespace TheQuietCurator.World
{
    /// <summary>
    /// Returns deterministic inspection/interaction responses based on perception state and narrative context.
    /// Fires a single completion event per interaction. Must not own save-file I/O.
    /// </summary>
    public sealed class RealityInteractable : MonoBehaviour
    {
        [SerializeField] private InteractableDataSO data;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private AudioSource audioSource;

        private bool _hasInteracted;
        private int _inspectionCount;

        public string InteractionId => data != null ? data.interactionId : string.Empty;
        public string PromptLabel => data != null ? $"{data.promptVerb} {data.displayName}" : "Inspect";
        public int Priority => data != null ? data.priority : 0;
        public bool IsActivelyInUse { get; private set; }

        public event Action<string, string, AudioClip> InspectionPresented;

        public bool CanInteract(float distance)
        {
            if (data == null)
            {
                return false;
            }

            if (data.oneShot && _hasInteracted)
            {
                return false;
            }

            return distance <= data.maxDistance;
        }

        public void Interact(double hesitationSeconds, float currentDependency = 0f)
        {
            if (data == null || (data.oneShot && _hasInteracted))
            {
                return;
            }

            IsActivelyInUse = true;
            _hasInteracted = true;
            _inspectionCount++;

            PerceptionMode mode = perceptionManager != null
                ? perceptionManager.TargetMode
                : PerceptionMode.RawReality;

            bool useCurated = mode == PerceptionMode.AICurated &&
                              currentDependency >= data.minDependencyForCuratedVariant;

            string text = useCurated && !string.IsNullOrEmpty(data.curatedInspectionText)
                ? data.curatedInspectionText
                : data.rawInspectionText;

            AudioClip clip = useCurated && data.curatedAudioClip != null
                ? data.curatedAudioClip
                : data.rawAudioClip;

            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }

            InspectionPresented?.Invoke(data.interactionId, text, clip);

            if (_inspectionCount > 1)
            {
                GameEvents.RaiseInspectionRepeated(data.interactionId, _inspectionCount);
            }

            GameEvents.RaiseInteractionCompleted(data.interactionId, hesitationSeconds);
            IsActivelyInUse = false;
        }
    }
}
