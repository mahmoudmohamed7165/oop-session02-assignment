using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment02
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string code, string desc, decimal w, decimal fee, DeliveryAddress destination) : base(code, desc, w, fee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            base.PrintShipment();
        }
    }
}
