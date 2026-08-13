using System;
using System.Collections.Generic;
using NSC.Room;
using UnityEngine;

namespace NSC.OrganInvestigation
{
    public class OrganInvestigationManager : MonoBehaviour
    {
        private class OrganRegistration
        {
            public string BackgroundSourceRoomId;
            public GameObject BackgroundPrefab;
            public GameObject SpecificContentPrefab;
            public readonly HashSet<GameObject> BodyObjectsToHide = new HashSet<GameObject>();
        }

        public static OrganInvestigationManager Instance { get; private set; }

        [Header("Hub Room")]
        [SerializeField] private string _hubRoomId = "organ";
        [SerializeField] private GameObject _hubContentPrefab;

        private readonly Dictionary<string, OrganRegistration> _registrations = new Dictionary<string, OrganRegistration>();
        private readonly HashSet<string> _inspectedOrganIds = new HashSet<string>();

        private string _activeSpecificOrganId;
        private bool _activeSpecificOpenedFromHub;

        public IReadOnlyCollection<string> InspectedOrganIds => _inspectedOrganIds;

        public event Action OnInspectedOrgansChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void RegisterOrgan(
            string organId,
            string backgroundSourceRoomId,
            GameObject backgroundPrefab,
            GameObject specificContentPrefab,
            GameObject bodyVisualToHide,
            GameObject bodyHitboxToDisable)
        {
            string normalizedOrganId = NormalizeOrganId(organId);
            if (string.IsNullOrEmpty(normalizedOrganId))
                return;

            if (!_registrations.TryGetValue(normalizedOrganId, out OrganRegistration registration))
            {
                registration = new OrganRegistration();
                _registrations.Add(normalizedOrganId, registration);
            }

            if (!string.IsNullOrWhiteSpace(backgroundSourceRoomId))
                registration.BackgroundSourceRoomId = backgroundSourceRoomId.Trim();

            if (backgroundPrefab != null)
                registration.BackgroundPrefab = backgroundPrefab;

            if (specificContentPrefab != null)
                registration.SpecificContentPrefab = specificContentPrefab;

            if (bodyVisualToHide != null)
                registration.BodyObjectsToHide.Add(bodyVisualToHide);

            if (bodyHitboxToDisable != null)
                registration.BodyObjectsToHide.Add(bodyHitboxToDisable);

            if (_inspectedOrganIds.Contains(normalizedOrganId))
                ApplyInspectedBodyState(registration);
        }

        public bool EnterOrganFromBody(OrganInvestigationEntry entry)
        {
            if (entry == null)
                return false;

            if (!TryResolveRegistration(entry, out string organId, out OrganRegistration registration))
                return false;

            if (registration.BackgroundPrefab == null)
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot enter organ '{organId}' because no background prefab is registered.");
                return false;
            }

            if (registration.SpecificContentPrefab == null)
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot enter organ '{organId}' because no specific organ content prefab is registered.");
                return false;
            }

            if (RoomManager.Instance == null)
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot enter organ '{organId}' because no RoomManager exists.");
                return false;
            }

            bool isNewInspection = _inspectedOrganIds.Add(organId);
            ApplyInspectedBodyState(registration);
            if (isNewInspection)
                OnInspectedOrgansChanged?.Invoke();

            _activeSpecificOrganId = organId;
            _activeSpecificOpenedFromHub = false;

            RoomManager.Instance.LoadSubRoom(BuildSpecificRoomId(organId), registration.BackgroundPrefab, registration.SpecificContentPrefab);
            return true;
        }

        public bool EnterOrganFromHub(string organId)
        {
            string normalizedOrganId = NormalizeOrganId(organId);
            if (string.IsNullOrEmpty(normalizedOrganId))
                return false;

            if (!_registrations.TryGetValue(normalizedOrganId, out OrganRegistration registration))
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot re-enter organ '{organId}' because it has not been registered.");
                return false;
            }

            if (registration.BackgroundPrefab == null || registration.SpecificContentPrefab == null)
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot re-enter organ '{organId}' because its room setup is incomplete.");
                return false;
            }

            if (RoomManager.Instance == null)
            {
                Debug.LogWarning($"[OrganInvestigationManager] Cannot re-enter organ '{organId}' because no RoomManager exists.");
                return false;
            }

            _activeSpecificOrganId = normalizedOrganId;
            _activeSpecificOpenedFromHub = true;

            RoomManager.Instance.LoadSubRoom(BuildSpecificRoomId(normalizedOrganId), registration.BackgroundPrefab, registration.SpecificContentPrefab);
            return true;
        }

        public bool TryHandleSubRoomExit()
        {
            if (!IsSpecificOrganRoomActive())
            {
                if (!string.IsNullOrEmpty(_activeSpecificOrganId))
                    ClearActiveSpecificContext();

                return false;
            }

            if (_activeSpecificOpenedFromHub)
            {
                ClearActiveSpecificContext();
                return false;
            }

            if (!_registrations.TryGetValue(_activeSpecificOrganId, out OrganRegistration registration))
            {
                ClearActiveSpecificContext();
                return false;
            }

            if (registration.BackgroundPrefab == null || _hubContentPrefab == null)
            {
                Debug.LogWarning("[OrganInvestigationManager] Cannot route exit to the organ hub because the hub setup is incomplete.");
                ClearActiveSpecificContext();
                return false;
            }

            if (RoomManager.Instance == null)
            {
                Debug.LogWarning("[OrganInvestigationManager] Cannot route exit to the organ hub because no RoomManager exists.");
                ClearActiveSpecificContext();
                return false;
            }

            RoomManager.Instance.ReplaceSubRoom(GetHubRoomId(), registration.BackgroundPrefab, _hubContentPrefab);
            ClearActiveSpecificContext();
            return true;
        }

        public bool IsOrganInspected(string organId)
        {
            string normalizedOrganId = NormalizeOrganId(organId);
            return !string.IsNullOrEmpty(normalizedOrganId) && _inspectedOrganIds.Contains(normalizedOrganId);
        }

        /// <summary>
        /// Reapplies body-object hiding after another system restores inspected child objects.
        /// </summary>
        public void RefreshInspectedBodyObjects()
        {
            foreach (string organId in _inspectedOrganIds)
            {
                if (_registrations.TryGetValue(organId, out OrganRegistration registration))
                    ApplyInspectedBodyState(registration);
            }
        }

        private bool TryResolveRegistration(OrganInvestigationEntry entry, out string organId, out OrganRegistration registration)
        {
            organId = NormalizeOrganId(entry.OrganId);
            registration = null;

            if (string.IsNullOrEmpty(organId))
            {
                Debug.LogWarning($"[OrganInvestigationManager] '{entry.gameObject.name}' has no Organ ID configured.");
                return false;
            }

            if (!entry.TryGetBackgroundSource(out string backgroundSourceRoomId, out GameObject backgroundPrefab))
            {
                Debug.LogWarning($"[OrganInvestigationManager] '{entry.gameObject.name}' cannot resolve its organ investigation background.");
                return false;
            }

            GameObject specificContentPrefab = entry.GetSpecificOrganContentPrefab();
            GameObject bodyVisualToHide = entry.GetBodyObjectToHide();
            GameObject bodyHitboxToDisable = entry.gameObject;

            RegisterOrgan(
                organId,
                backgroundSourceRoomId,
                backgroundPrefab,
                specificContentPrefab,
                bodyVisualToHide,
                bodyHitboxToDisable);
            return _registrations.TryGetValue(organId, out registration);
        }

        private void ApplyInspectedBodyState(OrganRegistration registration)
        {
            if (registration == null)
                return;

            foreach (GameObject bodyObject in registration.BodyObjectsToHide)
            {
                if (bodyObject != null)
                    bodyObject.SetActive(false);
            }
        }

        private bool IsSpecificOrganRoomActive()
        {
            if (string.IsNullOrEmpty(_activeSpecificOrganId) || RoomManager.Instance == null || RoomManager.Instance.ActiveRoom == null)
                return false;

            return string.Equals(
                RoomManager.Instance.ActiveRoom.RoomId,
                BuildSpecificRoomId(_activeSpecificOrganId),
                StringComparison.Ordinal);
        }

        private void ClearActiveSpecificContext()
        {
            _activeSpecificOrganId = null;
            _activeSpecificOpenedFromHub = false;
        }

        private string BuildSpecificRoomId(string organId)
        {
            return $"organ_specific_{NormalizeOrganId(organId)}";
        }

        private string GetHubRoomId()
        {
            return string.IsNullOrWhiteSpace(_hubRoomId)
                ? "organ"
                : _hubRoomId.Trim();
        }

        private static string NormalizeOrganId(string organId)
        {
            return string.IsNullOrWhiteSpace(organId)
                ? null
                : organId.Trim().ToLowerInvariant();
        }
    }
}
