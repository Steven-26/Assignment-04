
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
s1.UpdateTrackingStatus("In Transit");
s2.UpdateTrackingStatus("Out For Delivery");
s3.UpdateTrackingStatus("Delivered");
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
#region Assignment 05 - Part 1
#region Q1 
// a) Both variables refer to the same object
// b) No because it only copies the reference
// c) Object copying creates a new object but reference copying points to the same object
#endregion
#endregion
#region Q2

// a) Shallow copy creates a new object but shares its reference type members
// b) Deep copy creates a new object with independent copies of its members
// c) Both objects share the same referenced objects
// d) Each object has its own referenced objects
// e) Deep copy is safer when changing a copied delivery address

#endregion
#region Q3

// a) A static field is shared by all objects but an instance field belongs to each object
// b) A static method belongs to the class and cannot directly access instance members
// c) A static constructor runs once before the class is first used
// d) A static class cannot be instantiated and contains only static members

#endregion
#region Q4

// a) An extension method adds functionality to an existing type without modifying it
// b) The this keyword
// c) It must be declared as a static method inside a static class
// d) No it cannot access private members

#endregion
#region Q5

// a) A partial class allows a class to be split into multiple files
// b) To organize the code and make it easier to maintain
// c) A partial method can be declared in one part and implemented in another
// d) An optional partial method and its calls are removed by the compiler if it has no implementation

#endregion
#region Assignment 05 - Part 2

DeliveryUtilities.PrintSystemTitle();

Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Object Copying");
DeliveryUtilities.PrintSeparator();

Shipment shipment1 = s1;
Shipment shipment2 = shipment1;

Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

Shipment copiedShipment = shipment1.CopyShipment();

Console.WriteLine($"Same Object After Copy : {ReferenceEquals(shipment1, copiedShipment)}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Shallow Copy");
DeliveryUtilities.PrintSeparator();

Shipment shallow = shipment1.ShallowCopy();

Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");

shallow.Destination.City = "Giza";

Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
Console.WriteLine($"Same Shipment Object : {ReferenceEquals(shipment1, shallow)}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");

shipment1.Destination.City = "Cairo";

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Deep Copy");
DeliveryUtilities.PrintSeparator();

Shipment deep = shipment1.DeepCopy();

Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");

deep.Destination.City = "Giza";

Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Extension Methods");
DeliveryUtilities.PrintSeparator();

Console.WriteLine(s1.GetSummary());
Console.WriteLine(s2.GetSummary());
Console.WriteLine(s3.GetSummary());

Console.WriteLine($"SH001 Is Delivered : {s1.IsDelivered()}");
Console.WriteLine($"SH003 Is Delivered : {s3.IsDelivered()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Tracking Status");
DeliveryUtilities.PrintSeparator();

s1.UpdateTrackingStatus("Out For Delivery");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Static Utilities");
DeliveryUtilities.PrintSeparator();

DeliveryUtilities.PrintSystemTitle();

Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Partial Method");
DeliveryUtilities.PrintSeparator();

s1.UpdateTrackingStatus("Delivered");

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Assignment Completed");
DeliveryUtilities.PrintSeparator();

#endregion