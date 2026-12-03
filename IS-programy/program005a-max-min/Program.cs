Console.WriteLine("********** Max/Min - Jan Šindler **********");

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

int maximum = cisla[0];
int poziceMaxima = 0;
int minimum = cisla[0];
int poziceMinima = 0;

for (int i = 1; i < cisla.Length; i++)
{
   
    if (cisla[i] > maximum)
    {
        maximum = cisla[i];
        poziceMaxima = i;
    }

    if (cisla[i] < minimum)
    {
        minimum = cisla[i];
        poziceMinima = i;
    }
}

Console.WriteLine($"Maximum: {maximum}");
Console.WriteLine($"Pozice prvního maxima: {poziceMaxima}");
Console.WriteLine($"Minimum: {minimum}");
Console.WriteLine($"Pozice prvního minima: {poziceMinima}");
Console.WriteLine();


if (maximum >= 3)
{
    VykresliPresypaciHodiny(maximum);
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

static void VykresliPresypaciHodiny(int velikost)
{
    const string BARVA_RUZOVA = "\u001b[38;2;244;143;177m";
    const string BARVA_FIALOVA = "\u001b[38;2;123;31;162m";
    const string BARVA_RESET = "\u001b[0m";

    for (int radek = 0; radek < velikost; radek++)
    {
        int hvezdicek = velikost - 2 * Math.Min(radek, velikost - 1 - radek);
        int odsazeni = velikost - hvezdicek;

        Console.Write(radek % 2 == 0 ? BARVA_RUZOVA : BARVA_FIALOVA);
        Console.Write(new string(' ', odsazeni));

        for (int i = 0; i < hvezdicek; i++)
        {
            Console.Write("* ");
        }

        Console.WriteLine();
    }

    Console.Write(BARVA_RESET);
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
