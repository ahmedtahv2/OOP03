using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class InternationalShipment : Shipment
    {
        #region Fields
        private string destinationCountry;
        private decimal customerFee;
        #endregion

        #region Constructors
        public InternationalShipment(string trackingCode) : base(trackingCode)
        {

        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry,decimal customerFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomerFee = customerFee;
        }
        #endregion

        #region Properties
        public decimal CustomerFee
        {
            get { return customerFee; }
            set
            {
                if(value >=0)
                customerFee = value;
            }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5) + customerFee;
            }
        }
        #endregion

        #region Methods
        public override string PrintShipment()
        {
            return $"---International Shipment---\nTracking Code: {trackingCode}\nDescription: {description}\nWeight: {weight} kg\nDelivery Fee: {deliveryFee}EGP\nCustoms Fee: {CustomerFee}EGP\nEstimated Cost: {EstimatedCost}EGP\nDestination: {Destination.GetFullAddress()}\nDestination country: {destinationCountry}";

        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Report");
        }
        #endregion


    }
}
