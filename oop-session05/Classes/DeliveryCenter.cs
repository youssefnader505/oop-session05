namespace oop_session05;

public class DeliveryCenter
{
    private const int Capacity = 20;
    private readonly Shipment?[] shipments = new Shipment?[Capacity];

    public string CenterName { get; set; } = "Delivery Center";

    public Driver? Driver { get; set; }

    public Shipment? this[int index]
    {
        get => index >= 0 && index < Capacity ? shipments[index] : null;
        set
        {
            if (index >= 0 && index < Capacity)
                shipments[index] = value;
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment is not null &&
                    string.Equals(shipment.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            return null;
        }
    }

    public bool AddShipment(Shipment? shipment)
    {
        if (shipment is null)
            return false;

        for (int i = 0; i < Capacity; i++)
        {
            if (shipments[i] is null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (shipments[i] is Shipment shipment &&
                string.Equals(shipment.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine(CenterName);
        Console.WriteLine("==========================================");

        bool first = true;
        for (int i = 0; i < Capacity; i++)
        {
            if (shipments[i] is not Shipment shipment)
                continue;

            if (!first)
                Console.WriteLine("------------------------------------------");

            shipment.PrintShipment();
            first = false;
        }
    }

    public void PrintTrackingStatuses()
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (shipments[i] is ITrackable trackable)
                Console.WriteLine(trackable.GetTrackingStatus());
        }
    }
}
