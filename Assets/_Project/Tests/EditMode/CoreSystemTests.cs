using System.Collections.Generic;
using NUnit.Framework;
using TheQuietCurator.AI;
using TheQuietCurator.Core.State;
using TheQuietCurator.Persistence;
using UnityEngine;

namespace TheQuietCurator.Tests.EditMode
{
    public sealed class CoreSystemTests
    {
        [Test]
        public void DependencyScore_ClampsToZeroAndHundred()
        {
            var model = new DependencyModel(initialScore: 50f);

            model.ApplyDelta(150f);
            Assert.AreEqual(100f, model.Score);

            model.ApplyDelta(-250f);
            Assert.AreEqual(0f, model.Score);
        }

        [Test]
        public void HesitationAverage_HandlesZeroSamples()
        {
            var model = new DependencyModel();
            Assert.AreEqual(0, model.HesitationSampleCount);
            Assert.AreEqual(0.0, model.AverageHesitationSeconds);

            model.RecordHesitation(2.5);
            model.RecordHesitation(1.5);
            Assert.AreEqual(2, model.HesitationSampleCount);
            Assert.AreEqual(2.0, model.AverageHesitationSeconds, 0.0001);
        }

        [Test]
        public void SaveValidator_SanitizesInvalidValuesAndDefaults()
        {
            var invalid = new SaveDataDto
            {
                schemaVersion = 0,
                playthroughCount = -3,
                dependencyScore = 145f,
                preferredPerception = "InvalidMode",
                averageHesitationSeconds = double.NaN,
                hesitationSampleCount = 0
            };

            SaveDataDto sanitized = SaveValidator.ValidateAndSanitize(invalid);

            Assert.AreEqual(1, sanitized.schemaVersion);
            Assert.AreEqual(1, sanitized.playthroughCount);
            Assert.AreEqual(100f, sanitized.dependencyScore);
            Assert.AreEqual(PerceptionMode.RawReality.ToString(), sanitized.preferredPerception);
            Assert.AreEqual(0.0, sanitized.averageHesitationSeconds);
        }

        [Test]
        public void SaveMigrator_MigratesOlderVersionToCurrent()
        {
            var oldSave = new SaveDataDto { schemaVersion = 0, dependencyScore = 35f };
            SaveDataDto migrated = SaveMigrator.MigrateToCurrent(oldSave);

            Assert.AreEqual(SaveDataDto.CurrentSchemaVersion, migrated.schemaVersion);
            Assert.AreEqual(35f, migrated.dependencyScore);
        }

        [Test]
        public void DialogueMutation_RejectsVisibleOrActivelyReadText()
        {
            var entry = new DialogueLogEntry
            {
                EntryId = "note_1",
                OriginalText = "Do not open the door after midnight.",
                CurrentText = "Do not open the door after midnight.",
                IsMutated = false
            };

            var rule = new DialogueMutationRule
            {
                MutationId = "mut_1",
                TargetEntryId = "note_1",
                NewText = "The door is available whenever you feel ready.",
                MinDependencyScore = 20f,
                MinLookAwaySeconds = 2f
            };

            Assert.IsFalse(DialogueLogMutator.CanMutate(entry, rule, isLogVisible: true, isActivelyReading: false, unobservedSeconds: 5f, dependencyScore: 40f));
            Assert.IsFalse(DialogueLogMutator.CanMutate(entry, rule, isLogVisible: false, isActivelyReading: true, unobservedSeconds: 5f, dependencyScore: 40f));
            Assert.IsFalse(DialogueLogMutator.CanMutate(entry, rule, isLogVisible: false, isActivelyReading: false, unobservedSeconds: 1f, dependencyScore: 40f));
            Assert.IsTrue(DialogueLogMutator.CanMutate(entry, rule, isLogVisible: false, isActivelyReading: false, unobservedSeconds: 3f, dependencyScore: 40f));
        }

        [Test]
        public void NarrativeStateMachine_RejectsInvalidStateJumps()
        {
            var sm = new NarrativeStateMachine(NarrativeState.Arrival);

            Assert.IsFalse(sm.TryTransitionTo(NarrativeState.SliceComplete));
            Assert.AreEqual(NarrativeState.Arrival, sm.CurrentState);

            Assert.IsTrue(sm.TryTransitionTo(NarrativeState.Orientation));
            Assert.AreEqual(NarrativeState.Orientation, sm.CurrentState);
        }

        [Test]
        public void NarrativeRule_RespectsPrerequisitesCooldownAndSafetyGate()
        {
            var rule = ScriptableObject.CreateInstance<NarrativeRuleDefinitionSO>();
            rule.ruleId = "rule_test";
            rule.requiredState = NarrativeState.Orientation;
            rule.minDependency = 20f;
            rule.maxDependency = 80f;
            rule.cooldownSeconds = 10f;
            rule.requiredFlag = "inspected_note";
            rule.blocksCriticalClue = true;
            rule.fallbackRouteFlag = "fallback_available";

            var flags = new Dictionary<string, bool>();

            // NAR-01: Prerequisites missing
            Assert.IsFalse(NarrativeDirector.IsRuleEligible(rule, NarrativeState.Orientation, 30f, flags, 20.0, 0.0, false));

            flags["inspected_note"] = true;
            // NAR-03: Critical clue at risk without fallback
            Assert.IsFalse(NarrativeDirector.IsRuleEligible(rule, NarrativeState.Orientation, 30f, flags, 20.0, 0.0, false));

            flags["fallback_available"] = true;
            // NAR-02: Cooldown active
            Assert.IsFalse(NarrativeDirector.IsRuleEligible(rule, NarrativeState.Orientation, 30f, flags, 20.0, 15.0, true));

            // All gates satisfied
            Assert.IsTrue(NarrativeDirector.IsRuleEligible(rule, NarrativeState.Orientation, 30f, flags, 30.0, 15.0, true));

            Object.DestroyImmediate(rule);
        }

        [Test]
        public void NarrativeVariables_ClampsAndTracksIndependently()
        {
            var vars = new NarrativeVariables();
            vars.AddCuratorTrust(150);
            Assert.AreEqual(100, vars.curatorTrust);

            vars.AddIndependentAction(-20);
            Assert.AreEqual(0, vars.independentActions);

            vars.RecordComparison();
            Assert.AreEqual(1, vars.comparisonCount);

            vars.MarkEventCompleted("P1_NOTE_INSPECTED");
            vars.MarkEventCompleted("P1_NOTE_INSPECTED");
            Assert.AreEqual(1, vars.completedEvents.Count);
        }
    }
}
