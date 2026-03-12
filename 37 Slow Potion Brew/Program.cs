public class Program
{
    static async Task Main()
    {
        await BrewPotion();

    }
    static async Task BrewPotion()
    {
        Console.WriteLine("Starting potion brew...");
        await Task.Delay(3000);
        Console.WriteLine("Potion finished!");




    }
}