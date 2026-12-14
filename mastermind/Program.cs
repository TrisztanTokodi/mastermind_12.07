using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks.Dataflow;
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
bool nyer = false;
int probalkozas = 0;
int probalkozasokmax = 0;


//Vonalak(kesleltetesMs: 25);
Console.WriteLine();

char[] szinek = { 'P', 'Z', 'K', 'S', 'L', 'F' };
const int KodHossz = 4;
const int SzinekSzama = 6;
Console.CursorVisible = true;
Console.ReadKey();
Menu();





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
                probalkozasokmax = 6;
                Jatek();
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
            string tipp = Console.ReadLine() ?? ""; // Ha null lenne, üres string legyen
            if (Console.CursorTop > 0)
            {
                int aktualisSor1 = Console.CursorTop - 1; // Az előző sor, ahová a felhasználó írt
                Console.SetCursorPosition(0, aktualisSor1);
                Console.Write(new string(' ', Console.BufferWidth)); // Teljes sor kitisztítása szóközökkel
                Console.SetCursorPosition(0, aktualisSor1); // Vissza a sor elejére
            }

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
                probalkozas++;
                return jkod;
            }

            Console.WriteLine("Hibás színt adtál meg! Próbáld újra.");
        }
    }

    (int johely, int mashol) ertekeles(char[] titkosKod, char[] tippKod)
    {
        int johely = 0;
        int mashol = 0;

        bool[] gkod_foglalt = new bool[titkosKod.Length];
        bool[] jkod_foglalt = new bool[tippKod.Length];

        for (int i = 0; i < titkosKod.Length; i++)
        {
            if (tippKod[i] == titkosKod[i])
            {
                johely++;
                gkod_foglalt[i] = true;
                jkod_foglalt[i] = true;
            }
        }

        for (int i = 0; i < tippKod.Length; i++)
        {
            if (jkod_foglalt[i]) continue;

            for (int j = 0; j < titkosKod.Length; j++)
            {
                if (!gkod_foglalt[j] && tippKod[i] == titkosKod[j])
                {
                    mashol++;
                    gkod_foglalt[j] = true;
                    break;
                }
            }
        }
        if (johely == 4)
    {
        nyer = true;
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
    
    Console.WriteLine("╔════════════════ Mastermind ════════════════╗");
    Console.WriteLine("║                                            ║");
    Console.WriteLine("║                                            ║");
    Console.WriteLine("║                                            ║");
    Console.Write("║ Színek: ");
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
    Console.Write("F ⬤  ║");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine($"║ Próbálkozások: {probalkozas}/{probalkozasokmax}                         ║");
    Console.WriteLine("╚════════════════════════════════════════════╝");
}

void Jatek()
{
    tabla();
    char[] gkod = GepKod();
    do
    {
        nyer = false;
        char[] jkod = JatekosKod();
        (int jo, int rossz) = ertekeles(gkod, jkod);
        szineskiiras(jkod);
        Console.Write(" │ ");
        Jelek(jo, rossz);
        Console.WriteLine();
        var poz = Console.GetCursorPosition();
        Console.SetCursorPosition(0,0);
        tabla();
        Console.SetCursorPosition(poz.Left, poz.Top);
        //Console.Write("A gép színei:");
        //szineskiiras(gkod);
        Console.WriteLine();
        if (probalkozas > probalkozasokmax)
        {
            Console.WriteLine("Vesztettél");
        }
        if (nyer == true)
        {
            Console.WriteLine("Nyertél!");
        }
    } while (nyer == false);


}

void Jelek(int telijel, int uresjel)
{
    int maradekjel = 0;
    for (int i = 0; i < KodHossz; i++)
    {
        if (telijel == i)
        {
            for (int j = 0; j < i; j++)
            {
                Console.Write("● ");
                maradekjel++;
            }
        }

    }
    for (int i = 0; i < KodHossz; i++)
    {
        if (uresjel == i)
        {
            for (int j = 0; j < i; j++)
            {
                Console.Write("○ ");
                maradekjel++;
            }
        }

    }
    if (maradekjel != KodHossz)
    {
        for (int i = 0; i < KodHossz - maradekjel; i++)
        {
            Console.Write("· ");
        }
    }
}


