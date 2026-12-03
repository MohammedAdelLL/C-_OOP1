namespace C__OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            /* a)
                The original variable will not change 
                because the `DeliveryAddress` variable 
                is a value type, not a reference type.
             */
            /* b)
              Any change made to a copy of a `Customer` variable will affect the
              original `Customer` variable, because this variable is of a reference type.
            */

            #endregion

            #region Q02
            /* a)
            1- No input validation: External code can assign invalid values directly, such as a negative weight or delivery fee, or an empty description.

            2- Uncontrolled state modification: Any part of the program can change the fields freely without rules, restrictions, or consistency checks.
             
            3- Weak encapsulation and harder maintenance: Exposing public fields ties external code directly to internal representation, making future changes or read-only restrictions harder to enforce.
             
             */
            /* b)
             
             Data validation: Property set accessors can enforce rules before accepting a value—such as rejecting negative weights or delivery fees, or empty descriptions—keeping the struct in a valid state.

             Controlled access and encapsulation: Hiding the underlying fields prevents arbitrary outside modification and lets you restrict access (for example, making a property read-only or computed).
             
             Easier maintenance and refactoring: External callers interact with a stable property interface, allowing you to change internal storage or logic later without breaking existing code.
             
             
             */
            #endregion

            #region َ03

            //DeliveryAddress deliveryAddress = new DeliveryAddress("Cairo","Elnasr",11);
            //DeliveryAddress d2 = deliveryAddress;
            //d2.City = "Alex";
            //Console.WriteLine($"d1 :\n{deliveryAddress.GetFullAddress()}");
            //Console.WriteLine("===================================");
            //Console.WriteLine($"d2 :\n{d2.GetFullAddress()}");

            #endregion

            #region Q04
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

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

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }

            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];
            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.BuildingNumber = 20;
            copiedAddress.Street = "Makram Ebeid Street";

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");


            #endregion
        }
    }
}
