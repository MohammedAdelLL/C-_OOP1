using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__OOP1
{
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (_shipments == null || index < 0 || index >= _shipments.Length)
                    return default;

                return _shipments[index];
            }
            set
            {
                if (_shipments != null && index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (string.Equals(_shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
                _shipments = new Shipment[10];

            if (_count >= _shipments.Length)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }
    }
}
