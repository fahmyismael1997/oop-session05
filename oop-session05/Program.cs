using System;
using System.Reflection.Metadata;

namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Q1  Object Copying 
            //a) What happens when you assign one object variable to another object variable? 

            //it just assign a referance only i mean 2 object point the same object at memory (heap)

            //b) Does assigning one object to another create a new object? Explain.

            //no,it just 2 referances hold same address

            //c) What is the difference between copying an object and copying its reference ?

            //copying an object we need to make a copy same values at an another object
            //copyong an reference we hold same object but with aliace name any changes at one it make at anothe object we have 2 names to the same value at memory  
            #endregion

            #region Question 2
            // Q2 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?

            //Shallow copy is copy all the value types of object to another object but reference types or nested object it is same mean any change is arrive to the 2 objects   

            //b) What is a Deep Copy?

            //Deep copy is copy all values and reference types in a new object or another object and can make any changes its make at the object without any affacte on another object

            //c) What happens to reference-type members when a Shallow Copy is created?

            //The reference remains shared between the objects

            //d) What happens to reference-type members when a Deep Copy is created?

            //The object will have a cloned copy of it

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //To have a completely separate version from the original that I can edit without affecting another version
            #endregion

            #region Quesion 3
            //Q3 Static Members
            //a) What is a static field, and how is it different from an instance field ?

            //static field is a field shard on the class and any object instance from this class and can access with name class only ,After once object is created

            //b) What is a static method? Can a static method directly access instance members?

            // A static method belongs to the class whether an instance exists or not, and is best called via the class name.
            // A static method cannot directly access instance members it can only directly access static members (fields and methods).

            //c) What is a static constructor, and when is it executed ?

            //static constractor is a static member at class is Run on the once of class we need it if we need to assing initiel value to static member 

            //d) What is a static class? Can you create an object from a static class?

            // A static class is a helper/utility class that can only contain static members and cannot be instantiated (no objects can be created from it). Example: Math.
            #endregion

            #region Question 4
            //Q4 Extension Methods
            //a) What is an Extension Method?

            //An extension method adds new behavior to an existing type without modifying it or inheriting from it

            //b) What keyword must be used in the first parameter of an extension method?

            //after type add 'this '

            //c) Where must an extension method be declared?

            //Inside a top-level static class, as a public static method with 'this' on the first parameter (and in scope via using).

            //d) Can an extension method access private members of the class it extends?

            //No. It is compiled as an external static call, so it cannot access private members of the extended type.
            #endregion

            #region Question 5
            // Q5 Partial Classes and Partial Methods
            //a) What is a Partial Class?
            // A class definition split across multiple files/parts using 'partial' and merged into one type at compile time.

            //b) Why would a developer split one class into multiple files? 
            // Separate generated code from hand-written code, reduce merge conflicts in teams, and organize large classes.

            //c) What is a Partial Method?
            // A method inside a partial type whose declaration can be separated from its implementation (often used as a hook).

            //d) What happens if a declared partial method has no implementation?
            // Classic void/no-modifier partial methods are removed with their calls (no error); explicit access/non-void ones cause a compile error.
            #endregion

            #region Part 02 — Practical
            DeliveryUtilities.PrintSystemTitle();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment s1 = new StandardShipment("SH001", "Books", 3m, 50m)
            {
                deliveryAddress = new DeliveryAddress(10, "Tahrir", "Cairo")
            };
            Console.WriteLine("Standard Shipment Created");

            Shipment s2 = new ExpressShipment("SH002", "Laptop", 2m, 60m, 25m)
            {
                deliveryAddress = new DeliveryAddress(15, "Corniche", "Alexandria")
            };
            Console.WriteLine("Express Shipment Created");

            Shipment s3 = new InternationalShipment("SH003", "Sensors", 8m, 120m, "Germany", 200m)
            {
                deliveryAddress = new DeliveryAddress(22, "Dokki", "Giza")
            };
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // Reference assignment vs CopyShipment()
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Shipment shipment2 = s1;
            Console.WriteLine($"Original Shipment  : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(s1, shipment2)}");

            // Shallow Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");
            Shipment shallow = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {s1.deliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.deliveryAddress.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallow.deliveryAddress = new DeliveryAddress(10, "Tahrir", "Giza");
            Console.WriteLine($"Original Shipment Address : {s1.deliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.deliveryAddress.City}");
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(s1, shallow)}");

            // Deep Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");
            Shipment deep = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {s1.deliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.deliveryAddress.City}");
            Console.WriteLine("Changing copied shipment address...");
            deep.deliveryAddress = new DeliveryAddress(99, "Nasr", "Cairo");
            Console.WriteLine($"Original Shipment Address : {s1.deliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.deliveryAddress.City}");
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(s1, deep)}");

            // Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {s3.IsDelivered()}");

            // Tracking Status & Partial Method
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            s2.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            s3.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
            #endregion
        }
    }
}
