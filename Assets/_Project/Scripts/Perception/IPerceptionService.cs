using System;
using TheQuietCurator.Core.State;

namespace TheQuietCurator.Perception
{
    public interface IPerceptionService
    {
        float BlendValue { get; }
        PerceptionMode TargetMode { get; }
        PerceptionControlState ControlState { get; }
        bool IsLocked { get; }
        void SetTarget(PerceptionMode mode, float duration = -1f);
        void ForceMode(PerceptionMode mode, bool instant);
        void ReleaseLock();
        event Action<float> BlendChanged;
        event Action<PerceptionMode> PerceptionModeChanged;
    }
}
