#region CompletedShipment

public sealed class CompletedShipment : Shipment, ITrackable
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
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Completed.";
    }
}

#endregion