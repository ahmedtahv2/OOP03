using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal static class DeliveryHelper
    {

        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine(shipment.PrintShipment());
        }
    }
}
