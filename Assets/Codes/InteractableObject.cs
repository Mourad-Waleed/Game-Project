using UnityEngine;
using TMPro;

public class InteractableObject : MonoBehaviour
{
    public GameObject interactText;
    private CanvasGroup canvasGroup;
    private bool isPlayerNear;
    private bool fading;

    void Start()
    {
        canvasGroup = interactText.AddComponent<CanvasGroup>();
        interactText.SetActive(false);
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactText.SetActive(true);
            isPlayerNear = true;

            if (!fading)
                StartCoroutine(FadeRoutine());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            interactText.SetActive(false);
            isPlayerNear = false;
            fading = false;
        }
    }

    System.Collections.IEnumerator FadeRoutine()
    {
        fading = true;

        while (isPlayerNear)
        {
            // fade out
            for (float i = 1; i >= 0; i -= Time.deltaTime)
            {
                canvasGroup.alpha = i;
                yield return null;
            }

            // fade in
            for (float i = 0; i <= 1; i += Time.deltaTime)
            {
                canvasGroup.alpha = i;
                yield return null;
            }
        }
    }

    private void Interact()
    {
        Debug.Log("Interacted: " + name);
    }
}
