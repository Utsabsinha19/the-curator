using TheQuietCurator.Core.State;
using UnityEngine;
using UnityEngine.Audio;

namespace TheQuietCurator.Perception
{
    /// <summary>
    /// Transitions AudioMixerSnapshots only on target mode changes and optionally drives an exposed mixer float.
    /// </summary>
    public sealed class PerceptionAudioDriver : MonoBehaviour
    {
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private AudioMixer perceptionMixer;
        [SerializeField] private AudioMixerSnapshot rawSnapshot;
        [SerializeField] private AudioMixerSnapshot aiCuratedSnapshot;
        [SerializeField] private float snapshotTransitionSeconds = 0.85f;
        [SerializeField] private string exposedBlendParameter = "PerceptionBlend";

        private void OnEnable()
        {
            if (perceptionManager == null)
            {
                Debug.LogWarning("[PerceptionAudioDriver] PerceptionManager reference is missing.", this);
                return;
            }

            perceptionManager.PerceptionModeChanged += HandleModeChanged;
            perceptionManager.BlendChanged += HandleBlendChanged;
            HandleModeChanged(perceptionManager.TargetMode);
            HandleBlendChanged(perceptionManager.BlendValue);
        }

        private void OnDisable()
        {
            if (perceptionManager == null)
            {
                return;
            }

            perceptionManager.PerceptionModeChanged -= HandleModeChanged;
            perceptionManager.BlendChanged -= HandleBlendChanged;
        }

        private void HandleModeChanged(PerceptionMode mode)
        {
            AudioMixerSnapshot target = mode == PerceptionMode.AICurated ? aiCuratedSnapshot : rawSnapshot;
            if (target != null)
            {
                target.TransitionTo(Mathf.Max(0.01f, snapshotTransitionSeconds));
            }
        }

        private void HandleBlendChanged(float blend)
        {
            if (perceptionMixer != null && !string.IsNullOrEmpty(exposedBlendParameter))
            {
                perceptionMixer.SetFloat(exposedBlendParameter, Mathf.Clamp01(blend));
            }
        }
    }
}
