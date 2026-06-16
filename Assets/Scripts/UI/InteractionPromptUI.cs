using UnityEngine;
using UnityEngine.UI;
using NightShift.Player;
using TMPro;

namespace NightShift.UI
{
    /// <summary>
    /// Displays the interaction prompt on the HUD when the player
    /// is looking at an interactable object.
    /// </summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInteractor _playerInteractor;
        [SerializeField] private GameObject _promptPanel;
        [SerializeField] private TextMeshProUGUI _promptText;

        private void Update()
        {
            string prompt = _playerInteractor.GetCurrentPrompt();

            if (!string.IsNullOrEmpty(prompt))
            {
                _promptPanel.SetActive(true);
                _promptText.text = prompt;
            }
            else
            {
                _promptPanel.SetActive(false);
            }
        }
    }
}