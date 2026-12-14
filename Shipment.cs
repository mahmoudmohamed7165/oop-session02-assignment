using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment02
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }
        public Shipment(string trackingCode)
        {
            trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 1);
        }

        public Shipment(string code, string desc, decimal w, decimal fee, DeliveryAddress destination)
        {
            trackingCode = "Unknown";
            if (!string.IsNullOrWhiteSpace(code))
                trackingCode = code;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Description = desc;
            Weight = w;
            DeliveryFee = fee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Weight        : " + Weight + " KG");
            Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }



    }
}
