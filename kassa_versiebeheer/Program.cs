const decimal GroteKortingGrens = 100m;
const decimal MiddelKortingGrens = 50m;
const decimal GroteKortingPercentage = 0.10m;
const decimal MiddelKortingPercentage = 0.05m;
const decimal BtwPercentage = 0.21m;
Console.WriteLine("=== Kassa ===");

Console.Write("Productnaam: ");
string product = Console.ReadLine() ?? "";

Console.Write("Prijs per stuk: ");
decimal prijs = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Aantal: ");
int aantal = int.Parse(Console.ReadLine() ?? "");

decimal subtotaal = BerekenSubtotaal(prijs, aantal);
decimal korting = BerekenKorting(subtotaal);

decimal nakorting = subtotaal - korting;
decimal btw = BerekenBtw(nakorting);
decimal totaal = BerekenTeBetalen(nakorting, btw);

ToonKassabon(product, prijs, aantal, subtotaal, korting, btw, totaal);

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

void ToonKassabon(
    string productNaam,
    decimal prijsPerStuk,
    int stuks,
    decimal subtotaalBedrag,
    decimal kortingBedrag,
    decimal btwBedrag,
    decimal totaalBedrag)
{
    Console.WriteLine();
    Console.WriteLine("==========================");
    Console.WriteLine("         KASSABON");
    Console.WriteLine("==========================");
    Console.WriteLine("Product: " + productNaam);
    Console.WriteLine("Prijs per stuk: " + prijsPerStuk.ToString("C"));
    Console.WriteLine("Aantal: " + stuks);
    Console.WriteLine("Subtotaal: " + subtotaalBedrag.ToString("C"));
    Console.WriteLine("Korting: " + kortingBedrag.ToString("C"));
    Console.WriteLine("BTW: " + btwBedrag.ToString("C"));
    Console.WriteLine("--------------------------");
    Console.WriteLine("Te betalen: " + totaalBedrag.ToString("C"));
    Console.WriteLine("==========================");
}
