
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public int startingMoney = 500;

    public TMP_Text moneyText;

    private int currentMoney;
    public int CurrentMoney => currentMoney;

    void Start()
    {
        currentMoney = startingMoney;
        UpdateMoneyUI();
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateMoneyUI();
    }

    public bool SpendMoney(int amount)
    {
        if (currentMoney < amount)
        {
            Debug.Log("Yeterli paran yok!");
            return false;
        }

        currentMoney -= amount;
        UpdateMoneyUI();

        return true;
    }

    void UpdateMoneyUI()
    {
        moneyText.text = "PARA : " + currentMoney + " TL";
    }
}
