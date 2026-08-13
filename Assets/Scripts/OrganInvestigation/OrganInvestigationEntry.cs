using NSC.Interaction;
using NSC.Room;
using UnityEngine;

namespace NSC.OrganInvestigation
{
    [RequireComponent(typeof(SubroomInteractable))]
    public class OrganInvestigationEntry : MonoBehaviour
    {
        [SerializeField] private string _organId;
        [SerializeField] private GameObject _specificOrganContentPrefab;
        [SerializeField] private GameObject _bodyObjectToHide;

        private SubroomInteractable _subroomInteractable;

        public string OrganId => _organId;

        private void Awake()
        {
            _subroomInteractable = GetComponent<SubroomInteractable>();
            RegisterWithManagerIfPossible();
        }

        private void OnEnable()
        {
            RegisterWithManagerIfPossible();
        }

        public bool TryHandleInteract()
        {
            RegisterWithManagerIfPossible();

            if (OrganInvestigationManager.Instance == null)
            {
                Debug.LogWarning($"[OrganInvestigationEntry] No OrganInvestigationManager exists for '{gameObject.name}'.");
                return false;
            }

            return OrganInvestigationManager.Instance.EnterOrganFromBody(this);
        }

        public bool TryGetBackgroundSource(out string roomId, out GameObject backgroundPrefab)
        {
            roomId = null;
            backgroundPrefab = null;

            if (_subroomInteractable == null)
                _subroomInteractable = GetComponent<SubroomInteractable>();

            if (_subroomInteractable == null)
                return false;

            if (_subroomInteractable.SubroomData != null && _subroomInteractable.SubroomData.RoomPrefab != null)
            {
                roomId = _subroomInteractable.SubroomData.RoomId;
                backgroundPrefab = _subroomInteractable.SubroomData.RoomPrefab;
                return true;
            }

            if (_subroomInteractable.SubroomPrefab != null)
            {
                roomId = string.IsNullOrWhiteSpace(_subroomInteractable.SubroomPrefabId)
                    ? $"{gameObject.name}_background"
                    : _subroomInteractable.SubroomPrefabId.Trim();
                backgroundPrefab = _subroomInteractable.SubroomPrefab;
                return true;
            }

            return false;
        }

        public GameObject GetSpecificOrganContentPrefab()
        {
            if (_subroomInteractable == null)
                _subroomInteractable = GetComponent<SubroomInteractable>();

            if (_subroomInteractable != null && _subroomInteractable.OpenedContentPrefab == gameObject)
            {
                Debug.LogWarning(
                    $"[OrganInvestigationEntry] '{gameObject.name}' has OpenedContentPrefab set to itself. " +
                    "No valid organ content prefab will be loaded.");
                return null;
            }

            if (_subroomInteractable != null)
                return _subroomInteractable.OpenedContentPrefab;

            return null;
        }

        public GameObject GetBodyObjectToHide()
        {
            if (_bodyObjectToHide != null)
                return _bodyObjectToHide;

            if (_specificOrganContentPrefab != null)
                return _specificOrganContentPrefab;

            return gameObject;
        }

        private void RegisterWithManagerIfPossible()
        {
            if (OrganInvestigationManager.Instance == null)
                return;

            if (!TryGetBackgroundSource(out string roomId, out GameObject backgroundPrefab))
                return;

            OrganInvestigationManager.Instance.RegisterOrgan(
                _organId,
                roomId,
                backgroundPrefab,
                GetSpecificOrganContentPrefab(),
                GetBodyObjectToHide(),
                gameObject);
        }
    }
}
