#region Q1 - Object Copying

// a) What happens when you assign one object variable to another object variable?
//Both variables refer to the same object in memory
//Changes made through one variable can be seen through the other

// b)Does assigning one object to another create a new object? Explain. 
//No, assigning one object variable to another
//only copies the reference without creating a new object

// c) What is the difference between copying an object and copying its reference? 
//Copying an object creates a new object with copied data
//Copying a reference makes both variables refer to the same object

#endregion
#region Q2 - Shallow Copy vs Deep Copy

// a)What is a Shallow Copy?
// A shallow copy creates a new object and copies
//the values of its fields

// b)What is a Deep Copy?
//A deep copy creates a new object and also creates
//separate copies of its nested objects

// c) What happens to reference-type members when a Shallow Copy is created? 
//Both objects share the same reference-type members

// d)What happens to reference-type members when a Deep Copy is created? 
//Each object has its own copy of the nested objects
//Changes in one do not affect the other

// e)Give one situation where Deep Copy would be safer than Shallow Copy.
//Deep copy is safer when copying a shipment
//because changing the copied delivery address
//should not affect the original shipment

#endregion
#region Q3 - Static Members

// a)What is a static field, and how is it different from an instance field?
//A static field belongs to the class and is shared by all objects
// An instance field belongs to each object separately

// b)What is a static method? Can a static method directly access instance members? 
// A static method belongs to the class
//It cannot directly access instance members
// It needs an object to access them

// c) What is a static constructor, and when is it executed? 
//A static constructor initializes static members
//It runs automatically only once before the first object
//is created or a static member is accessed

// d) What is a static class? Can you create an object from a static class? 

//A static class contains only static members
//We cannot create an object from a static class

#endregion
#region Q4 - Extension Methods

// a)What is an Extension Method?
//An extension method adds new functionality to an existing
//class without changing its original code

// b) What keyword must be used in the first parameter of an extension method? 
//The "this" keyword must be used before the first parameter

// c) Where must an extension method be declared?
// It must be a static method inside a top level
//nongeneric static class

// d) Can an extension method access private members of the class it extends?
// No an extension method cannot directly access
//private members of the class it extends

#endregion
#region Q5 - Partial Classes and Partial Methods

// a) What is a Partial Class?
//A partial class is a class that can be divided into
//multiple files using the "partial" keyword

// b)Why would a developer split one class into multiple files?
//To organize the code, make it easier to maintain
//and allow multiple developers to work on the same class

// c)) What is a Partial Method?
//A partial method is a method declared in one part
//of a partial class and can be implemented in another part

// d)What happens if a declared partial method has no implementation?
// If the implementation is optional, the compiler removes
// the method declaration and all calls to it
//If it is required a compilation error occurs

#endregion
#region Q6 - Object Copying

//  Create CopyShipment method
//public Shipment CopyShipment()
//{
//    //  Create a copy of the current shipment
//    return (Shipment)MemberwiseClone();
//}

////  Demonstrate assignment and object copying
//public static void TestObjectCopying(Shipment shipment1)
//{
//    Shipment shipment2 = shipment1;
//    Shipment shipment3 = shipment1.CopyShipment();

//    Console.WriteLine(ReferenceEquals(shipment1, shipment2));
//    Console.WriteLine(ReferenceEquals(shipment1, shipment3));
//}

#endregion
#region Q7- Shallow Copy

// Create ShallowCopy method
//public Shipment ShallowCopy()
//{
//    //  Use MemberwiseClone
//    return (Shipment)MemberwiseClone();
//}

//public static void TestShallowCopy(Shipment original)
//{
//    Shipment copy = original.ShallowCopy();

//    //  Check if shipments are different objects
//    Console.WriteLine(ReferenceEquals(original, copy));

//    //  Check if they share the same address
//    Console.WriteLine(ReferenceEquals(original.Destination, copy.Destination));

//    //  Change the address through the copied shipment
//    copy.Destination.City = "Giza";

//    Console.WriteLine(original.Destination.City);
//    Console.WriteLine(copy.Destination.City);
//}

#endregion
#region Q8- Deep Copy

// Create DeepCopy method
//public Shipment DeepCopy()
//{
//    // Create a new shipment and a new address
//    Shipment copy = ShallowCopy();

//    copy.Destination = new DeliveryAddress(
//        Destination.City,
//        Destination.Street,
//        Destination.BuildingNumber
//    );

//    return copy;
//}

//// Change the copied address and check the original
//public static void TestDeepCopy(Shipment original)
//{
//    Shipment copy = original.DeepCopy();

//    Console.WriteLine("Before Change");
//    Console.WriteLine("Original: " + original.Destination.City);
//    Console.WriteLine("Copied: " + copy.Destination.City);

//    copy.Destination.City = "Giza";

//    Console.WriteLine("After Change");
//    Console.WriteLine("Original: " + original.Destination.City);
//    Console.WriteLine("Copied: " + copy.Destination.City);

//    Console.WriteLine("Same DeliveryAddress object?");
//    Console.WriteLine(ReferenceEquals(original.Destination, copy.Destination));
//}

#endregion
#region Q9 - Static Field

// Add a static field
//private static int TotalShipmentsCreated;

//// Track the total number of shipments
//protected Shipment(string trackingCode, string description,
//                   decimal weight, decimal deliveryFee,
//                   string city, string street, int buildingNumber)
//{
//    if (string.IsNullOrWhiteSpace(trackingCode))
//        throw new ArgumentException("Tracking code is required.");

//    if (string.IsNullOrWhiteSpace(description))
//        throw new ArgumentException("Description is required.");

//    if (deliveryFee <= 0)
//        throw new ArgumentException("Delivery fee must be positive.");

//    TrackingCode = trackingCode.Trim();
//    Description = description.Trim();
//    UpdateWeight(weight);
//    DeliveryFee = deliveryFee;

//    Destination = new DeliveryAddress(city, street, buildingNumber);

//    // Increment the counter
//    TotalShipmentsCreated++;
//}

////  Display the shared counter
//public static void TestStaticField()
//{
//    Console.WriteLine("Total Shipments Created: " + TotalShipmentsCreated);
//}

#endregion
#region Q10 - Static Constructor

// Create a static constructor
//static Shipment()
//{
//    //  Initialize the counter and display a message
//    TotalShipmentsCreated = 0;

//    Console.WriteLine("Shipment System Initialized");
//}

// The static constructor is called automatically

#endregion
#region Q11 - Static Method

// Create a static method
//public static int GetTotalShipmentsCreated()
//{
//    // Return the total number of shipments
//    return TotalShipmentsCreated;
//}

//// Call the method without creating an object
//public static void TestStaticMethod()
//{
//    Console.WriteLine("Total Shipments Created : "
//        + Shipment.GetTotalShipmentsCreated());
//}

#endregion
#region  Q12- Static Class

// Create a static class
//public static class DeliveryUtilities
//{
//    //  Add static methods
//    public static void PrintSeparator()
//    {
//        Console.WriteLine("=");
//    }

//    public static void PrintSystemTitle()
//    {
//        Console.WriteLine("Delivery Center");
//    }

//    // Use both methods to print the header
//    public static void PrintHeader()
//    {
//        PrintSeparator();
//        PrintSystemTitle();
//        PrintSeparator();
//    }
//}

#endregion
#region Q13- Extension Methods

//namespace SmartDelivery;

//// Create a static class
//public static class ShipmentExtensions
//{
//    // Create GetSummary method
//    public static string GetSummary(this Shipment shipment)
//    {
//        //  Display shipment information
//        string type = shipment.GetType().Name.Replace("Shipment", "");
//        string status = GetStatus(shipment);

//        return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {status}";
//    }

//    //  Create IsDelivered method
//    public static bool IsDelivered(this Shipment shipment)
//    {
//        // Return true only if the status is Delivered
//        return string.Equals(GetStatus(shipment), "Delivered",
//                             StringComparison.OrdinalIgnoreCase);
//    }

//    // Get the status from the tracking message
//    private static string GetStatus(Shipment shipment)
//    {
//        string code = shipment.TrackingCode;
//        string status = shipment.GetTrackingStatus();

//        return status.Replace($"Shipment {code} is ", "")
//                     .Replace($"Shipment {code} has been ", "")
//                     .TrimEnd('.');
//    }

//    // Test extension methods
//    public static void TestExtensionMethods(Shipment shipment)
//    {
//        Console.WriteLine(shipment.GetSummary());
//        Console.WriteLine("Delivered? " + shipment.IsDelivered());
//    }
//}

#endregion
#region Q14 - Partial Shipment Class

//namespace SmartDelivery;

////  Create the second part of Shipment
//public abstract partial class Shipment
//{
//    // Store the tracking status
//    public string TrackingStatus { get; private set; }

//    // Get the tracking status
//    public string GetTrackingStatus()
//    {
//        if (string.Equals(TrackingStatus, "Delivered",
//            StringComparison.OrdinalIgnoreCase))
//        {
//            return $"Shipment {TrackingCode} has been Delivered.";
//        }

//        return $"Shipment {TrackingCode} is {TrackingStatus}.";
//    }

//    //  Update the tracking status
//    public void UpdateTrackingStatus(string newStatus)
//    {
//        if (string.IsNullOrWhiteSpace(newStatus))
//            return;

//        newStatus = newStatus.Trim();

//        if (string.Equals(TrackingStatus, newStatus,
//            StringComparison.OrdinalIgnoreCase))
//            return;

//        TrackingStatus = newStatus;
//    }
//}

#endregion
#region Q15 - Partial Method
// Declare the partial method
//partial void OnTrackingStatusChanged(string newStatus);

//// Call it from UpdateTrackingStatus
//public void UpdateTrackingStatus(string newStatus)
//{
//    if (string.IsNullOrWhiteSpace(newStatus))
//        return;

//    newStatus = newStatus.Trim();

//    if (string.Equals(TrackingStatus, newStatus,
//        StringComparison.OrdinalIgnoreCase))
//        return;

//    TrackingStatus = newStatus;

//    OnTrackingStatusChanged(newStatus);
//}
//// Implement the partial method
//partial void OnTrackingStatusChanged(string newStatus)
//{
//    // Display a message when the status changes
//    Console.WriteLine("Tracking status changed to: " + newStatus);
//}
#endregion
#region Q16 - Main Checklist

//  Reference assignment
Shipment shipment2 = shipment1;

// Check if both variables reference the same object
Console.WriteLine(ReferenceEquals(shipment1, shipment2));

//  Create a shallow copy
//  Check if both shipments share the same address
Shipment.TestShallowCopy(shipment1);

//  Create a deep copy
//  Check if both shipments have different addresses
Shipment.TestDeepCopy(shipment1);

// Demonstrate the static counter
Shipment.TestStaticField();

// Static constructor runs automatically

// Call GetTotalShipmentsCreated
Console.WriteLine("Total Shipments Created : "
    + Shipment.GetTotalShipmentsCreated());

// Use DeliveryUtilities
DeliveryUtilities.PrintSeparator();
DeliveryUtilities.PrintSystemTitle();
DeliveryUtilities.PrintSeparator();

//  Use ShipmentExtensions
Shipment[] shipments = { shipment1, express, international };

foreach (Shipment shipment in shipments)
{
    //  Demonstrate GetSummary
    Console.WriteLine(shipment.GetSummary());

    //  Demonstrate IsDelivered
    Console.WriteLine(shipment.IsDelivered());
}

//  Demonstrate the partial Shipment class
Console.WriteLine(shipment1.TrackingStatus);

// Demonstrate the partial method
shipment1.UpdateTrackingStatus("Out For Delivery");

// Keep Assignment 04 functionality
center.PrintTrackingStatuses();

#endregion