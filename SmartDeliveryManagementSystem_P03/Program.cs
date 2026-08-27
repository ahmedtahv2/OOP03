

namespace SmartDeliveryManagementSystem_P03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            // Center Name
            Console.WriteLine("Please enter the Name of the center : ");
            center.CenterName = Console.ReadLine();

            // Standard Shipment

            Console.WriteLine("\n========== Standard Shipment ==========");

            Console.WriteLine("please enter the tracking code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.WriteLine("please enter the description: ");
            string standardDescription = Console.ReadLine();

            Console.WriteLine("please enter the weight: ");
            decimal standardWeight;
            decimal.TryParse(Console.ReadLine(), out standardWeight);

            Console.WriteLine("please enter the delivery fee: ");
            decimal standardDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out standardDeliveryFee);

            Console.WriteLine("please enter the city: ");
            string standardCity = Console.ReadLine();

            Console.WriteLine("please enter the street: ");
            string standardStreet = Console.ReadLine();

            Console.WriteLine("please enter the building number: ");
            int standardBuildingNumber;
            int.TryParse(Console.ReadLine(), out standardBuildingNumber);

            DeliveryAddress standardAddress =
                new DeliveryAddress(
                    standardCity,
                    standardStreet,
                    standardBuildingNumber);

            StandardShipment standardShipment =  new StandardShipment(
                    standardTrackingCode,
                    standardDescription,
                    standardWeight,
                    standardDeliveryFee,
                    standardAddress);


            // =========================================================
            // Express Shipment
            // =========================================================

            Console.WriteLine("\n========== Express Shipment ==========");

            Console.WriteLine("please enter the tracking code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.WriteLine("please enter the description: ");
            string expressDescription = Console.ReadLine();

            Console.WriteLine("please enter the weight: ");
            decimal expressWeight;
            decimal.TryParse(Console.ReadLine(), out expressWeight);

            Console.WriteLine("please enter the delivery fee: ");
            decimal expressDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out expressDeliveryFee);

            Console.WriteLine("please enter the extra delivery fee: ");
            decimal expressExtraDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out expressExtraDeliveryFee);

            Console.WriteLine("please enter the city: ");
            string expressCity = Console.ReadLine();

            Console.WriteLine("please enter the street: ");
            string expressStreet = Console.ReadLine();

            Console.WriteLine("please enter the building number: ");
            int expressBuildingNumber;
            int.TryParse(Console.ReadLine(), out expressBuildingNumber);

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuildingNumber);

            ExpressShipment expressShipment =
                new ExpressShipment(
                    expressTrackingCode,
                    expressDescription,
                    expressWeight,
                    expressDeliveryFee,
                    expressAddress,
                    expressExtraDeliveryFee);


            // International Shipment

            Console.WriteLine("\n========== International Shipment ==========");

            Console.WriteLine("please enter the tracking code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.WriteLine("please enter the description: ");
            string internationalDescription = Console.ReadLine();

            Console.WriteLine("please enter the weight: ");
            decimal internationalWeight;
            decimal.TryParse(Console.ReadLine(), out internationalWeight);

            Console.WriteLine("please enter the delivery fee: ");
            decimal internationalDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out internationalDeliveryFee);

            Console.WriteLine("please enter the customs fee: ");
            decimal internationalCustomsFee;
            decimal.TryParse(Console.ReadLine(), out internationalCustomsFee);

            Console.WriteLine("please enter the destination country: ");
            string destinationCountry = Console.ReadLine();

            Console.WriteLine("please enter the city: ");
            string internationalCity = Console.ReadLine();

            Console.WriteLine("please enter the street: ");
            string internationalStreet = Console.ReadLine();

            Console.WriteLine("please enter the building number: ");
            int internationalBuildingNumber;
            int.TryParse(Console.ReadLine(), out internationalBuildingNumber);

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuildingNumber);

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalDeliveryFee,
                    internationalAddress,
                    destinationCountry,
                    internationalCustomsFee);


            // Add Shipments to Delivery Center

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);


            // Print All Shipments

            Console.WriteLine("\n====================================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("====================================================");

            center.PrintAllShipments();


            // DeliveryHelper

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("====================================================");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("----------------------------------------");

            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("----------------------------------------");

            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            // Method Overloading - UpdateShipmentWeight()

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("====================================================");

            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");

            standardShipment.UpdateShipmentWeight(5);

            Console.WriteLine(
                $"Updated Weight : {standardShipment.Weight} KG");

            standardShipment.UpdateShipmentWeight(5, 0.5m);

            Console.WriteLine(
                $"Updated Weight After Packing : {standardShipment.Weight} KG");


            // Shipment[] - Dynamic Binding

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine("====================================================");

            Shipment[] shipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine(shipment.PrintShipment());
                Console.WriteLine("----------------------------------------");
            }


            // Search Shipment

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Search Shipment");
            Console.WriteLine("====================================================");

            Console.WriteLine(
                "Please enter the tracking code for the shipment you want to search for:");

            string searchingCode = Console.ReadLine();

            Shipment searchedShipment = center[searchingCode];

            if (searchedShipment != null)
                Console.WriteLine(searchedShipment);
            else
                Console.WriteLine("Shipment not found.");


            // Remove Shipment

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Remove Shipment");
            Console.WriteLine("====================================================");

            Console.WriteLine(
                "Please enter the tracking code for the shipment you want to remove:");

            string removerCode = Console.ReadLine();

            Console.WriteLine(
                $"Shipment Removed: {center.RemoveShipment(removerCode)}");


            // Remaining Shipments

            Console.WriteLine("\n====================================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("====================================================");

            center.PrintAllShipments();

        }
    }
}

