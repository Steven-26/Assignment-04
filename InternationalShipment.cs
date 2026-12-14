
#region InternationalShipment

public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private string destinationCountry = "Unknown";
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description,
      decimal weight, decimal deliveryFee,
      DeliveryAddress destination,
      string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }
    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        PrintShipmentDetails();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report");
    }
    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }
    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}

#endregion
