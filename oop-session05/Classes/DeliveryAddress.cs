namespace oop_session05;

public class DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public DeliveryAddress DeepCopy() => new(City, Street, BuildingNumber);

    public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";

    public override string ToString() => GetFullAddress();
}
