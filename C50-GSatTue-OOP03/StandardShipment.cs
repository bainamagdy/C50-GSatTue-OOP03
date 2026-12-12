using C50_GSatTue_OOP01;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class StandardShipment :Shipment
    {
        public StandardShipment(string trakingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination):base(trakingCode, description,weight, deliveryFee, destination)
        {

        }
    }
}
