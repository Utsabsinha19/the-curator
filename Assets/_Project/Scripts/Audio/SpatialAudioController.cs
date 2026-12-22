using UnityEngine;

namespace TheQuietCurator.Audio
{
    /// <summary>
    /// Configures 3D spatial audio sources cleanly without loud stingers or pumping.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class SpatialAudioController : MonoBehaviour
    {
        [SerializeField] private float minDistance = 1f;
        [SerializeField] private float maxDistance = 12f;

        private AudioSource _source;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.spatialBlend = 1f;
            _source.minDistance = minDistance;
            _source.maxDistance = maxDistance;
            _source.rolloffMode = AudioRolloffMode.Logarithmic;
        }
    }
}
