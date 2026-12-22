using System;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Core.State;
using UnityEngine;

namespace TheQuietCurator.Perception
{
    /// <summary>
    /// Orchestrates all perception presentation channels from a single BlendValue (0 = RawReality, 1 = AICurated).
    /// Must not own narrative decisions.
    /// </summary>
    public sealed class PerceptionManager : MonoBehaviour, IPerceptionService
    {
        [Header("Transition")]
        [SerializeField] private PerceptionMode initialMode = PerceptionMode.RawReality;
        [SerializeField] private float defaultBlendDuration = 0.85f;
        [SerializeField] private bool useUnscaledTime = false;

        [Header("Development Debug")]
        [SerializeField] private bool allowDebugOverride = false;
        [SerializeField, Range(0f, 1f)] private float debugOverrideBlend = 0f;

        private float _blendValue;
        private float _targetBlend;
        private float _activeDuration;
        private float _elapsed;
        private float _startBlend;
        private bool _isTransitioning;

        public float BlendValue => _blendValue;
        public PerceptionMode TargetMode { get; private set; }
        public PerceptionControlState ControlState { get; private set; } = PerceptionControlState.PlayerControlled;
        public bool IsLocked => ControlState != PerceptionControlState.PlayerControlled;

        public event Action<float> BlendChanged;
        public event Action<PerceptionMode> PerceptionModeChanged;

        private void Awake()
        {
            TargetMode = initialMode;
            _blendValue = initialMode == PerceptionMode.AICurated ? 1f : 0f;
            _targetBlend = _blendValue;
            _startBlend = _blendValue;
        }

        private void Start()
        {
            NotifyBlend(_blendValue);
            PerceptionModeChanged?.Invoke(TargetMode);
            GameEvents.RaisePerceptionTargetChanged(TargetMode);
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (allowDebugOverride)
            {
                if (!Mathf.Approximately(_blendValue, debugOverrideBlend))
                {
                    _blendValue = Mathf.Clamp01(debugOverrideBlend);
                    NotifyBlend(_blendValue);
                }
                return;
            }
#endif
            if (!_isTransitioning)
            {
                return;
            }

            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            _elapsed += dt;
            float t = _activeDuration > 0.0001f ? Mathf.Clamp01(_elapsed / _activeDuration) : 1f;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            _blendValue = Mathf.Lerp(_startBlend, _targetBlend, eased);

            NotifyBlend(_blendValue);

            if (t >= 1f)
            {
                _blendValue = _targetBlend;
                _isTransitioning = false;
                if (ControlState == PerceptionControlState.AITransitioning)
                {
                    ControlState = TargetMode == PerceptionMode.AICurated
                        ? PerceptionControlState.AIHold
                        : PerceptionControlState.RawHold;
                }
                NotifyBlend(_blendValue);
            }
        }

        public void RequestPlayerToggle()
        {
            if (IsLocked)
            {
                return;
            }

            PerceptionMode next = TargetMode == PerceptionMode.RawReality
                ? PerceptionMode.AICurated
                : PerceptionMode.RawReality;
            SetTarget(next);
        }

        public void SetTarget(PerceptionMode mode, float duration = -1f)
        {
            if (IsLocked)
            {
                return;
            }

            ApplyTarget(mode, duration, PerceptionControlState.PlayerControlled);
        }

        public void ForceMode(PerceptionMode mode, bool instant)
        {
            PerceptionControlState lockedState = instant
                ? (mode == PerceptionMode.AICurated ? PerceptionControlState.AIHold : PerceptionControlState.RawHold)
                : PerceptionControlState.AITransitioning;

            ApplyTarget(mode, instant ? 0f : defaultBlendDuration, lockedState);
        }

        public void ReleaseLock()
        {
            ControlState = PerceptionControlState.PlayerControlled;
        }

        private void ApplyTarget(PerceptionMode mode, float duration, PerceptionControlState nextControlState)
        {
            TargetMode = mode;
            ControlState = nextControlState;
            _targetBlend = mode == PerceptionMode.AICurated ? 1f : 0f;
            _activeDuration = duration >= 0f ? duration : defaultBlendDuration;

            PerceptionModeChanged?.Invoke(mode);
            GameEvents.RaisePerceptionTargetChanged(mode);

            if (_activeDuration <= 0.0001f)
            {
                _blendValue = _targetBlend;
                _isTransitioning = false;
                NotifyBlend(_blendValue);
                return;
            }

            _startBlend = _blendValue;
            _elapsed = 0f;
            _isTransitioning = true;
        }

        private void NotifyBlend(float value)
        {
            BlendChanged?.Invoke(value);
            GameEvents.RaisePerceptionBlendChanged(value);
        }
    }
}
