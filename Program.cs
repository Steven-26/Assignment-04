
#region Q1

// a) Abstraction means hiding unnecessary details and showing only the important features.

// b) It reduces complexity and makes the code easier to use and maintain.

#endregion
#region Q2

// a) An abstract class can contain fields constructors and methods while an interface defines a contract.

// b) We use an interface when different classes need to share common behavior.

// c) A class cannot inherit from multiple abstract classes but it can implement multiple interfaces.

#endregion
#region Part Two

DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr City", 10);

StandardShipment s1 = new StandardShipment("SH001", "Laptop", 5, 70, address);

ExpressShipment s2 = new ExpressShipment("SH002", "Mobile", 4, 50, address, 30);

InternationalShipment s3 = new InternationalShipment("SH003", "Computer", 10, 100, address, "Germany", 110);
DeliveryCenter center = new DeliveryCenter();

center.AddShipment(s1);
center.AddShipment(s2);
center.AddShipment(s3);

Console.WriteLine("==========================================");
Console.WriteLine("Delivery Center");
Console.WriteLine("==========================================");

s1.PrintShipment();

Console.WriteLine("------------------------------------------");

s2.PrintShipment();

Console.WriteLine("------------------------------------------");

s3.PrintShipment();

Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status");

center.PrintTrackingStatuses();
Console.WriteLine("==========================================");
Console.WriteLine("Insurance");

DeliveryReport report = new DeliveryReport();

Console.Write("Standard Shipment Insurance: ");
report.PrintInsurance(s1);

Console.Write("Express Shipment Insurance: ");
report.PrintInsurance(s2);

Console.Write("International Shipment Insurance: ");
report.PrintInsurance(s3);

Console.WriteLine("==========================================");
Console.WriteLine("Tracking Polymorphism");

ITrackable[] trackableShipments = { s1, s2, s3 };

foreach (ITrackable shipment in trackableShipments)
{
    report.PrintShipment(shipment);
}

Console.WriteLine("==========================================");
Console.WriteLine("Insurance Polymorphism");

IInsurable[] insurableShipments = { s1, s2, s3 };

foreach (IInsurable shipment in insurableShipments)
{
    report.PrintInsurance(shipment);
}

Console.WriteLine("==========================================");
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

#endregion