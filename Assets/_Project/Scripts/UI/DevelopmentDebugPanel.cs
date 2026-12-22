using System.Text;
using TheQuietCurator.AI;
using TheQuietCurator.Perception;
using UnityEngine;
using UnityEngine.UIElements;

namespace TheQuietCurator.UI
{
    /// <summary>
    /// Development-only debug overlay displaying blend, dependency, profile confidence,
    /// narrative state, and last mutation (BRAIN_ARCHITECTURE.md Section 11).
    /// </summary>
    public sealed class DevelopmentDebugPanel : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private AIInfluenceTracker influenceTracker;
        [SerializeField] private NarrativeDirector narrativeDirector;
        [SerializeField] private DialogueLogMutator logMutator;

        private Label _debugLabel;
        private readonly StringBuilder _sb = new StringBuilder(256);

        private void OnEnable()
        {
#if !(UNITY_EDITOR || DEVELOPMENT_BUILD)
            enabled = false;
            return;
#else
            if (uiDocument != null)
            {
                _debugLabel = uiDocument.rootVisualElement?.Q<Label>("debug-overlay");
            }
#endif
        }

        private void Update()
        {
            if (_debugLabel == null)
            {
                return;
            }

            _sb.Clear();
            if (perceptionManager != null)
            {
                _sb.AppendFormat("Blend: {0:F2} ({1}) Locked:{2}\n",
                    perceptionManager.BlendValue,
                    perceptionManager.TargetMode,
                    perceptionManager.IsLocked);
            }

            if (influenceTracker != null)
            {
                var p = influenceTracker.CurrentProfile;
                _sb.AppendFormat("Dependency: {0:F1}/100 | Profile: {1}\n",
                    influenceTracker.DependencyScore,
                    p.DominantProfile);
                _sb.AppendFormat("Hesitation: {0:F2}s (n={1})\n",
                    influenceTracker.AverageHesitationSeconds,
                    influenceTracker.HesitationSampleCount);
            }

            if (narrativeDirector != null)
            {
                _sb.AppendFormat("NarrativeState: {0} | Ending: {1}\n",
                    narrativeDirector.CurrentState,
                    narrativeDirector.SelectedEnding);
            }

            if (logMutator != null && logMutator.AuditTrail.Count > 0)
            {
                var last = logMutator.AuditTrail[logMutator.AuditTrail.Count - 1];
                _sb.AppendFormat("LastMutation: {0} ({1})", last.MutationId, last.Reason);
            }

            _debugLabel.text = _sb.ToString();
        }
    }
}
