using UnityEngine;
using UnityEngine.Rendering;

namespace TheQuietCurator.Perception
{
    /// <summary>
    /// Drives Adaptive Probe Volumes (APV) scenario blending between RawReality and AICurated.
    /// Configures scenario names once and updates blend factor only when BlendValue changes.
    /// </summary>
    public sealed class PerceptionAPVDriver : MonoBehaviour
    {
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private string rawScenarioName = "RawReality";
        [SerializeField] private string curatedScenarioName = "AICurated";

        private float _lastAppliedBlend = -1f;
        private bool _initialized;

        private void OnEnable()
        {
            if (perceptionManager == null)
            {
                Debug.LogWarning("[PerceptionAPVDriver] PerceptionManager reference is missing.", this);
                return;
            }

            InitializeScenario();
            perceptionManager.BlendChanged += HandleBlendChanged;
            HandleBlendChanged(perceptionManager.BlendValue);
        }

        private void OnDisable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.BlendChanged -= HandleBlendChanged;
            }
        }

        private void InitializeScenario()
        {
            if (_initialized)
            {
                return;
            }

            ProbeReferenceVolume probeRef = ProbeReferenceVolume.instance;
            if (probeRef != null && !string.IsNullOrEmpty(rawScenarioName))
            {
                probeRef.lightingScenario = rawScenarioName;
                _initialized = true;
            }
        }

        private void HandleBlendChanged(float blend)
        {
            float clamped = Mathf.Clamp01(blend);
            if (Mathf.Approximately(_lastAppliedBlend, clamped))
            {
                return;
            }

            _lastAppliedBlend = clamped;
            ProbeReferenceVolume probeRef = ProbeReferenceVolume.instance;
            if (probeRef == null || string.IsNullOrEmpty(curatedScenarioName))
            {
                return;
            }

            probeRef.BlendLightingScenario(curatedScenarioName, clamped);
        }
    }
}
