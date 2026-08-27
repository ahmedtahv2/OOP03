using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class DeliveryCenter
    {
        #region Fields
        private string centerName;
        private Shipment[] Shipments;
        #endregion

        #region Constructors
        public DeliveryCenter()
        {
            
            Shipments = new Shipment[20];
        }
        
        #endregion

        #region Properties
        public Shipment this[int position]
        {
            get
            {
                if (position >= 0 && position < Shipments.Length)
                    return Shipments[position];
                else
                    return default;
            }
            set
            {
                if (position >= 0 && position < Shipments.Length)
                    Shipments[position] = value;
            }
        }
        public Shipment this[string trackingCodeCheck]
        {
            get
            {
                for (int i = 0; i < Shipments.Length; i++)
                {
                    if (Shipments[i] !=null && Shipments[i].TrackingCode == trackingCodeCheck)
                        return Shipments[i];
                }
                return default;
            }

        }
        public string CenterName {
            get
            {
                return centerName;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < Shipments.Length; i++)
            {
                if (Shipments[i] == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < Shipments.Length; i++)
            {
                if (Shipments[i] != null &&trackingCode == Shipments[i].TrackingCode)
                {
                    Shipments[i] = default;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for(int i=0;i<Shipments.Length;i++)
            {
                if (Shipments[i] !=null)
                {
                    Console.WriteLine(Shipments[i].PrintShipment());
                    Console.WriteLine("\n-------------------------------------------------------------");
                }
            }
        }
        #endregion


    }
}
