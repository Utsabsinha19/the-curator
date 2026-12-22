using UnityEngine;

namespace TheQuietCurator.World
{
    /// <summary>
    /// Swaps an object's transform or presentation only when the player looks away
    /// (used for Scene 2.2 Impossible Window & Scene 2.3 Armchair shift).
    /// </summary>
    public sealed class GazeTriggeredVariant : MonoBehaviour
    {
        [SerializeField] private AttentionTarget attentionTarget;
        [SerializeField] private Vector3 shiftedLocalPosition;
        [SerializeField] private GameObject defaultVisual;
        [SerializeField] private GameObject swappedVisual;

        private bool _armed;
        private bool _hasTriggered;

        public bool HasTriggered => _hasTriggered;

        public void Arm()
        {
            _armed = true;
        }

        private void Update()
        {
            if (!_armed || _hasTriggered)
            {
                return;
            }

            if (attentionTarget == null || !attentionTarget.IsCurrentlyObserved)
            {
                ApplySwap();
            }
        }

        public void ApplySwap()
        {
            _hasTriggered = true;
            transform.localPosition += shiftedLocalPosition;
            if (defaultVisual != null) defaultVisual.SetActive(false);
            if (swappedVisual != null) swappedVisual.SetActive(true);
        }
    }
}
