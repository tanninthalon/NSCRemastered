namespace NSC.Core
{
    /// <summary>
    /// Defines what the player is currently doing within a room.
    /// </summary>
    public enum InteractionState
    {
        /// <summary>Player is free to click interactables; no object is being inspected.</summary>
        Idle,

        /// <summary>Player has clicked an interactable and the camera is focused on it.</summary>
        InspectingObject
    }
}
