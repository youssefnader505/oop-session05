namespace oop_session05;

public abstract partial class Shipment
{
    private string trackingCode = "UNKNOWN";
    private string description = "Unknown";
    private decimal weight = 1;
    private decimal deliveryFee = 50;

    public static readonly DeliveryAddress DefaultDestination =
        new DeliveryAddress("Cairo", "Unknown Street", 0);

    public string TrackingCode
    {
        get => trackingCode;
        private init => trackingCode = value;
    }

    public string Description
    {
        get => description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get => weight;
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
        private init
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, DefaultDestination)
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;

        totalShipmentsCreated++;
    }

    public abstract string ShipmentType { get; }

    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            deliveryFee = newFee;
    }


    public Shipment CopyShipment() => DeepCopy();

    public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        copy.Destination = Destination.DeepCopy();
        return copy;
    }

    protected static string Format(decimal value) =>
        value.ToString("0.##");
}
