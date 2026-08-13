using System;
using System.Collections.Generic;
using NSC.UI.Popup;
using UnityEngine;

namespace NSC.UI.Report
{
    public class ReportManager : MonoBehaviour
    {
        public static ReportManager Instance { get; private set; }

        [Header("Data")]
        [Tooltip("The template report data asset. A runtime copy will be made to protect your original file.")]
        [SerializeField] private CaseReportSO _reportTemplate;

        [Header("Report Update Cue")]
        [Tooltip("Show a popup automatically whenever runtime report data changes.")]
        [SerializeField] private bool _showReportUpdateCue = true;
        [Tooltip("Optional fully custom popup. When assigned, it is shown instead of the text popup below.")]
        [SerializeField] private PopupBase _reportUpdatePopupPrefab;
        [Tooltip("Optional text popup prefab. Leave empty to use PopupManager's Default Text Popup Prefab.")]
        [SerializeField] private TextPopupController _reportUpdateTextPopupPrefab;
        [TextArea(1, 3)]
        [SerializeField] private string _reportUpdateCueText = "Report updated";
        [SerializeField] private PopupPlacement _reportUpdateCuePlacement = PopupPlacement.Center;
        [SerializeField] private Vector2 _reportUpdateCueOffset = Vector2.zero;
        [SerializeField] private float _reportUpdateCueDuration = -1f;
        [SerializeField] private bool _closeExistingReportUpdateCue = true;
        
        /// <summary>
        /// The active runtime copy of the report. Safe to modify!
        /// </summary>
        public CaseReportSO CurrentReport { get; private set; }
        
        // Tracks IDs of collected clues so we don't apply the same updates twice.
        private HashSet<string> _collectedClueIDs = new HashSet<string>();
        private Dictionary<string, ClueData> _collectedCluesByID = new Dictionary<string, ClueData>();
        private HashSet<string> _appliedAutoFillIDs = new HashSet<string>();

        // Per-organ report pages, keyed by OrganID string
        private Dictionary<string, OrganReportSO> _organReports = new Dictionary<string, OrganReportSO>();

        private string _clueDrivenCauseOfDeath;
        private InterpretationDefinitionSO _selectedInterpretation;
        private InterpretationDefinitionSO _confirmedInterpretation;
        private bool _isCaseSigned;
        private InterpretationReportSnapshot _selectedInterpretationSnapshot;

        private class InterpretationReportSnapshot
        {
            public readonly Dictionary<ReportField, object> MainFieldValues = new Dictionary<ReportField, object>();
        }

        /// <summary>All unlocked organ reports, keyed by OrganID.</summary>
        public IReadOnlyDictionary<string, OrganReportSO> OrganReports => _organReports;
        public IReadOnlyCollection<string> CollectedClueIDs => _collectedClueIDs;
        public InterpretationDefinitionSO SelectedInterpretation => _selectedInterpretation;
        public InterpretationDefinitionSO ConfirmedInterpretation => _confirmedInterpretation;
        public bool IsCaseSigned => _isCaseSigned;

        /// <summary>Invoked whenever a clue is collected and the main report updates.</summary>
        public event Action OnReportUpdated;
        public event Action OnCaseSigned;

        /// <summary>Invoked whenever the live selected interpretation changes.</summary>
        public event Action<InterpretationDefinitionSO> OnInterpretationSelected;

        /// <summary>Invoked whenever the confirmed interpretation changes.</summary>
        public event Action<InterpretationDefinitionSO> OnInterpretationConfirmed;

        /// <summary>
        /// Invoked when a NEW organ page is created (i.e. first clue for that organ).
        /// The string parameter is the OrganID.
        /// </summary>
        public event Action<string> OnOrganPageUnlocked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            if (_reportTemplate != null)
            {
                // Instantiate a runtime copy to protect the original asset file from being modified!
                CurrentReport = Instantiate(_reportTemplate);
                _clueDrivenCauseOfDeath = CurrentReport.CauseOfDeath;
                InitializePrefilledOrganPages();
            }
        }

        // Removed Start() method so the ScriptableObject retains initial data

        /// <summary>
        /// Called when the player uses the pen tool on a valid interactable.
        /// </summary>
        public void CollectClue(ClueData clue)
        {
            if (clue == null || CurrentReport == null) return;
            
            // Prevent duplicate collection
            if (!string.IsNullOrEmpty(clue.ClueID))
            {
                if (_collectedClueIDs.Contains(clue.ClueID)) 
                    return; // Already collected
                    
                _collectedClueIDs.Add(clue.ClueID);
                _collectedCluesByID[clue.ClueID] = clue;
            }

            bool hadSelectedInterpretation = _selectedInterpretation != null;
            if (hadSelectedInterpretation)
                RestoreSelectedInterpretationSnapshot();

            // Apply all the updates this clue contains
            foreach (var update in clue.Updates)
            {
                ApplyUpdate(update);
            }

            string organID = clue.GetResolvedOrganID();
            string organDisplayName = clue.GetResolvedOrganDisplayName();

            // Apply organ page updates if this clue targets an organ
            if (!string.IsNullOrEmpty(organID) && clue.OrganUpdates != null && clue.OrganUpdates.Count > 0)
            {
                bool isNew = EnsureOrganReportExists(organID, organDisplayName);

                foreach (var organUpdate in clue.OrganUpdates)
                {
                    ApplyOrganUpdate(organID, organUpdate);
                }

                if (isNew)
                {
                    OnOrganPageUnlocked?.Invoke(organID);
                }
            }

            EvaluateAutoFillDefinitions();
            ReapplySelectedInterpretationIfNeeded();

            NotifyReportUpdated();
        }

        public bool HasCollectedClue(string clueID)
        {
            return !string.IsNullOrWhiteSpace(clueID) && _collectedClueIDs.Contains(clueID);
        }

        /// <summary>Gets the runtime clue asset that supplied a collected clue ID.</summary>
        public bool TryGetCollectedClue(string clueID, out ClueData clue)
        {
            if (string.IsNullOrWhiteSpace(clueID))
            {
                clue = null;
                return false;
            }

            return _collectedCluesByID.TryGetValue(clueID, out clue) && clue != null;
        }

        public bool IsReportReadyForSignOff()
        {
            if (CurrentReport == null)
                return false;

            return _selectedInterpretation != null
                && HasMeaningfulText(CurrentReport.ProbableTimeOfDeath)
                && IsValidMannerOfDeath(CurrentReport.MannerOfDeath);
        }

        public bool SetMannerOfDeath(MannerOfDeath manner)
        {
            if (CurrentReport == null || !IsValidMannerOfDeath(manner))
                return false;

            bool hadSelectedInterpretation = _selectedInterpretation != null;
            if (hadSelectedInterpretation)
                RestoreSelectedInterpretationSnapshot();

            if (CurrentReport.MannerOfDeath == manner)
            {
                ReapplySelectedInterpretationIfNeeded();
                return true;
            }

            CurrentReport.MannerOfDeath = manner;
            ReapplySelectedInterpretationIfNeeded();
            NotifyReportUpdated();
            return true;
        }

        public bool TrySignCase()
        {
            if (_isCaseSigned || !IsReportReadyForSignOff())
                return false;

            _isCaseSigned = true;
            OnCaseSigned?.Invoke();
            NotifyReportUpdated();
            return true;
        }

        public bool CanConfirmInterpretation(InterpretationDefinitionSO interpretation)
        {
            return interpretation != null && interpretation.AreRequirementsMet(_collectedClueIDs);
        }

        public bool SelectInterpretation(InterpretationDefinitionSO interpretation)
        {
            if (!CanConfirmInterpretation(interpretation) || CurrentReport == null)
                return false;

            RestoreSelectedInterpretationSnapshot();
            _selectedInterpretation = interpretation;
            ApplySelectedInterpretationOverlay();
            OnInterpretationSelected?.Invoke(_selectedInterpretation);
            NotifyReportUpdated();
            return true;
        }

        public bool ConfirmInterpretation(InterpretationDefinitionSO interpretation)
        {
            if (!SelectInterpretation(interpretation))
                return false;

            _confirmedInterpretation = interpretation;
            OnInterpretationConfirmed?.Invoke(_confirmedInterpretation);
            return true;
        }

        public void ClearSelectedInterpretation()
        {
            RestoreSelectedInterpretationSnapshot();
            _selectedInterpretation = null;
            OnInterpretationSelected?.Invoke(null);
            NotifyReportUpdated();
        }

        public void ClearConfirmedInterpretation()
        {
            _confirmedInterpretation = null;
            OnInterpretationConfirmed?.Invoke(null);
        }

        private void ApplyUpdate(ClueFieldUpdate update, bool updateClueDrivenCauseOfDeath = true)
        {
            switch (update.FieldToUpdate)
            {
                case ReportField.Decedent: CurrentReport.Decedent = update.StringValue; break;
                case ReportField.Age: CurrentReport.Age = update.StringValue; break;
                case ReportField.Sex: CurrentReport.Sex = update.StringValue; break;
                case ReportField.Race: CurrentReport.Race = update.StringValue; break;
                case ReportField.DateAndTimeOfExamination: CurrentReport.DateAndTimeOfExamination = update.StringValue; break;
                case ReportField.Weight: CurrentReport.Weight = update.StringValue; break;
                case ReportField.Height: CurrentReport.Height = update.StringValue; break;
                
                case ReportField.DescriptionOfTheBody: 
                    CurrentReport.DescriptionOfTheBody = update.BodyDescriptionValue; 
                    break;
                    
                case ReportField.Rigor: 
                    CurrentReport.Rigor = update.RigorValue; 
                    break;
                    
                case ReportField.ProbableTimeOfDeath: 
                    CurrentReport.ProbableTimeOfDeath = update.StringValue; 
                    break;
                    
                case ReportField.MarkAndWound: 
                    // Order-dependent field: we append the struct to the list!
                    CurrentReport.MarksAndWounds.Add(new MarkData 
                    {
                        Part = update.BodyPartValue,
                        Description = update.StringValue
                    }); 
                    break;
                
                case ReportField.CauseOfDeath: CurrentReport.CauseOfDeath = update.StringValue; break;
                case ReportField.Comment: CurrentReport.Comment = update.StringValue; break;
                
                case ReportField.MannerOfDeath: 
                    CurrentReport.MannerOfDeath = update.MannerOfDeathValue; 
                    break;
            }

            if (update.FieldToUpdate == ReportField.CauseOfDeath && updateClueDrivenCauseOfDeath)
            {
                _clueDrivenCauseOfDeath = update.StringValue;
            }
        }

        private void ApplyOrganUpdate(string organID, OrganClueFieldUpdate update)
        {
            if (!_organReports.TryGetValue(organID, out OrganReportSO organ)) return;

            switch (update.FieldToUpdate)
            {
                case OrganReportField.ExaminedOrgan:   organ.ExaminedOrgan   = update.StringValue; break;
                case OrganReportField.OrganImage:      organ.OrganImage      = update.SpriteValue; break;
                case OrganReportField.OrganWeight:     organ.OrganWeight     = update.StringValue; break;
                case OrganReportField.OrganSize:       organ.OrganSize       = update.StringValue; break;
                case OrganReportField.Color:           organ.Color           = update.StringValue; break;
                case OrganReportField.MarksAndWounds:
                    organ.AddMarkOrWound(update.StringValue);
                    break;
                case OrganReportField.Comment:         organ.Comment         = update.StringValue; break;
            }
        }

        private void EvaluateAutoFillDefinitions()
        {
            if (CurrentReport == null)
                return;

            List<ReportAutoFillDefinitionSO> definitions = CurrentReport.GetResolvedAutoFillDefinitions();
            for (int i = 0; i < definitions.Count; i++)
            {
                ReportAutoFillDefinitionSO definition = definitions[i];
                if (definition == null)
                    continue;

                string autoFillID = definition.GetResolvedID();
                if (string.IsNullOrWhiteSpace(autoFillID) || _appliedAutoFillIDs.Contains(autoFillID))
                    continue;

                if (!definition.AreRequirementsMet(_collectedClueIDs))
                    continue;

                ApplyAutoFillDefinition(definition);
                _appliedAutoFillIDs.Add(autoFillID);
            }
        }

        private void ApplyAutoFillDefinition(ReportAutoFillDefinitionSO definition)
        {
            if (definition == null)
                return;

            Debug.Log($"[ReportManager] Applying report auto-fill '{definition.GetResolvedID()}'.");

            for (int i = 0; i < definition.MainReportUpdates.Count; i++)
            {
                ClueFieldUpdate update = definition.MainReportUpdates[i];
                if (update != null)
                    ApplyUpdate(update);
            }

            for (int i = 0; i < definition.OrganReportUpdates.Count; i++)
            {
                OrganAutoFillUpdateBlock organBlock = definition.OrganReportUpdates[i];
                if (organBlock == null)
                    continue;

                string organID = organBlock.GetResolvedOrganID();
                if (string.IsNullOrWhiteSpace(organID))
                    continue;

                bool isNew = EnsureOrganReportExists(organID, organBlock.GetResolvedDisplayName());

                for (int updateIndex = 0; updateIndex < organBlock.Updates.Count; updateIndex++)
                {
                    OrganClueFieldUpdate organUpdate = organBlock.Updates[updateIndex];
                    if (organUpdate != null)
                        ApplyOrganUpdate(organID, organUpdate);
                }

                if (isNew)
                    OnOrganPageUnlocked?.Invoke(organID);
            }

        }

        private void InitializePrefilledOrganPages()
        {
            if (CurrentReport == null)
                return;

            List<PrefilledOrganReportPage> prefilledPages = CurrentReport.GetResolvedPrefilledOrganPages();
            for (int i = 0; i < prefilledPages.Count; i++)
            {
                PrefilledOrganReportPage page = prefilledPages[i];
                if (page == null)
                    continue;

                string organID = page.GetResolvedOrganID();
                if (string.IsNullOrWhiteSpace(organID) || _organReports.ContainsKey(organID))
                    continue;

                OrganReportSO organReport = ScriptableObject.CreateInstance<OrganReportSO>();
                organReport.name = organID;
                organReport.OrganID = organID;
                organReport.SyncHeader(CurrentReport);
                organReport.ExaminedOrgan = page.GetResolvedDisplayName();
                organReport.OrganImage = page.OrganImage;
                organReport.OrganWeight = page.OrganWeight;
                organReport.OrganSize = page.OrganSize;
                organReport.Color = page.Color;
                if (page.MarksAndWounds != null)
                    organReport.MarksAndWounds.AddRange(page.MarksAndWounds);
                organReport.Comment = page.Comment;

                _organReports[organID] = organReport;
            }
        }

        private bool EnsureOrganReportExists(string organID, string organDisplayName)
        {
            if (string.IsNullOrWhiteSpace(organID))
                return false;

            if (_organReports.ContainsKey(organID))
                return false;

            OrganReportSO organReport = ScriptableObject.CreateInstance<OrganReportSO>();
            organReport.name = organID;
            organReport.OrganID = organID;
            organReport.ExaminedOrgan = organDisplayName;
            organReport.SyncHeader(CurrentReport);
            _organReports[organID] = organReport;
            return true;
        }

        private void ApplySelectedInterpretationOverlay()
        {
            if (CurrentReport == null || _selectedInterpretation == null)
                return;

            _selectedInterpretationSnapshot = CaptureInterpretationSnapshot(_selectedInterpretation);

            if (_selectedInterpretation.HasExplicitReportUpdates())
            {
                for (int i = 0; i < _selectedInterpretation.ReportUpdates.Count; i++)
                {
                    ClueFieldUpdate update = _selectedInterpretation.ReportUpdates[i];
                    if (update != null)
                        ApplyUpdate(update, updateClueDrivenCauseOfDeath: false);
                }
            }
            else
            {
                CurrentReport.CauseOfDeath = _selectedInterpretation.GetResolvedTitle();
            }
        }

        private void RestoreSelectedInterpretationSnapshot()
        {
            if (_selectedInterpretationSnapshot == null || CurrentReport == null)
                return;

            foreach (KeyValuePair<ReportField, object> entry in _selectedInterpretationSnapshot.MainFieldValues)
            {
                RestoreMainFieldValue(entry.Key, entry.Value);
            }

            _selectedInterpretationSnapshot = null;
        }

        private void ReapplySelectedInterpretationIfNeeded()
        {
            if (_selectedInterpretation == null)
                return;

            ApplySelectedInterpretationOverlay();
        }

        private InterpretationReportSnapshot CaptureInterpretationSnapshot(InterpretationDefinitionSO interpretation)
        {
            if (interpretation == null)
                return null;

            InterpretationReportSnapshot snapshot = new InterpretationReportSnapshot();

            if (interpretation.HasExplicitReportUpdates())
            {
                for (int i = 0; i < interpretation.ReportUpdates.Count; i++)
                {
                    ClueFieldUpdate update = interpretation.ReportUpdates[i];
                    if (update == null || snapshot.MainFieldValues.ContainsKey(update.FieldToUpdate))
                        continue;

                    snapshot.MainFieldValues.Add(update.FieldToUpdate, CaptureMainFieldValue(update.FieldToUpdate));
                }
            }
            else
            {
                snapshot.MainFieldValues.Add(ReportField.CauseOfDeath, CurrentReport.CauseOfDeath);
            }

            return snapshot;
        }

        private object CaptureMainFieldValue(ReportField field)
        {
            switch (field)
            {
                case ReportField.Decedent: return CurrentReport.Decedent;
                case ReportField.Age: return CurrentReport.Age;
                case ReportField.Sex: return CurrentReport.Sex;
                case ReportField.Race: return CurrentReport.Race;
                case ReportField.DateAndTimeOfExamination: return CurrentReport.DateAndTimeOfExamination;
                case ReportField.Weight: return CurrentReport.Weight;
                case ReportField.Height: return CurrentReport.Height;
                case ReportField.DescriptionOfTheBody: return CurrentReport.DescriptionOfTheBody;
                case ReportField.Rigor: return CurrentReport.Rigor;
                case ReportField.ProbableTimeOfDeath: return CurrentReport.ProbableTimeOfDeath;
                case ReportField.MarkAndWound: return new List<MarkData>(CurrentReport.MarksAndWounds);
                case ReportField.CauseOfDeath: return CurrentReport.CauseOfDeath;
                case ReportField.Comment: return CurrentReport.Comment;
                case ReportField.MannerOfDeath: return CurrentReport.MannerOfDeath;
                default: return null;
            }
        }

        private void RestoreMainFieldValue(ReportField field, object value)
        {
            switch (field)
            {
                case ReportField.Decedent: CurrentReport.Decedent = value as string; break;
                case ReportField.Age: CurrentReport.Age = value as string; break;
                case ReportField.Sex: CurrentReport.Sex = value as string; break;
                case ReportField.Race: CurrentReport.Race = value as string; break;
                case ReportField.DateAndTimeOfExamination: CurrentReport.DateAndTimeOfExamination = value as string; break;
                case ReportField.Weight: CurrentReport.Weight = value as string; break;
                case ReportField.Height: CurrentReport.Height = value as string; break;
                case ReportField.DescriptionOfTheBody:
                    if (value is BodyDescription bodyDescription)
                        CurrentReport.DescriptionOfTheBody = bodyDescription;
                    break;
                case ReportField.Rigor:
                    if (value is RigorState rigorState)
                        CurrentReport.Rigor = rigorState;
                    break;
                case ReportField.ProbableTimeOfDeath: CurrentReport.ProbableTimeOfDeath = value as string; break;
                case ReportField.MarkAndWound:
                    CurrentReport.MarksAndWounds.Clear();
                    if (value is List<MarkData> marksAndWounds)
                        CurrentReport.MarksAndWounds.AddRange(marksAndWounds);
                    break;
                case ReportField.CauseOfDeath: CurrentReport.CauseOfDeath = value as string; break;
                case ReportField.Comment: CurrentReport.Comment = value as string; break;
                case ReportField.MannerOfDeath:
                    if (value is MannerOfDeath mannerOfDeath)
                        CurrentReport.MannerOfDeath = mannerOfDeath;
                    break;
            }
        }

        private void NotifyReportUpdated()
        {
            OnReportUpdated?.Invoke();
            ShowReportUpdateCue();
        }

        private void ShowReportUpdateCue()
        {
            if (!_showReportUpdateCue || PopupManager.Instance == null)
                return;

            if (_reportUpdatePopupPrefab != null)
            {
                PopupManager.Instance.ShowPopup(
                    _reportUpdatePopupPrefab,
                    _reportUpdateCuePlacement,
                    _reportUpdateCueOffset,
                    _closeExistingReportUpdateCue);
                return;
            }

            if (string.IsNullOrWhiteSpace(_reportUpdateCueText))
                return;

            if (_reportUpdateTextPopupPrefab != null)
            {
                PopupManager.Instance.ShowTextPopup(
                    _reportUpdateTextPopupPrefab,
                    _reportUpdateCueText,
                    _reportUpdateCuePlacement,
                    _reportUpdateCueOffset,
                    _closeExistingReportUpdateCue,
                    _reportUpdateCueDuration);
                return;
            }

            PopupManager.Instance.ShowTextPopup(
                _reportUpdateCueText,
                _reportUpdateCuePlacement,
                _reportUpdateCueOffset,
                _closeExistingReportUpdateCue,
                _reportUpdateCueDuration);
        }

        private static bool HasMeaningfulText(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        private static bool IsValidMannerOfDeath(MannerOfDeath manner)
        {
            return manner != MannerOfDeath.Null && manner != MannerOfDeath.Unknown;
        }
    }
}
