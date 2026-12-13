namespace oop_session05;

public abstract partial class Shipment
{
    private static int totalShipmentsCreated;

    static Shipment()
    {
        totalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public static int TotalShipmentsCreated => totalShipmentsCreated;

    public static int GetTotalShipmentsCreated() => totalShipmentsCreated;
}
