using UnityEngine;
using NSC.Room;
using NSC.OrganInvestigation;
using NSC.UI.Dialogue;

namespace NSC.Interaction
{
    /// <summary>
    /// Opens a subroom background, then optionally spawns a content prefab on top of it.
    /// This is useful for reusable organ investigation backgrounds with different organ prefabs.
    /// </summary>
    public class SubroomInteractable : Interactable
    {
        [Header("Subroom Background")]
        [Tooltip("RoomData for the reusable subroom background.")]
        public RoomData SubroomData;

        [Tooltip("Direct background prefab override. Use this if you want to skip making a RoomData asset.")]
        public GameObject SubroomPrefab;

        [Tooltip("Unique ID for the direct background prefab path. Only used when SubroomData is empty.")]
        public string SubroomPrefabId;

        [Header("Opened Content")]
        [Tooltip("Optional prefab to spawn on top of the subroom background, like a specific organ investigation layout.")]
        public GameObject OpenedContentPrefab;

        public override void OnInteract()
        {
            Debug.Log($"[SubroomInteractable] Interacted with {gameObject.name}. Entering Subroom.");
            DialogueSequenceClickTarget.NotifyTargets(gameObject);

            OrganInvestigationEntry organEntry = GetComponent<OrganInvestigationEntry>();
            if (organEntry != null)
            {
                if (organEntry.TryHandleInteract())
                    OnInteractEvent?.Invoke();

                return;
            }

            if (RoomManager.Instance != null)
            {
                if (SubroomData != null)
                {
                    RoomManager.Instance.LoadSubRoom(SubroomData, OpenedContentPrefab);
                }
                else if (SubroomPrefab != null)
                {
                    RoomManager.Instance.LoadSubRoom(SubroomPrefabId, SubroomPrefab, OpenedContentPrefab);
                }
                else
                {
                    Debug.LogWarning($"[SubroomInteractable] {gameObject.name} has no SubroomData or SubroomPrefab assigned.");
                }
            }

            OnInteractEvent?.Invoke();
        }
    }
}
