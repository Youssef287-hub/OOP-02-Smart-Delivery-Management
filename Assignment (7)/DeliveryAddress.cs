using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment__7_
{
    internal class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public DeliveryAddress(string street, string city, string country)
        {
            Street = street;
            City = city;
            Country = country;
        }

        public override string ToString() => $"{Street}, {City}, {Country}";
    }
}
