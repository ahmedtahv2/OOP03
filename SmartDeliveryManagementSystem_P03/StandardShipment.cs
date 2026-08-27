using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class StandardShipment : Shipment
    {
        #region Constructors
        public StandardShipment(string trackingCode) : base(trackingCode)
        {

        }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        #endregion

        #region Methods
        public override string PrintShipment()
        {
            return $"---Standard Shipment---\nTracking Code: {trackingCode}\nDescription: {description}\nWeight: {weight} kg\nDelivery Fee: {deliveryFee}EGP\nEstimated Cost: {EstimatedCost}EGP\nDestination: {Destination.GetFullAddress()}";
            ;
        } 
        #endregion

    }
}
