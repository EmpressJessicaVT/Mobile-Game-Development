using UnityEngine;
using BreakInfinity;
using System.Collections.Generic;
using System.Net.NetworkInformation;

public class CurrencyManager : MonoBehaviour
{
    public BigDouble money { get; private set;}


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Adds money
    public void AddMoney(BigDouble amount)
    {
        money += amount;
    }

    // Removes money (add safety check later)
    public void SubtractMoney(BigDouble amount)
    {
        money -= amount;
    }

    // Checks if we have enough money for purchase
    public bool CanAfford(BigDouble amount)
    {
        return money >= amount;
    }

    //Sciencetific number to number name. So Qi would be Quintillions.
    public static string SciNotToNumName(BigDouble value)
    {
        string displayNumber = $"{(value.Mantissa * BigDouble.Pow(10, value.Exponent % 3)):G3}";

        int suffixIndex = (int)BigDouble.Floor(BigDouble.Abs(value.Exponent)).ToDouble();
        string name = string.Empty;
        int suffixOffset = 0;

        if (value.Exponent <33)
        {
            suffixIndex /= 3;
            name += $"{Suffixes.suffixes[suffixIndex]}";
            //In our Suffix, we have 11 options, each allowing 3 places, thus less than 33, and divided by 3.
        }
        else
        {   
            //For our larger numbers it merges scientfic notation together.
            suffixIndex = (suffixIndex - 3) / 3;
            int tempSuffixIndex = suffixIndex;
            List<int> indices = new List<int>();

            for(int i = 0; i < suffixIndex.ToString().Length; i++)
            {
                int lastNum = tempSuffixIndex % 10; //this divides the number by 10, and gives us the remainer to find thats suffix
                indices.Add(lastNum);
                tempSuffixIndex /= 10;
                name += Suffixes.suffixParts[indices[i] + suffixIndex];
                suffixOffset += 10;
            }
        }

        return $"{displayNumber} {name}";
    }
}
