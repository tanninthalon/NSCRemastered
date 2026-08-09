using System.Collections.Generic;
using UnityEngine;

namespace NSC.Room
{
    /// <summary>
    /// Placed on the root GameObject of every Room prefab.
    ///
    /// Responsibilities:
    ///   - Announces itself to <see cref="RoomManager"/> when instantiated.
    ///   - Provides a clean public surface for room-level operations.
    ///   - Optionally hosts dynamic content spawned on top of the room background.
    /// </summary>
    public class RoomController : MonoBehaviour
    {
        [Header("Room")]
        [Tooltip("Must match the RoomId set in the corresponding RoomData asset.")]
        [SerializeField] private string _roomId;

        private string _runtimeRoomId;

        public string RoomId => string.IsNullOrWhiteSpace(_runtimeRoomId) ? _roomId : _runtimeRoomId;
        public string PrefabRoomId => _roomId;

        private GameObject _activeDynamicContent;
        private readonly Dictionary<GameObject, GameObject> _dynamicContentPool = new Dictionary<GameObject, GameObject>();

        private void OnEnable()
        {
            RoomManager.Instance?.RegisterActiveRoom(this);
        }

        private void OnDisable()
        {
            RoomManager.Instance?.UnregisterActiveRoom(this);
        }

        internal void SetRuntimeRoomId(string runtimeRoomId)
        {
            _runtimeRoomId = string.IsNullOrWhiteSpace(runtimeRoomId)
                ? _roomId
                : runtimeRoomId.Trim();
        }

        public void SetDynamicContent(GameObject contentPrefab)
        {
            ClearDynamicContent();

            if (contentPrefab == null)
                return;

            if (!_dynamicContentPool.TryGetValue(contentPrefab, out GameObject pooledContent) || pooledContent == null)
            {
                pooledContent = Instantiate(contentPrefab, transform, false);
                pooledContent.name = contentPrefab.name;
                pooledContent.SetActive(false);
                _dynamicContentPool[contentPrefab] = pooledContent;
            }

            _activeDynamicContent = pooledContent;
            _activeDynamicContent.transform.SetParent(transform, false);
            _activeDynamicContent.SetActive(true);
        }

        public void ClearDynamicContent()
        {
            if (_activeDynamicContent == null)
                return;

            _activeDynamicContent.SetActive(false);
            _activeDynamicContent = null;
        }

        /// <summary>
        /// Called by <see cref="RoomManager"/> when the room is activated from the pool.
        /// Override in subclasses to reset state (animations, positions) since Awake/Start won't run again.
        /// </summary>
        public virtual void OnRoomEnter() { }

        /// <summary>
        /// Called by <see cref="RoomManager"/> when the room is deactivated and returned to the pool.
        /// Override to clean up state or save puzzle progress.
        /// </summary>
        public virtual void OnRoomExit()
        {
            ClearDynamicContent();
        }

        /// <summary>
        /// Called by <see cref="RoomManager"/> just before the room is destroyed.
        /// </summary>
        public virtual void OnRoomUnloading()
        {
            foreach (GameObject pooledContent in _dynamicContentPool.Values)
            {
                if (pooledContent != null)
                    Destroy(pooledContent);
            }

            _dynamicContentPool.Clear();
            _activeDynamicContent = null;
        }
    }
}
