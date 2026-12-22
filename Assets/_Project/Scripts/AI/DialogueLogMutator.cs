using System;
using System.Collections.Generic;
using TheQuietCurator.AI.CuratorScript;
using TheQuietCurator.Core.Events;
using UnityEngine;

namespace TheQuietCurator.AI
{
    public enum MutationCueType
    {
        None = 0,
        CursorBlink = 1,
        TimestampMismatch = 2,
        LineBreakShift = 3
    }

    [Serializable]
    public sealed class DialogueLogEntry
    {
        public string EntryId;
        public string OriginalText;
        public string CurrentText;
        public bool IsMutated;
        public string AppliedMutationId;
    }

    [Serializable]
    public sealed class DialogueMutationRule
    {
        public string MutationId;
        public string TargetEntryId;
        public string OldText;
        public string NewText;
        public float MinDependencyScore;
        public float MinLookAwaySeconds = 2.0f;
        public MutationCueType Cue = MutationCueType.None;
    }

    public struct MutationAuditRecord
    {
        public string EntryId;
        public string MutationId;
        public string OldText;
        public string NewText;
        public string Reason;
    }

    /// <summary>
    /// Quietly alters prior AI log records to create fair, discoverable contradictions.
    /// Never mutates a line while it is on screen, selected, or being read.
    /// </summary>
    public sealed class DialogueLogMutator : MonoBehaviour
    {
        [SerializeField] private CuratorScriptAsset scriptAsset;
        [SerializeField] private List<DialogueLogEntry> entries = new List<DialogueLogEntry>();
        [SerializeField] private List<DialogueMutationRule> mutationRules = new List<DialogueMutationRule>();

        private readonly List<MutationAuditRecord> _auditTrail = new List<MutationAuditRecord>();
        private float _unobservedSeconds;
        private bool _isLogVisibleOnScreen;

        public IReadOnlyList<DialogueLogEntry> Entries => entries;
        public IReadOnlyList<MutationAuditRecord> AuditTrail => _auditTrail;

        private void Awake()
        {
            if (scriptAsset != null && scriptAsset.CompiledProgram != null)
            {
                LoadFromProgram(scriptAsset.CompiledProgram);
            }
        }

        public void LoadFromProgram(CuratorProgram program)
        {
            if (program == null)
            {
                return;
            }

            entries.Clear();
            for (int i = 0; i < program.Entries.Count; i++)
            {
                CuratorEntryDecl decl = program.Entries[i];
                entries.Add(new DialogueLogEntry
                {
                    EntryId = decl.EntryId,
                    OriginalText = decl.OriginalText,
                    CurrentText = decl.OriginalText,
                    IsMutated = false
                });
            }

            mutationRules.Clear();
            for (int i = 0; i < program.Mutations.Count; i++)
            {
                CuratorMutateDecl mut = program.Mutations[i];
                mutationRules.Add(new DialogueMutationRule
                {
                    MutationId = mut.MutationId,
                    TargetEntryId = mut.TargetEntryId,
                    NewText = mut.NewText,
                    MinDependencyScore = mut.MinDependency,
                    MinLookAwaySeconds = mut.MinLookAwaySeconds,
                    Cue = mut.Cue
                });
            }
        }

        public void SetLogVisibility(bool visible)
        {
            _isLogVisibleOnScreen = visible;
            if (visible)
            {
                _unobservedSeconds = 0f;
            }
        }

        private void Update()
        {
            if (!_isLogVisibleOnScreen)
            {
                _unobservedSeconds += Time.deltaTime;
            }
        }

        public static bool CanMutate(
            DialogueLogEntry entry,
            DialogueMutationRule rule,
            bool isLogVisible,
            bool isActivelyReading,
            float unobservedSeconds,
            float dependencyScore)
        {
            if (entry == null || rule == null || entry.IsMutated)
            {
                return false;
            }

            if (isLogVisible || isActivelyReading)
            {
                return false;
            }

            if (unobservedSeconds < rule.MinLookAwaySeconds)
            {
                return false;
            }

            if (dependencyScore < rule.MinDependencyScore)
            {
                return false;
            }

            return true;
        }

        public bool TryApplyMutation(string mutationId, float dependencyScore, bool isActivelyReading, string reason = "Condition met")
        {
            DialogueMutationRule rule = null;
            for (int i = 0; i < mutationRules.Count; i++)
            {
                if (mutationRules[i].MutationId == mutationId)
                {
                    rule = mutationRules[i];
                    break;
                }
            }

            if (rule == null)
            {
                return false;
            }

            DialogueLogEntry entry = null;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].EntryId == rule.TargetEntryId)
                {
                    entry = entries[i];
                    break;
                }
            }

            if (!CanMutate(entry, rule, _isLogVisibleOnScreen, isActivelyReading, _unobservedSeconds, dependencyScore))
            {
                return false;
            }

            entry.CurrentText = rule.NewText;
            entry.IsMutated = true;
            entry.AppliedMutationId = rule.MutationId;

            _auditTrail.Add(new MutationAuditRecord
            {
                EntryId = entry.EntryId,
                MutationId = rule.MutationId,
                OldText = entry.OriginalText,
                NewText = rule.NewText,
                Reason = reason
            });

            GameEvents.RaiseDialogueEntryMutated(entry.EntryId, rule.MutationId);
            return true;
        }
    }
}
