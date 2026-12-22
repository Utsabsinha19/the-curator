using System;
using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using TMPro;
using UnityEngine;

namespace TheQuietCurator.World
{
    /// <summary>
    /// Implements Scene 2.3 ("The Bleeding Keypad"):
    /// In AI View, all 9 keys display "9" (hallucination). In Raw Reality, keys display 1-9
    /// so the player can enter 4-9-2-7 to unlock the storage cabinet.
    /// </summary>
    public sealed class LumenKeypadController : MonoBehaviour
    {
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private string requiredCode = "4927";
        [SerializeField] private TMP_Text[] keyLabels;
        [SerializeField] private TMP_Text statusDisplay;
        [SerializeField] private AudioSource knockAudioSource;
        [SerializeField] private AudioClip knockClip;

        private string _enteredCode = string.Empty;
        private bool _isUnlocked;
        private bool _knockTriggered;

        public bool IsUnlocked => _isUnlocked;

        public event Action CabinetUnlocked;
        public event Action HallucinationTriggered;

        private void OnEnable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.PerceptionModeChanged += HandleModeChanged;
                HandleModeChanged(perceptionManager.TargetMode);
            }
        }

        private void OnDisable()
        {
            if (perceptionManager != null)
            {
                perceptionManager.PerceptionModeChanged -= HandleModeChanged;
            }
        }

        public void PressKey(int digit)
        {
            if (_isUnlocked)
            {
                return;
            }

            bool isAIView = perceptionManager != null && perceptionManager.TargetMode == PerceptionMode.AICurated;
            if (isAIView)
            {
                _enteredCode = (_enteredCode + "9").Length > 4 ? "9" : _enteredCode + "9";
                if (!_knockTriggered)
                {
                    _knockTriggered = true;
                    if (knockAudioSource != null && knockClip != null)
                    {
                        knockAudioSource.PlayOneShot(knockClip);
                    }
                    HallucinationTriggered?.Invoke();
                }
            }
            else
            {
                _enteredCode += digit.ToString();
                if (_enteredCode.Length >= requiredCode.Length)
                {
                    if (_enteredCode == requiredCode)
                    {
                        _isUnlocked = true;
                        CabinetUnlocked?.Invoke();
                    }
                    else
                    {
                        _enteredCode = string.Empty;
                    }
                }
            }

            UpdateDisplay();
        }

        private void HandleModeChanged(PerceptionMode mode)
        {
            bool isAIView = mode == PerceptionMode.AICurated;
            if (keyLabels != null)
            {
                for (int i = 0; i < keyLabels.Length; i++)
                {
                    if (keyLabels[i] != null)
                    {
                        keyLabels[i].text = isAIView ? "9" : (i + 1).ToString();
                    }
                }
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (statusDisplay != null)
            {
                statusDisplay.text = _isUnlocked ? "UNLOCKED" : _enteredCode.PadRight(4, '_');
            }
        }
    }
}
