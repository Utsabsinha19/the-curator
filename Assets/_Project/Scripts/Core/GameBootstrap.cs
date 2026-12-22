using TheQuietCurator.AI;
using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using TheQuietCurator.Persistence;
using TheQuietCurator.Player.Input;
using UnityEngine;

namespace TheQuietCurator.Core
{
    /// <summary>
    /// Deterministic startup coordinator implementing the 8-step initialization order
    /// defined in SYSTEM_ARCHITECTURE.md (Section 8).
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Core Services")]
        [SerializeField] private GameMemoryManager memoryManager;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private AIInfluenceTracker influenceTracker;
        [SerializeField] private NarrativeDirector narrativeDirector;
        [SerializeField] private PlayerInputReader inputReader;

        [Header("Accessibility")]
        [SerializeField] private AccessibilitySettingsSO accessibilitySettings;

        private void Start()
        {
            // 1. Load settings and save DTO
            SaveDataDto save = memoryManager != null ? memoryManager.LoadOrCreate() : SaveValidator.CreateDefault();

            // 2-5. Services & adapters register via OnEnable; lock gameplay input during setup
            if (inputReader != null)
            {
                inputReader.SetGameplayLock(true);
            }

            // 6. Initialize NarrativeDirector from save state
            if (narrativeDirector != null)
            {
                narrativeDirector.InitializeFromSave(save);
            }

            // 7. Apply initial perception state from saved preference
            if (perceptionManager != null &&
                System.Enum.TryParse<PerceptionMode>(save.preferredPerception, out PerceptionMode preferred))
            {
                perceptionManager.ForceMode(preferred, instant: true);
                perceptionManager.ReleaseLock();
            }

            // 8. Enable player control
            if (inputReader != null)
            {
                inputReader.SetGameplayLock(false);
            }
        }
    }
}
