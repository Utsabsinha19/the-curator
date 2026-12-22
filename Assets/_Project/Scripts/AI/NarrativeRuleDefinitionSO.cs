using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.AI
{
    /// <summary>
    /// Authored narrative intervention rule with cooldown and clue-safety gate (BRAIN_ARCHITECTURE.md Section 8).
    /// </summary>
    [CreateAssetMenu(fileName = "NarrativeRule", menuName = "The Quiet Curator/Narrative Rule")]
    public sealed class NarrativeRuleDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string ruleId;
        public int priority = 0;
        public float cooldownSeconds = 15f;

        [Header("Conditions")]
        public NarrativeState requiredState = NarrativeState.Arrival;
        [Range(0f, 100f)] public float minDependency = 0f;
        [Range(0f, 100f)] public float maxDependency = 100f;
        public BehaviorProfileType requiredProfile = BehaviorProfileType.Undetermined;
        public string requiredFlag;
        public string forbiddenFlag;

        [Header("Safety Gate")]
        public bool blocksCriticalClue = false;
        public string fallbackRouteFlag;

        [Header("Response")]
        public DialogueLineDefinitionSO responseLine;
    }
}
