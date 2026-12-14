const decimal GroteKortingGrens = 100m;
const decimal MiddelKortingGrens = 50m;
const decimal GroteKortingPercentage = 0.10m;
const decimal MiddelKortingPercentage = 0.05m;
const decimal BtwPercentage = 0.21m;

Console.WriteLine("=== Kassa ===");

string product = LeesProductnaam();
decimal prijs = LeesPrijs();
int aantal = LeesAantal();

decimal subtotaal = BerekenSubtotaal(prijs, aantal);
decimal korting = BerekenKorting(subtotaal);

decimal nakorting = subtotaal - korting;
decimal btw = BerekenBtw(nakorting);
decimal totaal = BerekenTeBetalen(nakorting, btw);

ToonKassabon(product, prijs, aantal, subtotaal, korting, btw, totaal);

string LeesProductnaam()
{
    while (true)
    {
        Console.Write("Productnaam: ");
        string invoer = (Console.ReadLine() ?? "").Trim();

        if (!string.IsNullOrWhiteSpace(invoer))
        {
            return invoer;
        }

        Console.WriteLine("Vul een geldige productnaam in.");
    }
}

decimal LeesPrijs()
{
    while (true)
    {
        Console.Write("Prijs per stuk: ");
        string invoer = (Console.ReadLine() ?? "").Trim();

        if (decimal.TryParse(invoer, out decimal waarde) && waarde > 0)
        {
            return waarde;
        }

        Console.WriteLine("Vul een geldig getal groter dan 0 in.");
    }
}

int LeesAantal()
{
    while (true)
    {
        Console.Write("Aantal: ");
        string invoer = (Console.ReadLine() ?? "").Trim();

        if (int.TryParse(invoer, out int waarde) && waarde > 0)
        {
            return waarde;
        }

        Console.WriteLine("Vul een heel getal groter dan 0 in.");
    }
}

decimal BerekenSubtotaal(decimal prijsPerStuk, int stuks)
{
    return prijsPerStuk * stuks;
}

decimal BerekenKorting(decimal bedrag)
{
    if (bedrag >= GroteKortingGrens)
    {
        return bedrag * GroteKortingPercentage;
    }
    else if (bedrag >= MiddelKortingGrens)
    {
        return bedrag * MiddelKortingPercentage;
    }

    return 0;
}

decimal BerekenBtw(decimal bedragNaKorting)
{
    return bedragNaKorting * BtwPercentage;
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
