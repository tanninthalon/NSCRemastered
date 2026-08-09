using UnityEngine;
using TMPro;
using System.Text;
using UnityEngine.UI;

namespace NSC.UI.Report
{
    /// <summary>
    /// Attach to the Organ Report Page prefab.
    /// Wire all TMP fields in the inspector then call Refresh() or Initialize() to populate.
    /// </summary>
    public class OrganReportDisplay : MonoBehaviour
    {
        [Header("Shared Header TMP Fields")]
        [SerializeField] private TextMeshProUGUI _decedentText;
        [SerializeField] private TextMeshProUGUI _ageText;
        [SerializeField] private TextMeshProUGUI _sexText;
        [SerializeField] private TextMeshProUGUI _raceText;
        [SerializeField] private TextMeshProUGUI _dateTimeText;
        [SerializeField] private TextMeshProUGUI _weightText;
        [SerializeField] private TextMeshProUGUI _heightText;

        [Header("Organ-Specific TMP Fields")]
        [SerializeField] private TextMeshProUGUI _examinedOrganText;
        [SerializeField] private Image _organImage;
        [SerializeField] private TextMeshProUGUI _organWeightText;
        [SerializeField] private TextMeshProUGUI _organSizeText;
        [SerializeField] private TextMeshProUGUI _colorText;
        [SerializeField] private TextMeshProUGUI _marksAndWoundsText;
        [SerializeField] private TextMeshProUGUI _commentText;

        private OrganReportSO _data;
        private string _organID;

        /// <summary>Called once when the page is first created by ReportPaperController.</summary>
        public void Initialize(string organID)
        {
            _organID = organID;

            // Subscribe so we auto-refresh when the report updates
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnReportUpdated += Refresh;

            Refresh();
        }

        private void OnDestroy()
        {
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnReportUpdated -= Refresh;
        }

        public void Refresh()
        {
            if (ReportManager.Instance == null) return;

            // Resolve data every refresh in case the dictionary was just created
            ReportManager.Instance.OrganReports.TryGetValue(_organID, out _data);

            if (_data == null) return;

            // ── Shared header ─────────────────────────────────────────────────
            SetText(_decedentText,  _data.Decedent);
            SetText(_ageText,       _data.Age);
            SetText(_sexText,       _data.Sex);
            SetText(_raceText,      _data.Race);
            SetText(_dateTimeText,  _data.DateAndTimeOfExamination);
            SetText(_weightText,    _data.Weight);
            SetText(_heightText,    _data.Height);

            // ── Organ-specific ────────────────────────────────────────────────
            SetText(_examinedOrganText, _data.ExaminedOrgan);
            SetImage(_organImage,       _data.OrganImage);
            SetText(_organWeightText,   _data.OrganWeight);
            SetText(_organSizeText,     _data.OrganSize);
            SetText(_colorText,         _data.Color);
            SetText(_marksAndWoundsText, BuildOrderedMarksAndWoundsText(_data));
            SetText(_commentText,       _data.Comment);
        }

        private void SetText(TextMeshProUGUI tmp, string value)
        {
            if (tmp != null) tmp.text = value ?? "";
        }

        private void SetImage(Image image, Sprite sprite)
        {
            if (image == null)
                return;

            image.sprite = sprite;
            image.enabled = sprite != null;
        }

        private string BuildOrderedMarksAndWoundsText(OrganReportSO data)
        {
            if (data == null)
                return string.Empty;

            if (data.MarksAndWounds != null && data.MarksAndWounds.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < data.MarksAndWounds.Count; i++)
                {
                    string entry = data.MarksAndWounds[i];
                    if (string.IsNullOrWhiteSpace(entry))
                        continue;

                    sb.AppendLine($"{i + 1}. {entry}");
                }

                return sb.ToString().TrimEnd();
            }

            return string.Empty;
        }
    }
}
