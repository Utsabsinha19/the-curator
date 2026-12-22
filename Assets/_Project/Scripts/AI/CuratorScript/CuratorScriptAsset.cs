using UnityEngine;

namespace TheQuietCurator.AI.CuratorScript
{
    /// <summary>
    /// Compiled ScriptableObject asset produced by importing a .curator DSL file.
    /// </summary>
    public sealed class CuratorScriptAsset : ScriptableObject
    {
        [TextArea(6, 20)]
        [SerializeField] private string rawSource;
        [SerializeField] private CuratorProgram compiledProgram;

        public string RawSource => rawSource;
        public CuratorProgram CompiledProgram => compiledProgram;

        public void Initialize(string source, CuratorProgram program)
        {
            rawSource = source;
            compiledProgram = program;
        }
    }
}
