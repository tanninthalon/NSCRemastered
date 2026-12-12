using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using NSC.UI.Popup;
using NSC.UI.Report;

namespace NSC.Quest
{
    public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        [Header("Quests")]
        [Tooltip("Template quest assets for the current case. Runtime copies are created from these on Awake.")]
        [FormerlySerializedAs("_quests")]
        [SerializeField] private List<QuestSO> _questTemplates = new List<QuestSO>();

        [Header("Quest Completion Cue")]
        [Tooltip("Show a popup automatically whenever a quest becomes complete.")]
        [SerializeField] private bool _showQuestCompletionCue = true;
        [Tooltip("Optional fully custom popup. When assigned, it is shown instead of the text popup below.")]
        [SerializeField] private PopupBase _questCompletionPopupPrefab;
        [Tooltip("Optional text popup prefab. Leave empty to use PopupManager's Default Text Popup Prefab.")]
        [SerializeField] private TextPopupController _questCompletionTextPopupPrefab;
        [TextArea(1, 3)]
        [SerializeField] private string _questCompletionCueText = "Quest completed: {quest}";
        [SerializeField] private PopupPlacement _questCompletionCuePlacement = PopupPlacement.Center;
        [SerializeField] private Vector2 _questCompletionCueOffset = Vector2.zero;
        [SerializeField] private float _questCompletionCueDuration = -1f;
        [SerializeField] private bool _closeExistingQuestCompletionCue = true;

        /// <summary>
        /// Requests completion for a quest in the active runtime tree.
        /// Returns false only when no active manager or matching quest exists.
        /// </summary>
        public static bool RequestQuestComplete(string questID)
        {
            if (Instance == null)
            {
                Debug.LogWarning($"[QuestManager] Cannot complete '{questID}': no active QuestManager exists.");
                return false;
            }

            return Instance.TryCompleteQuest(questID);
        }

        public event Action OnQuestsUpdated;

        public IReadOnlyList<QuestSO> Quests => _runtimeQuests;

        private readonly Dictionary<string, QuestSO> _cache = new Dictionary<string, QuestSO>();
        private readonly Dictionary<QuestSO, QuestSO> _parentByQuest = new Dictionary<QuestSO, QuestSO>();
        private readonly List<QuestSO> _runtimeQuests = new List<QuestSO>();
        private bool _isSubscribedToReportUpdates;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateRuntimeQuestCopies();
            BuildCache();
        }

        private void OnEnable()
        {
            SubscribeToReportUpdates();
        }

        private void Start()
        {
            // Components on the persistent Manager object can enable before the
            // ReportManager has assigned Instance. Retry after initialization.
            SubscribeToReportUpdates();
        }

        private void OnDisable()
        {
            UnsubscribeFromReportUpdates();
        }

        private void OnDestroy()
        {
            UnsubscribeFromReportUpdates();
            ReleaseRuntimeQuestCopies();
        }

        private void SubscribeToReportUpdates()
        {
            if (_isSubscribedToReportUpdates || ReportManager.Instance == null)
                return;

            ReportManager.Instance.OnReportUpdated += HandleReportUpdated;
            _isSubscribedToReportUpdates = true;

            // Cover clues collected during initialization before this listener bound.
            HandleReportUpdated();
        }

        private void UnsubscribeFromReportUpdates()
        {
            if (!_isSubscribedToReportUpdates)
                return;

            if (ReportManager.Instance != null)
                ReportManager.Instance.OnReportUpdated -= HandleReportUpdated;

            _isSubscribedToReportUpdates = false;
        }

        private void BuildCache()
        {
            _cache.Clear();
            _parentByQuest.Clear();

            foreach (QuestSO quest in _runtimeQuests)
                RegisterRecursive(quest, null);
        }

        private void CreateRuntimeQuestCopies()
        {
            ReleaseRuntimeQuestCopies();
            _runtimeQuests.Clear();

            foreach (QuestSO template in _questTemplates)
            {
                QuestSO runtimeQuest = CloneQuestTree(template);
                if (runtimeQuest != null)
                    _runtimeQuests.Add(runtimeQuest);
            }
        }

        private QuestSO CloneQuestTree(QuestSO source)
        {
            if (source == null)
                return null;

            QuestSO copy = ScriptableObject.CreateInstance<QuestSO>();
            copy.name = $"{source.name} (Runtime)";
            copy.QuestID = source.QuestID;
            copy.Description = source.Description;
            copy.State = source.State;
            copy.AutoCompleteFromClues = source.AutoCompleteFromClues;
            copy.RequiredClueIDs = new List<string>(source.RequiredClueIDs);
            copy.SubQuests = new List<QuestSO>();

            foreach (QuestSO subQuest in source.SubQuests)
            {
                QuestSO clonedSubQuest = CloneQuestTree(subQuest);
                if (clonedSubQuest != null)
                    copy.SubQuests.Add(clonedSubQuest);
            }

            return copy;
        }

        private void ReleaseRuntimeQuestCopies()
        {
            foreach (QuestSO quest in _runtimeQuests)
                DestroyQuestTree(quest);
        }

        private void DestroyQuestTree(QuestSO quest)
        {
            if (quest == null)
                return;

            foreach (QuestSO subQuest in quest.SubQuests)
                DestroyQuestTree(subQuest);

            Destroy(quest);
        }

        private void RegisterRecursive(QuestSO quest, QuestSO parent)
        {
            if (quest == null)
                return;

            _parentByQuest[quest] = parent;

            if (!string.IsNullOrEmpty(quest.QuestID))
            {
                if (_cache.ContainsKey(quest.QuestID))
                    Debug.LogWarning($"[QuestManager] Duplicate QuestID: '{quest.QuestID}'. Ignoring duplicate.");
                else
                    _cache[quest.QuestID] = quest;
            }

            foreach (QuestSO sub in quest.SubQuests)
                RegisterRecursive(sub, quest);
        }

        public bool TryCompleteQuest(string questID)
        {
            if (string.IsNullOrEmpty(questID))
                return false;

            if (!_cache.TryGetValue(questID, out QuestSO quest))
            {
                Debug.LogWarning($"[QuestManager] No quest found with ID: '{questID}'");
                return false;
            }

            if (quest.State == QuestState.Done)
                return true;

            CompleteQuestAndParentsIfNeeded(quest);
            OnQuestsUpdated?.Invoke();
            return true;
        }

        /// <summary>
        /// Development helper that completes the whole runtime quest tree in one refresh.
        /// Individual completion popups are intentionally skipped to avoid flooding the UI.
        /// </summary>
        public int CompleteAllQuests()
        {
            int completedCount = 0;

            for (int i = 0; i < _runtimeQuests.Count; i++)
                completedCount += MarkQuestTreeDone(_runtimeQuests[i]);

            if (completedCount > 0)
                OnQuestsUpdated?.Invoke();

            Debug.Log($"[QuestManager] Developer shortcut completed {completedCount} remaining quests.");
            return completedCount;
        }

        private static int MarkQuestTreeDone(QuestSO quest)
        {
            if (quest == null)
                return 0;

            int completedCount = 0;
            for (int i = 0; i < quest.SubQuests.Count; i++)
                completedCount += MarkQuestTreeDone(quest.SubQuests[i]);

            if (quest.State != QuestState.Done)
            {
                quest.State = QuestState.Done;
                completedCount++;
            }

            return completedCount;
        }

        private void HandleReportUpdated()
        {
            bool anyQuestCompleted = false;

            foreach (QuestSO quest in _runtimeQuests)
            {
                if (TryAutoCompleteQuestTree(quest))
                    anyQuestCompleted = true;
            }

            if (anyQuestCompleted)
                OnQuestsUpdated?.Invoke();
        }

        private bool TryAutoCompleteQuestTree(QuestSO quest)
        {
            if (quest == null)
                return false;

            bool anyQuestCompleted = false;

            for (int i = 0; i < quest.SubQuests.Count; i++)
            {
                if (TryAutoCompleteQuestTree(quest.SubQuests[i]))
                    anyQuestCompleted = true;
            }

            if (quest.State != QuestState.Done && ShouldAutoCompleteFromClues(quest))
            {
                CompleteQuestAndParentsIfNeeded(quest);
                anyQuestCompleted = true;
            }

            return anyQuestCompleted;
        }

        private bool ShouldAutoCompleteFromClues(QuestSO quest)
        {
            if (quest == null || !quest.AutoCompleteFromClues || ReportManager.Instance == null)
                return false;

            if (quest.RequiredClueIDs == null || quest.RequiredClueIDs.Count == 0)
                return false;

            for (int i = 0; i < quest.RequiredClueIDs.Count; i++)
            {
                string clueID = quest.RequiredClueIDs[i];
                if (string.IsNullOrWhiteSpace(clueID))
                    continue;

                if (!ReportManager.Instance.HasCollectedClue(clueID))
                    return false;
            }

            return true;
        }

        private void CompleteQuestAndParentsIfNeeded(QuestSO quest)
        {
            if (quest == null || quest.State == QuestState.Done)
                return;

            quest.State = QuestState.Done;
            Debug.Log($"[QuestManager] Quest completed: '{quest.QuestID}'");
            ShowQuestCompletionCue(quest);

            QuestSO current = quest;
            while (_parentByQuest.TryGetValue(current, out QuestSO parent) && parent != null)
            {
                if (parent.State == QuestState.Done || !AreAllSubQuestsDone(parent))
                    break;

                parent.State = QuestState.Done;
                Debug.Log($"[QuestManager] Parent quest auto-completed: '{parent.QuestID}'");
                ShowQuestCompletionCue(parent);
                current = parent;
            }
        }

        private void ShowQuestCompletionCue(QuestSO quest)
        {
            if (!_showQuestCompletionCue || quest == null || PopupManager.Instance == null)
                return;

            if (_questCompletionPopupPrefab != null)
            {
                PopupManager.Instance.ShowPopup(
                    _questCompletionPopupPrefab,
                    _questCompletionCuePlacement,
                    _questCompletionCueOffset,
                    _closeExistingQuestCompletionCue);
                return;
            }

            if (string.IsNullOrWhiteSpace(_questCompletionCueText))
                return;

            string displayName = string.IsNullOrWhiteSpace(quest.Description)
                ? quest.QuestID
                : quest.Description;
            string cueText = _questCompletionCueText.Replace("{quest}", displayName ?? string.Empty);

            if (_questCompletionTextPopupPrefab != null)
            {
                PopupManager.Instance.ShowTextPopup(
                    _questCompletionTextPopupPrefab,
                    cueText,
                    _questCompletionCuePlacement,
                    _questCompletionCueOffset,
                    _closeExistingQuestCompletionCue,
                    _questCompletionCueDuration);
                return;
            }

            PopupManager.Instance.ShowTextPopup(
                cueText,
                _questCompletionCuePlacement,
                _questCompletionCueOffset,
                _closeExistingQuestCompletionCue,
                _questCompletionCueDuration);
        }

        private static bool AreAllSubQuestsDone(QuestSO quest)
        {
            if (quest == null || quest.SubQuests == null || quest.SubQuests.Count == 0)
                return false;

            for (int i = 0; i < quest.SubQuests.Count; i++)
            {
                QuestSO subQuest = quest.SubQuests[i];
                if (subQuest == null || subQuest.State != QuestState.Done)
                    return false;
            }

            return true;
        }
    }
}
