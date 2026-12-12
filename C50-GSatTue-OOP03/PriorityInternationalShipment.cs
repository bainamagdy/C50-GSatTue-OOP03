using C50_GSatTue_OOP01;
using C50_GSatTue_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    public class PriorityInternationalShipment :InternationalShipment
    {
        public PriorityInternationalShipment(string trakingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry) 
            : base( trakingCode,  description,  weight,  deliveryFee,  destination,  customsFee,  destinationCountry)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }
        //In PriorityInternationalShipment (inherits from InternationalShipment), override it and mark that override sealed.
        public sealed override void GenerateCustomsReport()
        {

        }

    }
}
