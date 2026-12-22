using System;
using System.Collections.Generic;

namespace TheQuietCurator.Persistence
{
    [Serializable]
    public sealed class BehaviorSummaryDto
    {
        public int aiAdviceAccepted;
        public int unassistedInteractions;
        public int perceptionToggles;
    }

    [Serializable]
    public sealed class DecisionRecordDto
    {
        public string decisionId;
        public string selectedValue;
    }

    [Serializable]
    public sealed class NarrativeFlagDto
    {
        public string flagId;
        public bool value;
    }

    /// <summary>
    /// Versioned JSON DTO matching Section 13 of the PRD.
    /// </summary>
    [Serializable]
    public sealed class SaveDataDto
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public int playthroughCount = 1;
        public float dependencyScore = 0f;
        public string preferredPerception = "RawReality";
        public double averageHesitationSeconds = 0.0;
        public int hesitationSampleCount = 0;
        public List<DecisionRecordDto> decisions = new List<DecisionRecordDto>();
        public List<NarrativeFlagDto> narrativeFlags = new List<NarrativeFlagDto>();
        public BehaviorSummaryDto behaviorSummary = new BehaviorSummaryDto();
        public List<string> mutatedLogIds = new List<string>();
        public string lastSavedUtc = string.Empty;
    }
}
