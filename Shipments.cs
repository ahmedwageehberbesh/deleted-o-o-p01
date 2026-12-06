using System;
using System.Collections.Generic;
using System.Text;

namespace OOP01_Assignment
{
    public class Shipments
    {
        public string Description;
        public double Weight;
        public decimal DeliveryFee;
        public string Descriptions { get; set; }
        private double _weight;
        private decimal _deliveryFee;   
        public double Weights { 
            get {
                return _weight;
                    }
            set {
                if (value < 0) 
                    throw new ArgumentException("Weight cannot be negative."); 
                _weight = value;
            } 
        }
        public decimal DeliveryFees
        {
            get
            {
                return _deliveryFee;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }
    }
}
