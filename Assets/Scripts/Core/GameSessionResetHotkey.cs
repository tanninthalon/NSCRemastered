using NSC.Room;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NSC.Core
{
    /// <summary>
    /// Development hotkey that rebuilds the active room from its prefab.
    /// </summary>
    public class GameSessionResetHotkey : MonoBehaviour
    {
        public static GameSessionResetHotkey Instance { get; private set; }

        [Header("Reset")]
        [SerializeField] private bool _enableResetHotkey = true;
        [SerializeField] private bool _allowNumpadZero = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            // Keep the listener available across room and scene transitions.
            transform.SetParent(null);
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            if (!_enableResetHotkey || Keyboard.current == null)
                return;

            bool pressedZero = Keyboard.current.digit0Key.wasPressedThisFrame;
            bool pressedNumpadZero = _allowNumpadZero && Keyboard.current.numpad0Key.wasPressedThisFrame;
            if (pressedZero || pressedNumpadZero)
                ResetSession();
        }

        public void ResetSession()
        {
            if (RoomManager.Instance == null)
            {
                Debug.LogWarning("[GameSessionResetHotkey] Cannot reset because no RoomManager exists.");
                return;
            }

            if (RoomManager.Instance.ResetActiveRoomFromPrefab())
                Debug.Log("[GameSessionResetHotkey] Rebuilding the active room from its prefab with the 0 hotkey.");
        }
    }
}
