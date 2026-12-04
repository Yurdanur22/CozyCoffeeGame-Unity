
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject foodContainer;
    public GameObject drinksContainer;
    public GameObject decorationContainer;

    public void ShowFood()
    {
        foodContainer.SetActive(true);
        drinksContainer.SetActive(false);
        decorationContainer.SetActive(false);
    }

    public void ShowDrinks()
    {
        foodContainer.SetActive(false);
        drinksContainer.SetActive(true);
        decorationContainer.SetActive(false);
    }

    public void ShowDecoration()
    {
        foodContainer.SetActive(false);
        drinksContainer.SetActive(false);
        decorationContainer.SetActive(true);
    }
}
