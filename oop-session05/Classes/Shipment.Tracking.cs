namespace oop_session05;

public abstract partial class Shipment
{
    partial void OnTrackingStatusChanged(string newStatus);

    public ShipmentStatus TrackingStatus { get; private set; } = ShipmentStatus.InTransit;

    internal void SetInitialTrackingStatus(ShipmentStatus status) => TrackingStatus = status;

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is {TrackingStatus.GetDisplayName()}.";

    public void UpdateTrackingStatus(ShipmentStatus newStatus)
    {
        if (TrackingStatus == newStatus)
            return;

        TrackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus.GetDisplayName());
    }
}

public enum ShipmentStatus
{
    InTransit,
    Ready,
    OutForDelivery,
    Delivered
}

public static class ShipmentStatusExtensions
{
    public static string GetDisplayName(this ShipmentStatus status) => status switch
    {
        ShipmentStatus.InTransit => "In Transit",
        ShipmentStatus.Ready => "Ready",
        ShipmentStatus.OutForDelivery => "Out For Delivery",
        ShipmentStatus.Delivered => "Delivered",
        _ => status.ToString()
    };
}
