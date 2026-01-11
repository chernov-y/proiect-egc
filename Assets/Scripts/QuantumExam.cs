using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using Player;

public class QuantumExam : MonoBehaviour
{
    [Header("Referinte UI")]
    public GameObject examPanel;
    public GameObject interactionText;
    public TextMeshProUGUI questionDisplay;
    public TextMeshProUGUI feedbackDisplay;
    public TextMeshProUGUI[] buttonTexts;

    [Header("Setari Animatie")]
    public float fadeSpeed = 3f;

    [Header("Setari Vizuale Examen")]
    public SpriteRenderer logoSpriteRenderer; // Trage aici obiectul usv logo final_0
    public Sprite ripSprite;                  // Trage aici imaginea RIP din folderul tau
    public GameObject keyObject;              // Trage aici obiectul cheii din ierarhie

    [Header("Configurare Intrebare")]
    public string question = "Care este dimensiunea unui tip int în majoritatea sistemelor pe 32/64 biți?";
    public string[] answers = { "2 octeți", "4 octeți", "8 octeți" };
    public int correctIndex = 0;

    private bool _canInteract;
    private Player.Player _player;
    private bool _isExamOpen = false;
    private CanvasGroup _canvasGroup;
    private bool _isExamDone = false; // Previne repetarea examenului daca e deja RIP sau Succes

    private void Awake()
    {
        _canvasGroup = examPanel.GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = examPanel.AddComponent<CanvasGroup>();

        _canvasGroup.alpha = 0;
        examPanel.SetActive(false);

        // Ne asiguram ca cheia este ascunsa la inceput
        if (keyObject != null) keyObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Dacă examenul e gata, nu mai permitem interacțiunea deloc
        if (other.CompareTag("Player") && !_isExamDone)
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
            if (_isExamOpen) StartCoroutine(FadeOutAndClose());
        }
    }

    private void Update()
    {
        if (_canInteract && Keyboard.current.eKey.wasPressedThisFrame && !_isExamOpen && !_isExamDone)
        {
            OpenExam();
        }
    }

    public void OpenExam()
    {
        _isExamOpen = true;
        examPanel.SetActive(true);
        if (interactionText) interactionText.SetActive(false);
        if (feedbackDisplay) feedbackDisplay.text = "";

        _player.EnableControl = false;
        _player.ResetMovement();

        StopAllCoroutines();
        StartCoroutine(FadeIn());

        questionDisplay.text = question;
        for (int i = 0; i < buttonTexts.Length; i++)
        {
            buttonTexts[i].text = answers[i];
        }
    }

    public void SelectAnswer(int index)
    {
        _isExamDone = true;

        if (index == correctIndex)
        {
            feedbackDisplay.text = "<color=green>SUCCES!</color>";
            if (keyObject != null) keyObject.SetActive(true);

            // CORECTIE: Dezactivam doar imaginea, nu tot obiectul
            if (logoSpriteRenderer != null) logoSpriteRenderer.enabled = false;
        }
        else
        {
            if (feedbackDisplay) feedbackDisplay.text = "<color=red>RESTANȚĂ!</color>";

            if (logoSpriteRenderer != null && ripSprite != null)
            {
                logoSpriteRenderer.sprite = ripSprite;
                logoSpriteRenderer.transform.localScale = new Vector3(2.5f, 2.5f, 1f); // Marim RIP-ul

                // Mutam sprite-ul putin mai jos pe axa Y (ex: -0.5 unitati)
                Vector3 currentPos = logoSpriteRenderer.transform.position;
                logoSpriteRenderer.transform.position = new Vector3(currentPos.x, currentPos.y - 0.5f, currentPos.z);
            }

            _player.MinusLive();
        }

        StartCoroutine(WaitThenClose());
    }

    private IEnumerator WaitThenClose()
    {
        // Asteptam 1.5 secunde ca jucatorul sa vada feedback-ul (Succes/Restanta)
        yield return new WaitForSeconds(1.5f);

        // Incepem disparitia treptata (Fade Out)
        float alpha = 1;
        while (alpha > 0)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            if (_canvasGroup != null) _canvasGroup.alpha = alpha;
            yield return null;
        }

        // Dupa ce panelul e invizibil, il dezactivam
        examPanel.SetActive(false);
        _isExamOpen = false;

        // --- ACEASTA ESTE LINIA CRITICA ---
        // Ii redam controlul jucatorului
        if (_player != null)
        {
            _player.EnableControl = true;
            Debug.Log("Controlul a fost redat jucatorului!");
        }
    }

    private IEnumerator FadeIn()
    {
        while (_canvasGroup.alpha < 1)
        {
            _canvasGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
    }

    

    private IEnumerator FadeOutAndClose()
    {
        while (_canvasGroup.alpha > 0)
        {
            _canvasGroup.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        examPanel.SetActive(false);
        _isExamOpen = false;
        if (_player != null) _player.EnableControl = true;
    }
}