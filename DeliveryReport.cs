#region DeliveryReport

public class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine($"{shipment.CalculateInsurance():F2} EGP");
    }
}

#endregion