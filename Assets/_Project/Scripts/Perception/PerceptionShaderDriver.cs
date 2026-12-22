using UnityEngine;

namespace TheQuietCurator.Perception
{
    /// <summary>
    /// Exposes _PerceptionBlend as a global shader parameter for the Full Screen Pass Renderer Feature.
    /// </summary>
    public sealed class PerceptionShaderDriver : MonoBehaviour
    {
        private static readonly int PerceptionBlendId = Shader.PropertyToID("_PerceptionBlend");

        [SerializeField] private PerceptionManager perceptionManager;

        private float _lastBlend = -1f;

        private void OnEnable()
        {
            if (perceptionManager == null)
            {
                Debug.LogWarning("[PerceptionShaderDriver] PerceptionManager reference is missing.", this);
                return;
            }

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

        private void HandleBlendChanged(float blend)
        {
            float clamped = Mathf.Clamp01(blend);
            if (Mathf.Approximately(_lastBlend, clamped))
            {
                return;
            }

            _lastBlend = clamped;
            Shader.SetGlobalFloat(PerceptionBlendId, clamped);
        }
    }
}
