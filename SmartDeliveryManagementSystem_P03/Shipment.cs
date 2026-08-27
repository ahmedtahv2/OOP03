using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem_P03
{
    internal class Shipment
    {

        #region Fields
        protected private string trackingCode;
        protected private string description;
        protected private decimal weight;
        protected private decimal deliveryFee;
        #endregion

        #region Constructors
        public Shipment(string trackingCode)//defaut
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }
        #endregion

        #region Properties
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public virtual decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5);
            }
        }
        #endregion

        #region Methods
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
               DeliveryFee = newFee;
            }
            return deliveryFee;
        }
        public virtual string PrintShipment()
        {
            return $"Tracking Code: {trackingCode}\nDescription: {description}\nWeight: {weight} kg\nDelivery Fee: {deliveryFee}EGP\nEstimated Cost: {EstimatedCost}EGP\nDestination: {Destination.GetFullAddress()}";
        }
        public void AddDeliveryFee(decimal fee)
        {
             DeliveryFee = fee;
        }
        public void UpdateShipmentWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void UpdateShipmentWeight(decimal newWeight, decimal extraWeight)
        {
            if (newWeight > 0 && extraWeight > 0)
                Weight = newWeight+extraWeight;
        }
        #endregion

        #region Override
        public override string ToString()
        {
            return $"Tracking Code: {trackingCode}\n" +
                   $"Description: {description}\n" +
                   $"Weight: {weight} kg\n" +
                   $"Delivery Fee: {deliveryFee}EGP\n" +
                   $"Estimated Cost: {EstimatedCost}EGP\n" +
                   $"Destination: {Destination.GetFullAddress()}";
        } 
        #endregion

    }
}
