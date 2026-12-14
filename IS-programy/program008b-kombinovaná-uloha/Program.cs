Console.WriteLine("********** Kombinovaná úloha (Bubble sort) - Jan Šindler **********");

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

Console.WriteLine("Seřazená čísla pomocí metody Bubble sort:");
Console.WriteLine(string.Join("; ", cisla) + ";");
Console.WriteLine();

int nejvetsi = cisla[0];
int druheNejvetsi = 0;
bool existuje = false;

foreach (int cislo in cisla)
{
    if (cislo < nejvetsi)
    {
        druheNejvetsi = cislo;
        existuje = true;
        break;
    }
}

if (!existuje)
{
    Console.WriteLine("Druhé největší číslo neexistuje, všechna čísla jsou stejná.");
    return;
}

Console.WriteLine($"Druhé největší číslo je {druheNejvetsi}.");
Console.WriteLine();
Console.WriteLine("Obrazec:");
Console.WriteLine();

VykresliObdelnik(druheNejvetsi);

static void VykresliObdelnik(int velikost)
{
    for (int radek = 0; radek < velikost; radek++)
    {
        for (int sloupec = 0; sloupec < velikost; sloupec++)
        {
            bool naObvodu = radek == 0 || radek == velikost - 1
                         || sloupec == 0 || sloupec == velikost - 1;

            Console.Write(naObvodu ? "*" : " ");
        }

        Console.WriteLine();
    }
}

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
