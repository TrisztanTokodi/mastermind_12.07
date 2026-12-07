using System;
using System.Threading;

Console.CursorVisible = false;

string celszo = "MASTERMIND";
string abc = "AÁBCDEÉFGHIÍJKLMNOÓÖŐPQRSTUÚÜŰVWXYZ0123456789#!?*@$%";

Vonalak(kesleltetesMs: 25);
Console.WriteLine();
//HackerKiiras(celszo, abc, porgetesekSzama: 15, kesleltetesMs: 25);

Console.CursorVisible = true;
Console.ReadKey();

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
    for (int i = 0; i < 20; i++)
    {
        Console.Write("$");
        Thread.Sleep(kesleltetesMs);
    }
    Console.WriteLine();
    for (int i = 0; i < 20; i++)
    {
        Console.Write("-");
        Thread.Sleep(kesleltetesMs);
    }
    Console.WriteLine();
    Console.Write("     ");
    HackerKiiras(celszo, abc, porgetesekSzama: 15, kesleltetesMs: 15);
    Console.WriteLine();
    for (int i = 0; i < 20; i++)
    {
        Console.Write("-");
        Thread.Sleep(kesleltetesMs);
    }
    Console.WriteLine();
    for (int i = 0; i < 20; i++)
    {
        Console.Write("$");
        Thread.Sleep(kesleltetesMs);
    }
}

