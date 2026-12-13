namespace oop_session05;

public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override string ShipmentType => "Standard Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description : {Description}");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
