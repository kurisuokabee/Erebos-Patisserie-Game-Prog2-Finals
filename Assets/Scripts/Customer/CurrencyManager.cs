using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    public int coins = 0;
    public int todayEarnings = 0;

    TextMeshProUGUI moneyText;

    void Awake()
    {
        instance = this;
        moneyText = GetComponent<TextMeshProUGUI>();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        todayEarnings += amount;
        
        Debug.Log("Player earned " + amount + " coins! Total: " + coins);

        if (moneyText != null) moneyText.text = "₱" + coins;
    }

    public void ResetTodayEarnings()
    {
        todayEarnings = 0;
    }
}
