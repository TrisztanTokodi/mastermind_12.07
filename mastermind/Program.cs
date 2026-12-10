using System;
using System.Threading;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.CursorVisible = false;
string celszo = "MASTERMIND";
string abc = "AÁBCDEÉFGHIÍJKLMNOÓÖŐPQRSTUÚÜŰVWXYZ0123456789#!?*@$%";

//Vonalak(kesleltetesMs: 25);
Console.WriteLine();

char[] szinek = { 'P', 'Z', 'K', 'S', 'L', 'C' };
const int KodHossz = 4;
const int SzinekSzama = 6;

Console.CursorVisible = true;
Console.ReadKey();
Menu();
char[] kod = KodotSorsol();
char[]  tipp = TippetKer();
Kiertekel(kod, tipp, out int joHelyen, out int maskepp);


static void HackerKiiras(string celszo, string abc, int porgetesekSzama, int kesleltetesMs)
    {
        Random rnd = new Random();
        int startX = Console.CursorLeft;
        int startY = Console.CursorTop;

        for (int i = 0; i < celszo.Length; i++)
        {
            if (celszo[i] == ' ')
            {
                Console.SetCursorPosition(startX + i, startY);
                Console.Write(' ');
                continue;
            }

            for (int p = 0; p < porgetesekSzama; p++)
            {
                Console.SetCursorPosition(startX + i, startY);
                Console.Write(abc[rnd.Next(abc.Length)]);
                Thread.Sleep(kesleltetesMs);
            }

            Console.SetCursorPosition(startX + i, startY);
            Console.Write(celszo[i]);
        }
    }


    void Vonalak(int kesleltetesMs)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        for (int i = 0; i < 20; i++)
        {
            Console.Write("─");
            Thread.Sleep(kesleltetesMs);
        }
        Console.WriteLine();
        Console.Write("╔");
        for (int i = 0; i < 18; i++)
        {
            Console.Write("═");
            Thread.Sleep(kesleltetesMs);
        }
        Console.Write("╗");
        Console.WriteLine();
        Console.Write("║");
        Console.Write("    ");
        HackerKiiras(celszo, abc, porgetesekSzama: 15, kesleltetesMs: 15);
        Console.Write("    ║");
        Console.WriteLine();
        Console.Write("╚");
        for (int i = 0; i < 18; i++)
        {
            Console.Write("═");
            Thread.Sleep(kesleltetesMs);
        }
        Console.Write("╝");
        Console.WriteLine();
        for (int i = 0; i < 20; i++)
        {
            Console.Write("─");
            Thread.Sleep(kesleltetesMs);
        }
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Nyomj meg egy billentyűt a folytatáshoz!");
        Console.ResetColor();
    }


    void Menu()
{
    char valasztas;
    do
    {
        valasztas = Fomenu();
        switch (valasztas)
        {
            case '1':
                Console.WriteLine("Jatek");
                break;
            case 's':
            case 'S':
                Console.WriteLine("Szabaly");
                break;
            case 'k':
            case 'K':
                Console.WriteLine("Viszlát!");
                break;
            default:
                Console.WriteLine("Ismeretlen menüpont.");
                break;
        }

        if (valasztas != 'k' && valasztas != 'K')
        {
            Console.WriteLine("Nyomj meg egy billentyűt a folytatáshoz…");
            Console.ReadKey(true);
        }
    } while (valasztas != 'k' && valasztas != 'K');
    }
    

    char Fomenu()
    {
        Console.Clear();
        string logoSmall = @"
█▀▄▀█ ▄▀█ █▀ ▀█▀ █▀▀ █▀█ █▀▄▀█ █ █▄░█ █▀▄
█░▀░█ █▀█ ▄█ ░█░ ██▄ █▀▄ █░▀░█ █ █░▀█ █▄▀
                            ";
        Console.WriteLine(logoSmall);
        Console.WriteLine("[1] Új játék");
        Console.WriteLine("[S] Szabályok");
        Console.WriteLine("[K] Kilépés");
        Console.Write("Választás: ");
        char billentyu = Console.ReadKey().KeyChar;
        Console.WriteLine();
        return billentyu;
    }

    char[] KodotSorsol()
    {
        char[] kod = new char[KodHossz];
        for (int i = 0; i < kod.Length; i++)
        {
            kod[i] = szinek[Random.Shared.Next(SzinekSzama)];
        }
        return kod;
    }

    char[] TippetKer()
    {
        char[] tipp = new char[KodHossz];
        bool ervenyes;
        do
        {
            Console.Write($"Tipp ({KodHossz} betű): ");
            string sor = Console.ReadLine();

            ervenyes = sor.Length == KodHossz;
            for (int i = 0; ervenyes && i < KodHossz; i++)
            {
                tipp[i] = char.ToUpper(sor[i]);
                ervenyes = SzinE(tipp[i]);
            }

            if (!ervenyes)
            {
                Console.WriteLine($"{KodHossz} betűt kérek, csak ezekből: P Z K S L C");
            }
        }
        while (!ervenyes);

        return tipp;
    }

    bool SzinE(char betu)
    {
        for (int i = 0; i < SzinekSzama; i++)
        {
            if (szinek[i] == betu)
            {
                return true;
            }
        }
        return false;
    }

    void Kiertekel(char[] kod, char[] tipp, out int joHelyen, out int maskepp)
    {
        joHelyen = 0;
        maskepp = 0;
        bool[] kodFoglalt = new bool[kod.Length];
        bool[] tippFoglalt = new bool[tipp.Length];

        // 1. kör: a jó helyen álló színek
        for (int i = 0; i < kod.Length; i++)
        {
            if (tipp[i] == kod[i])
            {
                joHelyen++;
                kodFoglalt[i] = true;
                tippFoglalt[i] = true;
            }
        }

        // 2. kör: a máshol szereplő színek — csak a még szabad pozíciók között
        for (int i = 0; i < tipp.Length; i++)
        {
            if (tippFoglalt[i])
            {
                continue;
            }
            for (int j = 0; j < kod.Length; j++)
            {
                if (!kodFoglalt[j] && tipp[i] == kod[j])
                {
                    maskepp++;
                    kodFoglalt[j] = true;
                    break;
                }
            }
        }
    }

    ConsoleColor SzinBetuhoz(char betu)
    {
        return betu switch
        {
            'P' => ConsoleColor.Red,
            'Z' => ConsoleColor.Green,
            'K' => ConsoleColor.Blue,
            'S' => ConsoleColor.Yellow,
            'L' => ConsoleColor.Magenta,
            'C' => ConsoleColor.Cyan,
            _ => ConsoleColor.Gray
        };
    }

