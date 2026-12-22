using System;
using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.AI
{
    [Serializable]
    public struct BehaviorProfileSnapshot
    {
        public float TrustingScore;
        public float SkepticalScore;
        public float AvoidantScore;
        public float MethodicalScore;
        public float IndependentScore;
        public BehaviorProfileType DominantProfile;

        public static BehaviorProfileSnapshot Evaluate(
            int aiAdviceAccepted,
            int unassistedInteractions,
            int perceptionToggles,
            int repeatInspections,
            float aiViewSeconds,
            int totalInteractions)
        {
            var snapshot = new BehaviorProfileSnapshot
            {
                TrustingScore = Mathf.Clamp01(aiAdviceAccepted * 0.25f + (aiViewSeconds / 120f) * 0.4f),
                SkepticalScore = Mathf.Clamp01(perceptionToggles * 0.15f + repeatInspections * 0.15f),
                AvoidantScore = totalInteractions == 0 ? 0.5f : Mathf.Clamp01(1f - (totalInteractions / 6f)),
                MethodicalScore = Mathf.Clamp01(repeatInspections * 0.2f),
                IndependentScore = Mathf.Clamp01(unassistedInteractions * 0.25f)
            };

            snapshot.DominantProfile = ResolveDominant(snapshot);
            return snapshot;
        }

        private static BehaviorProfileType ResolveDominant(in BehaviorProfileSnapshot s)
        {
            const float minConfidence = 0.35f;
            float best = minConfidence;
            BehaviorProfileType result = BehaviorProfileType.Undetermined;

            if (s.TrustingScore > best) { best = s.TrustingScore; result = BehaviorProfileType.Trusting; }
            if (s.SkepticalScore > best) { best = s.SkepticalScore; result = BehaviorProfileType.Skeptical; }
            if (s.MethodicalScore > best) { best = s.MethodicalScore; result = BehaviorProfileType.Methodical; }
            if (s.IndependentScore > best) { best = s.IndependentScore; result = BehaviorProfileType.Independent; }
            if (s.AvoidantScore > best) { result = BehaviorProfileType.Avoidant; }

            return result;
        }
    }
}
