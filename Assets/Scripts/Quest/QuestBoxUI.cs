using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NSC.Quest
{
    /// <summary>
    /// Attach this to the Quest Box panel (the scrollable area).
    /// Builds the quest list on start and refreshes it whenever QuestManager fires OnQuestsUpdated.
    /// Sub-quests are indented and can be collapsed/expanded by clicking the parent's toggle button.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class QuestBoxUI : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The 'Content' child of your Scroll View. Quest rows are spawned here.")]
        [SerializeField] private Transform _content;

        [Tooltip("Prefab for one quest row. Must have QuestEntryUI script on it.")]
        [SerializeField] private GameObject _questEntryPrefab;

        [Header("Scene-Matched Style")]
        [SerializeField] private bool _applySceneMatchedStyle = true;

        [SerializeField] private Color _panelTint = new Color(0.18f, 0.20f, 0.20f, 0.56f);
        [SerializeField] private Color _scrollAreaTint = new Color(0.035f, 0.04f, 0.04f, 0.34f);
        [SerializeField] private Color _titleTint = new Color(0.88f, 0.93f, 0.92f, 1f);
        [SerializeField] private Color _scrollTrackTint = new Color(0.72f, 0.76f, 0.74f, 0.22f);
        [SerializeField] private Color _scrollHandleTint = new Color(0.92f, 0.95f, 0.93f, 0.86f);

        // All spawned rows (flat) so we can refresh them in one pass
        private readonly List<QuestEntryUI> _spawnedEntries = new List<QuestEntryUI>();
        private ScrollRect _scrollRect;
        private Coroutine _buildRoutine;
        private QuestManager _subscribedQuestManager;

        // ── Unity Lifecycle ───────────────────────────────────────────────────

        private void Start()
        {
            ApplySceneMatchedStyle();

            TrySubscribeQuestManager();
            StartBuildRoutine();
        }

        private void OnDestroy()
        {
            if (_buildRoutine != null)
                StopCoroutine(_buildRoutine);

            UnsubscribeQuestManager();
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private void BuildList()
        {
            if (_content == null || _questEntryPrefab == null || QuestManager.Instance == null)
            {
                Debug.LogWarning("[QuestBoxUI] Missing content, prefab, or QuestManager. Quest list cannot be built.");
                return;
            }

            if (QuestManager.Instance.Quests == null || QuestManager.Instance.Quests.Count == 0)
            {
                Debug.LogWarning("[QuestBoxUI] QuestManager has no quests to show yet.");
                return;
            }

            // Clear existing rows
            foreach (Transform child in _content)
                Destroy(child.gameObject);
            _spawnedEntries.Clear();

            // Spawn all top-level quests (sub-quests spawned recursively)
            foreach (var quest in QuestManager.Instance.Quests)
                SpawnEntry(quest, depth: 0, parent: null);

            ForceRebuildQuestLayout();
            NormalizeScrollPosition();
        }

        private void StartBuildRoutine()
        {
            if (_buildRoutine != null)
                StopCoroutine(_buildRoutine);

            _buildRoutine = StartCoroutine(BuildWhenReady());
        }

        private IEnumerator BuildWhenReady()
        {
            for (int i = 0; i < 180; i++)
            {
                TrySubscribeQuestManager();

                if (QuestManager.Instance != null && QuestManager.Instance.Quests != null && QuestManager.Instance.Quests.Count > 0)
                    break;

                yield return null;
            }

            if (QuestManager.Instance == null || QuestManager.Instance.Quests == null || QuestManager.Instance.Quests.Count == 0)
            {
                Debug.LogWarning("[QuestBoxUI] Quest list was not built because no quests were available.");
                _buildRoutine = null;
                yield break;
            }

            BuildList();

            // Let Unity finish the Destroy/Instantiate/layout pass, then rebuild once more.
            yield return null;
            ForceRebuildQuestLayout();
            NormalizeScrollPosition();

            _buildRoutine = null;
        }

        private void TrySubscribeQuestManager()
        {
            QuestManager manager = QuestManager.Instance;
            if (manager == null || _subscribedQuestManager == manager)
                return;

            UnsubscribeQuestManager();
            _subscribedQuestManager = manager;
            _subscribedQuestManager.OnQuestsUpdated += RefreshAll;
        }

        private void UnsubscribeQuestManager()
        {
            if (_subscribedQuestManager == null)
                return;

            _subscribedQuestManager.OnQuestsUpdated -= RefreshAll;
            _subscribedQuestManager = null;
        }

        /// <summary>
        /// Spawns one row for <paramref name="quest"/>, links it to <paramref name="parent"/>,
        /// then recurses into sub-quests one level deeper.
        /// </summary>
        private void SpawnEntry(QuestSO quest, int depth, QuestEntryUI parent)
        {
            if (quest == null) return;

            var go = Instantiate(_questEntryPrefab, _content);
            NormalizeSpawnedRowTransform(go);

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

        private void NormalizeSpawnedRowTransform(GameObject row)
        {
            if (row == null)
                return;

            row.SetActive(true);

            RectTransform rowRect = row.transform as RectTransform;
            if (rowRect != null)
            {
                rowRect.anchorMin = new Vector2(0f, 1f);
                rowRect.anchorMax = new Vector2(1f, 1f);
                rowRect.pivot = new Vector2(0f, 1f);
                rowRect.localScale = Vector3.one;
                rowRect.anchoredPosition = Vector2.zero;
                rowRect.sizeDelta = new Vector2(0f, Mathf.Max(rowRect.sizeDelta.y, 34f));
            }

            CanvasGroup canvasGroup = row.GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }
        }

        private void ApplySceneMatchedStyle()
        {
            if (!_applySceneMatchedStyle)
                return;

            Image panelImage = GetComponent<Image>();
            if (panelImage != null)
                panelImage.color = _panelTint;

            _scrollRect = GetComponentInChildren<ScrollRect>(true);
            if (_scrollRect == null)
                return;

            Image scrollBackground = _scrollRect.GetComponent<Image>();
            if (scrollBackground != null)
            {
                scrollBackground.color = _scrollAreaTint;
                scrollBackground.raycastTarget = true;
            }

            RectTransform viewport = _scrollRect.viewport;
            if (viewport != null)
            {
                Image viewportImage = viewport.GetComponent<Image>();
                if (viewportImage != null)
                {
                    // The Mask needs an opaque graphic to write a reliable stencil.
                    // showMaskGraphic=false keeps it invisible while still letting rows render.
                    Color maskColor = viewportImage.color;
                    maskColor.a = 1f;
                    viewportImage.color = maskColor;
                    viewportImage.enabled = true;
                    viewportImage.raycastTarget = false;
                }

                Mask viewportMask = viewport.GetComponent<Mask>();
                if (viewportMask != null)
                    viewportMask.showMaskGraphic = false;
            }

            ApplyContentLayoutStyle();
            ApplyScrollbarStyle(_scrollRect.verticalScrollbar);
            ApplyTitleStyle();
        }

        private void ApplyContentLayoutStyle()
        {
            if (_content == null)
                return;

            VerticalLayoutGroup layout = _content.GetComponent<VerticalLayoutGroup>();
            if (layout != null)
            {
                layout.padding.left = Mathf.Max(layout.padding.left, 8);
                layout.padding.right = Mathf.Max(layout.padding.right, 6);
                layout.padding.top = Mathf.Clamp(layout.padding.top, 8, 18);
                layout.padding.bottom = Mathf.Max(layout.padding.bottom, 8);
                layout.spacing = Mathf.Max(layout.spacing, 2f);
                layout.childAlignment = TextAnchor.UpperLeft;
                layout.childControlWidth = true;
                layout.childControlHeight = true;
                layout.childForceExpandWidth = true;
                layout.childForceExpandHeight = false;
            }

            ContentSizeFitter fitter = _content.GetComponent<ContentSizeFitter>();
            if (fitter != null)
            {
                fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
        }

        private void ApplyScrollbarStyle(Scrollbar scrollbar)
        {
            if (scrollbar == null)
                return;

            RectTransform scrollbarRect = scrollbar.transform as RectTransform;
            if (scrollbarRect != null)
            {
                scrollbarRect.anchorMin = new Vector2(1f, 0f);
                scrollbarRect.anchorMax = new Vector2(1f, 1f);
                scrollbarRect.pivot = new Vector2(1f, 1f);
                scrollbarRect.anchoredPosition = Vector2.zero;
                scrollbarRect.sizeDelta = new Vector2(13f, -4f);
            }

            Image track = scrollbar.GetComponent<Image>();
            if (track != null)
                track.color = _scrollTrackTint;

            Image handle = scrollbar.targetGraphic as Image;
            if (handle != null)
                handle.color = _scrollHandleTint;

            ColorBlock colors = scrollbar.colors;
            colors.normalColor = _scrollHandleTint;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.94f);
            colors.pressedColor = new Color(0.82f, 0.88f, 0.86f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.5f, 0.54f, 0.52f, 0.28f);
            scrollbar.colors = colors;
        }

        private void ApplyTitleStyle()
        {
            TextMeshProUGUI title = FindTitleText();
            if (title == null)
                return;

            title.text = "Case tasks";
            title.color = _titleTint;
            title.fontSize = 28f;
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.MidlineLeft;
            title.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -15f);
            titleRect.sizeDelta = new Vector2(-42f, 42f);
        }

        /// <summary>
        /// Called when QuestManager fires OnQuestsUpdated.
        /// Refreshes each row's done state without rebuilding the whole list.
        /// </summary>
        private void RefreshAll()
        {
            if (_spawnedEntries.Count == 0 && QuestManager.Instance != null && QuestManager.Instance.Quests.Count > 0)
            {
                StartBuildRoutine();
                return;
            }

            foreach (var entry in _spawnedEntries)
                entry.Refresh();

            ForceRebuildQuestLayout();
        }

        private TextMeshProUGUI FindTitleText()
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                TextMeshProUGUI text = texts[i];
                if (text == null)
                    continue;

                if (_content != null && text.transform.IsChildOf(_content))
                    continue;

                if (_scrollRect != null && text.transform.IsChildOf(_scrollRect.transform))
                    continue;

                return text;
            }

            return null;
        }

        private void NormalizeScrollPosition()
        {
            if (_scrollRect == null)
                return;

            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void ForceRebuildQuestLayout()
        {
            Canvas.ForceUpdateCanvases();

            if (_content is RectTransform contentRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

            if (_scrollRect != null)
            {
                if (_scrollRect.viewport != null)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.viewport);

                if (_scrollRect.transform is RectTransform scrollRect)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect);
            }

            if (transform is RectTransform panelRect)
                LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);

            Canvas.ForceUpdateCanvases();
        }
    }
}
