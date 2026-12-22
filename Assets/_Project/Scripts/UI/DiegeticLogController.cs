using System.Text;
using TheQuietCurator.AI;
using TMPro;
using UnityEngine;

namespace TheQuietCurator.UI
{
    /// <summary>
    /// Renders the diegetic AI log on an in-world TextMeshPro surface and notifies DialogueLogMutator of visibility.
    /// </summary>
    public sealed class DiegeticLogController : MonoBehaviour
    {
        [SerializeField] private DialogueLogMutator logMutator;
        [SerializeField] private TMP_Text logTextMesh;

        private readonly StringBuilder _builder = new StringBuilder(512);

        public void SetLogOpen(bool open)
        {
            if (logMutator != null)
            {
                logMutator.SetLogVisibility(open);
            }

            if (open)
            {
                RefreshView();
            }
        }

        public void RefreshView()
        {
            if (logMutator == null || logTextMesh == null)
            {
                return;
            }

            _builder.Clear();
            var entries = logMutator.Entries;
            for (int i = 0; i < entries.Count; i++)
            {
                _builder.AppendLine(entries[i].CurrentText);
            }

            logTextMesh.text = _builder.ToString();
        }
    }
}
