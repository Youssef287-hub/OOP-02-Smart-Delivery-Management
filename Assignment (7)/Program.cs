using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection;
using System.Threading.Channels;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment__7_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Question 1
            //a.)class is a blueprint of an object and object is an instance of a class,struct is a value type and class is a reference type,struct can not be inherited but class can be inherited,struct can not have default constructor but class can have default constructor,it is a value type and class is a reference type,struct can not have destructor but class can have destructor.
            //b.)Classes are better than structs for large applications because:
            //Reference type: Classes are shared by reference, so all parts of the program work on the same object.Structs are copied each time, so changes can be lost.
            //Better performance for big objects: Passing a class copies only a small reference.Passing a large struct copies all its data.
            //Inheritance and polymorphism: Classes support them(like Shipment → StandardShipment). Structs cannot inherit.
            //Easier to maintain: Classes behave predictably with complex objects that change over time.
            //Structs are only best for small, simple, immutable data .
            #endregion

            #region Question 2
            //a) Parent class: Shipment
            //b) Child class: ExpressShipment
            //c) Inherited members: ExpressShipment inherits the TrackingCode property from Shipment.So it has both TrackingCode(inherited) and its own ExtraFee.
            //d) Why inheritance is better than duplicating code:
            //Reuse: common members like TrackingCode are written once in the parent and shared by all child classes.
            //Easier maintenance: a change or bug fix in the parent applies to every child automatically.
            //Less code and fewer errors: no repeated code that can get out of sync.
            //Logical structure: it shows the "is-a" relationship (an ExpressShipment is a Shipment) and makes adding new types easy.
            #endregion
            #endregion

            #region Part 02 : Practical
            DeliveryCenter center = Retry(() => new DeliveryCenter(ReadText("Enter center name: ")));

            // 3 + 6) Create one StandardShipment (reading its data from the user)
            Console.WriteLine("\n--- Standard Shipment ---");
            StandardShipment standard = Retry(() =>
            {
                ReadCommon(out string code, out string desc, out decimal weight,
                           out decimal fee, out DeliveryAddress address);
                return new StandardShipment(code, desc, weight, fee, address);
            });

            // 4 + 6) Create one ExpressShipment
            Console.WriteLine("\n--- Express Shipment ---");
            ExpressShipment express = Retry(() =>
            {
                ReadCommon(out string code, out string desc, out decimal weight,
                           out decimal fee, out DeliveryAddress address);
                decimal extra = ReadDecimal("Extra fee: ");
                return new ExpressShipment(code, desc, weight, fee, address, extra);
            });

            // 5 + 6) Create one InternationalShipment
            Console.WriteLine("\n--- International Shipment ---");
            InternationalShipment international = Retry(() =>
            {
                ReadCommon(out string code, out string desc, out decimal weight,
                           out decimal fee, out DeliveryAddress address);
                // TODO: read the extra InternationalShipment properties here
                return new InternationalShipment(code, desc, weight, fee, address);
            });

            // 7) Add the shipments to the delivery center
            Console.WriteLine();
            Console.WriteLine(center.AddShipment(standard) ? "Standard shipment added." : "Could not add standard shipment.");
            Console.WriteLine(center.AddShipment(express) ? "Express shipment added." : "Could not add express shipment.");
            Console.WriteLine(center.AddShipment(international) ? "International shipment added." : "Could not add international shipment.");

            // 8) Print all shipments
            Console.WriteLine();
            center.PrintAllShipments();

            // 9) Search using the tracking code indexer
            Console.WriteLine();
            string searchCode = ReadText("Enter a tracking code to search for: ");
            Shipment_Class found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 10) Remove one shipment using its tracking code
            Console.WriteLine();
            string removeCode = ReadText("Enter a tracking code to remove: ");
            Console.WriteLine(center.RemoveShipment(removeCode) ? "Shipment removed." : "Shipment not found, nothing removed.");

            // 11) Print the remaining shipments
            Console.WriteLine();
            center.PrintAllShipments();
        }

        // ---------- Input helpers ----------

        // Keeps asking until the object is created without a validation error.
        private static T Retry<T>(Func<T> create)
        {
            while (true)
            {
                try
                {
                    return create();
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Invalid input: {ex.Message} Please try again.\n");
                }
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;
                Console.WriteLine("Please enter a valid number.");
            }
        }

        private static void ReadCommon(out string code, out string desc, out decimal weight,
                                       out decimal fee, out DeliveryAddress address)
        {
            code = ReadText("Tracking code: ");
            desc = ReadText("Description: ");
            weight = ReadDecimal("Weight (kg): ");
            fee = ReadDecimal("Delivery fee: ");

            string street = ReadText("Street: ");
            string city = ReadText("City: ");
            string country = ReadText("Country: ");
            address = new DeliveryAddress(street, city, country);
        }
    }

    // TEMPORARY PLACEHOLDER: the InternationalShipment spec is not visible yet.
    // Delete this class and use the real one once you send its requirements.
    public class InternationalShipment : Shipment_Class
    {
        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
            #endregion
    }
    
}
