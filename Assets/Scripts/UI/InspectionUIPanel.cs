using UnityEngine;
using NSC.Interaction;

namespace NSC.UI
{
    /// <summary>
    /// Base class for custom inspection UI panels.
    /// Provides initialization logic when a panel is pulled from the pool.
    /// </summary>
    public abstract class InspectionUIPanel : MonoBehaviour
    {
        /// <summary>
        /// Called when the panel is activated to inspect a specific target.
        /// </summary>
        /// <param name="target">The interactable currently being inspected.</param>
        public abstract void Initialize(Interactable target);
    }
}
