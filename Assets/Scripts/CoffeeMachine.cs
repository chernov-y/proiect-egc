using UnityEngine;
using UnityEngine.InputSystem;
using Player;

public class CoffeeMachine : MonoBehaviour
{
    [Header("Setari Cafea")]
    [SerializeField] private int healthCost = 5;
    [SerializeField] private GameObject interactionPrompt; // Textul "Apasă E"

    private bool _canInteract;
    private Player.Player _playerScript;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _canInteract = true;
            _playerScript = other.GetComponent<Player.Player>();
            if (interactionPrompt) interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _canInteract = false;
            if (interactionPrompt) interactionPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        // Detectăm tasta E folosind noul sistem de Input
        if (_canInteract && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (_playerScript != null && _playerScript.SpendCoins(healthCost))
            {
                _playerScript.AddOneLife();
            }
            else
            {
                Debug.Log("Nu ai destule monede!");
            }
        }
    }
}