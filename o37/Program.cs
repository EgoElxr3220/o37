internal class Program
{
    private static async Task Main(string[] args)
    {
        await BrewPotion();
    }

    public static async Task BrewPotion()
    {
        Console.WriteLine("Starting potion brew...");
        await Task.Delay(3000);
        Console.WriteLine("Potion finished!");
    }
}