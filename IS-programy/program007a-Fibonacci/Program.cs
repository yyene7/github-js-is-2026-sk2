Console.WriteLine("********** Fibonacci - Jan Šindler **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

int max = cisla[0];
foreach (int cislo in cisla)
{
    if (cislo > max)
    {
        max = cislo;
    }
}

const int MAX_PRVRKU = 94;

Console.WriteLine("=============================");

if (max <= 0)
{
    Console.WriteLine($"Pro nekladny pocet prvku ({max}) nelze posloupnost vygenerovat.");
}
else
{
    ulong[] cleny = VypocitejFibonaccihoPosloupnost(max, MAX_PRVRKU);

    Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {max}):");
    Console.WriteLine(string.Join(", ", cleny));

    if (max > MAX_PRVRKU)
    {
        Console.WriteLine($"Poznámka: z důvodu přetečení datového typu ulong je vypsáno jen prvních {MAX_PRVRKU} členů.");
    }

    Console.WriteLine($"Součet členů: {Soucet(cleny)}");
}

Console.WriteLine("=============================");

static int[] GenerujCisla(int pocet, int dolniMez, int horniMez)
{
    Random nahoda = new Random();
    int[] cisla = new int[pocet];

    for (int i = 0; i < cisla.Length; i++)
    {
        cisla[i] = (int)nahoda.NextInt64(dolniMez, (long)horniMez + 1);
    }

    return cisla;
}

static ulong[] VypocitejFibonaccihoPosloupnost(int pocet, int limit)
{
    int pocetVypisu = Math.Min(pocet, limit);
    ulong[] cleny = new ulong[pocetVypisu];

    if (pocetVypisu > 0)
    {
        cleny[0] = 0;
    }

    if (pocetVypisu > 1)
    {
        cleny[1] = 1;
    }

    for (int i = 2; i < pocetVypisu; i++)
    {
        cleny[i] = cleny[i - 1] + cleny[i - 2];
    }

    return cleny;
}

static decimal Soucet(ulong[] cleny)
{
    decimal soucet = 0;

    foreach (ulong clen in cleny)
    {
        soucet += clen;
    }

    return soucet;
}

static int? NactiCeleCislo(string vyzva, int minimum = int.MinValue)
{
    while (true)
    {
        Console.Write(vyzva);
        string? vstup = Console.ReadLine();

        if (vstup is null)
        {
            return null;
        }

        if (int.TryParse(vstup, out int cislo) && cislo >= minimum)
        {
            return cislo;
        }

        Console.WriteLine(minimum == int.MinValue
            ? "Zadej platne cele cislo."
            : $"Zadej cele cislo alespon {minimum}.");
    }
}
