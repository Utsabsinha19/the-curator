using System;
using System.IO;
using TheQuietCurator.AI;
using TheQuietCurator.Core.Events;
using TheQuietCurator.Core.State;
using TheQuietCurator.Perception;
using UnityEngine;

namespace TheQuietCurator.Persistence
{
    /// <summary>
    /// Persists authored memory across sessions using atomic writes and versioned JSON DTOs.
    /// Must not hold live scene object references inside the DTO.
    /// </summary>
    public sealed class GameMemoryManager : MonoBehaviour
    {
        private const string SaveFileName = "quiet_curator_save.json";
        private const string BackupFileName = "quiet_curator_save.bak.json";

        [SerializeField] private AIInfluenceTracker influenceTracker;
        [SerializeField] private PerceptionManager perceptionManager;
        [SerializeField] private NarrativeDirector narrativeDirector;

        private SaveDataDto _currentSave;

        public SaveDataDto CurrentSave => _currentSave;
        public string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        public string BackupFilePath => Path.Combine(Application.persistentDataPath, BackupFileName);

        private void Awake()
        {
            _currentSave = LoadOrCreate();
        }

        private void OnEnable()
        {
            GameEvents.EndingSelected += HandleEndingSelected;
            GameEvents.NarrativeFlagChanged += HandleFlagChanged;
            GameEvents.DialogueEntryMutated += HandleDialogueMutated;
        }

        private void OnDisable()
        {
            GameEvents.EndingSelected -= HandleEndingSelected;
            GameEvents.NarrativeFlagChanged -= HandleFlagChanged;
            GameEvents.DialogueEntryMutated -= HandleDialogueMutated;
        }

        public SaveDataDto LoadOrCreate()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (PlayerPrefs.HasKey(SaveFileName))
            {
                try
                {
                    var webSave = JsonUtility.FromJson<SaveDataDto>(PlayerPrefs.GetString(SaveFileName));
                    return SaveMigrator.MigrateToCurrent(webSave);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[GameMemoryManager] Failed to parse WebGL save: {ex.Message}");
                }
            }
            return SaveValidator.CreateDefault();
#else
            SaveDataDto loaded = TryReadFile(SaveFilePath) ?? TryReadFile(BackupFilePath);
            if (loaded == null)
            {
                return SaveValidator.CreateDefault();
            }

            return SaveMigrator.MigrateToCurrent(loaded);
#endif
        }

        public void SaveSnapshot()
        {
            if (_currentSave == null)
            {
                _currentSave = SaveValidator.CreateDefault();
            }

            if (influenceTracker != null)
            {
                _currentSave.dependencyScore = influenceTracker.DependencyScore;
                _currentSave.averageHesitationSeconds = influenceTracker.AverageHesitationSeconds;
                _currentSave.hesitationSampleCount = influenceTracker.HesitationSampleCount;
                _currentSave.behaviorSummary.aiAdviceAccepted = influenceTracker.AIAdviceAcceptanceCount;
                _currentSave.behaviorSummary.unassistedInteractions = influenceTracker.UnassistedInteractionCount;
                _currentSave.behaviorSummary.perceptionToggles = influenceTracker.PerceptionToggleCount;
            }

            if (perceptionManager != null)
            {
                _currentSave.preferredPerception = perceptionManager.TargetMode.ToString();
            }

            _currentSave.lastSavedUtc = DateTime.UtcNow.ToString("O");
            _currentSave = SaveValidator.ValidateAndSanitize(_currentSave);

            string json = JsonUtility.ToJson(_currentSave, true);
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.SetString(SaveFileName, json);
            PlayerPrefs.Save();
#else
            WriteAtomic(SaveFilePath, BackupFilePath, json);
#endif
            GameEvents.RaiseSaveCommitted(_currentSave.schemaVersion);
        }

        private static SaveDataDto TryReadFile(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<SaveDataDto>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[GameMemoryManager] Failed to read save file '{path}': {ex.Message}");
                return null;
            }
        }

        private static void WriteAtomic(string targetPath, string backupPath, string content)
        {
            string directory = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = targetPath + ".tmp";
            using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(fs))
            {
                writer.Write(content);
                writer.Flush();
                fs.Flush(true);
            }

            if (File.Exists(targetPath))
            {
                File.Replace(tempPath, targetPath, backupPath, ignoreMetadataErrors: true);
            }
            else
            {
                File.Move(tempPath, targetPath);
            }
        }

        private void HandleEndingSelected(EndingChoice choice)
        {
            _currentSave ??= SaveValidator.CreateDefault();
            _currentSave.decisions.Add(new DecisionRecordDto
            {
                decisionId = "vertical_slice_ending",
                selectedValue = choice.ToString()
            });
            _currentSave.playthroughCount++;
            SaveSnapshot();
        }

        private void HandleFlagChanged(string flagId, bool value)
        {
            _currentSave ??= SaveValidator.CreateDefault();
            for (int i = 0; i < _currentSave.narrativeFlags.Count; i++)
            {
                if (_currentSave.narrativeFlags[i].flagId == flagId)
                {
                    _currentSave.narrativeFlags[i].value = value;
                    return;
                }
            }

            _currentSave.narrativeFlags.Add(new NarrativeFlagDto { flagId = flagId, value = value });
        }

        private void HandleDialogueMutated(string entryId, string mutationId)
        {
            _currentSave ??= SaveValidator.CreateDefault();
            if (!_currentSave.mutatedLogIds.Contains(mutationId))
            {
                _currentSave.mutatedLogIds.Add(mutationId);
            }
        }
    }
}
