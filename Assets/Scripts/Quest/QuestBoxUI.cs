using System.Collections.Generic;
using UnityEngine;

namespace NSC.Quest
{
    /// <summary>
    /// Attach this to the Quest Box panel (the scrollable area).
    /// Builds the quest list on start and refreshes it whenever QuestManager fires OnQuestsUpdated.
    /// Sub-quests are indented and can be collapsed/expanded by clicking the parent's toggle button.
    /// </summary>
    public class QuestBoxUI : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The 'Content' child of your Scroll View. Quest rows are spawned here.")]
        [SerializeField] private Transform _content;

        [Tooltip("Prefab for one quest row. Must have QuestEntryUI script on it.")]
        [SerializeField] private GameObject _questEntryPrefab;

        // All spawned rows (flat) so we can refresh them in one pass
        private List<QuestEntryUI> _spawnedEntries = new List<QuestEntryUI>();

        // ── Unity Lifecycle ───────────────────────────────────────────────────

        private void Start()
        {
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.OnQuestsUpdated += RefreshAll;
                BuildList();
            }
            else
            {
                Debug.LogWarning("[QuestBoxUI] QuestManager not found! Quest box will be empty.");
            }
        }

        private void OnDestroy()
        {
            if (QuestManager.Instance != null)
                QuestManager.Instance.OnQuestsUpdated -= RefreshAll;
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private void BuildList()
        {
            // Clear existing rows
            foreach (Transform child in _content)
                Destroy(child.gameObject);
            _spawnedEntries.Clear();

            // Spawn all top-level quests (sub-quests spawned recursively)
            foreach (var quest in QuestManager.Instance.Quests)
                SpawnEntry(quest, depth: 0, parent: null);
        }

        /// <summary>
        /// Spawns one row for <paramref name="quest"/>, links it to <paramref name="parent"/>,
        /// then recurses into sub-quests one level deeper.
        /// </summary>
        private void SpawnEntry(QuestSO quest, int depth, QuestEntryUI parent)
        {
            if (quest == null) return;

            var go = Instantiate(_questEntryPrefab, _content);
            var entry = go.GetComponent<QuestEntryUI>();

            if (entry != null)
            {
                entry.Initialize(quest, depth);
                _spawnedEntries.Add(entry);

                // Tell the parent about this direct child so toggling works
                if (parent != null)
                    parent.AddDirectChild(entry);
            }

            // Recurse — each sub-quest's parent is this entry
            if (quest.SubQuests != null)
            {
                foreach (var sub in quest.SubQuests)
                    SpawnEntry(sub, depth + 1, parent: entry);
            }
        }

        /// <summary>
        /// Called when QuestManager fires OnQuestsUpdated.
        /// Refreshes each row's done state without rebuilding the whole list.
        /// </summary>
        private void RefreshAll()
        {
            foreach (var entry in _spawnedEntries)
                entry.Refresh();
        }
    }
}
