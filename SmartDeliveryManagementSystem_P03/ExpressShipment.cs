using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class ExpressShipment : Shipment
    {
        #region Fields
        private decimal extraFee;
        #endregion

        #region Constructors
        public ExpressShipment(string trackingCode) : base(trackingCode)
        {

        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        #endregion

        #region Properties
        public decimal ExtraFee 
        { 
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5) + extraFee;
            }
        }

        #endregion

        #region Methods
        public override string PrintShipment()
        {
            return $"---Express Shipment---\nTracking Code: {trackingCode}\nDescription: {description}\nWeight: {weight} kg\nDelivery Fee: {deliveryFee}EGP\nExtra fees: {extraFee}EGP\nEstimated Cost: {EstimatedCost}EGP\nDestination: {Destination.GetFullAddress()}";

        } 
        #endregion


    }
}
