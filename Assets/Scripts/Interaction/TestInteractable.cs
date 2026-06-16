using UnityEngine;
using NightShift.Interaction;

namespace NightShift.Interaction
{
    /// <summary>
    /// Attach this to any GameObject in the TestScene to verify interaction works.
    /// Delete this script once you start building real interactable objects.
    /// </summary>
    public class TestInteractable : MonoBehaviour, IInteractable
    {
        [Header("Settings")]
        [SerializeField] private string _prompt = "Press E to interact";
        [SerializeField] private bool _canInteract = true;

        // IInteractable implementation
        public string InteractPrompt => _prompt;
        public bool CanInteract => _canInteract;

        public void Interact()
        {
            Debug.Log($"[TestInteractable] Interacted with {gameObject.name}!");

            // Toggle the object's color to visually confirm interaction works
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = renderer.material.color == Color.red
                    ? Color.white
                    : Color.red;
            }
        }
    }
}