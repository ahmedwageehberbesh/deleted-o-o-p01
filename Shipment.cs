using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace OOP01_Assignment
{
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;

        // Read-only from outside
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        // Read / Write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid description.");
               
                _description = value;
                
            }
        }

        // Read / Write with validation
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                
                _weight = value;
                
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Delivery fee must be greater than zero.");
               
                 _deliveryFee = value;
                
            }
        }

        // Read / Write
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        // Calculated property
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }

        // Method to update the delivery fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("---AllShipments---");
            Console.WriteLine($"Tracking Code : {_trackingCode}");
            Console.WriteLine($"Description   : {_description}");
            Console.WriteLine($"Weight        : {_weight} KG");
            Console.WriteLine($"DeliveryFee   : {_deliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()} ");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // Constructor
       
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException(
                    "Tracking code cannot be null or empty.");
            }

            _trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public Shipment(string trackingCode)
           : this(
               trackingCode,
               "Unknown",
               1,
               50m,
               new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }
    }
}
