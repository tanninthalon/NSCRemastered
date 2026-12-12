using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NSC.UI;

namespace NSC.UI.Report
{
    public class InterpretationStickyNoteController : MonoBehaviour
    {
        [Header("Definitions")]
        [SerializeField] private List<InterpretationDefinitionSO> _interpretations = new List<InterpretationDefinitionSO>();

        [Header("List UI")]
        [SerializeField] private Transform _optionListParent;
        [SerializeField] private InterpretationOptionButton _optionButtonPrefab;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Detail UI")]
        [SerializeField] private TextMeshProUGUI _selectedTitleText;
        [SerializeField] private TextMeshProUGUI _selectedBodyText;
        [SerializeField] private TextMeshProUGUI _statusText;

        [Header("Visuals")]
        [SerializeField] private Color _selectedOptionColor = new Color(0.79f, 0.12f, 0.12f, 1f);
        [SerializeField] private Color _normalOptionColor = Color.black;

        private readonly List<InterpretationOptionButton> _spawnedButtons = new List<InterpretationOptionButton>();
        private readonly List<InterpretationDefinitionSO> _availableInterpretations = new List<InterpretationDefinitionSO>();

        private InterpretationDefinitionSO _selectedInterpretation;
        private UIDragHandle _noteDragHandle;

        private void Awake()
        {
            EnsureWholeNoteDrag();
            EnsureWheelOnlyScroll();
        }

        private void Start()
        {
            if (ReportManager.Instance != null)
            {
                ReportManager.Instance.OnReportUpdated += Refresh;
                ReportManager.Instance.OnInterpretationSelected += HandleInterpretationSelected;
            }

            Refresh();
        }

        private void OnDestroy()
        {
            if (ReportManager.Instance != null)
            {
                ReportManager.Instance.OnReportUpdated -= Refresh;
                ReportManager.Instance.OnInterpretationSelected -= HandleInterpretationSelected;
            }
        }

        private void EnsureWholeNoteDrag()
        {
            RectTransform noteRect = transform as RectTransform;
            if (noteRect == null)
                return;

            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas == null)
                return;

            UIDragHandle dragHandle = GetComponent<UIDragHandle>();
            if (dragHandle == null)
                dragHandle = gameObject.AddComponent<UIDragHandle>();

            dragHandle.Configure(noteRect, parentCanvas);
            dragHandle.SetIgnoreDragWhenStartedOverScrollRect(false);
            _noteDragHandle = dragHandle;
        }

        private void EnsureWheelOnlyScroll()
        {
            if (_scrollRect == null)
                return;

            MouseWheelOnlyScroll wheelOnlyScroll = _scrollRect.GetComponent<MouseWheelOnlyScroll>();
            if (wheelOnlyScroll == null)
                _scrollRect.gameObject.AddComponent<MouseWheelOnlyScroll>();

            EnsureDragProxy(_scrollRect.gameObject);

            if (_scrollRect.viewport != null)
                EnsureDragProxy(_scrollRect.viewport.gameObject);

            if (_scrollRect.content != null)
                EnsureDragProxy(_scrollRect.content.gameObject);
        }

        public void Refresh()
        {
            RefreshAvailableInterpretations();
            RebuildOptionButtons();
            RefreshSelectionPanel();
        }

        private void RefreshAvailableInterpretations()
        {
            _availableInterpretations.Clear();

            if (ReportManager.Instance == null)
                return;

            for (int i = 0; i < _interpretations.Count; i++)
            {
                InterpretationDefinitionSO interpretation = _interpretations[i];
                if (interpretation == null)
                    continue;

                if (interpretation.AreRequirementsMet(ReportManager.Instance.CollectedClueIDs))
                    _availableInterpretations.Add(interpretation);
            }

            if (_selectedInterpretation != null && !_availableInterpretations.Contains(_selectedInterpretation))
                _selectedInterpretation = null;

            if (_selectedInterpretation == null)
            {
                InterpretationDefinitionSO selected = ReportManager.Instance.SelectedInterpretation;
                if (selected != null && _availableInterpretations.Contains(selected))
                {
                    _selectedInterpretation = selected;
                }
            }
        }

        private void RebuildOptionButtons()
        {
            for (int i = 0; i < _spawnedButtons.Count; i++)
            {
                if (_spawnedButtons[i] != null)
                {
                    _spawnedButtons[i].gameObject.SetActive(false);
                    Destroy(_spawnedButtons[i].gameObject);
                }
            }

            _spawnedButtons.Clear();

            if (_optionListParent == null || _optionButtonPrefab == null)
                return;

            for (int i = 0; i < _availableInterpretations.Count; i++)
            {
                InterpretationDefinitionSO interpretation = _availableInterpretations[i];
                InterpretationOptionButton option = Instantiate(_optionButtonPrefab, _optionListParent);
                option.gameObject.SetActive(false);
                option.Bind(
                    interpretation,
                    interpretation == _selectedInterpretation,
                    HandleOptionSelected,
                    _selectedOptionColor,
                    _normalOptionColor);
                option.SetDragHandle(_noteDragHandle);
                option.gameObject.SetActive(true);
                _spawnedButtons.Add(option);
            }

            if (_optionListParent is RectTransform optionListRect)
            {
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(optionListRect);
            }

            if (_scrollRect != null)
                _scrollRect.verticalNormalizedPosition = 1f;
        }

        private void RefreshSelectionPanel()
        {
            InterpretationDefinitionSO selected = ReportManager.Instance != null
                ? ReportManager.Instance.SelectedInterpretation
                : null;

            if (_selectedTitleText != null)
                _selectedTitleText.text = _selectedInterpretation != null ? _selectedInterpretation.GetResolvedTitle() : string.Empty;

            if (_selectedBodyText != null)
                _selectedBodyText.text = _selectedInterpretation != null ? _selectedInterpretation.BodyText : string.Empty;

            if (_statusText != null)
            {
                if (_availableInterpretations.Count == 0)
                {
                    _statusText.text = "No interpretations available yet.";
                }
                else if (selected != null && selected == _selectedInterpretation)
                {
                    _statusText.text = "Applied to report.";
                }
                else if (selected != null)
                {
                    _statusText.text = $"Current: {selected.GetResolvedTitle()}";
                }
                else if (_selectedInterpretation != null)
                {
                    _statusText.text = "Click an interpretation to apply it.";
                }
                else
                {
                    _statusText.text = "Select an interpretation.";
                }
            }

        }

        private void HandleOptionSelected(InterpretationDefinitionSO interpretation)
        {
            if (interpretation == null || ReportManager.Instance == null)
                return;

            ReportManager.Instance.SelectInterpretation(interpretation);
        }

        private void HandleInterpretationSelected(InterpretationDefinitionSO interpretation)
        {
            _selectedInterpretation = interpretation;
            RefreshSelectionPanel();
        }

        private void EnsureDragProxy(GameObject target)
        {
            if (target == null || _noteDragHandle == null)
                return;

            UIDragProxy proxy = target.GetComponent<UIDragProxy>();
            if (proxy == null)
                proxy = target.AddComponent<UIDragProxy>();

            proxy.Configure(_noteDragHandle);
        }
    }
}
