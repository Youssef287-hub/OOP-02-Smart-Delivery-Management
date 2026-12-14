using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment__7_
{
    internal class Shipment_Class
    {
        public Shipment_Class(string trackingCode)
        {
            TrackingCode = trackingCode;
        }

        public Shipment_Class(string trackingCode,string Description)
        {
            TrackingCode = trackingCode;
            Description = Description;
        }

        public Shipment_Class(string trackingCode,string Description,decimal Weight, decimal DeliveryFee,DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = Description;
            Weight = Weight;
            DeliveryFee = DeliveryFee;
            Destination = destination;
        }

        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination { get; set; }
        private const decimal RatePerKg = 2.5m;

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * RatePerKg);

    }
}
