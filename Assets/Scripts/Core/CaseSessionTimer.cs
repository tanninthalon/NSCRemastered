using NSC.UI.Report;
using UnityEngine;

namespace NSC.Core
{
    /// <summary>
    /// Measures one case from MainScene startup until the report is signed.
    /// </summary>
    public class CaseSessionTimer : MonoBehaviour
    {
        public static CaseSessionTimer Instance { get; private set; }

        private float _startedAt;
        private float _stoppedAt = -1f;

        public bool IsStopped => _stoppedAt >= 0f;
        public float ElapsedSeconds => Mathf.Max(0f, (IsStopped ? _stoppedAt : Time.realtimeSinceStartup) - _startedAt);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _startedAt = Time.realtimeSinceStartup;
        }

        private void Start()
        {
            if (ReportManager.Instance != null)
                ReportManager.Instance.OnCaseSigned += StopTimer;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (ReportManager.Instance != null)
                ReportManager.Instance.OnCaseSigned -= StopTimer;
        }

        public void StopTimer()
        {
            if (IsStopped)
                return;

            _stoppedAt = Time.realtimeSinceStartup;
            Debug.Log($"[CaseSessionTimer] Case time locked at {ElapsedSeconds:F1} seconds.");
        }
    }
}
