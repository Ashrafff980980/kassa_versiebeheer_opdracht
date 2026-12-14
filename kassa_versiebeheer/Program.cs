Console.WriteLine("=== Kassa ===");

Console.Write("Productnaam: ");
string product = Console.ReadLine() ?? "";

Console.Write("Prijs per stuk: ");
decimal prijs = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Aantal: ");
int aantal = int.Parse(Console.ReadLine() ?? "");

decimal subtotaal = prijs * aantal;
decimal korting = 0;

if (subtotaal >= 100)
{
    korting = subtotaal * 0.10m;
}
else if (subtotaal >= 50)
{
    korting = subtotaal * 0.05m;
}

decimal nakorting = subtotaal - korting;
decimal btw = nakorting * 0.21m;
decimal totaal = nakorting + btw;

Console.WriteLine();
Console.WriteLine("==========================");
Console.WriteLine("         KASSABON");
Console.WriteLine("==========================");
Console.WriteLine("Product: " + product);
Console.WriteLine("Prijs per stuk: " + prijs.ToString("C"));
Console.WriteLine("Aantal: " + aantal);
Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
Console.WriteLine("Korting: " + korting.ToString("C"));
Console.WriteLine("BTW: " + btw.ToString("C"));
Console.WriteLine("--------------------------");
Console.WriteLine("Te betalen: " + totaal.ToString("C"));
Console.WriteLine("==========================");
decimal BerekenSubtotaal(decimal prijsPerStuk, int stuks)
{
    return prijsPerStuk * stuks;
}
decimal BerekenKorting(decimal bedrag)
{
    if (bedrag >= 100)
    {
        return bedrag * 0.10m;
    }
    else if (bedrag >= 50)
    {
        return bedrag * 0.05m;
    }

    return 0;
}
decimal BerekenBtw(decimal bedragNaKorting)
{
    return bedragNaKorting * 0.21m;
}

decimal BerekenTeBetalen(decimal bedragNaKorting, decimal btwBedrag)
{
    return bedragNaKorting + btwBedrag;
}


