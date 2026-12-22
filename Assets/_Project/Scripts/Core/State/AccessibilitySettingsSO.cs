using UnityEngine;

namespace TheQuietCurator.Core.State
{
    /// <summary>
    /// Player comfort and accessibility settings (ART_AUDIO_DIRECTION.md Section 9).
    /// </summary>
    [CreateAssetMenu(fileName = "AccessibilitySettings", menuName = "The Quiet Curator/Accessibility Settings")]
    public sealed class AccessibilitySettingsSO : ScriptableObject
    {
        [Header("Visual Comfort")]
        public bool reduceGrainAndBloom = false;
        public bool highContrastHUD = false;
        [Range(0.8f, 1.5f)] public float textScale = 1.0f;
        public bool reduceCameraMotion = false;

        [Header("Audio & Subtitles")]
        public bool subtitlesEnabled = true;
        [Range(0f, 1f)] public float dialogueVolume = 1.0f;
        [Range(0f, 1f)] public float ambienceVolume = 0.85f;

        [Header("Input")]
        [Range(0.02f, 2.0f)] public float lookSensitivity = 0.12f;
        public bool invertY = false;
    }
}
