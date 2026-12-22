using NUnit.Framework;
using TheQuietCurator.AI;
using TheQuietCurator.AI.CuratorScript;
using TheQuietCurator.Core.State;

namespace TheQuietCurator.Tests.EditMode
{
    public sealed class CuratorScriptTests
    {
        [Test]
        public void Parse_ValidProgram_ExtractsStatesEntriesAndMutations()
        {
            const string source = @"
# Sample script
ENTRY note_1 ""Original text""

STATE Arrival {
    SAY ""Welcome.""
    ON interact(""desk_note"") -> Orientation
}

MUTATE mut_1 ON note_1 {
    WHEN dependency >= 25 AND look_away >= 2.5
    CUE TimestampMismatch
    TO ""Curated text""
}
";
            CuratorProgram program = CuratorScriptParser.Parse(source);

            Assert.AreEqual(1, program.Entries.Count);
            Assert.AreEqual("note_1", program.Entries[0].EntryId);
            Assert.AreEqual("Original text", program.Entries[0].OriginalText);

            Assert.AreEqual(1, program.States.Count);
            Assert.AreEqual(NarrativeState.Arrival, program.States[0].State);
            Assert.AreEqual(1, program.States[0].DialogueLines.Count);
            Assert.AreEqual(1, program.States[0].Transitions.Count);
            Assert.AreEqual(NarrativeState.Orientation, program.States[0].Transitions[0].NextState);

            Assert.AreEqual(1, program.Mutations.Count);
            Assert.AreEqual("mut_1", program.Mutations[0].MutationId);
            Assert.AreEqual(25f, program.Mutations[0].MinDependency);
            Assert.AreEqual(2.5f, program.Mutations[0].MinLookAwaySeconds);
            Assert.AreEqual(MutationCueType.TimestampMismatch, program.Mutations[0].Cue);
            Assert.AreEqual("Curated text", program.Mutations[0].NewText);
        }

        [Test]
        public void Parse_InvalidState_ThrowsCuratorParseExceptionWithLineNumber()
        {
            const string badSource = "STATE MadeUpState {\n}";
            var ex = Assert.Throws<CuratorParseException>(() => CuratorScriptParser.Parse(badSource));
            Assert.AreEqual(1, ex.LineNumber);
        }
    }
}
