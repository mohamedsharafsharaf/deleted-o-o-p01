using static System.Runtime.InteropServices.JavaScript.JSType;

namespace o_o_p01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // part 1 
            // Q1
            //a :
            // When a `DeliveryAddress` variable is copied into another variable, a copy of its values is created because a struct is a Value Type.
            //Modifying the copied variable does not affect the original variable because each variable has its own independent copy of the data.

            // b :
            // When a `Customer` variable is copied into another variable, both variables refer to the same object in memory because a class is a Reference Type.

            //Therefore, modifying the object through one variable affects the other variable as well.

            ///////////////////////////////////////////////////////
            //Q2
            //a:
            //1. Direct Access:** All fields are public, allowing external code to access and modify them directly.

            //2. No Validation: **There is no validation to prevent invalid values, such as negative weight or delivery fees.

            //3. No Data Protection:**The class cannot control how its data is modified, which may lead to incorrect or inconsistent data.

            // b :
            //Private fields and public properties improve encapsulation by:

            //1. Hiding the internal data from direct external access.
            //2. Allowing controlled access to the data through public properties.
            //3. Applying validation before assigning new values to ensure data integrity and prevent invalid data.
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ///Part 2
            //

            //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            //DeliveryAddress address2 = address1;

            //address2.City = "Alexandria";
            //address2.Street = "Makram Ebeid Street";
            //address2.BuildingNumber = 20;

            //Console.WriteLine($"Original: {address1.GetFullAddress()}");
            //Console.WriteLine($"Copy: {address2.GetFullAddress()}");

            ////////////////////////////////////////////////////////////////////////////////////////
            // 

            DeliveryCenter center = new DeliveryCenter();

            
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }

          
            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = center.GetShipment(i);

                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }

            
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center.FindShipment(searchCode);

            if (foundShipment != null)
            {
                Console.WriteLine(
                    $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}"
                );
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo",
                "Tahrir Street",
                15
            );

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Cairo";
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.GetFullAddress()}"
            );

            Console.WriteLine(
                $"Copied Address: {copiedAddress.GetFullAddress()}"
            );













        }
    }
}
