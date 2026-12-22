using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheQuietCurator.AI
{
    public enum ChapterId
    {
        Prologue = 0,
        Chapter1 = 1,
        Chapter2 = 2,
        Chapter3 = 3,
        Chapter4 = 4,
        Endings = 5
    }

    public enum FinalBoundaryChoice
    {
        Undecided = 0,
        Keep = 1,
        Disable = 2,
        Negotiate = 3
    }

    [Flags]
    public enum EvidenceFlags
    {
        None = 0,
        PhotoDate = 1 << 0,
        DeviceHistory = 1 << 1,
        PermissionRecord = 1 << 2,
        FullNoteLine = 1 << 3,
        ArchiveAudit = 1 << 4
    }

    /// <summary>
    /// Full-game narrative variables (FULL_GAME_SCRIPT.md Section 2).
    /// Note: Time spent in Curated view does NOT automatically increase curatorTrust.
    /// </summary>
    [Serializable]
    public sealed class NarrativeVariables
    {
        public ChapterId currentChapter = ChapterId.Prologue;
        [Range(0, 100)] public int curatorTrust;
        [Range(0, 100)] public int independentActions;
        [Range(0, 100)] public int comparisonCount;
        public EvidenceFlags evidenceFound = EvidenceFlags.None;
        public bool maraMessageHeard;
        public bool sourceNoteRead;
        public bool archiveAuditOpened;
        public bool archiveLead;
        public FinalBoundaryChoice finalBoundary = FinalBoundaryChoice.Undecided;
        public List<string> completedEvents = new List<string>();
        public List<string> playedDialogueIds = new List<string>();

        public void AddCuratorTrust(int delta)
        {
            curatorTrust = Mathf.Clamp(curatorTrust + delta, 0, 100);
        }

        public void AddIndependentAction(int delta)
        {
            independentActions = Mathf.Clamp(independentActions + delta, 0, 100);
        }

        public void RecordComparison()
        {
            comparisonCount = Mathf.Clamp(comparisonCount + 1, 0, 100);
        }

        public void MarkEventCompleted(string eventId)
        {
            if (!string.IsNullOrEmpty(eventId) && !completedEvents.Contains(eventId))
            {
                completedEvents.Add(eventId);
            }
        }

        public void MarkDialoguePlayed(string lineId)
        {
            if (!string.IsNullOrEmpty(lineId) && !playedDialogueIds.Contains(lineId))
            {
                playedDialogueIds.Add(lineId);
            }
        }
    }
}
