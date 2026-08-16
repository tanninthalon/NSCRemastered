#if UNITY_EDITOR
using NSC.Room;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NSC.EditorTools
{
    /// <summary>
    /// Registers the authored forensic workflow rooms with the bootstrap RoomManager.
    /// This is intentionally idempotent so it can be safely run after content updates.
    /// </summary>
    public static class RegisterForensicWorkflowRooms
    {
        private const string MainScenePath = "Assets/Scenes/MainScene.unity";

        private static readonly string[] RoomDataPaths =
        {
            "Assets/RoomData/XrayRoom.asset",
            "Assets/RoomData/CentrifugeRoom.asset",
            "Assets/RoomData/SpectrometerRoom.asset",
            "Assets/RoomData/MicroscopeRoom.asset",
        };

        [MenuItem("NSC/Case Setup/Register Forensic Workflow Rooms")]
        private static void RegisterRooms()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            RoomManager roomManager = Object.FindFirstObjectByType<RoomManager>();
            if (roomManager == null)
            {
                Debug.LogError("[ForensicWorkflowSetup] MainScene has no RoomManager.");
                return;
            }

            SerializedObject serializedManager = new SerializedObject(roomManager);
            SerializedProperty roomList = serializedManager.FindProperty("_roomDataList");
            if (roomList == null || !roomList.isArray)
            {
                Debug.LogError("[ForensicWorkflowSetup] Could not read RoomManager._roomDataList.");
                return;
            }

            int added = 0;
            foreach (string roomDataPath in RoomDataPaths)
            {
                RoomData roomData = AssetDatabase.LoadAssetAtPath<RoomData>(roomDataPath);
                if (roomData == null)
                {
                    Debug.LogError($"[ForensicWorkflowSetup] Missing RoomData asset: {roomDataPath}");
                    continue;
                }

                if (Contains(roomList, roomData))
                    continue;

                roomList.InsertArrayElementAtIndex(roomList.arraySize);
                roomList.GetArrayElementAtIndex(roomList.arraySize - 1).objectReferenceValue = roomData;
                added++;
            }

            if (added == 0)
            {
                Debug.Log("[ForensicWorkflowSetup] All forensic workflow rooms are already registered.");
                return;
            }

            serializedManager.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[ForensicWorkflowSetup] Registered {added} forensic workflow room(s) in MainScene.");
        }

        private static bool Contains(SerializedProperty roomList, RoomData expected)
        {
            for (int i = 0; i < roomList.arraySize; i++)
            {
                if (roomList.GetArrayElementAtIndex(i).objectReferenceValue == expected)
                    return true;
            }

            return false;
        }
    }
}
#endif
