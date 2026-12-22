using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.AI
{
    public enum DialogueIntent
    {
        Reassure = 0,
        Clarify = 1,
        OfferAssistance = 2,
        RedirectAttention = 3,
        AcknowledgeDiscrepancy = 4,
        DeferDecision = 5,
        PreserveAmbiguity = 6
    }

    /// <summary>
    /// Authored dialogue line asset with stable ID and localization key (CONTENT_PIPELINE.md Section 6).
    /// </summary>
    [CreateAssetMenu(fileName = "DialogueLine", menuName = "The Quiet Curator/Dialogue Line")]
    public sealed class DialogueLineDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string lineId;
        public string speaker = "Curator";
        public string localizationKey;

        [Header("Content")]
        [TextArea(2, 4)] public string fallbackText;
        public AudioClip audioClip;
        public string subtitleMetadata;

        [Header("Eligibility")]
        public DialogueIntent intent = DialogueIntent.Clarify;
        public NarrativeState minimumState = NarrativeState.Arrival;
        public NarrativeState maximumState = NarrativeState.SliceComplete;
        public BehaviorProfileType requiredProfile = BehaviorProfileType.Undetermined;
        public float cooldownSeconds = 10f;
        public int priority = 0;
    }
}
