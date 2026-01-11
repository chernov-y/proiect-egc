using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class TreasureChest : MonoBehaviour
{
    [Header("Setari Comoara")]
    public int requiredKeys = 7;
    public GameObject interactionText;
    public TextMeshProUGUI statusDisplay;

    private bool _canInteract = false;
    private Player.Player _player;
    private bool _isResetting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detectăm jucătorul și activăm textul "Apasă E"
        if (other.CompareTag("Player") && !_isResetting)
        {
            _canInteract = true;
            _player = other.GetComponent<Player.Player>();
            if (interactionText) interactionText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _canInteract = false;
            if (interactionText) interactionText.SetActive(false);
        }
    }

    private void Update()
    {
        if (_canInteract && !_isResetting && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartResetProcess();
        }
    }

    private void StartResetProcess()
    {
        _isResetting = true;
        if (interactionText) interactionText.SetActive(false);
        if (statusDisplay) statusDisplay.gameObject.SetActive(true);

        int currentKeys = _player.keysCollected;

        if (currentKeys >= requiredKeys)
        {
            statusDisplay.text = $"<color=yellow>VICTORIE!</color>\nAi salvat Campusul cu {currentKeys} chei!\nSe reia aventura...";
        }
        else
        {
            statusDisplay.text = $"Ai doar {currentKeys} / {requiredKeys} chei.\n<color=red>RESTRANȚĂ GENERALĂ!</color>\nSe resetează totul...";
        }

        // Pornim corutina care va curăța scena
        StartCoroutine(ExecuteFullReset(4f));
    }

    private IEnumerator ExecuteFullReset(float delay)
    {
        // Înghețăm jucătorul
        if (_player != null) _player.EnableControl = false;

        yield return new WaitForSeconds(delay);

        // SceneManager.LoadScene resetează ABSOLUT TOT ce nu este static
        // Asta înseamnă: inimi, chei, poziție, examene (RIP-uri)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}