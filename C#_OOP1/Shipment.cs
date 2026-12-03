using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace C__OOP1
{
    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public decimal EstimatedCost => _deliveryFee + ((decimal)_weight * 5m);

        public Shipment(string trackingCode)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress();

            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode,string description,double weight, decimal deliveryFee,DeliveryAddress destination)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }
        public void UpdateDeliveryFee(decimal delivery)
        {
            DeliveryFee = delivery;
        }
        public void PrintShipment()
        {
            Console.WriteLine("----- Shipment Details -----");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine("----------------------------");
        }
    }
}