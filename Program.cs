using System.Threading.Channels;

namespace OOP01_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1 
                #region Question  1
                //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
                DeliveryAddress address1 = new DeliveryAddress();
                address1.City = "New York";
                address1.Street = "5th Avenue";
                DeliveryAddress address2 = address1; // Copying the struct

                Console.WriteLine($"Address 1: {address1.City}, {address1.Street}");// Output: Address 1: New York, 5th Avenue
                Console.WriteLine($"Address 2: {address2.City}, {address2.Street}");// Output: Address 2: New York, 5th Avenue
                // Modifying the copy
                address1.City = "Los Angeles"; // Modifying the original struct
                address1.Street = "Sunset Boulevard"; // Modifying the original struct

                Console.WriteLine($"Address 1: {address1.City}, {address1.Street}");// Output: Address 1: Los Angeles, Sunset Boulevard
                Console.WriteLine($"Address 2: {address2.City}, {address2.Street}");// Output: Address 2: New York, 5th Avenue
                // Answer: A new copy of the struct is created, and modifying the copy does not affect the original.
                //becuse the DeliveryAddress is a struct, which is a value type
                //When you copy a struct, a new instance is created, and modifying one instance does not affect the other.



                // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
                Customer customer1 = new Customer();
                customer1.Name = "Ahmed Wageeh ";
                Customer customer2 = customer1; // Copying the reference
                Console.WriteLine($"Customer 1: {customer1.Name}");// Output: Customer 1: Ahmed Wageeh
                Console.WriteLine($"Customer 2: {customer2.Name}");// Output: Customer 2: Ahmed Wageeh
                customer1.Name = "Mohamed Abdelhamid";
                Console.WriteLine($"Customer 1: {customer1.Name}");// Output: Customer 1: Mohamed Abdelhamid
                Console.WriteLine($"Customer 2: {customer2.Name}");// Output: Customer 2: Mohamed Abdelhamid
                // Answer: A new reference to the same object is created, and modifying the object through either reference affects both references.
                //because the Customer is a class, which is a reference type

                #endregion

                #region َQuestion 2
                //a) Identify at least three problems with this design from an encapsulation perspective.
                Shipments shipment1 = new Shipments()
                {
                    Description = "Sample Shipment",
                    Weight = -10.5,
                    DeliveryFee = 25.00m
                };
                Console.WriteLine($"Shipment Before Validation: {shipment1.Description}, Weight: {shipment1.Weight}, Delivery Fee: {shipment1.DeliveryFee}");
                // Problems with the design from an encapsulation perspective:
                // 1. Public Fields: The fields Description, Weight, and DeliveryFee are public, which violates encapsulation principles.
                // They should be private or protected and accessed through properties or methods.
                // 2. No Validation: There is no validation to ensure that the values assigned to the fields are valid.
                // 3. No Business Logic: The class does not contain any business logic, making it difficult to maintain and extend.

                // b) Suggest improvements to the design to address these problems.
                Shipments shipment2 = new Shipments();
                try
                {
                    shipment2.Descriptions = "Sample Shipment";
                    shipment2.Weights = -10.5; // This will throw an exception due to validation
                    shipment2.DeliveryFees = 25.00m;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                Console.WriteLine($"Shipment After Validation: {shipment2.Descriptions}, Weight: {shipment2.Weights}, Delivery Fee: {shipment2.DeliveryFees}");
            // Improvements to the design to address these problems:
            // 1. Use Properties: Change the public fields to private fields and provide public properties with getters and setters to access them.
            // 2. Implement Validation: Add validation logic in the setters of the properties to ensure that the values assigned are valid.
            // 3. Add Business Logic: Include methods that encapsulate business logic related to the shipment, such as calculating delivery fees based on weight or distance.
            #endregion
            #endregion

            #region Part 2 
            #region 1.
            DeliveryAddress address3 = new DeliveryAddress("Cairo", "Tahrir Street", 10);
            Console.WriteLine($"Address 3: {address3.GetFullAddress()}");
            DeliveryAddress address4 = new DeliveryAddress();
            address4 = address3; // Copying the struct
            Console.WriteLine($"Address 4: {address4.GetFullAddress()}");
            address3= new DeliveryAddress("Alexandria", "Corniche", 20); // Modifying the original struct
            Console.WriteLine("both addresses 3 and 4 after modifying address 3:");
            Console.WriteLine($"Address 3: {address3.GetFullAddress()}");
            Console.WriteLine($"Address 4: {address4.GetFullAddress()}");

            #endregion

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            Console.WriteLine("Enter  data for Your three shipments ");

            string trackingCode;
            string description;
            double weight;
            decimal deliveryFee;
            string city;
            string street;
            int buildingNumber;
            bool isValid;
            DeliveryAddress address;
            for (int i = 0; i < 3; i++)
            {
               Console.WriteLine($"\nEnter data for Shipment {i + 1}");

                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                description = Console.ReadLine();

                Console.Write("Weight: ");
                do
                {
                    isValid = double.TryParse(Console.ReadLine(), out weight);
                } while (!isValid);

                Console.Write("Delivery Fee: ");
               
                do
                {
                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                } while (!isValid);

                Console.Write("City: ");
                city = Console.ReadLine();

                Console.Write("Street: ");
                street = Console.ReadLine();

                Console.Write("Building Number: ");
                do
                {
                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);
                } while (!isValid);

                address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                bool added = deliveryCenter.AddShipment(shipment);

                Console.WriteLine(added
                    ? "Shipment added successfully."
                    : "Delivery Center is full.");
            }
            Console.WriteLine("\n========== All Shipments ==========");

            for (int i = 0; i < 3; i++)
            {
                if (deliveryCenter[i] != null)
                {
                    deliveryCenter[i].PrintShipment();
                }
            }
            Console.Write("\nEnter Tracking Code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = deliveryCenter[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion
        }

    }
}
