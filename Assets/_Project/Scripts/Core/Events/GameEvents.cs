using System;
using TheQuietCurator.Core.State;

namespace TheQuietCurator.Core.Events
{
    /// <summary>
    /// Typed gameplay event bus for cross-system communication.
    /// Avoids generic dictionaries and per-frame allocations.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<float> PerceptionBlendChanged;
        public static event Action<PerceptionMode> PerceptionTargetChanged;
        public static event Action<string, double> InteractionStarted;
        public static event Action<string, double> InteractionCompleted;
        public static event Action<string, float> AttentionTargetObserved;
        public static event Action<string, int> InspectionRepeated;
        public static event Action<string> AIAdviceAccepted;
        public static event Action<string, bool> NarrativeFlagChanged;
        public static event Action<string, string> DialogueEntryMutated;
        public static event Action<int> SaveCommitted;
        public static event Action<NarrativeState, NarrativeState> NarrativeStateChanged;
        public static event Action<EndingChoice> EndingSelected;

        public static void RaisePerceptionBlendChanged(float value) => PerceptionBlendChanged?.Invoke(value);
        public static void RaisePerceptionTargetChanged(PerceptionMode mode) => PerceptionTargetChanged?.Invoke(mode);
        public static void RaiseInteractionStarted(string interactionId, double time) => InteractionStarted?.Invoke(interactionId, time);
        public static void RaiseInteractionCompleted(string interactionId, double hesitationSeconds) => InteractionCompleted?.Invoke(interactionId, hesitationSeconds);
        public static void RaiseAttentionTargetObserved(string targetId, float dwellSeconds) => AttentionTargetObserved?.Invoke(targetId, dwellSeconds);
        public static void RaiseInspectionRepeated(string targetId, int count) => InspectionRepeated?.Invoke(targetId, count);
        public static void RaiseAIAdviceAccepted(string adviceId) => AIAdviceAccepted?.Invoke(adviceId);
        public static void RaiseNarrativeFlagChanged(string flagId, bool value) => NarrativeFlagChanged?.Invoke(flagId, value);
        public static void RaiseDialogueEntryMutated(string entryId, string mutationId) => DialogueEntryMutated?.Invoke(entryId, mutationId);
        public static void RaiseSaveCommitted(int schemaVersion) => SaveCommitted?.Invoke(schemaVersion);
        public static void RaiseNarrativeStateChanged(NarrativeState previous, NarrativeState next) => NarrativeStateChanged?.Invoke(previous, next);
        public static void RaiseEndingSelected(EndingChoice choice) => EndingSelected?.Invoke(choice);
    }
}
