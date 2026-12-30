using System;
using System.Diagnostics; // Új: Stopwatch az időlimithez
using System.Linq; // Új: .Contains() a JatekosKod()-hoz
using System.Runtime.InteropServices;
using System.Threading;
using System.IO; // Új: eredmenyek.csv létrehozásához és mentéséhez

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
int idokeretMp = 0; // Új: teljes játékra szóló időlimit (0 = nincs limit)
bool qteEngedelyezett = false; // Új: QTE csak Brutális szinten
string nehezsegNev = "Normál"; // Új: aktuális nehézség neve



//Vonalak(kesleltetesMs: 25);
Console.WriteLine();

char[] szinek = { 'P', 'Z', 'K', 'S', 'L', 'F' };
const int KodHossz = 4;
const int SzinekSzama = 6;
int aktualisSzinekSzama = SzinekSzama; // Alapból 6, Normálon 4-re állítjuk
Console.CursorVisible = true;
Console.ReadKey(true); // Módosítva: ne írja ki a gombnyomást a képernyőre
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
    int balMargo = Math.Max(0, Math.Min(92, Console.WindowWidth - teljesSzelesseg - 1)); // Módosítva: zoomnál ne dobjon SetCursorPosition hibát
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
    int szovegMargo = Math.Max(0, Math.Min(83, Console.WindowWidth - folytatasSzoveg.Length - 1)); // Módosítva: zoomnál ne csússzon ki az ablakból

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
                if (probalkozasokmax == 0)
                {
                    NehezsegBeallitasa(1);
                }
                Jatek();
                break;
            case 'b': // Új: beállítások menü megnyitása
            case 'B': // Új: beállítások menü megnyitása
                BeallitasokMenu(); // Új: nehézség és zoom beállítások
                continue; // Módosítva: ne álljon meg még egy extra gombfelhíváson
            case 's':
            case 'S':
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=== SZABÁLYOK ===");
                Console.WriteLine();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine("A gép egy 4 színű titkos kódot generál (P, K, Z, S, és nehezebb fokozatokon: L, F).");
                Console.WriteLine("Tippelj 4 betűt egyben, majd a visszajelzés segít:");
                Console.WriteLine("  ●  = jó szín, jó helyen");
                Console.WriteLine("  ○  = jó szín, rossz helyen");
                Console.WriteLine("  ·  = nincs a kódban");
                Console.WriteLine("Nyeréshez minden helyet el kell találnod a kör- és időlimiten belül (A · · · ·  jelenti a győzelmet).");
                Console.WriteLine("Brutális szinten véletlen QTE jöhet: nyomkodd az [F] gombot!");
                Console.ResetColor();
                break;
            case 'D':
            case 'd':
                DicsosegtablaKiirasa();
                break;
            case 'k':
            case 'K':
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("KILÉPÉS A PROGRAMBÓL...");
                Console.ResetColor();
                break;
            default:
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ismeretlen menüpont.");
                Console.ResetColor();
                break;
        }

        if (valasztas != 'k' && valasztas != 'K')
        {
            Console.WriteLine();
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
    Console.WriteLine($"[1] Új játék  (Nehézség: {nehezsegNev})"); // Módosítva: látszódjon a kiválasztott nehézség
    Console.WriteLine("[B] Beállítások"); // Új: menüpont a beállításoknak
    Console.WriteLine("[S] Szabályok");
    Console.WriteLine("[D] Dicsőségtábla");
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
        gkod[i] = szinek[Random.Shared.Next(aktualisSzinekSzama)];
    }
    return gkod;
}

char[] JatekosKod()
{
    while (true)
    {
        string tipp = Console.ReadLine() ?? "";
        if (Console.CursorTop > 0)
        {
            int aktualisSor1 = Console.CursorTop - 1;
            Console.SetCursorPosition(0, aktualisSor1);
            Console.Write(new string(' ', Console.BufferWidth));
            Console.SetCursorPosition(0, aktualisSor1);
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

            bool benneVan = false;
            for (int j = 0; j < aktualisSzinekSzama; j++)
            {
                if (szinek[j] == jkod[i])
                {
                    benneVan = true;
                    break;
                }
            }

            if (benneVan)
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
    Console.Write("S ⬤ ");
    Console.ResetColor();
    Console.Write("| ");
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
    probalkozas = 0; // Módosítva: új játék elején nullázza a számlálót
    nyer = false; // Módosítva: új játék elején nullázza a győzelmi állapotot
    TimeSpan limit = TimeSpan.FromSeconds(idokeretMp); // Új: időlimit TimeSpan-né alakítva
    Stopwatch? stopper = idokeretMp > 0 ? Stopwatch.StartNew() : null; // Új: teljes játékra szóló stopper
    int qteMaradek = qteEngedelyezett ? 2 : 0; // Új: Brutális szinten max. 2 QTE

    tabla();
    char[] gkod = GepKod();
    do
    {
        if (qteMaradek > 0 && probalkozas > 0 && Random.Shared.Next(100) < 45) // Új: kizárólagos QTE a tipp előtt
        {
            int szuksegesNyomas = Random.Shared.Next(25, 81);
            FuttassQte(szuksegesNyomas); // Új: F nyomkodás
            qteMaradek--; // Új: elfogyaszt egy QTE-t
        }

        nyer = false;
        char[] jkod = JatekosKod();
        (int jo, int rossz) = ertekeles(gkod, jkod);
        szineskiiras(jkod);
        Console.Write(" │ ");
        Jelek(jo, rossz);
        Console.WriteLine();
        if (stopper is not null) // Új: kiírás után mutatja a maradék időt
        {
            TimeSpan t = limit - stopper.Elapsed; // Új: hátralévő idő számítása
            TimeSpan hatralevo = t < TimeSpan.Zero ? TimeSpan.Zero : t; // Új: ne menjen mínuszba
            Console.WriteLine($"Hátralévő idő: {hatralevo:mm\\:ss}"); // Új: idő kiírása
        }
        var poz = Console.GetCursorPosition();
        Console.SetCursorPosition(0, 0);
        tabla();
        Console.SetCursorPosition(poz.Left, poz.Top);
        //Console.Write("A gép színei:");
        //szineskiiras(gkod);
        Console.WriteLine();
        if (stopper is not null && stopper.Elapsed >= limit) // Új: időlejárat miatti vereség és kilépés
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Lejárt az idő! Vesztettél."); // Új: vereség üzenet
            Console.ResetColor();
            break; // Új: ne kérjen több tippet
        }
        if (probalkozas >= probalkozasokmax && !nyer) // Módosítva: körlfogyásnál is kilép, ne csak kiírja
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Vesztettél");
            Console.ResetColor();
            break; // Új: kilép a ciklusból vereségkor
        }
        if (nyer == true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Nyertél!");
            Console.ResetColor();
            Bekeres();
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

// ==================== ÚJ RÉSZEK (BEÁLLÍTÁSOK, ZOOM, QTE) ====================

const byte VK_CONTROL = 0x11; // Új: Ctrl billentyűkód
const byte VK_OEM_PLUS = 0xBB; // Új: '+' / '=' billentyűkód
const byte VK_OEM_MINUS = 0xBD; // Új: '-' billentyűkód

static void Nagyit() // Új: Ctrl + '+' szimuláció
{
    keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
    keybd_event(VK_OEM_PLUS, 0, 0, UIntPtr.Zero);
    keybd_event(VK_OEM_PLUS, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
}

static void Kicsinyit() // Új: Ctrl + '-' szimuláció
{
    keybd_event(VK_CONTROL, 0, 0, UIntPtr.Zero);
    keybd_event(VK_OEM_MINUS, 0, 0, UIntPtr.Zero);
    keybd_event(VK_OEM_MINUS, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    keybd_event(VK_CONTROL, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
}

void NehezsegBeallitasa(int szint) // Új: nehézségi paraméterek beállítása
{
    switch (szint)
    {
        case 1:
            nehezsegNev = "Normál";
            probalkozasokmax = 8;
            idokeretMp = 0;
            qteEngedelyezett = false;
            aktualisSzinekSzama = 4;
            break;
        case 2:
            nehezsegNev = "Nehéz";
            probalkozasokmax = 6;
            idokeretMp = 150;
            qteEngedelyezett = false;
            aktualisSzinekSzama = 6;
            break;
        case 3:
            nehezsegNev = "Brutális";
            probalkozasokmax = 5;
            idokeretMp = 90;
            qteEngedelyezett = true;
            aktualisSzinekSzama = 6;
            break;
    }
}

void BeallitasokMenu() // Új: beállítások menü (nehézség + zoom)
{
    while (true)
    {
        Console.Clear();
        string idoSzoveg;
        if (idokeretMp == 0)
        {
            idoSzoveg = "nincs";
        }
        else
        {
            idoSzoveg = $"{idokeretMp} mp";
        }
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("=== BEÁLLÍTÁSOK ===");
        Console.WriteLine($"Aktuális nehézség: {nehezsegNev} ({probalkozasokmax} kör, idő: {idoSzoveg}, QTE: {(qteEngedelyezett ? "BE" : "KI")})");
        Console.ResetColor();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("[1] Nehézség: Normál (csak 4 szín)");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[2] Nehézség: Nehéz (kevesebb kör + időlimit)");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("[3] Nehézség: Brutális (még kevesebb kör + szigorú idő + QTE)");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("[+] Szöveg nagyítása");
        Console.WriteLine("[-] Szöveg kicsinyítése");
        Console.WriteLine("[V] Vissza a főmenübe");
        Console.Write("Választás: ");
        Console.ResetColor();

        char k = char.ToUpperInvariant(Console.ReadKey(true).KeyChar);
        if (k == '1') NehezsegBeallitasa(1);
        else if (k == '2') NehezsegBeallitasa(2);
        else if (k == '3') NehezsegBeallitasa(3);
        else if (k == '+') { Nagyit(); Thread.Sleep(80); }
        else if (k == '-') { Kicsinyit(); Thread.Sleep(80); }
        else if (k == 'V') break;
    }
}

void FuttassQte(int szuksegesNyomas) // Módosítva: egyszerű, stabil ReadKey-es QTE (nincs Win32 hiba és időküszöb-akadás)
{
    int nyomasok = 0;
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine();
    Console.WriteLine($"[QTE!] Nyomkodd az [F] gombot {szuksegesNyomas}x, hogy eltűnjön!");
    Console.ResetColor();

    while (nyomasok < szuksegesNyomas)
    {
        ConsoleKeyInfo info = Console.ReadKey(true);
        if (info.Key == ConsoleKey.F)
        {
            nyomasok++;
            Console.Write($"\rFolyamat: {nyomasok}/{szuksegesNyomas}   ");
        }
    }

    while (Console.KeyAvailable)
    {
        Console.ReadKey(true);
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("QTE teljesítve, folytathatod.");
    Console.ResetColor();
}

void Bekeres()
{
    Console.WriteLine();
    Console.WriteLine($"Gratulálok, megfejtetted {probalkozas} próbálkozásból!");
    Console.Write("Szeretnéd elmenteni a dicsőségtáblára? (I/N) ");

    char dicse = char.ToUpperInvariant(Console.ReadKey(true).KeyChar);
    Console.WriteLine(dicse);

    if (dicse == 'I')
    {
        Console.Write("Add meg a neved: ");
        string beirtNev = Console.ReadLine();
        string nev = "Névtelen";

        if (beirtNev != null)
        {
            beirtNev = beirtNev.Trim();
            if (beirtNev != "")
            {
                nev = beirtNev;
            }
        }

        try
        {
            EredmenyMentese(nev, probalkozas, nehezsegNev);
            Console.WriteLine("Elmentve az eredmenyek.csv fájlba.");
        }
        catch (IOException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nem sikerült menteni (zárd be az eredmenyek.csv-t, ha nyitva van).");
            Console.ResetColor();
        }
    }
}

void EredmenyMentese(string nev, int probalkozasokSzama, string nehezseg) // Új: próbálkozások és nehézség mentése
{
    string fajlNev = "eredmenyek.csv";
    string tisztitottNev = nev.Replace(';', ',').Replace('\n', ' ').Replace('\r', ' ');
    string tisztitottNehezseg = nehezseg.Replace(';', ',').Replace('\n', ' ').Replace('\r', ' ');
    string idoSzoveg;
    if (idokeretMp == 0)
    {
        idoSzoveg = "nincs";
    }
    else
    {
        idoSzoveg = $"{idokeretMp} mp";
    }

    if (!File.Exists(fajlNev))
    {
        File.WriteAllText(fajlNev, "Datum;Nev;Nehezseg;Probalkozasok;MaxProbalkozas;Idokeret\n", System.Text.Encoding.UTF8);
    }

    string sor = $"{DateTime.Now:yyyy-MM-dd HH:mm};{tisztitottNev};{tisztitottNehezseg};{probalkozasokSzama};{probalkozasokmax};{idoSzoveg}\n";
    File.AppendAllText(fajlNev, sor, System.Text.Encoding.UTF8);
}

void DicsosegtablaKiirasa()
{
    string fajlNev = "eredmenyek.csv";

    Console.WriteLine();
    Console.WriteLine("=== DICSŐSÉGTÁBLA ===");
    Console.WriteLine(" NÉV | NEHÉZSÉG | PRÓBÁLKOZÁSOK | IDŐLIMIT | DÁTUM |");

    if (!File.Exists(fajlNev))
    {
        Console.WriteLine("Még nincs elmentett eredmény.");
        return;
    }

    string[] sorok;
    try
    {
        sorok = File.ReadAllLines(fajlNev, System.Text.Encoding.UTF8);
    }
    catch (IOException)
    {
        Console.WriteLine("Nem sikerült beolvasni az eredmenyek.csv fájlt.");
        return;
    }

    if (sorok.Length <= 1)
    {
        Console.WriteLine("Még nincs elmentett eredmény.");
        return;
    }

    int sorszam = 1;
    for (int i = 1; i < sorok.Length; i++)
    {
        string sor = sorok[i].Trim();
        if (sor == "")
        {
            continue;
        }

        string[] mezok = sor.Split(';');
        if (mezok.Length >= 6)
        {
            Console.WriteLine($"{sorszam}. {mezok[1]} | {mezok[2]} | {mezok[3]}/{mezok[4]} próba | {mezok[5]} | {mezok[0]}");
            sorszam++;
        }
    }
}