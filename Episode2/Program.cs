using System;
using System.Threading;
using System.Threading.Tasks;

class Toast { }
class Coffee { }


class Kitchen
{
    static async Task Main()
    {
        await MakeBreakfastAsync();
    }

    public static async Task MakeBreakfastAsync()
    {
        PrepareIngredients();
        Task<Toast> toast = MakeToastAsync();
        Task<Coffee> coffee = PrepareDrinkAsync();
        Toast t = await toast;
        Coffee c = await coffee;
        Console.WriteLine("breakfast is ready!");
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

    static async Task<Toast> MakeToastAsync()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast started");
        Console.ResetColor();

        await Task.Delay(3000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast ready");
        Console.ResetColor();

        return new Toast();
    }

    static async Task HeatWaterAsync()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water started");
        Console.ResetColor();

        await Task.Delay(2000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water ready");
        Console.ResetColor();
    }

    static async Task<Coffee> PrepareDrinkAsync()
    {
        await HeatWaterAsync();

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink started");
        Console.ResetColor();

        await Task.Delay(1000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink ready");
        Console.ResetColor();

        return new Coffee();
    }
}
