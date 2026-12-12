using System.Collections.Generic;
using UnityEngine;

namespace NSC.UI.Report
{
    /// <summary>
    /// Master controller for the case file's Chrome-style tab bar + page area.
    ///
    /// Setup in the Unity Inspector:
    ///   _tabBar         — the horizontal layout group that holds tabs (HorizontalLayoutGroup)
    ///   _mainTabButton  — the always-visible "Main" tab button (assign directly)
    ///   _mainPage       — the existing ReportPaperDisplay GameObject
    ///   _pagesParent    — the parent under which organ pages are spawned
    ///   _tabPrefab      — a Button prefab with OrganTabButton script + label TMP
    ///   _organPagePrefab— a full-page UI prefab with OrganReportDisplay script
    ///
    ///   _activeTabColor / _inactiveTabColor — optional color tint for selected vs unselected tabs
    /// </summary>
    public class ReportPaperController : MonoBehaviour
    {
        private const string MainPageID = "__MAIN__";

        [Header("Tab Bar")]
        [Tooltip("The horizontal transform that holds the tab buttons.")]
        [SerializeField] private Transform _tabBar;

        [Tooltip("The always-present main report tab button.")]
        [SerializeField] private UnityEngine.UI.Button _mainTabButton;

        [Header("Pages")]
        [Tooltip("The existing Main Report page (has ReportPaperDisplay on it).")]
        [SerializeField] private GameObject _mainPage;

        [Tooltip("Parent transform under which organ pages are instantiated.")]
        [SerializeField] private Transform _pagesParent;

        [Header("Prefabs")]
        [Tooltip("Prefab for a Chrome-style tab. Must have OrganTabButton + TextMeshProUGUI label.")]
        [SerializeField] private GameObject _tabPrefab;

        [Tooltip("Prefab for an organ report page. Must have OrganReportDisplay script.")]
        [SerializeField] private GameObject _organPagePrefab;

        [Header("Tab Colors (optional)")]
        [SerializeField] private Color _activeTabColor   = Color.white;
        [SerializeField] private Color _inactiveTabColor = new Color(0.75f, 0.75f, 0.75f, 1f);

        // Runtime state
        private string _activePageID = MainPageID;
        private Dictionary<string, GameObject> _organPages = new Dictionary<string, GameObject>();
        private Dictionary<string, OrganTabButton> _organTabs = new Dictionary<string, OrganTabButton>();

        // ── Unity Lifecycle ───────────────────────────────────────────────────

        private void Start()
        {
            // Listen for new organ pages being unlocked
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnOrganPageUnlocked += HandleOrganPageUnlocked;

            // Hook up main tab
            if (_mainTabButton != null)
                _mainTabButton.onClick.AddListener(() => ShowPage(MainPageID));

            // Show the main page by default
            ShowPage(MainPageID);

            // Restore any pages that already existed when we subscribed
            // (handles the case where the report was loaded before this controller woke up)
            if (ReportManager.Instance != null)
            {
                foreach (var kvp in ReportManager.Instance.OrganReports)
                {
                    if (!_organPages.ContainsKey(kvp.Key))
                        CreateOrganPageAndTab(kvp.Key);
                }
            }
        }

        private void OnDestroy()
        {
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnOrganPageUnlocked -= HandleOrganPageUnlocked;
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Switch the visible page. Pass "__MAIN__" or an OrganID.</summary>
        public void ShowPage(string pageID)
        {
            _activePageID = pageID;

            // Toggle the main page
            if (_mainPage != null)
                _mainPage.SetActive(pageID == MainPageID);

            // Toggle organ pages
            foreach (var kvp in _organPages)
                kvp.Value.SetActive(kvp.Key == pageID);

            // Update tab tints
            UpdateTabColors();
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private void HandleOrganPageUnlocked(string organID)
        {
            if (_organPages.ContainsKey(organID)) return; // safety: don't double-create
            CreateOrganPageAndTab(organID);
        }

        private void CreateOrganPageAndTab(string organID)
        {
            // ── Page ─────────────────────────────────────────────────────────
            if (_organPagePrefab == null || _pagesParent == null)
            {
                Debug.LogError("[ReportPaperController] _organPagePrefab or _pagesParent is null! Please assign them in the inspector.");
                return;
            }

            var pageGO = Instantiate(_organPagePrefab, _pagesParent);
            pageGO.SetActive(false); // Hidden until the tab is clicked

            var display = pageGO.GetComponent<OrganReportDisplay>();
            if (display != null)
                display.Initialize(organID);
            else
                Debug.LogWarning($"[ReportPaperController] Organ page prefab is missing an OrganReportDisplay script! OrganID: {organID}");

            _organPages[organID] = pageGO;

            // ── Tab ──────────────────────────────────────────────────────────
            if (_tabPrefab == null || _tabBar == null)
            {
                Debug.LogError("[ReportPaperController] _tabPrefab or _tabBar is null! Please assign them in the inspector.");
                return;
            }

            var tabGO = Instantiate(_tabPrefab, _tabBar);
            var tabBtn = tabGO.GetComponent<OrganTabButton>();
            if (tabBtn != null)
                tabBtn.Initialize(organID, ResolveOrganDisplayName(organID), this);
            else
                Debug.LogWarning($"[ReportPaperController] Tab prefab is missing an OrganTabButton script! OrganID: {organID}");

            _organTabs[organID] = tabBtn;

            UpdateTabColors();
        }

        private static string ResolveOrganDisplayName(string organID)
        {
            if (ReportManager.Instance != null
                && ReportManager.Instance.OrganReports.TryGetValue(organID, out OrganReportSO report)
                && report != null
                && !string.IsNullOrWhiteSpace(report.ExaminedOrgan))
            {
                return report.ExaminedOrgan;
            }

            return organID;
        }

        private void UpdateTabColors()
        {
            // Tint the main tab
            if (_mainTabButton != null)
            {
                var img = _mainTabButton.GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.color = (_activePageID == MainPageID) ? _activeTabColor : _inactiveTabColor;
            }

            // Tint organ tabs
            foreach (var kvp in _organTabs)
            {
                if (kvp.Value == null) continue;
                var img = kvp.Value.GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.color = (_activePageID == kvp.Key) ? _activeTabColor : _inactiveTabColor;
            }
        }
    }
}
