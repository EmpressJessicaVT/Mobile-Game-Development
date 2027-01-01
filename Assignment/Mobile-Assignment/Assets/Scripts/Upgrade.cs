using UnityEngine;
using BreakInfinity;
using UnityEngine.UI;
using TMPro;

public class Upgrade : MonoBehaviour
{

    //All public fields mean various upgrades all have these settings by default I can adjust in the editor, so not copying and pasting code!
    public string upgradeName;
    public string upgradeDescription;

    public BigDouble upgradeCost;
    public BigDouble baseCost;
    public BigDouble count;
    public BigDouble costModifier;

    public CurrencyManager currencyManager;

    public bool singlePurchase = false; //Can be changed to make an upgrade only purchasable once, useful if want every upgrade to be unique, or for special upgrades.

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI costText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        if(currencyManager == null) //we will assign these in manager, but this gives a fall back encase I forget/mess up
        {
            currencyManager = FindAnyObjectByType<CurrencyManager>();   
        }
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Button>().interactable = currencyManager.CanAfford(upgradeCost);
    }

    public void UpdateUI()
    {
        nameText.text = upgradeName;
        descriptionText.text = upgradeDescription;
        costText.text = $"Cost: {CurrencyManager.SciNotToNumName(upgradeCost)}";
    }

    public void HandlePurchase()
    {
        currencyManager.SubtractMoney(upgradeCost);

        if (!singlePurchase) //If this is an upgrade you can buy multiple times, add to the count and increase its cost.
        {
            count++;
            upgradeCost = baseCost * BigDouble.Pow(costModifier, count);
            UpdateUI();
        }
        else //If this is an upgrade that can only be bought once, just delete the button, as then you can't buy a second on mistake!
        {
            Destroy(gameObject);
        }
    }
}
