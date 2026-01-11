using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowTextWithMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup infoPanel;
    [SerializeField] private TextMeshProUGUI infoText;
    [TextArea]
    [SerializeField] private string message;

    [Header("Settings")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private string playerTag = "Player";

    private Coroutine currentFade;

    private void Start()
    {
        if (infoPanel != null)
        {
            infoPanel.alpha = 0f;
            infoPanel.interactable = false;
            infoPanel.blocksRaycasts = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            if (infoText != null)
                infoText.text = message;

            FadeIn();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            FadeOut();
        }
    }

    private void FadeIn()
    {
        if (infoPanel == null) return;
        if (currentFade != null) StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeCanvasGroup(infoPanel, infoPanel.alpha, 1f));
    }

    private void FadeOut()
    {
        if (infoPanel == null) return;
        if (currentFade != null) StopCoroutine(currentFade);
        currentFade = StartCoroutine(FadeCanvasGroup(infoPanel, infoPanel.alpha, 0f));
    }

    private System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, end, elapsed / fadeDuration);
            yield return null;
        }

        cg.alpha = end;
        cg.interactable = end >= 0.95f;
        cg.blocksRaycasts = end >= 0.95f;
    }
}
