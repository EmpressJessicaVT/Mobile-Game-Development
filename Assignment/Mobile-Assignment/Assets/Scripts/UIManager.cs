using UnityEngine;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    private CurrencyManager currencyManager;
    public TextMeshProUGUI currencyText;

    [Header("Stats")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI totalMoneyText;
    public TextMeshProUGUI clickMoneyText;
    public TextMeshProUGUI idleMoneyText;
    public TextMeshProUGUI clickText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currencyManager = GetComponent<CurrencyManager>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCurrencyText();
        UpdateStatText();
    }

    private void UpdateCurrencyText()
    {
        currencyText.text = $"Money: {CurrencyManager.SciNotToNumName(currencyManager.money)}";
    }

    public void OpenMenu(CanvasGroup menu)
    {
        menu.alpha = 1;
        menu.interactable = true;
        menu.blocksRaycasts = true;
    }

    public void CloseMenu(CanvasGroup menu)
    {
        menu.alpha = 0;
        menu.interactable = false;
        menu.blocksRaycasts = false;
    }

    private void UpdateStatText()
    {
        TimeSpan time = TimeSpan.FromSeconds(StatTracker.Instance.timePlayed.ToDouble());
        timeText.text = "Time Spent: " + string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);
        totalMoneyText.text = $"Total Money: {CurrencyManager.SciNotToNumName(StatTracker.Instance.totalMoney)}";
        clickMoneyText.text = $"Money from Clicks: {CurrencyManager.SciNotToNumName(StatTracker.Instance.moneyFromClicks)}";
        idleMoneyText.text = $"Money from Idle: {CurrencyManager.SciNotToNumName(StatTracker.Instance.moneyFromIdle)}";
        clickText.text = $"Total Clicks: {CurrencyManager.SciNotToNumName(StatTracker.Instance.clicksCount)}";
    }
}
