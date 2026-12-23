using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine($"{shipment.GetType().Name}");
            shipment.PrintShipment();
            Console.WriteLine("------------------------------------");
        }
    }
}
