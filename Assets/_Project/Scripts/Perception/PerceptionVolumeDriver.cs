using UnityEngine;
using UnityEngine.Rendering;

namespace TheQuietCurator.Perception
{
    /// <summary>
    /// Drives complementary weights on Raw and AI Global Volumes (equal priority, matching overrides).
    /// </summary>
    public sealed class PerceptionVolumeDriver : MonoBehaviour
    {
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private Volume rawVolume;
        [SerializeField] private Volume aiVolume;

        private bool _warnedMissing;

        private void OnEnable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.BlendChanged += HandleBlendChanged;
                HandleBlendChanged(perceptionManager.BlendValue);
            }
            else if (!_warnedMissing)
            {
                _warnedMissing = true;
                Debug.LogWarning("[PerceptionVolumeDriver] PerceptionManager reference is missing.", this);
            }
        }

        private void OnDisable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.BlendChanged -= HandleBlendChanged;
            }
        }

        private void HandleBlendChanged(float blend)
        {
            float clamped = Mathf.Clamp01(blend);
            if (rawVolume != null)
            {
                rawVolume.weight = 1f - clamped;
            }
            if (aiVolume != null)
            {
                aiVolume.weight = clamped;
            }
        }
    }
}
