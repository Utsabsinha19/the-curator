using TheQuietCurator.Perception;
using TMPro;
using UnityEngine;

namespace TheQuietCurator.World
{
    /// <summary>
    /// Authors paired Raw/Curated presentation variants on a single object without duplicating the scene.
    /// Uses MaterialPropertyBlock (never Renderer.material) and gates text/collider changes safely.
    /// </summary>
    public sealed class PerceivedObject : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Header("Identity & Threshold")]
        [SerializeField] private string objectId;
        [SerializeField, Range(0f, 100f)] private float minDependencyThreshold = 0f;
        [SerializeField] private bool onlyChangeWhenNotObserved = true;

        [Header("References")]
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private AttentionTarget attentionTarget;
        [SerializeField] private RealityInteractable linkedInteractable;
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Collider targetCollider;
        [SerializeField] private TMP_Text targetText;

        [Header("Transform Offsets (Local)")]
        [SerializeField] private Vector3 rawLocalPositionOffset;
        [SerializeField] private Vector3 curatedLocalPositionOffset;
        [SerializeField] private Vector3 rawLocalEulerOffset;
        [SerializeField] private Vector3 curatedLocalEulerOffset;

        [Header("Visibility & Collider Policy")]
        [SerializeField] private bool visibleInRaw = true;
        [SerializeField] private bool visibleInCurated = true;
        [SerializeField] private bool colliderEnabledInRaw = true;
        [SerializeField] private bool colliderEnabledInCurated = true;

        [Header("Material Property Block")]
        [SerializeField] private bool driveBaseColor = false;
        [SerializeField] private Color rawBaseColor = Color.white;
        [SerializeField] private Color curatedBaseColor = Color.white;

        [Header("Text Variants (TMP)")]
        [SerializeField, TextArea(2, 4)] private string rawText;
        [SerializeField, TextArea(2, 4)] private string curatedText;

        private Vector3 _canonicalLocalPos;
        private Quaternion _canonicalLocalRot;
        private MaterialPropertyBlock _propBlock;
        private float _currentDependency;
        private float _pendingBlend;
        private bool _hasPendingChange;

        public string ObjectId => objectId;

        private void Awake()
        {
            _canonicalLocalPos = transform.localPosition;
            _canonicalLocalRot = transform.localRotation;
            _propBlock = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.BlendChanged += HandleBlendChanged;
                ApplyOrQueue(perceptionManager.BlendValue);
            }
        }

        private void OnDisable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.BlendChanged -= HandleBlendChanged;
            }
        }

        private void Update()
        {
            if (!_hasPendingChange)
            {
                return;
            }

            if (CanApplyPresentationChange())
            {
                ApplyPresentation(_pendingBlend);
                _hasPendingChange = false;
            }
        }

        public void SetDependencyScore(float score)
        {
            _currentDependency = Mathf.Clamp(score, 0f, 100f);
            if (perceptionManager != null)
            {
                ApplyOrQueue(perceptionManager.BlendValue);
            }
        }

        public void RestoreCanonical()
        {
            transform.localPosition = _canonicalLocalPos + rawLocalPositionOffset;
            transform.localRotation = _canonicalLocalRot * Quaternion.Euler(rawLocalEulerOffset);

            if (targetRenderer != null)
            {
                targetRenderer.enabled = visibleInRaw;
                if (driveBaseColor)
                {
                    targetRenderer.GetPropertyBlock(_propBlock);
                    _propBlock.SetColor(BaseColorId, rawBaseColor);
                    targetRenderer.SetPropertyBlock(_propBlock);
                }
            }

            if (targetCollider != null)
            {
                targetCollider.enabled = colliderEnabledInRaw;
            }

            if (targetText != null && !string.IsNullOrEmpty(rawText))
            {
                targetText.text = rawText;
            }

            _hasPendingChange = false;
        }

        private void HandleBlendChanged(float blend)
        {
            ApplyOrQueue(blend);
        }

        private void ApplyOrQueue(float blend)
        {
            if (_currentDependency < minDependencyThreshold)
            {
                blend = 0f;
            }

            if (onlyChangeWhenNotObserved && !CanApplyPresentationChange())
            {
                _pendingBlend = blend;
                _hasPendingChange = true;
                return;
            }

            ApplyPresentation(blend);
            _hasPendingChange = false;
        }

        private bool CanApplyPresentationChange()
        {
            if (linkedInteractable != null && linkedInteractable.IsActivelyInUse)
            {
                return false;
            }

            if (attentionTarget != null && attentionTarget.IsCurrentlyObserved)
            {
                return false;
            }

            return true;
        }

        private void ApplyPresentation(float blend)
        {
            float t = Mathf.Clamp01(blend);
            bool isCuratedDominant = t >= 0.5f;

            Vector3 posOffset = Vector3.Lerp(rawLocalPositionOffset, curatedLocalPositionOffset, t);
            Vector3 rotOffset = Vector3.Lerp(rawLocalEulerOffset, curatedLocalEulerOffset, t);
            transform.localPosition = _canonicalLocalPos + posOffset;
            transform.localRotation = _canonicalLocalRot * Quaternion.Euler(rotOffset);

            if (targetRenderer != null)
            {
                targetRenderer.enabled = isCuratedDominant ? visibleInCurated : visibleInRaw;
                if (driveBaseColor)
                {
                    targetRenderer.GetPropertyBlock(_propBlock);
                    _propBlock.SetColor(BaseColorId, Color.Lerp(rawBaseColor, curatedBaseColor, t));
                    targetRenderer.SetPropertyBlock(_propBlock);
                }
            }

            // Never disable collider while player is actively using the object.
            if (targetCollider != null && (linkedInteractable == null || !linkedInteractable.IsActivelyInUse))
            {
                targetCollider.enabled = isCuratedDominant ? colliderEnabledInCurated : colliderEnabledInRaw;
            }

            if (targetText != null)
            {
                string nextText = isCuratedDominant ? curatedText : rawText;
                if (!string.IsNullOrEmpty(nextText) && targetText.text != nextText)
                {
                    targetText.text = nextText;
                }
            }
        }
    }
}
