#region CompletedShipment

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode)
        : base(trackingCode)
    {
    }
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        PrintShipmentDetails();
    }
}

#endregion