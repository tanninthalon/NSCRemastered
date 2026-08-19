using System.Collections.Generic;
using UnityEngine;
using NSC.Tools;

namespace NSC.Interaction
{
    /// <summary>Tracks active interaction components and resolves the top click hit.</summary>
    public static class InteractableRegistry
    {
        private static readonly HashSet<Interactable> _activeInteractables = new HashSet<Interactable>();
        private static readonly Collider2D[] _hitResults = new Collider2D[32];
        private static readonly ContactFilter2D _allCollidersFilter = CreateAllCollidersFilter();

        public static void Register(Interactable interactable)
        {
            if (interactable != null)
                _activeInteractables.Add(interactable);
        }

        public static void Unregister(Interactable interactable)
        {
            if (interactable != null)
                _activeInteractables.Remove(interactable);
        }

        public static Interactable GetAt(Vector2 worldPosition)
        {
            int hitCount = Physics2D.OverlapPoint(worldPosition, _allCollidersFilter, _hitResults);
            Interactable bestInteractable = null;
            int bestLayer = int.MinValue;
            int bestOrder = int.MinValue;
            float bestDepth = float.NegativeInfinity;
            int bestHierarchy = int.MinValue;
            ToolManager toolManager = ToolManager.Instance;

            for (int i = 0; i < hitCount; i++)
            {
                Collider2D collider = _hitResults[i];
                if (collider == null)
                    continue;

                Interactable resolved = InteractionDispatcher.Resolve(
                    collider.GetComponents<Interactable>(),
                    toolManager);
                if (resolved == null || !_activeInteractables.Contains(resolved))
                    continue;

                GetRenderSortData(collider, out int layer, out int order, out float depth, out int hierarchy);
                if (bestInteractable == null || ShouldReplaceCurrentHit(
                        layer, order, depth, hierarchy,
                        bestLayer, bestOrder, bestDepth, bestHierarchy))
                {
                    bestInteractable = resolved;
                    bestLayer = layer;
                    bestOrder = order;
                    bestDepth = depth;
                    bestHierarchy = hierarchy;
                }
            }

            for (int i = 0; i < hitCount; i++)
                _hitResults[i] = null;

            return bestInteractable;
        }

        private static ContactFilter2D CreateAllCollidersFilter()
        {
            return ContactFilter2D.noFilter;
        }

        private static bool ShouldReplaceCurrentHit(
            int layer, int order, float depth, int hierarchy,
            int currentLayer, int currentOrder, float currentDepth, int currentHierarchy)
        {
            if (layer != currentLayer)
                return layer > currentLayer;
            if (order != currentOrder)
                return order > currentOrder;
            if (!Mathf.Approximately(depth, currentDepth))
                return depth > currentDepth;
            return hierarchy > currentHierarchy;
        }

        private static void GetRenderSortData(
            Collider2D collider,
            out int sortingLayerValue,
            out int sortingOrder,
            out float depth,
            out int hierarchyDepth)
        {
            sortingLayerValue = 0;
            sortingOrder = 0;
            depth = -collider.transform.position.z;
            hierarchyDepth = GetHierarchyDepth(collider.transform);

            Renderer renderer = collider.GetComponent<Renderer>() ?? collider.GetComponentInParent<Renderer>();
            if (renderer == null)
                return;

            sortingLayerValue = SortingLayer.GetLayerValueFromID(renderer.sortingLayerID);
            sortingOrder = renderer.sortingOrder;
            depth = -renderer.transform.position.z;
            hierarchyDepth = GetHierarchyDepth(renderer.transform);
        }

        private static int GetHierarchyDepth(Transform current)
        {
            int depth = 0;
            while (current != null)
            {
                depth++;
                current = current.parent;
            }

            return depth;
        }

        public static int Count => _activeInteractables.Count;
    }

    /// <summary>Deterministic mode selection for sibling interaction components.</summary>
    public static class InteractionDispatcher
    {
        public static Interactable Resolve(IReadOnlyList<Interactable> candidates, ToolManager toolManager)
        {
            if (candidates == null || candidates.Count == 0)
                return null;

            ToolInteractable toolTarget = null;
            ZoomInteractable zoomTarget = null;
            Interactable fallback = null;

            for (int i = 0; i < candidates.Count; i++)
            {
                Interactable candidate = candidates[i];
                if (candidate == null || !candidate.isActiveAndEnabled)
                    continue;

                fallback ??= candidate;
                if (toolTarget == null && candidate is ToolInteractable tool)
                    toolTarget = tool;
                if (zoomTarget == null && candidate is ZoomInteractable zoom)
                    zoomTarget = zoom;
            }

            bool holdingTool = toolManager != null
                && (toolManager.HeldTool() != ToolType.None || toolManager.HeldItem() != null);

            if (toolTarget != null && (holdingTool || toolTarget.HasBareHandBehavior()))
                return toolTarget;

            if (zoomTarget != null)
                return zoomTarget;

            return toolTarget ?? fallback;
        }
    }
}
