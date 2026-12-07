using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace o_o_p01
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[10];
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
        public Shipment FindShipment(string trackingCode)
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }

}
