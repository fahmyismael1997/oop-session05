using System;

namespace oop_session05
{
    internal static class DeliveryUtilities
    {
        private const string Separator = "==========================================";

        public static void PrintSeparator()
        {
            Console.WriteLine(Separator);
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System")
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
            Console.WriteLine();
        }
    }
}
