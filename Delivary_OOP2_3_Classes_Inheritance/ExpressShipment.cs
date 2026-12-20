using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_3_Classes_Inheritance;

namespace Delivary_OOP2_Classes_Inheritance
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _ExtraFee;

        public decimal ExtraFee
        {
            get { return _ExtraFee; }
            set
            {
                if (value >= 0)
                {
                    _ExtraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"EstimatedCost: ${EstimatedCost}");
            Console.WriteLine($"Extra Fee: ${ExtraFee}");
        }
        public string GetTrackingStatus()
        {
           return "Out for Delivery";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        public override Shipment CopyShipment()
        {
           return new ExpressShipment(
              this.TrackingCode,
              this.Description,
              this.Weight,
              this.DeliveryFee,
              this.Destination,
              this.ExtraFee
           );
        }
    }
}