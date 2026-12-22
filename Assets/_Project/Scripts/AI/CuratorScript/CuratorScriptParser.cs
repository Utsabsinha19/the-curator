using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TheQuietCurator.Core.State;

namespace TheQuietCurator.AI.CuratorScript
{
    public sealed class CuratorParseException : Exception
    {
        public int LineNumber { get; }

        public CuratorParseException(int lineNumber, string message)
            : base($"Line {lineNumber}: {message}")
        {
            LineNumber = lineNumber;
        }
    }

    /// <summary>
    /// Deterministic parser for CuraScript (.curator), a compact narrative and mutation DSL
    /// designed specifically for The Quiet Curator.
    /// </summary>
    public static class CuratorScriptParser
    {
        private static readonly Regex EntryRegex =
            new Regex(@"^ENTRY\s+([A-Za-z0-9_]+)\s+""([^""]*)""$", RegexOptions.Compiled);

        private static readonly Regex StateHeaderRegex =
            new Regex(@"^STATE\s+([A-Za-z0-9_]+)\s*\{$", RegexOptions.Compiled);

        private static readonly Regex OnTransitionRegex =
            new Regex(@"^ON\s+([A-Za-z0-9_]+)\(""([^""]*)""\)\s*->\s*([A-Za-z0-9_]+)$", RegexOptions.Compiled);

        private static readonly Regex SayRegex =
            new Regex(@"^SAY\s+""([^""]*)""$", RegexOptions.Compiled);

        private static readonly Regex MutateHeaderRegex =
            new Regex(@"^MUTATE\s+([A-Za-z0-9_]+)\s+ON\s+([A-Za-z0-9_]+)\s*\{$", RegexOptions.Compiled);

        private static readonly Regex WhenRegex =
            new Regex(@"^WHEN\s+dependency\s*>=\s*([0-9]+(?:\.[0-9]+)?)\s+AND\s+look_away\s*>=\s*([0-9]+(?:\.[0-9]+)?)$", RegexOptions.Compiled);

        private static readonly Regex CueRegex =
            new Regex(@"^CUE\s+([A-Za-z0-9_]+)$", RegexOptions.Compiled);

        private static readonly Regex ToRegex =
            new Regex(@"^TO\s+""([^""]*)""$", RegexOptions.Compiled);

        public static CuratorProgram Parse(string source)
        {
            var program = new CuratorProgram();
            if (string.IsNullOrWhiteSpace(source))
            {
                return program;
            }

            string[] lines = source.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            CuratorStateDecl currentState = null;
            CuratorMutateDecl currentMutate = null;

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNum = i + 1;
                string line = lines[i].Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                if (line == "}")
                {
                    if (currentState != null)
                    {
                        program.States.Add(currentState);
                        currentState = null;
                        continue;
                    }

                    if (currentMutate != null)
                    {
                        if (string.IsNullOrEmpty(currentMutate.NewText))
                        {
                            throw new CuratorParseException(lineNum, $"MUTATE '{currentMutate.MutationId}' is missing a TO \"...\" clause.");
                        }
                        program.Mutations.Add(currentMutate);
                        currentMutate = null;
                        continue;
                    }

                    throw new CuratorParseException(lineNum, "Unexpected closing brace '}'.");
                }

                if (currentState != null)
                {
                    ParseStateBodyLine(lineNum, line, currentState);
                    continue;
                }

                if (currentMutate != null)
                {
                    ParseMutateBodyLine(lineNum, line, currentMutate);
                    continue;
                }

                Match entryMatch = EntryRegex.Match(line);
                if (entryMatch.Success)
                {
                    program.Entries.Add(new CuratorEntryDecl
                    {
                        EntryId = entryMatch.Groups[1].Value,
                        OriginalText = entryMatch.Groups[2].Value
                    });
                    continue;
                }

                Match stateMatch = StateHeaderRegex.Match(line);
                if (stateMatch.Success)
                {
                    if (!Enum.TryParse<NarrativeState>(stateMatch.Groups[1].Value, out NarrativeState parsedState))
                    {
                        throw new CuratorParseException(lineNum, $"Unknown NarrativeState '{stateMatch.Groups[1].Value}'.");
                    }

                    currentState = new CuratorStateDecl { State = parsedState };
                    continue;
                }

                Match mutateMatch = MutateHeaderRegex.Match(line);
                if (mutateMatch.Success)
                {
                    currentMutate = new CuratorMutateDecl
                    {
                        MutationId = mutateMatch.Groups[1].Value,
                        TargetEntryId = mutateMatch.Groups[2].Value
                    };
                    continue;
                }

                throw new CuratorParseException(lineNum, $"Unrecognized statement: '{line}'.");
            }

            if (currentState != null || currentMutate != null)
            {
                throw new CuratorParseException(lines.Length, "Unterminated block; missing closing '}'.");
            }

            return program;
        }

        private static void ParseStateBodyLine(int lineNum, string line, CuratorStateDecl state)
        {
            Match onMatch = OnTransitionRegex.Match(line);
            if (onMatch.Success)
            {
                if (!Enum.TryParse<NarrativeState>(onMatch.Groups[3].Value, out NarrativeState nextState))
                {
                    throw new CuratorParseException(lineNum, $"Unknown target NarrativeState '{onMatch.Groups[3].Value}'.");
                }

                state.Transitions.Add(new CuratorTransitionDecl
                {
                    TriggerEvent = onMatch.Groups[1].Value,
                    TargetId = onMatch.Groups[2].Value,
                    NextState = nextState
                });
                return;
            }

            Match sayMatch = SayRegex.Match(line);
            if (sayMatch.Success)
            {
                state.DialogueLines.Add(sayMatch.Groups[1].Value);
                return;
            }

            throw new CuratorParseException(lineNum, $"Invalid statement inside STATE block: '{line}'.");
        }

        private static void ParseMutateBodyLine(int lineNum, string line, CuratorMutateDecl mutate)
        {
            Match whenMatch = WhenRegex.Match(line);
            if (whenMatch.Success)
            {
                mutate.MinDependency = float.Parse(whenMatch.Groups[1].Value, CultureInfo.InvariantCulture);
                mutate.MinLookAwaySeconds = float.Parse(whenMatch.Groups[2].Value, CultureInfo.InvariantCulture);
                return;
            }

            Match cueMatch = CueRegex.Match(line);
            if (cueMatch.Success)
            {
                if (!Enum.TryParse<MutationCueType>(cueMatch.Groups[1].Value, out MutationCueType cue))
                {
                    throw new CuratorParseException(lineNum, $"Unknown MutationCueType '{cueMatch.Groups[1].Value}'.");
                }

                mutate.Cue = cue;
                return;
            }

            Match toMatch = ToRegex.Match(line);
            if (toMatch.Success)
            {
                mutate.NewText = toMatch.Groups[1].Value;
                return;
            }

            throw new CuratorParseException(lineNum, $"Invalid statement inside MUTATE block: '{line}'.");
        }
    }
}
