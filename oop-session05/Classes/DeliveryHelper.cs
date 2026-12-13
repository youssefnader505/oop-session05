namespace oop_session05;

public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        shipment.PrintShipment();
    }
}
