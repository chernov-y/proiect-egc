using UnityEngine;
using System.Collections;

public class KeyItem : MonoBehaviour
{
    private bool _isCollected = false;
    private UnityEngine.Camera _mainCam;

    void Start()
    {
        _mainCam = UnityEngine.Camera.main;
    }

    void Update()
    {
        if (!_isCollected)
        {
            // Plutire ușoară
            transform.position += new Vector3(0, Mathf.Sin(Time.time * 5f) * 0.005f, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !_isCollected)
        {
            Player.Player playerScript = other.GetComponent<Player.Player>();
            if (playerScript != null)
            {
                StartCoroutine(FlyToScore(playerScript));
            }
        }
    }

    private IEnumerator FlyToScore(Player.Player player)
    {
        _isCollected = true;
        if (GetComponent<Collider2D>()) GetComponent<Collider2D>().enabled = false;

        // --- PASUL 1: Așteptăm să dispară panelul ---
        // Deoarece fadeSpeed-ul tău este 3, panelul dispare în aprox 0.5 - 1 secundă
        yield return new WaitForSeconds(0.8f);

        // --- PASUL 2: Calculăm ținta (Dreapta-Sus) ---
        Vector3 targetPos;
        if (player.keyUIText != null)
        {
            targetPos = _mainCam.ScreenToWorldPoint(player.keyUIText.transform.position);
        }
        else
        {
            // Coordonate pentru colțul din dreapta sus
            targetPos = _mainCam.ScreenToWorldPoint(new Vector3(Screen.width - 100, Screen.height - 100, 10));
        }
        targetPos.z = 0;

        // --- PASUL 3: Animația de zbor ---
        float duration = 2.2f; // O facem puțin mai lentă ca să fie vizibilă
        float elapsed = 0;
        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float smoothT = t * t * (3f - 2f * t); // Mișcare fluidă

            transform.position = Vector3.Lerp(startPos, targetPos, smoothT);
            transform.localScale = Vector3.Lerp(startScale, startScale * 0.2f, smoothT);

            yield return null;
        }

        player.AddKey(); // Actualizăm HUD-ul după ce cheia a "ajuns"
        Destroy(gameObject);
    }
}