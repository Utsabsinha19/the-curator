using System.Collections.Generic;
using UnityEngine;

namespace TheQuietCurator.World
{
    /// <summary>
    /// Registered gaze target so AIInfluenceTracker and PerceivedObject can evaluate observation
    /// without raycasting every renderer in the scene.
    /// </summary>
    public sealed class AttentionTarget : MonoBehaviour
    {
        private static readonly List<AttentionTarget> ActiveTargets = new List<AttentionTarget>(16);

        [SerializeField] private string targetId;
        [SerializeField, Range(0f, 1f)] private float requiredDotThreshold = 0.85f;
        [SerializeField] private float maxObservationDistance = 6f;

        public string TargetId => targetId;
        public float RequiredDotThreshold => requiredDotThreshold;
        public float MaxObservationDistance => maxObservationDistance;
        public bool IsCurrentlyObserved { get; internal set; }

        public static IReadOnlyList<AttentionTarget> All => ActiveTargets;

        private void OnEnable()
        {
            if (!ActiveTargets.Contains(this))
            {
                ActiveTargets.Add(this);
            }
        }

        private void OnDisable()
        {
            IsCurrentlyObserved = false;
            ActiveTargets.Remove(this);
        }
    }
}
