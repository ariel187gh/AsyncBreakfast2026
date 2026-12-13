using System;
using System.Threading.Tasks;

class Kitchen
{
	static async Task Main()
	{

		await MakeToast();
		await MakeMilk();
		await MakePastry();
	}
	public static async Task MakeBreakfast()
	{
		await MakeToast();
		await MakeMilk();
		await MakePastry();
	}

	static async Task MakeToast()
	{
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkRed;
		Console.WriteLine("Toast: start");
		Console.ResetColor();

		await Task.Delay(3000);

		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkRed;
		Console.WriteLine("Toast: done");
		Console.ResetColor();
	}

	static async Task MakeMilk()
	{
		Console.ForegroundColor = ConsoleColor.Black;
		Console.BackgroundColor = ConsoleColor.DarkYellow;
		Console.WriteLine("Milk: start");
		Console.ResetColor();

		await Task.Delay(1000);

		Console.ForegroundColor = ConsoleColor.Black;
		Console.BackgroundColor = ConsoleColor.DarkYellow;
		Console.WriteLine("Milk: done");
		Console.ResetColor();
	}

	static async Task MakePastry()
	{
		Console.ForegroundColor = ConsoleColor.Black;
		Console.BackgroundColor = ConsoleColor.Gray;
		Console.WriteLine("Pastry: start");
		Console.ResetColor();

		await Task.Delay(2000);

		Console.ForegroundColor = ConsoleColor.Black;
		Console.BackgroundColor = ConsoleColor.Gray;
		Console.WriteLine("Pastry: done");
		Console.ResetColor();
	}
}