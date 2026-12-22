using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.World
{
    [CreateAssetMenu(fileName = "InteractableData", menuName = "The Quiet Curator/Interactable Data")]
    public sealed class InteractableDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string interactionId;
        public string displayName = "Object";
        public string promptVerb = "Inspect";

        [Header("Behavior")]
        public bool oneShot = false;
        public int priority = 0;
        public float maxDistance = 2.5f;
        public float minDependencyForCuratedVariant = 0f;
        public BehaviorProfileType requiredProfile = BehaviorProfileType.Undetermined;

        [Header("Raw Reality")]
        [TextArea(2, 5)] public string rawInspectionText;
        public AudioClip rawAudioClip;

        [Header("AI-Curated")]
        [TextArea(2, 5)] public string curatedInspectionText;
        public AudioClip curatedAudioClip;

        [Header("AI Advice Offer (Optional)")]
        public string adviceId;
        [TextArea(1, 3)] public string advicePrompt;
    }
}
