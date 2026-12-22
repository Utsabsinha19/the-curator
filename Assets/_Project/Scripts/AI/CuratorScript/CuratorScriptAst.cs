using System;
using System.Collections.Generic;
using TheQuietCurator.Core.State;

namespace TheQuietCurator.AI.CuratorScript
{
    [Serializable]
    public sealed class CuratorTransitionDecl
    {
        public string TriggerEvent;
        public string TargetId;
        public NarrativeState NextState;
    }

    [Serializable]
    public sealed class CuratorStateDecl
    {
        public NarrativeState State;
        public List<CuratorTransitionDecl> Transitions = new List<CuratorTransitionDecl>();
        public List<string> DialogueLines = new List<string>();
    }

    [Serializable]
    public sealed class CuratorEntryDecl
    {
        public string EntryId;
        public string OriginalText;
    }

    [Serializable]
    public sealed class CuratorMutateDecl
    {
        public string MutationId;
        public string TargetEntryId;
        public float MinDependency;
        public float MinLookAwaySeconds = 2.0f;
        public MutationCueType Cue = MutationCueType.None;
        public string NewText;
    }

    [Serializable]
    public sealed class CuratorProgram
    {
        public List<CuratorStateDecl> States = new List<CuratorStateDecl>();
        public List<CuratorEntryDecl> Entries = new List<CuratorEntryDecl>();
        public List<CuratorMutateDecl> Mutations = new List<CuratorMutateDecl>();
    }
}
