using System;
using System.Runtime.InteropServices;
using System.Threading;
Console.OutputEncoding = System.Text.Encoding.UTF8;

[DllImport("user32.dll")]
static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

const byte VK_F11 = 0x7A;
const uint KEYEVENTF_KEYUP = 0x0002;

static void TeljesKepernyo()
{
    keybd_event(VK_F11, 0x57, 0, UIntPtr.Zero);
    keybd_event(VK_F11, 0x57, KEYEVENTF_KEYUP, UIntPtr.Zero);
}


    TeljesKepernyo();   // a Main első sora
    // ...


Console.CursorVisible = false;
string celszo = "MASTERMIND";
string abc = "AÁBCDEÉFGHIÍJKLMNOÓÖŐPQRSTUÚÜŰVWXYZ0123456789#!?*@$%";

Vonalak(kesleltetesMs: 25);
Console.WriteLine();

char[] szinek = { 'P', 'Z', 'K', 'S', 'L', 'F' };
const int KodHossz = 4;
const int SzinekSzama = 6;
Console.CursorVisible = true;
Console.ReadKey();
Menu();
char[] gkod = GepKod();
char[] jkod = JatekosKod();

(int jo, int rossz) = ertekeles();
Console.Write("A te színeid:");
szineskiiras(jkod);
Console.WriteLine();
Console.Write("A gép színei:");
szineskiiras(gkod);
Console.WriteLine();
Console.WriteLine($"jo helyen: {jo}, mashol de van benne: {rossz}");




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
    Console.CursorVisible = false;
    Console.ForegroundColor = ConsoleColor.Cyan;

    int belsoSzelesseg = celszo.Length + 8;
    int teljesSzelesseg = belsoSzelesseg + 2;

    // Kiszámolja az aktuális terminálszélesség alapján a vízszintes közepet
    int balMargo = 92;
    int aktualisSor = Console.CursorTop; // Ott kezdi, ahol épp áll a kurzor (legfelül, ha üres a képernyő)

    // 1. sor: Felső szimpla vonal
    Console.SetCursorPosition(balMargo, aktualisSor++);
    for (int i = 0; i < teljesSzelesseg; i++)
    {
        Console.Write("─");
        Thread.Sleep(kesleltetesMs);
    }

    // 2. sor: Dupla keret teteje
    Console.SetCursorPosition(balMargo, aktualisSor++);
    Console.Write("╔");
    for (int i = 0; i < belsoSzelesseg; i++)
    {
        Console.Write("═");
        Thread.Sleep(kesleltetesMs);
    }
    Console.Write("╗");

    // 3. sor: Középső sor a HackerKiiras szöveggel
    Console.SetCursorPosition(balMargo, aktualisSor++);
    Console.Write("║    ");
    HackerKiiras(celszo, abc, porgetesekSzama: 15, kesleltetesMs: 15);
    Console.Write("    ║");

    // 4. sor: Dupla keret alja
    Console.SetCursorPosition(balMargo, aktualisSor++);
    Console.Write("╚");
    for (int i = 0; i < belsoSzelesseg; i++)
    {
        Console.Write("═");
        Thread.Sleep(kesleltetesMs);
    }
    Console.Write("╝");

    // 5. sor: Alsó szimpla vonal
    Console.SetCursorPosition(balMargo, aktualisSor++);
    for (int i = 0; i < teljesSzelesseg; i++)
    {
        Console.Write("─");
        Thread.Sleep(kesleltetesMs);
    }

    // Folytatás szöveg szintén vízszintesen középen alatta
    string folytatasSzoveg = "Nyomj meg egy billentyűt a folytatáshoz!";
    int szovegMargo = 83;

    aktualisSor++; // 1 üres sor
    Console.SetCursorPosition(szovegMargo, aktualisSor);
    Console.WriteLine(folytatasSzoveg);

    Console.ResetColor();
    Console.CursorVisible = true;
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
                Console.Clear();
                tabla();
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

    char[] GepKod()
    {
    char[] gkod = new char[KodHossz];
    for (int i = 0; i < gkod.Length; i++)
        {
        gkod[i] = szinek[Random.Shared.Next(SzinekSzama)];
        }
    return gkod;
    }

    char[] JatekosKod()
    {
        while (true) 
        {
            Console.Write("Add meg a tipped: ");
            string tipp = Console.ReadLine() ?? ""; // Ha null lenne, üres string legyen

            
            if (tipp.Length != KodHossz)
            {
                Console.WriteLine($"Pontosan {KodHossz} karaktert adj meg!");
                continue; 
            }

            char[] jkod = new char[KodHossz];
            int ervenyes_szam = 0;

            
            for (int i = 0; i < KodHossz; i++)
            {
                jkod[i] = char.ToUpper(tipp[i]);
                if (szinek.Contains(jkod[i]))
                {
                    ervenyes_szam++;
                }
            }

       
            if (ervenyes_szam == KodHossz)
            {
                return jkod;
            }

            Console.WriteLine("Hibás színt adtál meg! Próbáld újra.");
        }
    }

    (int johely, int mashol) ertekeles()
    {
        int johely = 0;
        int mashol = 0;

        bool[] gkod_foglalt = new bool[gkod.Length];
        bool[] jkod_foglalt = new bool[jkod.Length];

        for (int i = 0; i < gkod.Length; i++)
        {
            if (jkod[i] == gkod[i])
            {
                johely++;
                gkod_foglalt[i] = true;
                jkod_foglalt[i] = true;
            }
        }

        for (int i = 0; i < jkod.Length; i++)
        {
            if (jkod_foglalt[i]) continue;

            for (int j = 0; j < gkod.Length; j++)
            {
                if (!gkod_foglalt[j] && jkod[i] == gkod[j])
                {
                    mashol++;
                    gkod_foglalt[j] = true;
                    break;
                }
            }
        }

        return (johely, mashol);
    }

    void szineskiiras(char[] kod)
    {
        foreach (char c in kod)
        {
            Console.ForegroundColor = c switch
            {
                'P' => ConsoleColor.Red,      // Piros
                'K' => ConsoleColor.Blue,     // Kék
                'Z' => ConsoleColor.Green,    // Zöld
                'S' => ConsoleColor.Yellow,   // Sárga
                'L' => ConsoleColor.Magenta,  // Lila
                'F' => ConsoleColor.White,    // Fehér
                _ => ConsoleColor.Gray
            };

            Console.Write("⬤ "); // Vagy használhatsz "██ "-t is teli négyzetekhez!
        }

        // MINDIG állítsd vissza az alapértelmezett színt a sor végén!
        Console.ResetColor();
    }

void tabla()
{
    
    Console.WriteLine("┌────────────────────────────────────────────┐");
    Console.WriteLine("│                 Mastermind                 │");
    Console.WriteLine("│                                            │");
    Console.WriteLine("│                                            │");
    Console.Write("│ Színek: ");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("P ⬤   ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write("K ⬤   ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Z ⬤   ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("S ⬤   ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.Write("L ⬤   ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("F ⬤  │");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine("│ Próbálkozások:                             │");
    Console.WriteLine("└────────────────────────────────────────────┘");
}