using System.Collections.Generic;
using UnityEngine;

namespace NSC.Interaction
{
    /// <summary>
    /// Static registry that tracks all currently active <see cref="Interactable"/> objects.
    /// Eliminates the need for FindObjectsOfType or manual inspector arrays.
    /// The Input system queries this to resolve clicks.
    /// </summary>
    public static class InteractableRegistry
    {
        private static readonly HashSet<Interactable> _activeInteractables = new HashSet<Interactable>();

        public static void Register(Interactable interactable)
        {
            if (interactable != null)
            {
                _activeInteractables.Add(interactable);
            }
        }

        public static void Unregister(Interactable interactable)
        {
            if (interactable != null)
            {
                _activeInteractables.Remove(interactable);
            }
        }

        private static readonly Collider2D[] _hitResults = new Collider2D[10];
        private static readonly ContactFilter2D _allCollidersFilter = CreateAllCollidersFilter();

        private static ContactFilter2D CreateAllCollidersFilter()
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.NoFilter();
            return filter;
        }

        /// <summary>
        /// Performs a 2D raycast against registered interactables.
        /// Uses NonAlloc to prevent garbage collection allocation on every click.
        /// </summary>
        public static Interactable GetAt(Vector2 worldPosition)
        {
            int hitCount = Physics2D.OverlapPoint(worldPosition, _allCollidersFilter, _hitResults);
            
            Interactable foundInteractable = null;
            int foundSortingLayerValue = int.MinValue;
            int foundSortingOrder = int.MinValue;
            float foundDepth = float.NegativeInfinity;
            int foundHierarchyDepth = int.MinValue;
            int foundPriority = int.MinValue;

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D hitCollider = _hitResults[i];
                if (hitCollider == null)
                    continue;

                GetRenderSortData(hitCollider, out int sortingLayerValue, out int sortingOrder, out float depth, out int hierarchyDepth);

                var interactables = hitCollider.GetComponents<Interactable>();
                for (int j = 0; j < interactables.Length; j++)
                {
                    Interactable interactable = interactables[j];
                    if (!_activeInteractables.Contains(interactable))
                        continue;

                    int priority = GetPriority(interactable);
                    if (!ShouldReplaceCurrentHit(
                            sortingLayerValue,
                            sortingOrder,
                            depth,
                            hierarchyDepth,
                            priority,
                            foundSortingLayerValue,
                            foundSortingOrder,
                            foundDepth,
                            foundHierarchyDepth,
                            foundPriority))
                        continue;

                    foundInteractable = interactable;
                    foundSortingLayerValue = sortingLayerValue;
                    foundSortingOrder = sortingOrder;
                    foundDepth = depth;
                    foundHierarchyDepth = hierarchyDepth;
                    foundPriority = priority;
                }
            }

            // Clear the array immediately to prevent the static field from holding references
            // to destroyed components, which causes Unity Editor SerializedObject exceptions.
            for (int i = 0; i < hitCount; i++)
            {
                _hitResults[i] = null;
            }

            return foundInteractable;
        }

        private static bool ShouldReplaceCurrentHit(
            int sortingLayerValue,
            int sortingOrder,
            float depth,
            int hierarchyDepth,
            int priority,
            int currentSortingLayerValue,
            int currentSortingOrder,
            float currentDepth,
            int currentHierarchyDepth,
            int currentPriority)
        {
            if (sortingLayerValue != currentSortingLayerValue)
                return sortingLayerValue > currentSortingLayerValue;

            if (sortingOrder != currentSortingOrder)
                return sortingOrder > currentSortingOrder;

            if (!Mathf.Approximately(depth, currentDepth))
                return depth > currentDepth;

            if (hierarchyDepth != currentHierarchyDepth)
                return hierarchyDepth > currentHierarchyDepth;

            return priority > currentPriority;
        }

        private static void GetRenderSortData(Collider2D collider, out int sortingLayerValue, out int sortingOrder, out float depth, out int hierarchyDepth)
        {
            sortingLayerValue = 0;
            sortingOrder = 0;
            depth = -collider.transform.position.z;
            hierarchyDepth = GetHierarchyDepth(collider.transform);

            Renderer renderer = collider.GetComponent<Renderer>();
            if (renderer == null)
                renderer = collider.GetComponentInParent<Renderer>();

            if (renderer != null)
            {
                sortingLayerValue = SortingLayer.GetLayerValueFromID(renderer.sortingLayerID);
                sortingOrder = renderer.sortingOrder;
                depth = -renderer.transform.position.z;
                hierarchyDepth = GetHierarchyDepth(renderer.transform);
            }
        }

        private static int GetHierarchyDepth(Transform transform)
        {
            int depth = 0;
            while (transform != null)
            {
                depth++;
                transform = transform.parent;
            }

            return depth;
        }

        private static int GetPriority(Interactable interactable)
        {
            if (interactable == null)
                return int.MinValue;

            var type = interactable.GetType();
            int depth = 0;

            while (type != null && type != typeof(Interactable))
            {
                depth++;
                type = type.BaseType;
            }

            return depth;
        }
        
        // Expose count for debugging if needed
        public static int Count => _activeInteractables.Count;
    }
}
