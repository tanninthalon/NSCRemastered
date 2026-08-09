using UnityEngine;

namespace NSC.Room
{
    /// <summary>
    /// Data asset that links a logical room identifier to its prefab.
    /// Create one per room via the Asset menu and add it to
    /// <see cref="RoomManager.RoomDataList"/> in the inspector.
    ///
    /// This is the ONLY inspector wiring required for the room system.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomData_New", menuName = "NSC/Room Data")]
    public class RoomData : ScriptableObject
    {
        [Tooltip("Unique string identifier for this room (e.g. 'library', 'garden').")]
        public string RoomId;

        [Tooltip("The prefab that contains the room's background, interactables, and optional room UI.")]
        public GameObject RoomPrefab;
    }
}
