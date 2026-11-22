Console.WriteLine("********** Generator celych cisel **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

Console.WriteLine("---------- Vygenerovana cisla ----------");
Console.WriteLine(string.Join(", ", cisla));

int kladna = 0;
int zaporna = 0;
int nulova = 0;
int suda = 0;
int licha = 0;

foreach (int cislo in cisla)
{
    if (cislo > 0)
    {
        kladna++;
    }
    else if (cislo < 0)
    {
        zaporna++;
    }
    else
    {
        nulova++;
    }

    // Nula je suda a test funguje i pro zaporna cisla.
    if (cislo % 2 == 0)
    {
        suda++;
    }
    else
    {
        licha++;
    }
}

Console.WriteLine("---------- Podle znamenka ----------");
Console.WriteLine($"Kladna: {kladna}");
Console.WriteLine($"Zaporna: {zaporna}");
Console.WriteLine($"Nulova: {nulova}");

Console.WriteLine("---------- Suda a licha cisla ----------");
Console.WriteLine($"Suda: {suda}");
Console.WriteLine($"Licha: {licha}");

static int[] GenerujCisla(int pocet, int dolniMez, int horniMez)
{
    Random nahoda = new Random();
    int[] cisla = new int[pocet];

    for (int i = 0; i < cisla.Length; i++)
    {
        // NextInt64 horni mez vylucuje. Typ long umozni pricist 1 i k int.MaxValue.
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
