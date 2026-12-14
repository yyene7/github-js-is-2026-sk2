Console.WriteLine("********** Stupně vítězů - Jan Šindler **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

for (int i = 0; i < cisla.Length - 1; i++)
{
    for (int j = 0; j < cisla.Length - 1 - i; j++)
    {
        if (cisla[j] < cisla[j + 1])
        {
            int pomocna = cisla[j];
            cisla[j] = cisla[j + 1];
            cisla[j + 1] = pomocna;
        }
    }
}

Console.WriteLine("Seřazená čísla (sestupně):");
Console.WriteLine(string.Join("; ", cisla) + ";");
Console.WriteLine();

int[] unikatni = new int[cisla.Length];
int pocetUnikatnich = 0;

foreach (int cislo in cisla)
{
    if (pocetUnikatnich == 0 || unikatni[pocetUnikatnich - 1] != cislo)
    {
        unikatni[pocetUnikatnich] = cislo;
        pocetUnikatnich++;
    }
}

Console.WriteLine($"Počet unikátních hodnot: {pocetUnikatnich}");
Console.WriteLine();

int[] pozadavky = new int[3];

for (int i = 0; i < pozadavky.Length; i++)
{
    int misto = NactiCeleCislo($"Zadejte {i + 1}. požadované místo: ", minimum: 1) ?? 0;
    pozadavky[i] = misto;

    if (misto > pocetUnikatnich)
    {
        Console.WriteLine($"Upozornění: {misto}. místo nelze vypsat, unikátních hodnot je jen {pocetUnikatnich}.");
    }
}

Console.WriteLine();
Console.WriteLine("=============================");
Console.WriteLine("Stupně vítězů (unikátní pořadí):");

foreach (int misto in pozadavky)
{
    if (misto >= 1 && misto <= pocetUnikatnich)
    {
        Console.WriteLine($"{misto}. místo: {unikatni[misto - 1]}");
    }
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
