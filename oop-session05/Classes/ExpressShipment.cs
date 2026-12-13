namespace oop_session05;

public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get => extraFee;
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        decimal extraFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override string ShipmentType => "Express Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee : {Format(ExtraFee)} EGP");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}
