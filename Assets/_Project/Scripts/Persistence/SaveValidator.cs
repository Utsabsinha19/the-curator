using System;
using System.Collections.Generic;
using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.Persistence
{
    public static class SaveValidator
    {
        public static SaveDataDto ValidateAndSanitize(SaveDataDto data)
        {
            if (data == null)
            {
                return CreateDefault();
            }

            if (data.schemaVersion < 1)
            {
                data.schemaVersion = 1;
            }

            data.playthroughCount = Math.Max(1, data.playthroughCount);
            data.dependencyScore = Mathf.Clamp(data.dependencyScore, 0f, 100f);

            if (!Enum.TryParse<PerceptionMode>(data.preferredPerception, out _))
            {
                data.preferredPerception = PerceptionMode.RawReality.ToString();
            }

            if (double.IsNaN(data.averageHesitationSeconds) || double.IsInfinity(data.averageHesitationSeconds) || data.averageHesitationSeconds < 0.0)
            {
                data.averageHesitationSeconds = 0.0;
            }

            data.hesitationSampleCount = Math.Max(0, data.hesitationSampleCount);
            if (data.hesitationSampleCount == 0)
            {
                data.averageHesitationSeconds = 0.0;
            }

            data.decisions ??= new List<DecisionRecordDto>();
            data.narrativeFlags ??= new List<NarrativeFlagDto>();
            data.mutatedLogIds ??= new List<string>();

            if (data.behaviorSummary == null)
            {
                data.behaviorSummary = new BehaviorSummaryDto();
            }
            else
            {
                data.behaviorSummary.aiAdviceAccepted = Math.Max(0, data.behaviorSummary.aiAdviceAccepted);
                data.behaviorSummary.unassistedInteractions = Math.Max(0, data.behaviorSummary.unassistedInteractions);
                data.behaviorSummary.perceptionToggles = Math.Max(0, data.behaviorSummary.perceptionToggles);
            }

            return data;
        }

        public static SaveDataDto CreateDefault()
        {
            return new SaveDataDto
            {
                schemaVersion = SaveDataDto.CurrentSchemaVersion,
                playthroughCount = 1,
                dependencyScore = 0f,
                preferredPerception = PerceptionMode.RawReality.ToString(),
                averageHesitationSeconds = 0.0,
                hesitationSampleCount = 0,
                lastSavedUtc = DateTime.UtcNow.ToString("O")
            };
        }
    }
}
