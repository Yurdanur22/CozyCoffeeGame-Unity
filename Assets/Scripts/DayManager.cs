
using UnityEngine;
using TMPro;

public class DayManager : MonoBehaviour
{
    [Header("Gün Ayarları")]
    public int currentDay = 1;
    public int customersPerDay = 1;

    [Header("Arayüz")]
    public GameObject dayEndPanel;
    public TMP_Text dayCompletedText;
    public TMP_Text dailyEarningsText;
    public TMP_Text totalMoneyText;

    [Header("Para Sistemi")]
    public MoneyManager moneyManager;

    private int customersLeft;
    private int dailyEarnings;
    private bool dayFinished;

    void Start()
    {
        customersLeft = customersPerDay;
        dailyEarnings = 0;
        dayFinished = false;

        dayEndPanel.SetActive(false);
    }

    public void CustomerFinished(int earnedAmount)
    {
        if (dayFinished)
            return;

        dailyEarnings += earnedAmount;
        customersLeft--;

        if (customersLeft <= 0)
        {
            EndDay();
        }
    }

    void EndDay()
    {
        dayFinished = true;

        dayCompletedText.text = "GÜN " + currentDay.ToString("00") + " TAMAMLANDI";
        dailyEarningsText.text = "Günlük Kazanç : " + dailyEarnings + " TL";
        totalMoneyText.text = "Toplam Para : " + moneyManager.CurrentMoney + " TL";

        dayEndPanel.SetActive(true);
    }
    public void StartNextDay()
    {
        currentDay++;

        customersLeft = customersPerDay;
        dailyEarnings = 0;
        dayFinished = false;

        dayEndPanel.SetActive(false);
    }
}
