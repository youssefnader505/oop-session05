namespace oop_session05;

public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        UpdateTrackingStatus(ShipmentStatus.Delivered);
    }

    public override string ShipmentType => "Completed Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description : {Description}");
        Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
