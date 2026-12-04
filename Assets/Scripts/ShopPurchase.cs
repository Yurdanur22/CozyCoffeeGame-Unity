
using UnityEngine;

public class ShopPurchase : MonoBehaviour
{
    public MoneyManager moneyManager;
    public int productPrice;

    public void BuyProduct()
    {
        if (moneyManager.SpendMoney(productPrice))
        {
            Debug.Log("Ürün satın alındı!");
        }
        else
        {
            Debug.Log("Yeterli paran yok!");
        }
    }
}
