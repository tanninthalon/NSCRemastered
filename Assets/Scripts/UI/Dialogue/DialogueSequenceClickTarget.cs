using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NSC.UI.Dialogue
{
    public class DialogueSequenceClickTarget : MonoBehaviour, IPointerClickHandler
    {
        [Header("Identity")]
        [SerializeField] private string _targetKey;

        [Header("Highlight")]
        [SerializeField] private List<SpriteRenderer> _highlightRenderers = new List<SpriteRenderer>();
        [SerializeField] private List<Graphic> _highlightGraphics = new List<Graphic>();
        [SerializeField] private bool _autoCollectChildSprites = true;
        [SerializeField] private bool _autoCollectChildGraphics = true;
        [SerializeField] private bool _includeInactiveChildren = false;
        [SerializeField] private Color _highlightColor = new Color(1f, 0.92f, 0.2f, 1f);
        [SerializeField] [Range(0f, 1f)] private float _spriteHighlightBlend = 0.45f;
        [SerializeField] private Vector2 _uiOutlineDistance = new Vector2(6f, 6f);

        public event Action<DialogueSequenceClickTarget> Clicked;

        public string TargetKey => _targetKey;
        public bool WasClickedThisSession { get; private set; }

        private class GraphicHighlightEntry
        {
            public Outline Outline;
            public bool OutlineWasEnabled;
            public bool OutlineWasAddedByTarget;
            public Color OriginalEffectColor;
            public Vector2 OriginalEffectDistance;
        }

        private static readonly Dictionary<string, List<DialogueSequenceClickTarget>> TargetsByKey = new Dictionary<string, List<DialogueSequenceClickTarget>>();

        private readonly Dictionary<SpriteRenderer, Color> _originalSpriteColors = new Dictionary<SpriteRenderer, Color>();
        private readonly List<GraphicHighlightEntry> _graphicHighlightEntries = new List<GraphicHighlightEntry>();

        private string _registeredTargetKey;
        private bool _highlightVisible;

        private void Awake()
        {
            RefreshHighlightTargets();
        }

        private void OnEnable()
        {
            RegisterTargetKey();
            RefreshHighlightTargets();
            ApplyHighlightState();
        }

        private void OnDisable()
        {
            HideHighlight();
            UnregisterTargetKey();
        }

        private void OnValidate()
        {
            RegisterTargetKey();
            RefreshHighlightTargets();
            ApplyHighlightState();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            NotifyClicked();
        }

        public void NotifyClicked()
        {
            WasClickedThisSession = true;
            Clicked?.Invoke(this);
        }

        public void ResetClickedState()
        {
            WasClickedThisSession = false;
        }

        public void ShowHighlight()
        {
            _highlightVisible = true;
            ApplyHighlightState();
        }

        public void HideHighlight()
        {
            _highlightVisible = false;
            ApplyHighlightState();
        }

        public static void NotifyTargets(GameObject source)
        {
            if (source == null)
                return;

            NotifyTargetsOnObject(source);

            Transform parent = source.transform.parent;
            while (parent != null)
            {
                NotifyTargetsOnObject(parent.gameObject);
                parent = parent.parent;
            }

            DialogueSequenceClickTarget[] childTargets = source.GetComponentsInChildren<DialogueSequenceClickTarget>(true);
            for (int i = 0; i < childTargets.Length; i++)
            {
                if (childTargets[i] != null)
                    childTargets[i].NotifyClicked();
            }
        }

        public static void CollectTargetsForKey(string targetKey, List<DialogueSequenceClickTarget> results)
        {
            if (results == null || string.IsNullOrWhiteSpace(targetKey))
                return;

            if (!TargetsByKey.TryGetValue(targetKey, out List<DialogueSequenceClickTarget> targets))
                return;

            for (int i = 0; i < targets.Count; i++)
            {
                DialogueSequenceClickTarget target = targets[i];
                if (target == null || results.Contains(target))
                    continue;

                results.Add(target);
            }
        }

        private void RefreshHighlightTargets()
        {
            if (_autoCollectChildSprites)
            {
                _highlightRenderers.Clear();
                SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(_includeInactiveChildren);
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                        _highlightRenderers.Add(renderers[i]);
                }
            }

            if (_autoCollectChildGraphics)
            {
                _highlightGraphics.Clear();
                Graphic[] graphics = GetComponentsInChildren<Graphic>(_includeInactiveChildren);
                for (int i = 0; i < graphics.Length; i++)
                {
                    if (graphics[i] != null)
                        _highlightGraphics.Add(graphics[i]);
                }
            }

            CacheSpriteColors();
            CacheGraphicHighlights();
        }

        private void CacheSpriteColors()
        {
            _originalSpriteColors.Clear();

            for (int i = 0; i < _highlightRenderers.Count; i++)
            {
                SpriteRenderer renderer = _highlightRenderers[i];
                if (renderer == null || _originalSpriteColors.ContainsKey(renderer))
                    continue;

                _originalSpriteColors[renderer] = renderer.color;
            }
        }

        private void CacheGraphicHighlights()
        {
            ClearGraphicHighlights();

            for (int i = 0; i < _highlightGraphics.Count; i++)
            {
                Graphic graphic = _highlightGraphics[i];
                if (graphic == null)
                    continue;

                Outline outline = graphic.GetComponent<Outline>();
                bool wasAdded = false;
                if (outline == null)
                {
                    outline = graphic.gameObject.AddComponent<Outline>();
                    wasAdded = true;
                }

                _graphicHighlightEntries.Add(new GraphicHighlightEntry
                {
                    Outline = outline,
                    OutlineWasEnabled = outline.enabled,
                    OutlineWasAddedByTarget = wasAdded,
                    OriginalEffectColor = outline.effectColor,
                    OriginalEffectDistance = outline.effectDistance
                });

                outline.effectColor = _highlightColor;
                outline.effectDistance = _uiOutlineDistance;
            }
        }

        private void ApplyHighlightState()
        {
            for (int i = 0; i < _highlightRenderers.Count; i++)
            {
                SpriteRenderer renderer = _highlightRenderers[i];
                if (renderer == null || !_originalSpriteColors.TryGetValue(renderer, out Color originalColor))
                    continue;

                renderer.color = _highlightVisible
                    ? Color.Lerp(originalColor, _highlightColor, _spriteHighlightBlend)
                    : originalColor;
            }

            for (int i = 0; i < _graphicHighlightEntries.Count; i++)
            {
                GraphicHighlightEntry entry = _graphicHighlightEntries[i];
                if (entry == null || entry.Outline == null)
                    continue;

                entry.Outline.effectColor = _highlightColor;
                entry.Outline.effectDistance = _uiOutlineDistance;
                entry.Outline.enabled = _highlightVisible;
            }
        }

        private void RegisterTargetKey()
        {
            UnregisterTargetKey();

            if (string.IsNullOrWhiteSpace(_targetKey))
                return;

            if (!TargetsByKey.TryGetValue(_targetKey, out List<DialogueSequenceClickTarget> targets))
            {
                targets = new List<DialogueSequenceClickTarget>();
                TargetsByKey[_targetKey] = targets;
            }

            if (!targets.Contains(this))
                targets.Add(this);

            _registeredTargetKey = _targetKey;
        }

        private void UnregisterTargetKey()
        {
            if (string.IsNullOrWhiteSpace(_registeredTargetKey))
                return;

            if (!TargetsByKey.TryGetValue(_registeredTargetKey, out List<DialogueSequenceClickTarget> targets))
                return;

            targets.Remove(this);
            if (targets.Count == 0)
                TargetsByKey.Remove(_registeredTargetKey);

            _registeredTargetKey = null;
        }

        private static void NotifyTargetsOnObject(GameObject source)
        {
            DialogueSequenceClickTarget[] targets = source.GetComponents<DialogueSequenceClickTarget>();
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].NotifyClicked();
            }
        }

        private void ClearGraphicHighlights()
        {
            for (int i = 0; i < _graphicHighlightEntries.Count; i++)
            {
                GraphicHighlightEntry entry = _graphicHighlightEntries[i];
                if (entry == null || entry.Outline == null)
                    continue;

                if (entry.OutlineWasAddedByTarget)
                {
                    if (Application.isPlaying)
                        Destroy(entry.Outline);
                    else
                        DestroyImmediate(entry.Outline);
                }
                else
                {
                    entry.Outline.effectColor = entry.OriginalEffectColor;
                    entry.Outline.effectDistance = entry.OriginalEffectDistance;
                    entry.Outline.enabled = entry.OutlineWasEnabled;
                }
            }

            _graphicHighlightEntries.Clear();
        }
    }
}
