using UnityEngine;
using NightShift.Interaction;

namespace NightShift.Player
{
    /// <summary>
    /// Attached to the Player.
    /// Shoots a raycast from the camera every frame.
    /// If it hits an IInteractable, shows a prompt and waits for input.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _interactRange = 2.5f;
        [SerializeField] private LayerMask _interactableLayer;

        [Header("References")]
        [SerializeField] private Camera _playerCamera;

        private IInteractable _currentInteractable;

        private void Update()
        {
            CheckForInteractable();
            HandleInteractInput();
        }

        private void CheckForInteractable()
        {
            Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, _interactRange, _interactableLayer))
            {
                // Check if the hit object has an IInteractable component
                if (hit.collider.TryGetComponent(out IInteractable interactable))
                {
                    _currentInteractable = interactable;

                    // Debug: show what we're looking at
                    Debug.Log($"Looking at: {hit.collider.gameObject.name} | Prompt: {interactable.InteractPrompt}");
                }
                else
                {
                    _currentInteractable = null;
                }
            }
            else
            {
                _currentInteractable = null;
            }

            // Debug: draw the raycast in Scene view
            Debug.DrawRay(ray.origin, ray.direction * _interactRange, Color.green);
        }

        private void HandleInteractInput()
        {
            if (_currentInteractable == null) return;
            if (!_currentInteractable.CanInteract) return;

            if (Input.GetKeyDown(KeyCode.E))
            {
                _currentInteractable.Interact();
            }
        }

        // Public getter so UI can read the current prompt
        public string GetCurrentPrompt()
        {
            if (_currentInteractable != null && _currentInteractable.CanInteract)
                return _currentInteractable.InteractPrompt;

            return string.Empty;
        }
    }
}