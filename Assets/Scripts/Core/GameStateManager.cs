using System;
using UnityEngine;

namespace NSC.Core
{
    /// <summary>
    /// Single source of truth for all game states.
    /// Lives in the bootstrap scene with DontDestroyOnLoad.
    /// Other systems subscribe to state-change events — no polling.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        // ── Singleton ─────────────────────────────────────────────────────────
        public static GameStateManager Instance { get; private set; }

        // ── State ─────────────────────────────────────────────────────────────
        public NavigationState  NavigationState  { get; private set; } = NavigationState.RoomView;
        public InteractionState InteractionState { get; private set; } = InteractionState.Idle;
        public bool IsPaused { get; private set; }

        // ── Events ────────────────────────────────────────────────────────────
        /// <summary>Fired whenever the navigation state changes. Args: previous, next.</summary>
        public event Action<NavigationState, NavigationState>   OnNavigationStateChanged;

        /// <summary>Fired whenever the interaction state changes. Args: previous, next.</summary>
        public event Action<InteractionState, InteractionState> OnInteractionStateChanged;
        public event Action<bool> OnPauseStateChanged;

        // ── Unity Lifecycle ───────────────────────────────────────────────────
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

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// Transitions to a new <see cref="NavigationState"/> and fires the change event.
        /// Call is a no-op if the state is already the requested value.
        /// </summary>
        public void SetNavigationState(NavigationState next)
        {
            if (NavigationState == next) return;

            NavigationState previous = NavigationState;
            NavigationState = next;

            Debug.Log($"[GameStateManager] NavigationState: {previous} → {next}");
            OnNavigationStateChanged?.Invoke(previous, next);
        }

        /// <summary>
        /// Transitions to a new <see cref="InteractionState"/> and fires the change event.
        /// Call is a no-op if the state is already the requested value.
        /// </summary>
        public void SetInteractionState(InteractionState next)
        {
            if (InteractionState == next) return;

            InteractionState previous = InteractionState;
            InteractionState = next;

            Debug.Log($"[GameStateManager] InteractionState: {previous} → {next}");
            OnInteractionStateChanged?.Invoke(previous, next);
        }

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused) return;

            IsPaused = paused;
            Debug.Log($"[GameStateManager] Paused: {paused}");
            OnPauseStateChanged?.Invoke(paused);
        }
    }
}
