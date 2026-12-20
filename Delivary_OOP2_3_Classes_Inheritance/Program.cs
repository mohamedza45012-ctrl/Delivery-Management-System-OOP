using System;
using Delivary_OOP2_3_Classes_Inheritance;

namespace Delivary_OOP2_Classes_Inheritance
{
    #region Part1_Session3
    /*
        Part 01 — Theoretical Questions

        Q1: Overloading, Overriding, and Binding

        a) Method Overloading vs Method Overriding:

        - Overloading: Same method name with different parameters.
        - Overriding: A derived class provides a new implementation of an inherited virtual method.

        b) Static Binding vs Dynamic Binding:

        - Static Binding: Method call is resolved at compile time.
        - Dynamic Binding: Method call is resolved at runtime.

        Q2: Sealed Classes and Methods

        a) What is the purpose of the sealed keyword when applied to a class?

        It prevents other classes from inheriting from it.

        b) What is the difference between a sealed class and a sealed method?

        - Sealed Class:** Cannot be inherited.
        - Sealed Method:** Cannot be overridden further.

        c) Can a sealed method be overridden? Why?

        No, because a sealed method prevents further overriding.
    */
    #endregion
    #region Part1_Session4
    /*  Q1 
        a) Abstraction is hiding internal details and showing only essential features to the user.
        b) Because it reduces complexity and allows users to focus on important features without knowing internal details.

        Q2               
        a)
        * Abstract Class: Can contain abstract methods, normal methods, fields, and constructors.
        * Interface: Defines a contract that classes must implement.

        b) When different classes need to implement the same behavior without sharing a common base class.
        c) No, a class cannot inherit from multiple classes, but it can implement multiple interfaces.
    */
    #endregion
    #region Part1_Session5
    /*
Q1 – Object Copying

    a) What happens when you assign one object variable to another?
    When we assign one object variable to another, the reference is copied, and both variables point to the same object in memory.

    b) Does assigning an object to another object create a new object? Explain.

    No, assigning an object variable to another does not create a new object. It only copies the reference to the existing object.

    c) What is the difference between copying an object and copying its reference?

    * Copying an Object: Creates a new object, and each object is independent of the other.
    * Copying a Reference: Does not create a new object. Both variables point to the same object, so changes made through one variable affect the other.

Q2 - Shallow Copy vs Deep Copy
    Shallow Copy:
        * Creates a new object.
        * Value Types are copied independently.
        * Reference Types point to the same nested objects.
        * Changes to nested objects affect both copies.

    Deep Copy:
    * Creates a new object.
    * Value Types are copied independently.
    * Reference Types are also copied into new objects.
    * Each object is independent of the other, including nested objects.

Q3 - Static Members
    A) Static Field vs Instance Field
        A Static Field belongs to the class itself, not to an object. It is shared by all objects of the class.
        An Instance Field belongs to an object, and each object has its own copy.
    B) Static Method
        A Static Method belongs to the class itself and can be called using the class name without creating an object.
        A Static Method cannot access Instance Members directly because Instance Members belong to objects.

    C) Static Constructor
        A Static Constructor is used to initialize static members of a class.
        It is executed automatically once, before the class is used for the first time. 
    D) Static Class
        A Static Class is a class that contains only static members.
        We cannot create an object from a Static Class because it cannot be instantiated.    
    
Q4 - Extension Methods
    A)
      An Extension Method is a method that allows us to add new functionality to an existing class without modifying its original code or inheriting from it.
    B)
      The this keyword must be used in the first parameter to specify the type that the extension method extends.
    C) 
      An extension method must be declared inside a static class, and the method itself must be static.
    D)
      No an extension method cannot access private members of the class it extends because it is not a member of that class.

Q5 - Partial Classes and Partial Methods  
    A)
      A Partial Class allows us to split one class definition into multiple files. The compiler combines all parts into one class.    
    B)
      A developer may split a class into multiple files to organize the code, improve readability, make maintenance easier, and allow multiple developers to work on different parts.
    C)
      A Partial Method is a method declared in one part of a partial class and implemented in another part of the same class.
    D)
      If a partial method has no implementation, the compiler removes its declaration and all calls to it, so no compilation error occurs.
    */
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine()!;
            
            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);
            
            Console.WriteLine("\nEnter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine()!;

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string standardCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string standardStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress standardAddress =
                new DeliveryAddress(standardCity, standardStreet, standardBuilding);

            StandardShipment standardShipment =
                new StandardShipment(standardCode, standardDescription, standardWeight, standardFee, standardAddress);


            Console.WriteLine("\nEnter Express Shipment Data:");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine()!;

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string expressCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string expressStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuilding);

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);

            ExpressShipment expressShipment =
                new ExpressShipment(expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);


            Console.WriteLine("\nEnter International Shipment Data:");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine()!;

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine()!;
            
            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine()!);

            Console.Write("Address City: ");
            string internationalCity = Console.ReadLine()!;

            Console.Write("Address Street: ");
            string internationalStreet = Console.ReadLine()!;

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine()!);

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuilding);

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine()!;

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            InternationalShipment internationalShipment =
                new InternationalShipment(internationalCode, internationalDescription, internationalWeight, internationalFee, internationalAddress, destinationCountry, customsFee);


            if (deliveryCenter.AddShipment(standardShipment))
                Console.WriteLine("\nShipment Added Successfully.");

            if (deliveryCenter.AddShipment(expressShipment))
                Console.WriteLine("Shipment Added Successfully.");

            if (deliveryCenter.AddShipment(internationalShipment))
                Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine(" ================Output================ ");
            Console.WriteLine($"\nDelivery Center : {deliveryCenter.CenterName}");
            deliveryCenter.PrintAllShipments();
            deliveryCenter.PrintTrackingStatus();

            DeliveryReport report = new DeliveryReport();
            report.PrintInsurance(standardShipment);
            report.PrintInsurance(expressShipment);
            report.PrintInsurance(internationalShipment);

            ITrackable[] trackableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            ITrackable[] insurableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(shipment.CalculateInsurance());
            }
            
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine()!;

            Shipment? foundShipment = deliveryCenter[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine()!;

            if (deliveryCenter.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
                Console.WriteLine("\nRemaining Shipments");
                deliveryCenter.PrintAllShipments();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }
            Driver driver = new Driver();
            deliveryCenter.Driver = driver;
            DeliveryAddress priorityAddress = new DeliveryAddress("Giza", "Faisal", 15);
            
            PriorityInternationalShipment priorityInternationalShipment = new PriorityInternationalShipment(
            "PRIO-201",
            "Priority Electronics",
            3.0m,
            120.0m,
            priorityAddress,
            "Germany",
            45.0m
        );

        if (deliveryCenter.AddShipment(priorityInternationalShipment))
        {
            Console.WriteLine("Priority International Shipment Added Successfully.");
        }
        DeliveryAddress completedAddress = new DeliveryAddress("Cairo", "Tahrir St", 10);

        CompletedShipment completedShipment = new CompletedShipment(
            "CMP-301",
            "Completed Parcel",
            1.5m,
            60.0m,
            completedAddress
        );
            if (deliveryCenter.AddShipment(completedShipment))
            {
                Console.WriteLine("Completed Shipment Added Successfully.");
            }
            DeliveryHelper.PrintShipmentDetails(priorityInternationalShipment);
            DeliveryHelper.PrintShipmentDetails(completedShipment);
       
            Shipment[] shipments =
            [
                priorityInternationalShipment,
                completedShipment
            ];
            completedShipment.UpdateWeight(2.2m);
            completedShipment.UpdateWeight(2.5m, 0.5m);

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine($"Tracking: {shipment.TrackingCode} | Type: {shipment.GetType().Name}");
            }
            
            // Copying the reference
            Shipment shipmentReference = standardShipment;
            Console.WriteLine($"Same Object: {ReferenceEquals(standardShipment,shipmentReference)}");
            // Creating a new object copy
            Shipment shipmentCopy = standardShipment.CopyShipment();
            // test 1: Modiry the reference 
            shipmentReference.Description = "Update Through Reference";
            Console.WriteLine($"Original: {standardShipment.Description}");
            Console.WriteLine($"Reference: {shipmentReference.Description}");
            // test 2: Modiry the copy 
            shipmentCopy.Description = "Update Through Copy";
            Console.WriteLine($"Original: {standardShipment.Description}");
            Console.WriteLine($"Copy: {shipmentCopy.Description}");

            // Shallow Copy 
            Shipment shalloCopy = standardShipment.SHalloCopy();
            Console.WriteLine($"Same Address: {ReferenceEquals(standardShipment.Destination,shalloCopy.Destination)}");
            // Test 1: Modify Description
            shalloCopy.Description = " Update shalloCopy";
       
            Console.WriteLine("===== Description Test ======");
            Console.WriteLine($"Original: {standardShipment.Description}");
            Console.WriteLine($"Shallow Copy: {shalloCopy.Description}");
            // Test 2: Modify Destination
            shalloCopy.Destination.Street = "New Street";

            Console.WriteLine("===== Destination Test ======");
            Console.WriteLine($"Original: {standardShipment.Destination.GetFullAddress}");
            Console.WriteLine($"Shallow Copy: {shalloCopy.Destination.GetFullAddress}");

            // Deep Copy
            Shipment deepCopy = standardShipment.DeepCopy();

            // Test 1: Modify Description
            deepCopy.Description = "Update Deep Copy";

            // Test 2: Modify Destination
            deepCopy.Destination.Street = "New Deep Copy Street";

            // Display Results
            Console.WriteLine("===== Deep Copy Test =====");

            Console.WriteLine($"Original Description: {standardShipment.Description}");
            Console.WriteLine($"Deep Copy Description: {deepCopy.Description}");

            Console.WriteLine($"Original Address: {standardShipment.Destination.GetFullAddress()}");
            Console.WriteLine($"Deep Copy Address: {deepCopy.Destination.GetFullAddress()}");

            // Test 3: Check Object References
            Console.WriteLine($"Same Shipment Object: {ReferenceEquals(standardShipment, deepCopy)}");

            Console.WriteLine($"Same Address Object: {ReferenceEquals(standardShipment.Destination, deepCopy.Destination)}");

            Console.WriteLine($"Total Shipment: {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();
             
            Console.WriteLine(standardShipment.trackingStatus);
            standardShipment.UpdateTrackingStatus(TrackingStatus.Delivered);
            Console.WriteLine(standardShipment.trackingStatus);
            
            standardShipment.UpdateTrackingStatus(TrackingStatus.Delivered);
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(standardShipment.IsDelivered());
        }   
    }
}