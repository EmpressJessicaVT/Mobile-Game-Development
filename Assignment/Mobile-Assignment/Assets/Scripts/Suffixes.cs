using System.Collections.Generic;


public static class Suffixes  
{
    //Sufxes for exponents less than 33.
    public static string[] suffixes = new string[]
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No"
    };
    //List of suffixes to put after numbers, hundreds need nothing, thousands get K, Millions get M
    //Billions=B, Trillions=T, Quadrillions=Qa, Quintillions=Qi, Sixtillions=Sx, Septillions=Sp, Octillions=Oc, Nonillion=No.
    //These suffixes are common practise amongst idle incremental games designed to go to very large numbers.
    //Because of this we need to make use of a script by Razenpok which can help unity handle these large numebrs without slowing down or lagging the game.

    // Suffix parts for larger numbers, each line is 10 times larger than the previous one
    public static List<string> suffixParts = new List<string>
    {
        "", "U", "D", "T", "QU", "QI", "SX", "SP", "O", "N",
        "", "Dc", "Vg", "Tg", "Qug", "Qig", "Sxg", "Spg", "Og", "Ng",
        "", "CE", "DC", "TC", "QUC", "QIC", "SXC", "SPC", "OC", "NC",
        "", "-Mi", "-Du", "-Tr"
    };
    //List stops at -Tr as any larger breaks the BigDouble script, however MOST idle games should never need to get this large.

}
