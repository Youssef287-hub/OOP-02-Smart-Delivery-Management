using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment__7_
{
    internal class StandardShipment : Shipment_Class
    {
        public StandardShipment(string trackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress destination) : base(trackingCode, Description, Weight, DeliveryFee, destination)
        {
            
        }
    }
}
