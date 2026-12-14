
#region StandardShipment

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)

        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        PrintShipmentDetails();
    }
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }
}

#endregion
