namespace TheQuietCurator.Core.State
{
    public enum PerceptionMode
    {
        RawReality = 0,
        AICurated = 1
    }

    public enum PerceptionControlState
    {
        PlayerControlled = 0,
        AITransitioning = 1,
        AIHold = 2,
        RawHold = 3
    }

    public enum NarrativeState
    {
        Arrival = 0,
        Orientation = 1,
        FirstAssistance = 2,
        TrustEstablished = 3,
        FirstDiscrepancy = 4,
        DependencyEscalation = 5,
        ExitDecision = 6,
        SliceComplete = 7
    }

    public enum BehaviorProfileType
    {
        Undetermined = 0,
        Trusting = 1,
        Skeptical = 2,
        Avoidant = 3,
        Methodical = 4,
        Independent = 5
    }

    public enum EndingChoice
    {
        None = 0,
        KeepFilter = 1,
        TurnOff = 2,
        Negotiate = 3
    }
}
