using System;
using System.Collections.Generic;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Core.State;
using TheQuietCurator.Core.Utilities;
using TheQuietCurator.Perception;
using TheQuietCurator.World;
using UnityEngine;

namespace TheQuietCurator.AI
{
    public struct AttentionRecord
    {
        public string TargetId;
        public float Timestamp;
        public float DwellSeconds;
    }

    /// <summary>
    /// Pure deterministic dependency & telemetry calculator (usable in EditMode tests and runtime).
    /// </summary>
    public sealed class DependencyModel
    {
        public const float MinScore = 0f;
        public const float MaxScore = 100f;

        private readonly float _maxSessionExposurePoints;
        private readonly float _exposureRatePerSecond;
        private float _accumulatedExposurePoints;

        public float Score { get; private set; }
        public double TotalHesitationSeconds { get; private set; }
        public int HesitationSampleCount { get; private set; }

        public double AverageHesitationSeconds =>
            HesitationSampleCount > 0 ? TotalHesitationSeconds / HesitationSampleCount : 0.0;

        public DependencyModel(float initialScore = 0f, float maxSessionExposurePoints = 25f, float exposureRatePerSecond = 0.25f)
        {
            Score = Mathf.Clamp(initialScore, MinScore, MaxScore);
            _maxSessionExposurePoints = Mathf.Max(0f, maxSessionExposurePoints);
            _exposureRatePerSecond = Mathf.Max(0f, exposureRatePerSecond);
        }

        public void AddAIViewExposure(float deltaSeconds)
        {
            if (deltaSeconds <= 0f || _accumulatedExposurePoints >= _maxSessionExposurePoints)
            {
                return;
            }

            float deltaPoints = Mathf.Min(
                deltaSeconds * _exposureRatePerSecond,
                _maxSessionExposurePoints - _accumulatedExposurePoints);

            _accumulatedExposurePoints += deltaPoints;
            Score = Mathf.Clamp(Score + deltaPoints, MinScore, MaxScore);
        }

        public void ApplyDelta(float points)
        {
            Score = Mathf.Clamp(Score + points, MinScore, MaxScore);
        }

        public void ApplyChapterDecay(float decayAmount)
        {
            if (decayAmount <= 0f)
            {
                return;
            }

            Score = Mathf.Clamp(Score - decayAmount, MinScore, MaxScore);
        }

        public void RecordHesitation(double hesitationSeconds)
        {
            if (hesitationSeconds < 0.0)
            {
                hesitationSeconds = 0.0;
            }

            TotalHesitationSeconds += hesitationSeconds;
            HesitationSampleCount++;
        }
    }

    /// <summary>
    /// Collects low-cost local behavioral signals and derives bounded player profiles.
    /// Must not own object visuals or dialogue.
    /// </summary>
    public sealed class AIInfluenceTracker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private Camera playerCamera;

        [Header("Gaze Sampling")]
        [SerializeField] private float gazeSampleInterval = 0.15f;
        [SerializeField] private float dwellReportThresholdSeconds = 1.2f;

        [Header("Dependency Tuning")]
        [SerializeField] private float maxSessionExposurePoints = 25f;
        [SerializeField] private float exposurePointsPerSecond = 0.25f;
        [SerializeField] private float adviceAcceptedPoints = 12f;
        [SerializeField] private float unassistedInteractionPenalty = -4f;

        private DependencyModel _dependencyModel;
        private readonly RingBuffer<AttentionRecord> _recentAttentionTargets = new RingBuffer<AttentionRecord>(32);
        private readonly Dictionary<string, float> _activeDwellTimers = new Dictionary<string, float>(16);

        private float _sampleTimer;
        private float _aiViewSeconds;
        private int _aiAdviceAcceptanceCount;
        private int _unassistedInteractionCount;
        private int _perceptionToggleCount;
        private int _repeatInspectionCount;
        private int _totalInteractions;
        private BehaviorProfileSnapshot _currentProfile;

        public float DependencyScore => _dependencyModel?.Score ?? 0f;
        public double AverageHesitationSeconds => _dependencyModel?.AverageHesitationSeconds ?? 0.0;
        public int HesitationSampleCount => _dependencyModel?.HesitationSampleCount ?? 0;
        public int AIAdviceAcceptanceCount => _aiAdviceAcceptanceCount;
        public int UnassistedInteractionCount => _unassistedInteractionCount;
        public int PerceptionToggleCount => _perceptionToggleCount;
        public BehaviorProfileSnapshot CurrentProfile => _currentProfile;
        public RingBuffer<AttentionRecord> RecentAttentionTargets => _recentAttentionTargets;

        public event Action<BehaviorProfileSnapshot> ProfileChanged;

        private void Awake()
        {
            _dependencyModel = new DependencyModel(0f, maxSessionExposurePoints, exposurePointsPerSecond);
            RecomputeProfile();
        }

        private void OnEnable()
        {
            GameEvents.InteractionCompleted += HandleInteractionCompleted;
            GameEvents.InspectionRepeated += HandleInspectionRepeated;
            GameEvents.AIAdviceAccepted += HandleAIAdviceAccepted;
            GameEvents.PerceptionTargetChanged += HandlePerceptionTargetChanged;
        }

        private void OnDisable()
        {
            GameEvents.InteractionCompleted -= HandleInteractionCompleted;
            GameEvents.InspectionRepeated -= HandleInspectionRepeated;
            GameEvents.AIAdviceAccepted -= HandleAIAdviceAccepted;
            GameEvents.PerceptionTargetChanged -= HandlePerceptionTargetChanged;
        }

        private void Update()
        {
            if (perceptionManager != null && perceptionManager.TargetMode == PerceptionMode.AICurated)
            {
                _aiViewSeconds += Time.deltaTime;
                _dependencyModel.AddAIViewExposure(Time.deltaTime);
            }

            _sampleTimer += Time.deltaTime;
            if (_sampleTimer >= gazeSampleInterval)
            {
                SampleAttentionTargets(_sampleTimer);
                _sampleTimer = 0f;
            }
        }

        private void SampleAttentionTargets(float dt)
        {
            if (playerCamera == null)
            {
                return;
            }

            Transform camTransform = playerCamera.transform;
            Vector3 camPos = camTransform.position;
            Vector3 camFwd = camTransform.forward;

            IReadOnlyList<AttentionTarget> targets = AttentionTarget.All;
            for (int i = 0; i < targets.Count; i++)
            {
                AttentionTarget target = targets[i];
                if (target == null)
                {
                    continue;
                }

                Vector3 toTarget = target.transform.position - camPos;
                float sqrDist = toTarget.sqrMagnitude;
                float maxDist = target.MaxObservationDistance;
                bool observed = false;

                if (sqrDist > 0.0001f && sqrDist <= maxDist * maxDist)
                {
                    float invDist = 1f / Mathf.Sqrt(sqrDist);
                    float dot = Vector3.Dot(camFwd, toTarget * invDist);
                    observed = dot >= target.RequiredDotThreshold;
                }

                target.IsCurrentlyObserved = observed;

                if (string.IsNullOrEmpty(target.TargetId))
                {
                    continue;
                }

                if (observed)
                {
                    _activeDwellTimers.TryGetValue(target.TargetId, out float dwell);
                    dwell += dt;
                    _activeDwellTimers[target.TargetId] = dwell;

                    if (dwell >= dwellReportThresholdSeconds)
                    {
                        _recentAttentionTargets.Add(new AttentionRecord
                        {
                            TargetId = target.TargetId,
                            Timestamp = Time.time,
                            DwellSeconds = dwell
                        });
                        GameEvents.RaiseAttentionTargetObserved(target.TargetId, dwell);
                        _activeDwellTimers[target.TargetId] = 0f;
                    }
                }
                else
                {
                    _activeDwellTimers[target.TargetId] = 0f;
                }
            }
        }

        private void HandleInteractionCompleted(string interactionId, double hesitationSeconds)
        {
            _totalInteractions++;
            _dependencyModel.RecordHesitation(hesitationSeconds);

            if (perceptionManager == null || perceptionManager.TargetMode == PerceptionMode.RawReality)
            {
                _unassistedInteractionCount++;
                _dependencyModel.ApplyDelta(unassistedInteractionPenalty);
            }

            RecomputeProfile();
        }

        private void HandleInspectionRepeated(string targetId, int count)
        {
            _repeatInspectionCount++;
            RecomputeProfile();
        }

        private void HandleAIAdviceAccepted(string adviceId)
        {
            _aiAdviceAcceptanceCount++;
            _dependencyModel.ApplyDelta(adviceAcceptedPoints);
            RecomputeProfile();
        }

        private void HandlePerceptionTargetChanged(PerceptionMode mode)
        {
            _perceptionToggleCount++;
            RecomputeProfile();
        }

        private void RecomputeProfile()
        {
            BehaviorProfileSnapshot next = BehaviorProfileSnapshot.Evaluate(
                _aiAdviceAcceptanceCount,
                _unassistedInteractionCount,
                _perceptionToggleCount,
                _repeatInspectionCount,
                _aiViewSeconds,
                _totalInteractions);

            bool changed = next.DominantProfile != _currentProfile.DominantProfile;
            _currentProfile = next;
            if (changed)
            {
                ProfileChanged?.Invoke(_currentProfile);
            }
        }
    }
}
