using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace NSC.UI.Report
{
    public class ReportSignOffController : MonoBehaviour
    {
        [Header("Signature UI")]
        [SerializeField] private Button _signatureHotspotButton;
        [SerializeField] private GameObject _signatureImage;

        [Header("Evaluation Scene")]
        [SerializeField] private string _evaluationSceneName = "EvaluationScene";
        [SerializeField] private CanvasGroup _fadeCanvasGroup;

        [Header("Optional Interaction Lock")]
        [SerializeField] private CanvasGroup _reportInteractionCanvasGroup;

        [Header("Timing")]
        [SerializeField] private float _signatureHoldDuration = 0.2f;
        [SerializeField] private float _transitionDuration = 0.7f;

        private Coroutine _transitionRoutine;

        private void Awake()
        {
            if (_signatureHotspotButton != null)
            {
                _signatureHotspotButton.onClick.RemoveListener(HandleSignatureHotspotClicked);
                _signatureHotspotButton.onClick.AddListener(HandleSignatureHotspotClicked);
            }

            EnsureFadeCanvasGroup();
            InitializeVisualState();
        }

        private void OnEnable()
        {
            if (ReportManager.Instance != null)
            {
                ReportManager.Instance.OnReportUpdated += RefreshSignOffState;
                ReportManager.Instance.OnCaseSigned += HandleCaseSigned;
            }

            RefreshSignOffState();
        }

        private void OnDisable()
        {
            if (ReportManager.Instance != null)
            {
                ReportManager.Instance.OnReportUpdated -= RefreshSignOffState;
                ReportManager.Instance.OnCaseSigned -= HandleCaseSigned;
            }
        }

        public void RefreshSignOffState()
        {
            ReportManager manager = ReportManager.Instance;
            bool isSigned = manager != null && manager.IsCaseSigned;
            bool canSign = manager != null && manager.IsReportReadyForSignOff() && !isSigned;

            if (_signatureImage != null)
                _signatureImage.SetActive(isSigned);

            if (_signatureHotspotButton != null)
            {
                _signatureHotspotButton.gameObject.SetActive(canSign);
                _signatureHotspotButton.interactable = canSign;
            }
        }

        private void HandleSignatureHotspotClicked()
        {
            if (ReportManager.Instance == null || !ReportManager.Instance.TrySignCase())
                return;

            if (_transitionRoutine != null)
                StopCoroutine(_transitionRoutine);

            _transitionRoutine = StartCoroutine(SignOffRoutine());
        }

        private void HandleCaseSigned()
        {
            if (_signatureImage != null)
                _signatureImage.SetActive(true);

            if (_signatureHotspotButton != null)
            {
                _signatureHotspotButton.interactable = false;
                _signatureHotspotButton.gameObject.SetActive(false);
            }
        }

        private void InitializeVisualState()
        {
            EnsureFadeCanvasGroup();

            if (_fadeCanvasGroup != null)
            {
                _fadeCanvasGroup.alpha = 0f;
                _fadeCanvasGroup.blocksRaycasts = false;
                _fadeCanvasGroup.interactable = false;
            }
        }

        private IEnumerator SignOffRoutine()
        {
            HandleCaseSigned();
            SetReportInteractionLocked(true);
            EnsureFadeCanvasGroup();

            if (_signatureHoldDuration > 0f)
                yield return new WaitForSecondsRealtime(_signatureHoldDuration);

            if (_fadeCanvasGroup != null)
            {
                _fadeCanvasGroup.transform.SetAsLastSibling();
                _fadeCanvasGroup.blocksRaycasts = true;
                _fadeCanvasGroup.interactable = true;
                yield return FadeCanvasGroup(_fadeCanvasGroup, 0f, 1f, Mathf.Max(0.01f, _transitionDuration));
            }
            else if (_transitionDuration > 0f)
            {
                yield return new WaitForSecondsRealtime(_transitionDuration);
            }

            if (string.IsNullOrWhiteSpace(_evaluationSceneName))
            {
                Debug.LogWarning("[ReportSignOffController] Evaluation scene name is empty.");
            }
            else
            {
                SceneManager.LoadScene(_evaluationSceneName);
            }

            _transitionRoutine = null;
        }

        private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float from, float to, float duration)
        {
            if (canvasGroup == null)
                yield break;

            float elapsed = 0f;
            canvasGroup.alpha = from;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            canvasGroup.alpha = to;
        }

        private void SetReportInteractionLocked(bool locked)
        {
            if (_reportInteractionCanvasGroup == null)
                return;

            _reportInteractionCanvasGroup.interactable = !locked;
            _reportInteractionCanvasGroup.blocksRaycasts = !locked;
        }

        private void EnsureFadeCanvasGroup()
        {
            if (_fadeCanvasGroup != null)
                return;

            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas == null)
                parentCanvas = FindFirstObjectByType<Canvas>();

            if (parentCanvas == null)
            {
                Debug.LogWarning("[ReportSignOffController] No Canvas found for runtime fade blocker.");
                return;
            }

            Transform existing = parentCanvas.transform.Find("ReportSceneFadeBlocker");
            if (existing != null)
            {
                _fadeCanvasGroup = existing.GetComponent<CanvasGroup>();
                if (_fadeCanvasGroup != null)
                    return;
            }

            GameObject fadeRoot = new GameObject("ReportSceneFadeBlocker",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(CanvasGroup));

            fadeRoot.transform.SetParent(parentCanvas.transform, false);
            fadeRoot.transform.SetAsLastSibling();

            RectTransform rectTransform = fadeRoot.GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            Image fadeImage = fadeRoot.GetComponent<Image>();
            fadeImage.color = Color.black;
            fadeImage.raycastTarget = true;

            _fadeCanvasGroup = fadeRoot.GetComponent<CanvasGroup>();
            _fadeCanvasGroup.alpha = 0f;
            _fadeCanvasGroup.blocksRaycasts = false;
            _fadeCanvasGroup.interactable = false;
        }
    }
}
