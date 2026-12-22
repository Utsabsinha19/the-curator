using System.IO;
using TheQuietCurator.AI.CuratorScript;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace TheQuietCurator.Editor
{
    /// <summary>
    /// Imports .curator files directly into CuratorScriptAsset ScriptableObjects in Unity.
    /// </summary>
    [ScriptedImporter(1, "curator")]
    public sealed class CuratorScriptImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            string source = File.ReadAllText(ctx.assetPath);
            CuratorProgram program = null;

            try
            {
                program = CuratorScriptParser.Parse(source);
            }
            catch (CuratorParseException ex)
            {
                ctx.LogImportError($"[CuratorScript] {ctx.assetPath} -> {ex.Message}");
                program = new CuratorProgram();
            }

            var asset = ScriptableObject.CreateInstance<CuratorScriptAsset>();
            asset.Initialize(source, program);

            ctx.AddObjectToAsset("main", asset);
            ctx.SetMainObject(asset);
        }
    }
}
