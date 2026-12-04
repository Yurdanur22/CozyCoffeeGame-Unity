
using UnityEngine;

public class ShopInteraction : MonoBehaviour
{
    public GameObject shopPanel;

    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            shopPanel.SetActive(false);
        }
    }
}
