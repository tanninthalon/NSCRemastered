using NSC.UI.Report;
using UnityEngine;

namespace NSC.Quest
{
    /// <summary>
    /// Converts report UI lifecycle events into quest completion requests without
    /// coupling the report controllers to the quest system.
    /// </summary>
    public class ReportQuestBridge : MonoBehaviour
    {
        [SerializeField] private string _reportOpenedQuestID = "body_identify";
        [SerializeField] private string _interpretationSelectedQuestID = "intepretation";
        [SerializeField] private string _caseSignedQuestID = "completion";

        private ReportManager _boundReportManager;

        private void OnEnable()
        {
            RequestCompletion(_reportOpenedQuestID);
            BindReportManager();
        }

        private void Start()
        {
            // Managers normally exist first, but a dynamically created report panel
            // can enable during scene initialization before ReportManager.Awake.
            BindReportManager();
        }

        private void OnDisable()
        {
            UnbindReportManager();
        }

        private void BindReportManager()
        {
            ReportManager manager = ReportManager.Instance;
            if (manager == null || manager == _boundReportManager)
                return;

            UnbindReportManager();
            _boundReportManager = manager;
            _boundReportManager.OnInterpretationSelected += HandleInterpretationSelected;
            _boundReportManager.OnCaseSigned += HandleCaseSigned;
        }

        private void UnbindReportManager()
        {
            if (_boundReportManager == null)
                return;

            _boundReportManager.OnInterpretationSelected -= HandleInterpretationSelected;
            _boundReportManager.OnCaseSigned -= HandleCaseSigned;
            _boundReportManager = null;
        }

        private void HandleInterpretationSelected(InterpretationDefinitionSO interpretation)
        {
            if (interpretation != null)
                RequestCompletion(_interpretationSelectedQuestID);
        }

        private void HandleCaseSigned()
        {
            RequestCompletion(_caseSignedQuestID);
        }

        private static void RequestCompletion(string questID)
        {
            if (!string.IsNullOrWhiteSpace(questID))
                QuestManager.RequestQuestComplete(questID);
        }
    }
}
