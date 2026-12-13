using System;
using System.Threading;

class Toast { }
class Coffee { }


class Kitchen
{
    static void Main()
    {
        MakeBreakfast();
    }

    public static void MakeBreakfast()
    {
        PrepareIngredients();
        Toast toast = MakeToast();
        Coffee coffee = PrepareDrink();
    }

    static void PrepareIngredients()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("ingredients started");
        Console.ResetColor();

        Thread.Sleep(2000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("ingredients ready");
        Console.ResetColor();
    }

    static Toast MakeToast()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast started");
        Console.ResetColor();

        Thread.Sleep(3000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast ready");
        Console.ResetColor();

        return new Toast();
    }

    static void HeatWater()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water started");
        Console.ResetColor();

        Thread.Sleep(2000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water ready");
        Console.ResetColor();
    }

    static Coffee PrepareDrink()
    {
        HeatWater();

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink started");
        Console.ResetColor();

        Thread.Sleep(1000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink ready");
        Console.ResetColor();

        return new Coffee();
    }
}
