using System;
using System.Collections.Generic;
using UnityEngine;

namespace NSC.Investigation
{
    public enum InvestigationPointCategory
    {
        Preparation = 0,
        Completion = 1,
        Correctness = 2,
        Cleanliness = 3,
        Restoration = 4,
    }

    /// <summary>
    /// Runtime-only manager for investigation score tracking.
    /// </summary>
    public class InvestigationPointsManager : MonoBehaviour
    {
        public static InvestigationPointsManager Instance { get; private set; }

        [Header("Evaluation")]
        [Tooltip("The maximum investigation score used to calculate the final evaluation percentage.")]
        [SerializeField, Min(1)] private int _maximumScore = 100;

        public event Action<InvestigationPointCategory, int, int> OnScoreChanged;

        private readonly Dictionary<InvestigationPointCategory, int> _scores = new Dictionary<InvestigationPointCategory, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureCategoriesInitialized();
        }

        public void ChangeScore(InvestigationPointCategory category, int scoreChange)
        {
            EnsureCategoriesInitialized();

            int previousScore = _scores[category];
            int newScore = previousScore + scoreChange;
            _scores[category] = newScore;

            Debug.Log($"[InvestigationPointsManager] {category} score changed by {scoreChange}. New score: {newScore}.");
            OnScoreChanged?.Invoke(category, scoreChange, newScore);
        }

        public int GetScore(InvestigationPointCategory category)
        {
            EnsureCategoriesInitialized();
            return _scores[category];
        }

        public int GetTotalScore()
        {
            EnsureCategoriesInitialized();

            int total = 0;
            foreach (KeyValuePair<InvestigationPointCategory, int> entry in _scores)
                total += entry.Value;

            return total;
        }

        public int GetMaximumScore()
        {
            return Mathf.Max(1, _maximumScore);
        }

        /// <summary>
        /// Development helper that sets the total to the configured maximum while
        /// keeping the evaluation's category breakdown evenly distributed.
        /// </summary>
        public void SetScoresToMaximumTotal()
        {
            EnsureCategoriesInitialized();

            Array categories = Enum.GetValues(typeof(InvestigationPointCategory));
            int maximumScore = GetMaximumScore();
            int scorePerCategory = maximumScore / categories.Length;
            int remainder = maximumScore % categories.Length;

            for (int i = 0; i < categories.Length; i++)
            {
                InvestigationPointCategory category = (InvestigationPointCategory)categories.GetValue(i);
                int targetScore = scorePerCategory + (i < remainder ? 1 : 0);
                int scoreChange = targetScore - _scores[category];

                if (scoreChange != 0)
                    ChangeScore(category, scoreChange);
            }

            Debug.Log($"[InvestigationPointsManager] Developer shortcut set total score to {GetTotalScore()}/{maximumScore}.");
        }

        public void ResetScores()
        {
            _scores.Clear();
            EnsureCategoriesInitialized();
            Debug.Log("[InvestigationPointsManager] Scores reset.");
        }

        private void EnsureCategoriesInitialized()
        {
            Array categories = Enum.GetValues(typeof(InvestigationPointCategory));
            for (int i = 0; i < categories.Length; i++)
            {
                InvestigationPointCategory category = (InvestigationPointCategory)categories.GetValue(i);
                if (!_scores.ContainsKey(category))
                    _scores.Add(category, 0);
            }
        }
    }
}
