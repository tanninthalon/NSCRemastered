using System.Collections.Generic;
using UnityEngine;

namespace NSC.UI
{
    /// <summary>
    /// Generic UI panel pool manager.
    /// Instantiates a prefab on first request (or tracks an existing scene object), then toggles it on/off.
    /// Any button with UIPanelTrigger can call into this.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Tooltip("The parent container where dynamic panels will be instantiated (e.g. the Case File frame, or Canvas root).")]
        [SerializeField] private Transform _panelContainer;

        // Key = source prefab or scene reference, Value = the live instance inside the container
        private Dictionary<GameObject, GameObject> _pool = new Dictionary<GameObject, GameObject>();
        private Dictionary<GameObject, UIPanelTrigger> _openTriggers = new Dictionary<GameObject, UIPanelTrigger>();
        // All currently visible panel instances
        private List<GameObject> _activePanels = new List<GameObject>();

        public event System.Action<GameObject> OnPanelOpened;
        public event System.Action<GameObject> OnPanelClosed;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// Shows the panel for the given reference.
        /// If <paramref name="closeOthers"/> is true, all currently visible panels are hidden first.
        /// Returns the live instance so callers can initialise it further if needed.
        /// </summary>
        public GameObject ShowPanel(GameObject reference, bool closeOthers = false, UIPanelTrigger openedBy = null)
        {
            if (reference == null) return null;

            if (closeOthers) CloseAllPanels();

            GameObject instance = GetOrSpawn(reference);
            instance.SetActive(true);

            if (openedBy != null)
                _openTriggers[reference] = openedBy;

            if (!_activePanels.Contains(instance))
            {
                _activePanels.Add(instance);
                OnPanelOpened?.Invoke(instance);
            }

            return instance;
        }

        /// <summary>
        /// Hides the panel that belongs to the given reference.
        /// </summary>
        public void ClosePanel(GameObject reference)
        {
            if (reference == null) return;

            GameObject sourceReference = GetSourceReference(reference);
            GameObject instance = GetInstance(sourceReference);
            if (instance != null)
            {
                instance.SetActive(false);
                _activePanels.Remove(instance);
                _openTriggers.Remove(sourceReference);
                OnPanelClosed?.Invoke(instance);
            }
        }

        /// <summary>
        /// Closes a panel through the trigger that opened it, so configured animations still play.
        /// Falls back to an instant close when no trigger owns the visible instance.
        /// </summary>
        public bool TryClosePanelWithTransition(GameObject referenceOrInstance)
        {
            if (referenceOrInstance == null) return false;

            GameObject sourceReference = GetSourceReference(referenceOrInstance);
            GameObject instance = GetInstance(sourceReference);
            if (instance == null) return false;

            if (_openTriggers.TryGetValue(sourceReference, out UIPanelTrigger trigger) && trigger != null)
            {
                trigger.TriggerClose();
                return true;
            }

            ClosePanel(sourceReference);
            return true;
        }

        /// <summary>Hides all currently visible panels.</summary>
        public void CloseAllPanels()
        {
            for (int i = _activePanels.Count - 1; i >= 0; i--)
            {
                GameObject instance = _activePanels[i];
                if (instance != null)
                {
                    instance.SetActive(false);
                    GameObject sourceReference = GetSourceReference(instance);
                    _openTriggers.Remove(sourceReference);
                    OnPanelClosed?.Invoke(instance);
                }
            }
            _activePanels.Clear();
        }

        /// <summary>Returns true if the panel for this reference is currently visible.</summary>
        public bool IsPanelOpen(GameObject reference)
        {
            if (reference == null) return false;

            GameObject instance = GetInstance(GetSourceReference(reference));
            if (instance != null) return instance.activeSelf;
            
            return false;
        }

        /// <summary>Retrieves the active instance for the reference, if one exists.</summary>
        public GameObject GetInstance(GameObject reference)
        {
            if (reference == null) return null;
            if (_pool.TryGetValue(reference, out GameObject instance) && instance != null)
                return instance;
                
            // Fallback: If it's a scene object, return itself
            if (reference.scene.IsValid())
                return reference;
                
            return null;
        }

        private GameObject GetSourceReference(GameObject referenceOrInstance)
        {
            if (referenceOrInstance == null) return null;
            if (_pool.ContainsKey(referenceOrInstance)) return referenceOrInstance;

            foreach (KeyValuePair<GameObject, GameObject> entry in _pool)
            {
                if (entry.Value == referenceOrInstance)
                    return entry.Key;
            }

            return referenceOrInstance;
        }

        // ── Internals ─────────────────────────────────────────────────────────

        private GameObject GetOrSpawn(GameObject reference)
        {
            if (_pool.TryGetValue(reference, out GameObject existing) && existing != null)
                return existing;

            // If it's already a scene object (not a project prefab), we just use it directly!
            if (reference.scene.IsValid())
            {
                _pool[reference] = reference;
                return reference;
            }

            // Otherwise, it's a prefab. Instantiate a clone.
            Transform parent = _panelContainer != null ? _panelContainer : transform;
            GameObject fresh = Instantiate(reference, parent);
            _pool[reference] = fresh;
            return fresh;
        }
    }
}
