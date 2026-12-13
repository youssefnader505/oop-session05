namespace oop_session05;

public static class DeliveryUtilities
{
    private const string Separator = "------------------------------------------";

    public static void PrintSeparator() => Console.WriteLine(Separator);

    public static void PrintSystemTitle()
    {
        PrintSeparator();
        Console.WriteLine("Smart Delivery Management System");
        PrintSeparator();
    }
}
