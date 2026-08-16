using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using NSC.Core;

namespace NSC.Room
{
    /// <summary>
    /// Loads and unloads rooms dynamically via prefabs.
    /// Lives in the bootstrap scene with DontDestroyOnLoad.
    /// </summary>
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance { get; private set; }

        [Tooltip("List of all rooms available in the game. Drag RoomData assets here.")]
        [SerializeField] private List<RoomData> _roomDataList = new List<RoomData>();

        [Tooltip("If true, automatically loads the first room in the list on start.")]
        [SerializeField] private bool _autoLoadFirstRoomOnStart = true;

        [Header("Transition Settings")]
        [Tooltip("How long the fade to black takes in seconds.")]
        [SerializeField] private float _fadeDuration = 0.3f;
        [Tooltip("Color to fade to (usually black).")]
        [SerializeField] private Color _fadeColor = Color.black;

        public RoomController ActiveRoom { get; private set; }

        private Dictionary<string, RoomData> _roomDataCache;
        private readonly Dictionary<string, RoomController> _roomPool = new Dictionary<string, RoomController>();
        private readonly Dictionary<string, RoomPoolSource> _roomPoolSources = new Dictionary<string, RoomPoolSource>();
        private readonly Stack<RoomController> _subRoomHistory = new Stack<RoomController>();

        private bool _isTransitioning = false;
        private CanvasGroup _fadeCanvasGroup;
        private Image _fadeImage;

        private class RoomPoolSource
        {
            public GameObject BackgroundPrefab;
            public GameObject DynamicContentPrefab;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildCache();
            CreateFaderUI();
        }

        private void CreateFaderUI()
        {
            GameObject faderObj = new GameObject("RoomTransitionFader");
            faderObj.transform.SetParent(transform);

            var canvas = faderObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;

            faderObj.AddComponent<CanvasScaler>();
            faderObj.AddComponent<GraphicRaycaster>();

            GameObject imageObj = new GameObject("FadeImage");
            imageObj.transform.SetParent(faderObj.transform, false);

            _fadeImage = imageObj.AddComponent<Image>();
            _fadeImage.color = _fadeColor;

            var rect = _fadeImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _fadeCanvasGroup = faderObj.AddComponent<CanvasGroup>();
            _fadeCanvasGroup.alpha = 0f;
            _fadeCanvasGroup.blocksRaycasts = false;
            _fadeCanvasGroup.interactable = false;
        }

        private void Start()
        {
            if (_autoLoadFirstRoomOnStart && _roomDataList.Count > 0)
                LoadRoom(_roomDataList[0].RoomId);
        }

        private void BuildCache()
        {
            _roomDataCache = new Dictionary<string, RoomData>();
            foreach (var data in _roomDataList)
            {
                if (data == null || string.IsNullOrEmpty(data.RoomId))
                {
                    Debug.LogWarning("[RoomManager] Found invalid RoomData in list.");
                    continue;
                }

                if (_roomDataCache.ContainsKey(data.RoomId))
                {
                    Debug.LogError($"[RoomManager] Duplicate Room ID: {data.RoomId}");
                    continue;
                }

                _roomDataCache.Add(data.RoomId, data);
            }
        }

        public void LoadRoom(string roomId)
        {
            if (_isTransitioning)
                return;

            StartCoroutine(LoadRoomRoutine(roomId));
        }

        private IEnumerator LoadRoomRoutine(string roomId)
        {
            if (!_roomDataCache.TryGetValue(roomId, out RoomData data))
            {
                Debug.LogError($"[RoomManager] Cannot load room: '{roomId}' not found.");
                yield break;
            }

            if (data.RoomPrefab == null)
            {
                Debug.LogError($"[RoomManager] RoomData '{roomId}' has no prefab assigned.");
                yield break;
            }

            _isTransitioning = true;
            try
            {
                yield return StartCoroutine(FadeRoutine(1f));

                _subRoomHistory.Clear();
                if (NSC.Interaction.InspectionController.Instance != null)
                    NSC.Interaction.InspectionController.Instance.ClearInspection();
                NSC.OrganInvestigation.OrganInvestigationManager.Instance?.RefreshInspectedBodyObjects();

                DeactivateCurrentRoom();

                RememberRoomPoolSource(roomId, data.RoomPrefab, null);
                RoomController room = GetOrCreateRoom(roomId, data.RoomPrefab, "room");
                if (room != null)
                {
                    room.SetDynamicContent(null);
                    room.gameObject.SetActive(true);
                    room.OnRoomEnter();
                }

                GameStateManager.Instance?.SetNavigationState(NavigationState.RoomView);
                GameStateManager.Instance?.SetInteractionState(InteractionState.Idle);

                yield return StartCoroutine(FadeRoutine(0f));
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        public void DeactivateCurrentRoom()
        {
            if (ActiveRoom == null)
                return;

            ActiveRoom.OnRoomExit();
            ActiveRoom.gameObject.SetActive(false);
        }

        public void LoadSubRoom(RoomData subRoomData)
        {
            LoadSubRoom(subRoomData, null);
        }

        public void LoadSubRoom(RoomData subRoomData, GameObject dynamicContentPrefab)
        {
            if (subRoomData == null || subRoomData.RoomPrefab == null)
                return;

            if (string.IsNullOrEmpty(subRoomData.RoomId))
            {
                Debug.LogError("[RoomManager] Cannot load SubRoom because its RoomData has no RoomId set! Please assign a unique ID in the asset.");
                return;
            }

            if (ActiveRoom != null && ActiveRoom.RoomId == subRoomData.RoomId)
            {
                Debug.LogWarning($"[RoomManager] Already in SubRoom: {subRoomData.RoomId}. Ignoring.");
                return;
            }

            LoadSubRoomInternal(subRoomData.RoomId, subRoomData.RoomPrefab, dynamicContentPrefab, pushCurrentRoomToHistory: true);
        }

        public void LoadSubRoom(string roomId, GameObject backgroundPrefab)
        {
            LoadSubRoom(roomId, backgroundPrefab, null);
        }

        public void LoadSubRoom(string roomId, GameObject backgroundPrefab, GameObject dynamicContentPrefab)
        {
            if (backgroundPrefab == null)
            {
                Debug.LogError("[RoomManager] Cannot load SubRoom because the background prefab is null.");
                return;
            }

            if (string.IsNullOrWhiteSpace(roomId))
            {
                Debug.LogError("[RoomManager] Cannot load SubRoom because no subroom ID was provided.");
                return;
            }

            if (ActiveRoom != null && ActiveRoom.RoomId == roomId)
            {
                Debug.LogWarning($"[RoomManager] Already in SubRoom: {roomId}. Ignoring.");
                return;
            }

            LoadSubRoomInternal(roomId, backgroundPrefab, dynamicContentPrefab, pushCurrentRoomToHistory: true);
        }

        public void ReplaceSubRoom(string roomId, GameObject backgroundPrefab, GameObject dynamicContentPrefab)
        {
            if (backgroundPrefab == null)
            {
                Debug.LogError("[RoomManager] Cannot replace SubRoom because the background prefab is null.");
                return;
            }

            if (string.IsNullOrWhiteSpace(roomId))
            {
                Debug.LogError("[RoomManager] Cannot replace SubRoom because no subroom ID was provided.");
                return;
            }

            LoadSubRoomInternal(roomId, backgroundPrefab, dynamicContentPrefab, pushCurrentRoomToHistory: false);
        }

        private void LoadSubRoomInternal(string roomId, GameObject backgroundPrefab, GameObject dynamicContentPrefab, bool pushCurrentRoomToHistory)
        {
            if (_isTransitioning)
                return;

            StartCoroutine(LoadSubRoomRoutine(roomId, backgroundPrefab, dynamicContentPrefab, pushCurrentRoomToHistory));
        }

        private IEnumerator LoadSubRoomRoutine(string roomId, GameObject backgroundPrefab, GameObject dynamicContentPrefab, bool pushCurrentRoomToHistory)
        {
            _isTransitioning = true;
            yield return StartCoroutine(FadeRoutine(1f));

            if (NSC.Interaction.InspectionController.Instance != null)
                NSC.Interaction.InspectionController.Instance.ClearInspection();
            NSC.OrganInvestigation.OrganInvestigationManager.Instance?.RefreshInspectedBodyObjects();

            GameStateManager.Instance?.SetInteractionState(InteractionState.Idle);
            NSC.Camera.CameraController.Instance?.SnapToRoom();

            if (ActiveRoom != null)
            {
                if (pushCurrentRoomToHistory)
                    _subRoomHistory.Push(ActiveRoom);

                DeactivateCurrentRoom();
            }

            RememberRoomPoolSource(roomId, backgroundPrefab, dynamicContentPrefab);
            RoomController room = GetOrCreateRoom(roomId, backgroundPrefab, "SubRoom");
            if (room != null)
            {
                room.SetDynamicContent(dynamicContentPrefab);
                room.gameObject.SetActive(true);
                room.OnRoomEnter();
            }

            GameStateManager.Instance?.SetNavigationState(NavigationState.SubRoomView);
            yield return StartCoroutine(FadeRoutine(0f));
            _isTransitioning = false;
        }

        public void ExitSubRoom()
        {
            if (_isTransitioning)
                return;
            if (GameStateManager.Instance.NavigationState != NavigationState.SubRoomView)
                return;
            if (_subRoomHistory.Count == 0)
                return;

            StartCoroutine(ExitSubRoomRoutine());
        }

        /// <summary>
        /// Removes every pooled runtime room, then recreates the currently active room from its source prefab.
        /// This resets room-local objects and behaviours without restarting the whole game session.
        /// </summary>
        public bool ResetActiveRoomFromPrefab()
        {
            if (_isTransitioning)
            {
                Debug.LogWarning("[RoomManager] Cannot reset the active room while a room transition is already running.");
                return false;
            }

            if (ActiveRoom == null)
            {
                Debug.LogWarning("[RoomManager] Cannot reset because there is no active room.");
                return false;
            }

            string activeRoomId = ActiveRoom.RoomId;
            if (!TryGetRoomPoolSource(activeRoomId, out RoomPoolSource source))
            {
                Debug.LogWarning($"[RoomManager] Cannot reset active room '{activeRoomId}' because its source prefab is unknown.");
                return false;
            }

            bool restoreAsSubRoom = GameStateManager.Instance != null
                && GameStateManager.Instance.NavigationState == NavigationState.SubRoomView;
            StartCoroutine(ResetActiveRoomRoutine(activeRoomId, source, restoreAsSubRoom));
            return true;
        }

        private IEnumerator ResetActiveRoomRoutine(string roomId, RoomPoolSource source, bool restoreAsSubRoom)
        {
            _isTransitioning = true;
            yield return StartCoroutine(FadeRoutine(1f));

            if (NSC.Interaction.InspectionController.Instance != null)
                NSC.Interaction.InspectionController.Instance.ClearInspection();
            NSC.OrganInvestigation.OrganInvestigationManager.Instance?.RefreshInspectedBodyObjects();

            NSC.Camera.CameraController.Instance?.SnapToRoom();
            ClearRoomPool();

            RoomController room = GetOrCreateRoom(roomId, source.BackgroundPrefab, "reset room");
            if (room != null)
            {
                room.SetDynamicContent(source.DynamicContentPrefab);
                room.gameObject.SetActive(true);
                room.OnRoomEnter();
            }

            GameStateManager.Instance?.SetNavigationState(
                restoreAsSubRoom ? NavigationState.SubRoomView : NavigationState.RoomView);
            GameStateManager.Instance?.SetInteractionState(InteractionState.Idle);

            yield return StartCoroutine(FadeRoutine(0f));
            _isTransitioning = false;
        }

        private IEnumerator ExitSubRoomRoutine()
        {
            _isTransitioning = true;
            yield return StartCoroutine(FadeRoutine(1f));

            DeactivateCurrentRoom();

            RoomController previousRoom = _subRoomHistory.Pop();
            if (previousRoom != null)
            {
                Debug.Log($"[RoomManager] Returning to Room: {previousRoom.RoomId}");
                previousRoom.gameObject.SetActive(true);
                previousRoom.OnRoomEnter();
            }

            if (_subRoomHistory.Count == 0)
                GameStateManager.Instance?.SetNavigationState(NavigationState.RoomView);

            NSC.Camera.CameraController.Instance?.ReturnToRoom();
            yield return StartCoroutine(FadeRoutine(0f));
            _isTransitioning = false;
        }

        public void LoadNextRoom()
        {
            if (_roomDataList.Count == 0)
                return;

            int currentIndex = GetCurrentRoomIndex();
            int nextIndex = (currentIndex + 1) % _roomDataList.Count;
            LoadRoom(_roomDataList[nextIndex].RoomId);
        }

        public void LoadPreviousRoom()
        {
            if (_roomDataList.Count == 0)
                return;

            int currentIndex = GetCurrentRoomIndex();
            int prevIndex = currentIndex - 1;
            if (prevIndex < 0)
                prevIndex = _roomDataList.Count - 1;

            LoadRoom(_roomDataList[prevIndex].RoomId);
        }

        private int GetCurrentRoomIndex()
        {
            if (ActiveRoom == null)
                return -1;

            for (int i = 0; i < _roomDataList.Count; i++)
            {
                if (_roomDataList[i].RoomId == ActiveRoom.RoomId)
                    return i;
            }

            return -1;
        }

        private RoomController GetOrCreateRoom(string roomId, GameObject prefab, string logLabel)
        {
            if (_roomPool.TryGetValue(roomId, out RoomController pooledRoom) && pooledRoom != null)
            {
                pooledRoom.SetRuntimeRoomId(roomId);
                Debug.Log($"[RoomManager] Activating pooled {logLabel}: {roomId}");
                return pooledRoom;
            }

            Debug.Log($"[RoomManager] Instantiating {logLabel}: {roomId}");
            var go = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            var roomCtrl = go.GetComponent<RoomController>();
            if (roomCtrl == null)
            {
                Debug.LogError($"[RoomManager] Prefab '{prefab.name}' is missing a RoomController on its root.");
                Destroy(go);
                return null;
            }

            roomCtrl.SetRuntimeRoomId(roomId);
            _roomPool[roomId] = roomCtrl;
            return roomCtrl;
        }

        private void RememberRoomPoolSource(string roomId, GameObject backgroundPrefab, GameObject dynamicContentPrefab)
        {
            if (string.IsNullOrWhiteSpace(roomId) || backgroundPrefab == null)
                return;

            _roomPoolSources[roomId] = new RoomPoolSource
            {
                BackgroundPrefab = backgroundPrefab,
                DynamicContentPrefab = dynamicContentPrefab,
            };
        }

        private bool TryGetRoomPoolSource(string roomId, out RoomPoolSource source)
        {
            if (_roomPoolSources.TryGetValue(roomId, out source)
                && source != null
                && source.BackgroundPrefab != null)
            {
                return true;
            }

            if (_roomDataCache.TryGetValue(roomId, out RoomData roomData) && roomData != null && roomData.RoomPrefab != null)
            {
                source = new RoomPoolSource
                {
                    BackgroundPrefab = roomData.RoomPrefab,
                    DynamicContentPrefab = null,
                };
                return true;
            }

            source = null;
            return false;
        }

        private void ClearRoomPool()
        {
            _subRoomHistory.Clear();
            ActiveRoom = null;

            foreach (RoomController room in _roomPool.Values)
            {
                if (room == null)
                    continue;

                room.OnRoomExit();
                room.OnRoomUnloading();
                Destroy(room.gameObject);
            }

            _roomPool.Clear();
            _roomPoolSources.Clear();
        }

        private IEnumerator FadeRoutine(float targetAlpha)
        {
            if (_fadeCanvasGroup == null)
                yield break;

            if (targetAlpha > 0f)
                _fadeCanvasGroup.blocksRaycasts = true;

            float startAlpha = _fadeCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < _fadeDuration)
            {
                // UI navigation must remain responsive while gameplay time is paused.
                elapsed += Time.unscaledDeltaTime;
                _fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / _fadeDuration);
                yield return null;
            }

            _fadeCanvasGroup.alpha = targetAlpha;

            if (targetAlpha == 0f)
                _fadeCanvasGroup.blocksRaycasts = false;
        }

        internal void RegisterActiveRoom(RoomController room)
        {
            ActiveRoom = room;
            Debug.Log($"[RoomManager] Room Registered: {room.RoomId}");
        }

        internal void UnregisterActiveRoom(RoomController room)
        {
            if (ActiveRoom == room)
            {
                ActiveRoom = null;
                Debug.Log($"[RoomManager] Room Unregistered: {room.RoomId}");
            }
        }
    }
}
