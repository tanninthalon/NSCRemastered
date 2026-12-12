using System.Collections.Generic;
using NSC.Investigation;
using NSC.Quest;
using NSC.UI.Report;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace NSC.Core
{
    /// <summary>
    /// Development-only shortcut for exercising report, interpretation, sign-off, and evaluation flows.
    /// </summary>
    public class DeveloperCaseCompletionHotkey : MonoBehaviour
    {
        [SerializeField] private bool _enableHotkey = true;
        [SerializeField] private Key _completeAllQuestsKey = Key.F7;
        [SerializeField] private Key _maximumScoreKey = Key.F8;
        [SerializeField] private Key _grantAllCaseDataKey = Key.F9;
        [SerializeField] private Key _resetFullGameKey = Key.F10;
        [SerializeField] private string _mainSceneName = "MainScene";
        [SerializeField] private List<ClueData> _allCaseClues = new List<ClueData>();

        private void Update()
        {
            if (!_enableHotkey || Keyboard.current == null)
                return;

            if (Keyboard.current[_completeAllQuestsKey].wasPressedThisFrame)
                CompleteAllQuests();
            else if (Keyboard.current[_maximumScoreKey].wasPressedThisFrame)
                GrantMaximumScore();
            else if (Keyboard.current[_grantAllCaseDataKey].wasPressedThisFrame)
                GrantAllCaseData();
            else if (Keyboard.current[_resetFullGameKey].wasPressedThisFrame)
                ResetFullGame();
        }

        public void CompleteAllQuests()
        {
            if (QuestManager.Instance == null)
            {
                Debug.LogWarning("[DeveloperCaseCompletionHotkey] QuestManager is unavailable.");
                return;
            }

            int completedCount = QuestManager.Instance.CompleteAllQuests();
            Debug.Log($"[DeveloperCaseCompletionHotkey] {_completeAllQuestsKey} completed {completedCount} remaining quests.");
        }

        public void GrantMaximumScore()
        {
            if (InvestigationPointsManager.Instance == null)
            {
                Debug.LogWarning("[DeveloperCaseCompletionHotkey] InvestigationPointsManager is unavailable.");
                return;
            }

            InvestigationPointsManager.Instance.SetScoresToMaximumTotal();
            Debug.Log($"[DeveloperCaseCompletionHotkey] {_maximumScoreKey} granted the maximum investigation score.");
        }

        public void GrantAllCaseData()
        {
            ReportManager reportManager = ReportManager.Instance;
            if (reportManager == null)
            {
                Debug.LogWarning("[DeveloperCaseCompletionHotkey] ReportManager is unavailable.");
                return;
            }

            int validClueCount = 0;
            for (int i = 0; i < _allCaseClues.Count; i++)
            {
                ClueData clue = _allCaseClues[i];
                if (clue == null)
                    continue;

                validClueCount++;
                reportManager.CollectClue(clue);
            }

            Debug.Log($"[DeveloperCaseCompletionHotkey] {_grantAllCaseDataKey} collected {validClueCount} authored clues. Choose an interpretation normally from the report.");
        }

        public void ResetFullGame()
        {
            if (string.IsNullOrWhiteSpace(_mainSceneName))
            {
                Debug.LogWarning("[DeveloperCaseCompletionHotkey] Main scene name is empty.");
                return;
            }

            Debug.Log($"[DeveloperCaseCompletionHotkey] {_resetFullGameKey} resetting the full case session.");

            // The manager owns all persistent runtime state. Immediate teardown prevents
            // its singleton instances from rejecting the freshly loaded MainScene manager.
            DestroyImmediate(gameObject);
            SceneManager.LoadScene(_mainSceneName);
        }
    }
}
