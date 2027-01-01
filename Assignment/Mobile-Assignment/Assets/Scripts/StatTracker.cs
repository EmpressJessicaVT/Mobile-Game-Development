using UnityEngine;
using BreakInfinity;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using Unity.VisualScripting;

public class StatTracker : MonoBehaviour
{
    public static StatTracker Instance;
    [Header("Stats")]
    public BigDouble timePlayed;
    public BigDouble totalMoney => moneyFromClicks + moneyFromIdle;
    public BigDouble moneyFromClicks;
    public BigDouble moneyFromIdle;
    public BigDouble clicksCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        timePlayed += Time.deltaTime;
    }
}
