using System.Collections.Generic;
using UnityEngine;

namespace NSC.Quest
{
    public enum QuestState
    {
        Unfinished,
        Done
    }

    /// <summary>
    /// One quest or sub-quest entry.
    /// Nest sub-quests inside the SubQuests list to create a tree.
    ///
    /// Example tree:
    ///   "Examine the Body"
    ///       |- "Brain"
    ///       |- "Heart"
    /// </summary>
    [CreateAssetMenu(fileName = "NewQuest", menuName = "NSC/Quest/Quest")]
    public class QuestSO : ScriptableObject
    {
        [Tooltip("Unique identifier used by QuestManager.CompleteQuest().")]
        public string QuestID;

        [Tooltip("Text shown in the quest list.")]
        public string Description;

        [Header("Player Guidance")]
        [Tooltip("Short objective text shown in the compact quest tracker. Falls back to Description when empty.")]
        [TextArea(1, 2)]
        public string ObjectiveText;

        [Tooltip("Optional extra guidance shown when the player hovers or clicks the quest row. Falls back to Description when empty.")]
        [TextArea(2, 5)]
        public string TutorText;

        [Tooltip("Current state of this quest. The game updates this at runtime.")]
        public QuestState State = QuestState.Unfinished;

        [Tooltip("Optional child quests. Shown indented below this quest in the UI.")]
        public List<QuestSO> SubQuests = new List<QuestSO>();

        [Header("Auto Complete")]
        [Tooltip("If enabled, this quest auto-completes when all listed clue IDs have been collected.")]
        public bool AutoCompleteFromClues;

        [Tooltip("All listed clue IDs must be collected before this quest auto-completes.")]
        public List<string> RequiredClueIDs = new List<string>();

        public string DisplayText => string.IsNullOrWhiteSpace(ObjectiveText) ? Description : ObjectiveText;
        public string GuidanceText => string.IsNullOrWhiteSpace(TutorText) ? Description : TutorText;

        /// <summary>Resets this quest and all sub-quests to Unfinished.</summary>
        public void ResetState()
        {
            State = QuestState.Unfinished;
            foreach (var sub in SubQuests)
                if (sub != null) sub.ResetState();
        }
    }
}
