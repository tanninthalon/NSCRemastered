namespace NSC.Core
{
    /// <summary>
    /// Defines where in the game's navigation hierarchy the player currently is.
    /// </summary>
    public enum NavigationState
    {
        /// <summary>Player is inside a specific room, viewing it up-close.</summary>
        RoomView,

        /// <summary>Player is viewing the overview / map screen between rooms.</summary>
        OverviewView,

        /// <summary>Player has entered a sub-room (e.g. looking inside a drawer or box).</summary>
        SubRoomView
    }
}
