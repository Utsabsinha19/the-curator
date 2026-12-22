using System;
using System.Collections.Generic;
using TheQuietCurator.AI.CuratorScript;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Core.State;
using TheQuietCurator.Persistence;
using UnityEngine;

namespace TheQuietCurator.AI
{
    /// <summary>
    /// Pure narrative state machine validating authored state transitions.
    /// </summary>
    public sealed class NarrativeStateMachine
    {
        private static readonly Dictionary<NarrativeState, NarrativeState[]> AllowedTransitions =
            new Dictionary<NarrativeState, NarrativeState[]>
            {
                { NarrativeState.Arrival, new[] { NarrativeState.Orientation } },
                { NarrativeState.Orientation, new[] { NarrativeState.FirstAssistance, NarrativeState.ExitDecision } },
                { NarrativeState.FirstAssistance, new[] { NarrativeState.TrustEstablished, NarrativeState.FirstDiscrepancy } },
                { NarrativeState.TrustEstablished, new[] { NarrativeState.FirstDiscrepancy, NarrativeState.ExitDecision } },
                { NarrativeState.FirstDiscrepancy, new[] { NarrativeState.DependencyEscalation, NarrativeState.ExitDecision } },
                { NarrativeState.DependencyEscalation, new[] { NarrativeState.ExitDecision } },
                { NarrativeState.ExitDecision, new[] { NarrativeState.SliceComplete } },
                { NarrativeState.SliceComplete, Array.Empty<NarrativeState>() }
            };

        public NarrativeState CurrentState { get; private set; }

        public NarrativeStateMachine(NarrativeState initialState = NarrativeState.Arrival)
        {
            CurrentState = initialState;
        }

        public bool CanTransitionTo(NarrativeState next)
        {
            if (!AllowedTransitions.TryGetValue(CurrentState, out NarrativeState[] allowed))
            {
                return false;
            }

            for (int i = 0; i < allowed.Length; i++)
            {
                if (allowed[i] == next)
                {
                    return true;
                }
            }

            return false;
        }

        public bool TryTransitionTo(NarrativeState next)
        {
            if (!CanTransitionTo(next))
            {
                return false;
            }

            CurrentState = next;
            return true;
        }
    }

    /// <summary>
    /// Owns authored narrative state transitions and trigger decisions.
    /// Must not own rendering implementation.
    /// </summary>
    public sealed class NarrativeDirector : MonoBehaviour
    {
        [SerializeField] private AIInfluenceTracker influenceTracker;
        [SerializeField] private CuratorScriptAsset scriptAsset;

        private NarrativeStateMachine _stateMachine;
        private readonly Dictionary<string, bool> _flags = new Dictionary<string, bool>(16);

        public NarrativeState CurrentState => _stateMachine?.CurrentState ?? NarrativeState.Arrival;
        public EndingChoice SelectedEnding { get; private set; } = EndingChoice.None;
        public IReadOnlyDictionary<string, bool> Flags => _flags;

        private readonly Dictionary<string, double> _ruleLastTriggeredTime = new Dictionary<string, double>(16);

        public static bool IsRuleEligible(
            NarrativeRuleDefinitionSO rule,
            NarrativeState currentState,
            float dependencyScore,
            IReadOnlyDictionary<string, bool> flags,
            double currentTime,
            double lastTriggeredTime,
            bool hasTriggeredBefore)
        {
            if (rule == null || rule.requiredState != currentState)
            {
                return false;
            }

            if (dependencyScore < rule.minDependency || dependencyScore > rule.maxDependency)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(rule.requiredFlag) &&
                (flags == null || !flags.TryGetValue(rule.requiredFlag, out bool reqVal) || !reqVal))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(rule.forbiddenFlag) &&
                flags != null && flags.TryGetValue(rule.forbiddenFlag, out bool forbVal) && forbVal)
            {
                return false;
            }

            if (hasTriggeredBefore && (currentTime - lastTriggeredTime) < rule.cooldownSeconds)
            {
                return false;
            }

            // Safety gate: never block a critical clue unless a fallback route flag is active.
            if (rule.blocksCriticalClue &&
                (string.IsNullOrEmpty(rule.fallbackRouteFlag) ||
                 flags == null || !flags.TryGetValue(rule.fallbackRouteFlag, out bool fb) || !fb))
            {
                return false;
            }

            return true;
        }

        public void InitializeFromSave(SaveDataDto save)
        {
            if (save == null || save.narrativeFlags == null)
            {
                return;
            }

            _flags.Clear();
            for (int i = 0; i < save.narrativeFlags.Count; i++)
            {
                NarrativeFlagDto f = save.narrativeFlags[i];
                if (!string.IsNullOrEmpty(f.flagId))
                {
                    _flags[f.flagId] = f.value;
                }
            }
        }

        private void Awake()
        {
            _stateMachine = new NarrativeStateMachine(NarrativeState.Arrival);
        }

        private void OnEnable()
        {
            GameEvents.InteractionCompleted += HandleInteractionCompleted;
            GameEvents.PerceptionTargetChanged += HandlePerceptionChanged;
            GameEvents.DialogueEntryMutated += HandleDialogueMutated;
        }

        private void OnDisable()
        {
            GameEvents.InteractionCompleted -= HandleInteractionCompleted;
            GameEvents.PerceptionTargetChanged -= HandlePerceptionChanged;
            GameEvents.DialogueEntryMutated -= HandleDialogueMutated;
        }

        public bool TryAdvanceState(NarrativeState nextState)
        {
            NarrativeState previous = _stateMachine.CurrentState;
            if (!_stateMachine.TryTransitionTo(nextState))
            {
                return false;
            }

            GameEvents.RaiseNarrativeStateChanged(previous, nextState);
            return true;
        }

        public void SetFlag(string flagId, bool value)
        {
            if (string.IsNullOrEmpty(flagId))
            {
                return;
            }

            if (_flags.TryGetValue(flagId, out bool existing) && existing == value)
            {
                return;
            }

            _flags[flagId] = value;
            GameEvents.RaiseNarrativeFlagChanged(flagId, value);
        }

        public void SelectEnding(EndingChoice choice)
        {
            if (choice == EndingChoice.None)
            {
                return;
            }

            SelectedEnding = choice;
            SetFlag($"ending_{choice}", true);
            GameEvents.RaiseEndingSelected(choice);
            TryAdvanceState(NarrativeState.SliceComplete);
        }

        private void HandleInteractionCompleted(string interactionId, double _)
        {
            if (CurrentState == NarrativeState.Arrival)
            {
                TryAdvanceState(NarrativeState.Orientation);
            }
            else if (CurrentState == NarrativeState.Orientation)
            {
                TryAdvanceState(NarrativeState.FirstAssistance);
            }

            if (interactionId == "exit_door" && CurrentState != NarrativeState.SliceComplete)
            {
                TryAdvanceState(NarrativeState.ExitDecision);
            }
        }

        private void HandlePerceptionChanged(PerceptionMode mode)
        {
            if (mode == PerceptionMode.AICurated && CurrentState == NarrativeState.FirstAssistance)
            {
                TryAdvanceState(NarrativeState.TrustEstablished);
            }
        }

        private void HandleDialogueMutated(string entryId, string mutationId)
        {
            if (CurrentState == NarrativeState.TrustEstablished)
            {
                TryAdvanceState(NarrativeState.FirstDiscrepancy);
            }
            else if (CurrentState == NarrativeState.FirstDiscrepancy &&
                     influenceTracker != null &&
                     influenceTracker.DependencyScore >= 40f)
            {
                TryAdvanceState(NarrativeState.DependencyEscalation);
            }
        }
    }
}
