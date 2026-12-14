Console.WriteLine("********** Bubble sort - Jan Šindler **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

Console.WriteLine("Náhodná čísla:");
Console.WriteLine(string.Join("; ", cisla) + ";");
Console.WriteLine();

int porovnani = 0;
int vymeny = 0;

for (int i = 0; i < cisla.Length - 1; i++)
{
    for (int j = 0; j < cisla.Length - 1 - i; j++)
    {
        porovnani++;

        if (cisla[j] > cisla[j + 1])
        {
            int pomocna = cisla[j];
            cisla[j] = cisla[j + 1];
            cisla[j + 1] = pomocna;
            vymeny++;
        }
    }
}

Console.WriteLine("Seřazená čísla pomocí metody Bubble sort:");
Console.WriteLine(string.Join("; ", cisla) + ";");
Console.WriteLine();

Console.WriteLine($"Počet porovnání: {porovnani}");
Console.WriteLine($"Počet výměn: {vymeny}");
Console.WriteLine();
Console.WriteLine($"Kontrola: n * (n - 1) / 2 = {pocet} * {pocet - 1} / 2 = {pocet * (pocet - 1) / 2}");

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
