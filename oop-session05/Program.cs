using oop_session05;

DeliveryUtilities.PrintSystemTitle();
_ = Shipment.GetTotalShipmentsCreated();

List<string> usedTrackingCodes = new List<string>();

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Creating Shipments...");
DeliveryUtilities.PrintSeparator();

Console.WriteLine();
Console.WriteLine("-- Standard Shipment --");
string standardTracking = ReadTrackingCode(usedTrackingCodes, "Standard");
string standardDescription = ReadRequired("Description: ");
decimal standardWeight = ReadPositiveDecimal("Weight (KG): ");
decimal standardFee = ReadPositiveDecimal("Delivery Fee (EGP): ");
DeliveryAddress standardAddress = ReadAddress();
ShipmentStatus standardStatus = ReadStatus();
StandardShipment standard = new StandardShipment(
    standardTracking, standardDescription, standardWeight, standardFee, standardAddress);
standard.SetInitialTrackingStatus(standardStatus);
Console.WriteLine("Standard Shipment Created");

Console.WriteLine();
Console.WriteLine("-- Express Shipment --");
string expressTracking = ReadTrackingCode(usedTrackingCodes, "Express");
string expressDescription = ReadRequired("Description: ");
decimal expressWeight = ReadPositiveDecimal("Weight (KG): ");
decimal expressFee = ReadPositiveDecimal("Delivery Fee (EGP): ");
decimal expressExtraFee = ReadNonNegativeDecimal("Extra Fee (EGP): ");
DeliveryAddress expressAddress = ReadAddress();
ShipmentStatus expressStatus = ReadStatus();
ExpressShipment express = new ExpressShipment(
    expressTracking, expressDescription, expressWeight, expressFee, expressExtraFee, expressAddress);
express.SetInitialTrackingStatus(expressStatus);
Console.WriteLine("Express Shipment Created");

Console.WriteLine();
Console.WriteLine("-- International Shipment --");
string internationalTracking = ReadTrackingCode(usedTrackingCodes, "International");
string internationalDescription = ReadRequired("Description: ");
decimal internationalWeight = ReadPositiveDecimal("Weight (KG): ");
decimal internationalFee = ReadPositiveDecimal("Delivery Fee (EGP): ");
string destinationCountry = ReadRequired("Destination Country: ");
decimal customsFee = ReadNonNegativeDecimal("Customs Fee (EGP): ");
DeliveryAddress internationalAddress = ReadAddress();
ShipmentStatus internationalStatus = ReadStatus();
InternationalShipment international = new InternationalShipment(
    internationalTracking, internationalDescription, internationalWeight, internationalFee,
    destinationCountry, customsFee, internationalAddress);
international.SetInitialTrackingStatus(internationalStatus);
Console.WriteLine("International Shipment Created");

Shipment[] allShipments = { standard, express, international };
DeliveryCenter center = new DeliveryCenter();
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

Console.WriteLine($"Total Shipments Created : {Shipment.TotalShipmentsCreated}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Object Copying");
DeliveryUtilities.PrintSeparator();

Shipment shipment1 = standard;
Shipment shipment2 = shipment1;
Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Shallow Copy");
DeliveryUtilities.PrintSeparator();

Shipment shallowOriginal = standard;
Shipment shallowCopy = shallowOriginal.ShallowCopy();
Console.WriteLine($"Original Shipment Address : {shallowOriginal.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
Console.WriteLine("Changing copied shipment address...");
DeliveryAddress shallowAddress = ReadAddress();
shallowCopy.Destination.City = shallowAddress.City;
shallowCopy.Destination.Street = shallowAddress.Street;
shallowCopy.Destination.BuildingNumber = shallowAddress.BuildingNumber;
Console.WriteLine($"Original Shipment Address : {shallowOriginal.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shallowOriginal.Destination, shallowCopy.Destination)}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Deep Copy");
DeliveryUtilities.PrintSeparator();

Shipment deepOriginal = international;
Shipment deepCopy = deepOriginal.DeepCopy();
Console.WriteLine($"Original Shipment Address : {deepOriginal.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
Console.WriteLine("Changing copied shipment address...");
DeliveryAddress deepAddress = ReadAddress();
deepCopy.Destination.City = deepAddress.City;
deepCopy.Destination.Street = deepAddress.Street;
deepCopy.Destination.BuildingNumber = deepAddress.BuildingNumber;
Console.WriteLine($"Original Shipment Address : {deepOriginal.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(deepOriginal.Destination, deepCopy.Destination)}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Extension Methods");
DeliveryUtilities.PrintSeparator();
foreach (Shipment shipment in allShipments)
    Console.WriteLine(shipment.GetSummary());

Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Tracking Status");
DeliveryUtilities.PrintSeparator();
ShipmentStatus trackingDemoStatus = standard.TrackingStatus == ShipmentStatus.OutForDelivery
    ? ShipmentStatus.Ready
    : ShipmentStatus.OutForDelivery;
standard.UpdateTrackingStatus(trackingDemoStatus);

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Static Utilities");
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Delivery Center");
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Partial Method");
DeliveryUtilities.PrintSeparator();
ShipmentStatus partialMethodDemoStatus = express.TrackingStatus == ShipmentStatus.Delivered
    ? ShipmentStatus.Ready
    : ShipmentStatus.Delivered;
express.UpdateTrackingStatus(partialMethodDemoStatus);

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Assignment Completed");
DeliveryUtilities.PrintSeparator();

string ReadTrackingCode(List<string> usedCodes, string shipmentType)
{
    while (true)
    {
        string code = ReadRequired($"{shipmentType} Shipment Tracking Code: ");

        if (!usedCodes.Contains(code, StringComparer.OrdinalIgnoreCase))
        {
            usedCodes.Add(code);
            return code;
        }

        Console.WriteLine("Invalid input: this tracking code is already used. Try another one.");
    }
}

string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();

        Console.WriteLine("Invalid input: this value cannot be empty. Try again.");
    }
}

decimal ReadPositiveDecimal(string prompt) => ReadDecimal(prompt, allowZero: false);

decimal ReadNonNegativeDecimal(string prompt) => ReadDecimal(prompt, allowZero: true);

decimal ReadDecimal(string prompt, bool allowZero)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal value) && (allowZero ? value >= 0 : value > 0))
            return value;

        string requirement = allowZero
            ? "greater than or equal to 0 (for example 0 or 30)."
            : "greater than 0 (for example 3 or 2.5).";
        Console.WriteLine($"Invalid input: enter a number {requirement}");
    }
}

int ReadBuildingNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value >= 0)
            return value;

        Console.WriteLine("Invalid input: enter a whole number greater than or equal to 0.");
    }
}

DeliveryAddress ReadAddress()
{
    Console.WriteLine("Destination Address:");
    string city = ReadRequired("  City: ");
    string street = ReadRequired("  Street: ");
    int buildingNumber = ReadBuildingNumber("  Building Number: ");

    return new DeliveryAddress(city, street, buildingNumber);
}

ShipmentStatus ReadStatus()
{
    string[] choices = { "In Transit", "Ready", "Out For Delivery", "Delivered" };
    Console.WriteLine("Tracking Status options: " + string.Join(" / ", choices));

    while (true)
    {
        Console.Write("Tracking Status: ");
        string? input = Console.ReadLine()?.Trim();
        int choice = Array.FindIndex(choices, status =>
            string.Equals(status, input, StringComparison.OrdinalIgnoreCase));

        if (choice >= 0)
            return (ShipmentStatus)choice;

        Console.WriteLine("Invalid input: type one of the listed statuses (for example Ready).");
    }
}
