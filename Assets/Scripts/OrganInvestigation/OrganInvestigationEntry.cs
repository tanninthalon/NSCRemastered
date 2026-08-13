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
            GameObject configuredPrefab = GetValidatedContentPrefab(_specificOrganContentPrefab, nameof(_specificOrganContentPrefab));
            if (configuredPrefab != null)
                return configuredPrefab;

            if (_subroomInteractable == null)
                _subroomInteractable = GetComponent<SubroomInteractable>();

            if (_subroomInteractable != null)
                return GetValidatedContentPrefab(_subroomInteractable.OpenedContentPrefab, nameof(SubroomInteractable.OpenedContentPrefab));

            return null;
        }

        public GameObject GetBodyObjectToHide()
        {
            if (_bodyObjectToHide != null)
                return _bodyObjectToHide;

            return gameObject;
        }

        private GameObject GetValidatedContentPrefab(GameObject candidate, string fieldName)
        {
            if (candidate == null)
                return null;

            if (candidate == gameObject)
            {
                Debug.LogWarning(
                    $"[OrganInvestigationEntry] '{gameObject.name}' has {fieldName} set to itself. " +
                    "No valid organ content prefab will be loaded from that field.");
                return null;
            }

            return candidate;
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
