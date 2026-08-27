using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode) : base(trackingCode)
        {
        }
         public sealed override  void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
        }
    }
}
