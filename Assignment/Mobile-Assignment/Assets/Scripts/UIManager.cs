using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    private CurrencyManager currencyManager;
    public TextMeshProUGUI currencyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currencyManager = GetComponent<CurrencyManager>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCurrencyText();
    }

    private void UpdateCurrencyText()
    {
        currencyText.text = $"Money: {CurrencyManager.SciNotToNumName(currencyManager.money)}";
    }
}
