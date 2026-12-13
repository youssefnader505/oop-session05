using System.Globalization;

namespace oop_session05;

public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);

        string name = shipment is Shipment s ? s.ShipmentType : "Shipment";
        string cost = shipment.CalculateInsurance().ToString("0.00", CultureInfo.InvariantCulture);
        Console.WriteLine($"{name} Insurance : {cost} EGP");
    }
}
