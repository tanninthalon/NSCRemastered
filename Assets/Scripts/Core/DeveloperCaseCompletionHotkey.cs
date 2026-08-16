using System.Collections.Generic;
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
        [SerializeField] private string _mainSceneName = "MainScene";
        [SerializeField] private List<ClueData> _allCaseClues = new List<ClueData>();

        private void Update()
        {
            if (!_enableHotkey || Keyboard.current == null)
                return;

            if (Keyboard.current.f9Key.wasPressedThisFrame)
                GrantAllCaseData();
            else if (Keyboard.current.f10Key.wasPressedThisFrame)
                ResetFullGame();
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

            Debug.Log($"[DeveloperCaseCompletionHotkey] F9 collected {validClueCount} authored clues. Choose an interpretation normally from the report.");
        }

        public void ResetFullGame()
        {
            if (string.IsNullOrWhiteSpace(_mainSceneName))
            {
                Debug.LogWarning("[DeveloperCaseCompletionHotkey] Main scene name is empty.");
                return;
            }

            Debug.Log("[DeveloperCaseCompletionHotkey] F10 resetting the full case session.");

            // The manager owns all persistent runtime state. Immediate teardown prevents
            // its singleton instances from rejecting the freshly loaded MainScene manager.
            DestroyImmediate(gameObject);
            SceneManager.LoadScene(_mainSceneName);
        }
    }
}
