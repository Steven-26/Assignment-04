
#region Shipment

public abstract partial class Shipment
{
    private string trackingCode = "Unknown";
    private string description = "Unknown";
    private decimal weight = 1;
    private decimal deliveryFee = 50;
    public static int TotalShipmentsCreated;
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }
    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }
    public string TrackingCode
    {
        get { return trackingCode; }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public abstract decimal EstimatedCost { get; }

    #region Constructor Overloading

    public Shipment(string trackingCode)
    {
        TotalShipmentsCreated++;

        if (!string.IsNullOrWhiteSpace(trackingCode))
            this.trackingCode = trackingCode;

        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(string trackingCode, string description,
                  decimal weight, decimal deliveryFee,
                  DeliveryAddress destination) : this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    #endregion

    #region Shipment Methods

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }
    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }
    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (newWeight > 0 && packingWeight >= 0)
            Weight = newWeight + packingWeight;
    }
    protected void PrintShipmentDetails()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    #endregion
    #region Object Copying

    public Shipment CopyShipment()
    {
        TotalShipmentsCreated++;
        return (Shipment)MemberwiseClone();
    }

    public Shipment ShallowCopy()
    {
        TotalShipmentsCreated++;
        return (Shipment)MemberwiseClone();
    }
    public Shipment DeepCopy()
    {
        TotalShipmentsCreated++;
        Shipment copy = (Shipment)MemberwiseClone();

        copy.Destination = new DeliveryAddress(
            Destination.City,
            Destination.Street,
            Destination.BuildingNumber
        );

        return copy;
    }
    #endregion
    #region Partial Method

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }

    #endregion
    public abstract void PrintShipment();
}

#endregion
