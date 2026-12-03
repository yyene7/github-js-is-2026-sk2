Console.WriteLine("********** Převod maxima do binární soustavy - Jan Šindler **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

int max = cisla[0];
int poziceMaxima = 0;
int min = cisla[0];
int poziceMinima = 0;

for (int i = 1; i < cisla.Length; i++)
{
    if (cisla[i] > max)
    {
        max = cisla[i];
        poziceMaxima = i;
    }

    if (cisla[i] < min)
    {
        min = cisla[i];
        poziceMinima = i;
    }
}

Console.WriteLine("=============================");
Console.WriteLine($"Maximum: {max}");
Console.WriteLine($"Pozice prvního maxima: {poziceMaxima}");
Console.WriteLine($"Minimum: {min}");
Console.WriteLine($"Pozice prvního minima: {poziceMinima}");
Console.WriteLine("=============================");
Console.WriteLine();

Console.WriteLine("=============================");
Console.WriteLine($"Převod maxima ({max}) do binární soustavy:");

if (max < 0)
{
    Console.WriteLine($"Záporné číslo ({max}) se tímto postupem nepřevádí.");
}
else
{
    Console.WriteLine($"Binární zápis: {PrevedNaBinarni(max)}");
}

Console.WriteLine("=============================");

static string PrevedNaBinarni(int cislo)
{
    if (cislo == 0)
    {
        return "0";
    }

    int[] zbytky = new int[32];
    int pocetZbytku = 0;
    int hodnota = cislo;

    while (hodnota > 0)
    {
        zbytky[pocetZbytku] = hodnota % 2;
        pocetZbytku++;
        hodnota = hodnota / 2;
    }

    string binarni = "";
    for (int i = pocetZbytku - 1; i >= 0; i--)
    {
        binarni += zbytky[i];
    }

    return binarni;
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
