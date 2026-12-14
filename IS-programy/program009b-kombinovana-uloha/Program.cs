Console.WriteLine("********** NSD, NSN a obrazec - Jan Šindler **********");

if (NactiCeleCislo("Pocet cisel: ", minimum: 1) is not int pocet ||
    NactiCeleCislo("Dolni mez: ") is not int dolniMez ||
    NactiCeleCislo("Horni mez: ", minimum: dolniMez) is not int horniMez)
{
    return;
}

int[] cisla = GenerujCisla(pocet, dolniMez, horniMez);

Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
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

Console.WriteLine("Unikátní hodnoty:");
Console.WriteLine(string.Join("; ", unikatni[0..pocetUnikatnich]) + ";");
Console.WriteLine();

Console.WriteLine("=============================");
Console.WriteLine("Analýza vybraných pořadí:");

if (pocetUnikatnich >= 2)
{
    Console.WriteLine($"2. unikátní pořadí (výška obrazce): {unikatni[1]}");
}
else
{
    Console.WriteLine("2. unikátní pořadí (výška obrazce): nelze určit, pole nemá alespoň 2 unikátní hodnoty.");
}

if (pocetUnikatnich >= 3)
{
    Console.WriteLine($"3. unikátní pořadí (číslo A): {unikatni[2]}");
}
else
{
    Console.WriteLine("3. unikátní pořadí (číslo A): nelze určit, pole nemá alespoň 3 unikátní hodnoty.");
}

if (pocetUnikatnich >= 5)
{
    Console.WriteLine($"5. unikátní pořadí (číslo B): {unikatni[4]}");
}
else
{
    Console.WriteLine("5. unikátní pořadí (číslo B): nelze určit, pole nemá alespoň 5 unikátních hodnot.");
}

Console.WriteLine("=============================");

if (pocetUnikatnich >= 5)
{
    int cisloA = unikatni[2];
    int cisloB = unikatni[4];

    if (cisloA > 0 && cisloB > 0)
    {
        int nsd = Nsd(cisloA, cisloB);
        Console.WriteLine($"NSD({cisloA}, {cisloB}) = {nsd}");
        Console.WriteLine($"NSN({cisloA}, {cisloB}) = {(long)cisloA * cisloB / nsd}");
    }
    else
    {
        Console.WriteLine($"Výpočet NSD a NSN nelze provést, obě čísla musí být kladná (A = {cisloA}, B = {cisloB}).");
    }
}
else
{
    Console.WriteLine("Výpočet NSD a NSN nelze provést, pole nemá alespoň 5 unikátních hodnot.");
}

Console.WriteLine("=============================");
Console.WriteLine();

if (pocetUnikatnich >= 2 && unikatni[1] >= 3)
{
    int vyska = unikatni[1];

    Console.WriteLine($"Obrazec (výška {vyska} - rovnoramenný trojúhelník):");

    for (int radek = 1; radek <= vyska; radek++)
    {
        int hvezdicek = 2 * radek - 1;

        Console.Write(new string(' ', vyska - radek));

        for (int i = 0; i < hvezdicek; i++)
        {
            Console.Write("*");
        }

        Console.WriteLine();
    }
}
else
{
    Console.WriteLine("Obrazec nelze vykreslit, druhá unikátní hodnota je menší než 3 nebo neexistuje.");
}

static int Nsd(int a, int b)
{
    while (b != 0)
    {
        int zbytek = a % b;
        a = b;
        b = zbytek;
    }

    return a;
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
