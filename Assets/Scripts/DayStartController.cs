
using UnityEngine;
using System.Collections;

public class DayStartController : MonoBehaviour
{
    public CanvasGroup dayStartGroup;
    public float fadeDuration = 1.5f;

    public GameObject customer;

    private Renderer[] customerRenderers;
    private bool dayStarted = false;

    void Start()
    {
        dayStarted = false;

        if (customer != null)
        {
            customerRenderers = customer.GetComponentsInChildren<Renderer>(true);
            SetCustomerVisible(false);
        }

        dayStartGroup.alpha = 1f;
        dayStartGroup.interactable = true;
        dayStartGroup.blocksRaycasts = true;
    }

    void SetCustomerVisible(bool visible)
    {
        if (customerRenderers == null)
            return;

        foreach (Renderer renderer in customerRenderers)
        {
            renderer.enabled = visible;
        }
    }

    public void StartDay()
    {
        if (dayStarted)
            return;

        dayStarted = true;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        dayStartGroup.interactable = false;
        dayStartGroup.blocksRaycasts = false;

        float elapsed = 0f;
        float startAlpha = dayStartGroup.alpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            dayStartGroup.alpha = Mathf.Lerp(
                startAlpha,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        dayStartGroup.alpha = 0f;
        dayStartGroup.gameObject.SetActive(false);

        SetCustomerVisible(true);
    }
}
