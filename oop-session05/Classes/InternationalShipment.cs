namespace oop_session05;

public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private string destinationCountry = "Unknown";

    public string DestinationCountry
    {
        get => destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    private decimal customsFee;

    public decimal CustomsFee
    {
        get => customsFee;
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        string destinationCountry,
        decimal customsFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override string ShipmentType => "International Shipment";

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Estimated Cost: {Format(EstimatedCost)} EGP");
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.12m;

    public virtual string GenerateCustomsReport() =>
        $"[{TrackingCode}] Customs report -> destination: {DestinationCountry}, customs fee: {Format(CustomsFee)} EGP.";
}
