using UnityEngine;
using Player; // Avem nevoie de asta pentru a vedea clasa Player

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificăm dacă obiectul care a atins moneda este Player-ul
        if (other.CompareTag("Player"))
        {
            // Încercăm să luăm componenta Player script de pe el
            Player.Player playerScript = other.GetComponent<Player.Player>();

            if (playerScript != null)
            {
                // Adăugăm banii
                playerScript.AddCoins(coinValue);

                // Distrugem moneda (dispare din scenă)
                Destroy(gameObject);
            }
        }
    }
}