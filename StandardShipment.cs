
#region StandardShipment

public class StandardShipment : Shipment, ITrackable, IInsurable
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
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }
    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

#endregion
