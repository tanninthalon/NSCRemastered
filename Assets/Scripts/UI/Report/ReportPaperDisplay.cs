using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

namespace NSC.UI.Report
{
    [System.Serializable]
    public class CheckboxOption<T> where T : System.Enum
    {
        [Tooltip("Which enum value this checkmark represents.")]
        public T Value;
        [Tooltip("The checkmark GameObject to show when this option is selected. Position it over the printed checkbox on your PNG.")]
        public GameObject CheckmarkObject;
        [Tooltip("Optional clickable hotspot object for this option. Assign an invisible button/image here if the player should be able to click this option.")]
        public GameObject ClickTarget;
    }

    /// <summary>
    /// Attach to the Report Paper panel.
    /// Assign the CaseReportSO and all TMP + checkbox fields in the inspector.
    /// Refreshes automatically via ReportManager.OnReportUpdated.
    /// </summary>
    public class ReportPaperDisplay : MonoBehaviour
    {
        // Removed Data Source field! It now pulls the safe runtime copy from ReportManager directly.

        [Header("TMP Fields — Fixed")]
        [SerializeField] private TextMeshProUGUI _decedentText;
        [SerializeField] private TextMeshProUGUI _ageText;
        [SerializeField] private TextMeshProUGUI _sexText;
        [SerializeField] private TextMeshProUGUI _raceText;
        [SerializeField] private TextMeshProUGUI _dateTimeText;
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _heightText;
        [SerializeField] private TextMeshProUGUI _probableTimeOfDeathText;

        [Header("TMP Fields — Order-Dependent")]
        [SerializeField] private TextMeshProUGUI _marksAndWoundsText;

        [Header("TMP Fields — Conclusions")]
        [SerializeField] private TextMeshProUGUI _causeOfDeathText;
        [SerializeField] private TextMeshProUGUI _commentText;

        [Header("Checkboxes — Body Description")]
        [SerializeField] private List<CheckboxOption<BodyDescription>> _bodyDescriptionBoxes;

        [Header("Checkboxes — Rigor")]
        [SerializeField] private List<CheckboxOption<RigorState>> _rigorBoxes;

        [Header("Checkboxes — Manner of Death")]
        [SerializeField] private List<CheckboxOption<MannerOfDeath>> _mannerOfDeathBoxes;

        [Header("Body Diagram Markers")]
        [Tooltip("The circles/markers overlaid on the body diagram. Value = which body part, CheckmarkObject = the circle GameObject.")]
        [SerializeField] private List<CheckboxOption<BodyPart>> _bodyPartMarkers;

        private void Start()
        {
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnReportUpdated += Refresh;

            ConfigureMannerOfDeathClickTargets();
            Refresh();
        }

        private void OnDestroy()
        {
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnReportUpdated -= Refresh;
        }

        public void Refresh()
        {
            CaseReportSO activeReport = ReportManager.Instance != null ? ReportManager.Instance.CurrentReport : null;
            
            if (activeReport == null)
            {
                Debug.LogWarning("[ReportPaperDisplay] No runtime CaseReportSO found in ReportManager.");
                return;
            }

            // ── Fixed TMP Fields ──────────────────────────────────────────
            SetText(_decedentText,           activeReport.Decedent);
            SetText(_ageText,                activeReport.Age);
            SetText(_sexText,                activeReport.Sex);
            SetText(_raceText,               activeReport.Race);
            SetText(_dateTimeText,           activeReport.DateAndTimeOfExamination);
            SetText(_weightText,             activeReport.Weight);
            SetText(_heightText,             activeReport.Height);
            SetText(_probableTimeOfDeathText, activeReport.ProbableTimeOfDeath);

            // ── Marks & Wounds (order-dependent, numbered list) ───────────
            if (_marksAndWoundsText != null)
            {
                if (activeReport.MarksAndWounds.Count == 0)
                {
                    _marksAndWoundsText.text = "";
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < activeReport.MarksAndWounds.Count; i++)
                    {
                        var mark = activeReport.MarksAndWounds[i];
                        sb.AppendLine($"{i + 1}. {mark.Description}");
                    }
                    _marksAndWoundsText.text = sb.ToString().TrimEnd();
                }
            }

            // ── Body Diagram Markers ──────────────────────────────────────
            if (_bodyPartMarkers != null)
            {
                // Turn them all off first
                foreach (var marker in _bodyPartMarkers)
                {
                    if (marker.CheckmarkObject != null)
                        marker.CheckmarkObject.SetActive(false);
                }

                // Turn on the ones we have in MarksAndWounds
                foreach (var mark in activeReport.MarksAndWounds)
                {
                    foreach (var marker in _bodyPartMarkers)
                    {
                        // Enable it if the part matches (multiple marks on the same part will just re-enable it, which is fine)
                        if (marker.Value == mark.Part && marker.CheckmarkObject != null)
                        {
                            marker.CheckmarkObject.SetActive(true);
                        }
                    }
                }
            }

            // ── Conclusions TMP ───────────────────────────────────────────
            SetText(_causeOfDeathText, activeReport.CauseOfDeath);
            SetText(_commentText,      activeReport.Comment);

            // ── Checkboxes ────────────────────────────────────────────────
            RefreshCheckboxes(_bodyDescriptionBoxes, activeReport.DescriptionOfTheBody);
            RefreshCheckboxes(_rigorBoxes,           activeReport.Rigor);
            RefreshCheckboxes(_mannerOfDeathBoxes,   activeReport.MannerOfDeath);
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private void SetText(TextMeshProUGUI tmp, string value)
        {
            if (tmp != null) tmp.text = value ?? "";
        }

        private void RefreshCheckboxes<T>(List<CheckboxOption<T>> options, T currentValue)
            where T : System.Enum
        {
            if (options == null) return;
            foreach (var option in options)
            {
                if (option.CheckmarkObject != null)
                    option.CheckmarkObject.SetActive(
                        EqualityComparer<T>.Default.Equals(option.Value, currentValue));
            }
        }

        private void ConfigureMannerOfDeathClickTargets()
        {
            if (_mannerOfDeathBoxes == null)
                return;

            for (int i = 0; i < _mannerOfDeathBoxes.Count; i++)
            {
                CheckboxOption<MannerOfDeath> option = _mannerOfDeathBoxes[i];
                if (option == null || option.ClickTarget == null)
                    continue;

                ReportMannerOfDeathClickTarget clickTarget = option.ClickTarget.GetComponent<ReportMannerOfDeathClickTarget>();
                if (clickTarget == null)
                    clickTarget = option.ClickTarget.AddComponent<ReportMannerOfDeathClickTarget>();

                clickTarget.Configure(option.Value);
            }
        }
    }
}
