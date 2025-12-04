using UnityEngine;
using TMPro;

public class GameTime : MonoBehaviour
{   
    public static GameTime instance;
    [SerializeField] GameObject daySummaryPanel;
    [SerializeField] TextMeshProUGUI daySummaryText;
    [SerializeField]TextMeshProUGUI timeText;
    [SerializeField]TextMeshProUGUI dayText;

    float currentMinutes = 8 * 60; // Start at 8:00 AM
    float endMinutes = 15 * 60 + 1; // End at 3:00 PM
    int currentDay = 1;

    public bool dayEnded = false;
    int lastDisplayedMinutes = -1;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (dayEnded) return;

        currentMinutes += Time.deltaTime * 2f;

        if (currentMinutes >= endMinutes)
        {
            currentMinutes = endMinutes;
            OnDayEnd();
        }

        int roundedMinutes = Mathf.FloorToInt(currentMinutes / 2f) * 2;

        if (roundedMinutes != lastDisplayedMinutes)
        {
            lastDisplayedMinutes = roundedMinutes;
            UpdateClockUI(roundedMinutes);
        }
    }

    void UpdateClockUI(int displayMinutes)
    {
        int hours = Mathf.FloorToInt(displayMinutes / 60);
        int minutes = displayMinutes % 60;

        string suffix = hours >= 12 ? "PM" : "AM";
        int displayHour = hours > 12 ? hours - 12 : hours;

        timeText.text = displayHour.ToString("00") + ":" + minutes.ToString("00") + " " + suffix;
        dayText.text = "Day " + currentDay;
    }

    void OnDayEnd()
    {
        Debug.Log("Bakery is now closed!");
        dayEnded = true;

        // Customers leave
        CustomerManager.instance.AllCustomerLeaves();
        Player.instance.DisableMovement();

        // Show summary UI
        daySummaryPanel.SetActive(true);

        daySummaryText.text =
            "Day " + currentDay.ToString() + " Report\n" +
            "Total Sales Today: $" + CurrencyManager.instance.todayEarnings;
    }

    public void StartNewDay()
    {
        // Reset time
        currentDay++;
        currentMinutes = 8 * 60;
        dayEnded = false;

        // Reset earnings
        CurrencyManager.instance.ResetTodayEarnings();

        // Hide summary UI
        daySummaryPanel.SetActive(false);

        
        Player.instance.EnableMovement();
        
        // Resume game
        CustomerManager.instance.StartDay();
    }
}
