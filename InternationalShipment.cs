using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace OOPAssignment02
{
    public class InternationalShipment : Shipment
    {

        private string destinationCountry;
        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }

        }

        public InternationalShipment(string code, string desc, decimal w, decimal fee,
                                DeliveryAddress destination,
                                string country, decimal customsFee)
       : base(code, desc, w, fee, destination)
        { 
            DestinationCountry = country;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code       : " + TrackingCode);
            Console.WriteLine("Description         : " + Description);
            Console.WriteLine("Weight              : " + Weight + " KG");
            Console.WriteLine("Delivery Fee        : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        }
    }
}
