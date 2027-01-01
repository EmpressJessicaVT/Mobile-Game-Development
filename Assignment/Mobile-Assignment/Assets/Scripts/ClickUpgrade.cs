using UnityEngine;
using BreakInfinity;

public class ClickUpgrade : Upgrade
{
    public BigDouble clickPowerIncrease;
    public ClickManager clickManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        if (clickManager == null) //we will assign these in manager, but this gives a fall back encase I forget/mess up
        {
            clickManager = FindAnyObjectByType<ClickManager>();
        }
    }

    // Increases click power
    public void BuyUpgrade()
    {
        clickManager.moneyPerClick += clickPowerIncrease;
        HandlePurchase();
    }

}
