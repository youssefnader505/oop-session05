namespace oop_session05;

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);

        string type = shipment.ShipmentType.Replace(" Shipment", string.Empty);
        string weight = shipment.Weight.ToString("0.##");
        string status = shipment.TrackingStatus.GetDisplayName();

        return $"{shipment.TrackingCode} | {type} | {weight} KG | {status}";
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        return shipment.TrackingStatus == ShipmentStatus.Delivered;
    }
}
