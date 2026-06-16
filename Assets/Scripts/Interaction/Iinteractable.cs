namespace NightShift.Interaction
{
    /// <summary>
    /// Implement this interface on any object the player can interact with.
    /// Examples: FuelPump, CashRegister, Door, Note, TestObject
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Called when the player presses the interact key while looking at this object.
        /// </summary>
        void Interact();
 
        /// <summary>
        /// The prompt shown on the HUD when the player looks at this object.
        /// Example: "Press E to pump fuel"
        /// </summary>
        string InteractPrompt { get; }
 
        /// <summary>
        /// Whether this object can currently be interacted with.
        /// Use this to disable interaction contextually (e.g. pump already in use).
        /// </summary>
        bool CanInteract { get; }
    }
}
 