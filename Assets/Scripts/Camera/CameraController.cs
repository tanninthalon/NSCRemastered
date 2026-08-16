using System.Collections;
using UnityEngine;

namespace NSC.Camera
{
    /// <summary>
    /// Simple camera controller that tweens the orthographic camera 
    /// between a default room view and an inspect target view.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        [Header("Room Defaults")]
        [Tooltip("The default camera position when viewing a room.")]
        [SerializeField] private Vector3 _defaultRoomPosition = new Vector3(0, 0, -10f);
        
        [Tooltip("The default orthographic size when viewing a room.")]
        [SerializeField] private float _defaultOrthographicSize = 5f;

        [Header("Inspection Settings")]
        [Tooltip("The fallback orthographic size if the target has no RectTransform.")]
        [SerializeField] private float _inspectOrthographicSize = 2f;

        [Tooltip("The border space left at the edge of the screen for the longest side of the object.")]
        [SerializeField] private float _borderValue = 0f;
        
        [Tooltip("How fast the camera transitions.")]
        [SerializeField] private float _transitionDuration = 0.5f;

        private UnityEngine.Camera _cam;
        private Coroutine _transitionCoroutine;

        // Saved camera state — used to restore the subroom view after exiting zoom
        private Vector3 _savedPosition;
        private float _savedSize;
        private bool _hasSavedPosition = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _cam = UnityEngine.Camera.main;
            if (_cam == null) _cam = GetComponent<UnityEngine.Camera>();
        }

        /// <summary>
        /// Tweens the camera to focus on a specific target.
        /// The position uses target.GetInspectTarget(), while the zoom uses the target's RectTransform.
        /// </summary>
        public void FocusOn(NSC.Interaction.ZoomInteractable target)
        {
            if (_cam == null || target == null) return;

            Vector3 targetPos = target.GetInspectTarget().position;
            targetPos.z = _defaultRoomPosition.z; // Maintain camera Z depth

            float targetSize = _inspectOrthographicSize;

            var rectTransform = target.GetComponent<RectTransform>();
            if (rectTransform == null) rectTransform = target.GetComponentInChildren<RectTransform>();

            if (rectTransform != null)
            {
                float aspect = _cam.aspect;
                
                // Get world space extents (half width and height)
                float extentsY = (rectTransform.rect.height * Mathf.Abs(rectTransform.lossyScale.y)) / 2f;
                float extentsX = (rectTransform.rect.width * Mathf.Abs(rectTransform.lossyScale.x)) / 2f;
                
                // Calculate required orthographic size to fit height and width.
                // The border value is added directly to ensure that exact gap on the edge.
                float sizeY = extentsY + _borderValue;
                float sizeX = (extentsX + _borderValue) / aspect;

                // Taking the max ensures the longest side (relative to the screen aspect) 
                // The larger size ensures both dimensions fit on screen.
                targetSize = Mathf.Max(sizeX, sizeY);
            }
            else
            {
                // Fallback to BoxCollider2D if there is no RectTransform
                var collider = target.GetComponent<BoxCollider2D>();
                if (collider == null) collider = target.GetComponentInChildren<BoxCollider2D>();

                if (collider != null)
                {
                    float aspect = _cam.aspect;
                    
                    // BoxCollider2D.bounds returns (0,0) if the collider is disabled!
                    // Since InspectionController disables the collider, we MUST calculate world size manually:
                    Vector2 worldSize = new Vector2(
                        collider.size.x * Mathf.Abs(collider.transform.lossyScale.x),
                        collider.size.y * Mathf.Abs(collider.transform.lossyScale.y)
                    );
                    
                    float extentsY = worldSize.y / 2f;
                    float extentsX = worldSize.x / 2f;
                    
                    float sizeY = extentsY + _borderValue;
                    float sizeX = (extentsX + _borderValue) / aspect;

                    targetSize = Mathf.Max(sizeX, sizeY);
                }
            }

            StartTransition(targetPos, targetSize);
        }

        /// <summary>
        /// Tweens the camera back to the default room view.
        /// </summary>
        public void ReturnToRoom()
        {
            _hasSavedPosition = false;
            StartTransition(_defaultRoomPosition, _defaultOrthographicSize);
        }

        /// <summary>
        /// Instantly snaps the camera back to the default room view with no tween.
        /// </summary>
        public void SnapToRoom()
        {
            _hasSavedPosition = false;
            SnapTo(_defaultRoomPosition, _defaultOrthographicSize);
        }

        /// <summary>
        /// Saves the current camera position and size so it can be restored later.
        /// </summary>
        public void SaveCurrentPosition()
        {
            if (_cam == null) return;
            _savedPosition = _cam.transform.position;
            _savedSize = _cam.orthographicSize;
            _hasSavedPosition = true;
        }

        /// <summary>
        /// Returns to the last saved position (e.g. the subroom view before zooming in).
        /// Falls back to ReturnToRoom() if nothing was saved.
        /// </summary>
        public void ReturnToSavedPosition()
        {
            if (_hasSavedPosition)
            {
                StartTransition(_savedPosition, _savedSize);
                _hasSavedPosition = false;
            }
            else
            {
                ReturnToRoom();
            }
        }

        private void SnapTo(Vector3 targetPosition, float targetSize)
        {
            if (_cam == null)
                return;

            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
                _transitionCoroutine = null;
            }

            _cam.transform.position = targetPosition;
            _cam.orthographicSize = targetSize;
        }

        private void StartTransition(Vector3 targetPosition, float targetSize)
        {
            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
            }
            _transitionCoroutine = StartCoroutine(TransitionRoutine(targetPosition, targetSize));
        }

        private IEnumerator TransitionRoutine(Vector3 targetPosition, float targetSize)
        {
            Vector3 startPos = _cam.transform.position;
            float startSize = _cam.orthographicSize;
            float elapsed = 0f;

            while (elapsed < _transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0, 1, elapsed / _transitionDuration);

                _cam.transform.position = Vector3.Lerp(startPos, targetPosition, t);
                _cam.orthographicSize = Mathf.Lerp(startSize, targetSize, t);

                yield return null;
            }

            _cam.transform.position = targetPosition;
            _cam.orthographicSize = targetSize;
            _transitionCoroutine = null;
        }
    }
}
