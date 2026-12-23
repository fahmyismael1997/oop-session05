using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
       
        
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal custemFee) : base(trackingCode, description, weight, deliveryFee, destinationCountry, custemFee)
        {

        }
        

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();

    }
    }
}
