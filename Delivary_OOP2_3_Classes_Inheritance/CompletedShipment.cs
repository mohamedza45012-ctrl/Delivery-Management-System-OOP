using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_Classes_Inheritance;

namespace Delivary_OOP2_3_Classes_Inheritance
{
    public sealed class CompletedShipment : Shipment 
    {
      public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
      : base(trackingCode, description, weight, deliveryFee, destination)
        {    
        }
        public override decimal EstimatedCost
        {
          get
          {
            return DeliveryFee + (Weight * 5);
          }
        }
        public override void PrintShipment()
        {
          Console.WriteLine($"Tracking Code: {TrackingCode}");
          Console.WriteLine($"Description: {Description}");
          Console.WriteLine($"Weight: {Weight} kg");
          Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
          Console.WriteLine($"EstimatedCost: ${EstimatedCost}");
          Console.WriteLine("Shipment Status Completed");
        }
        public override Shipment CopyShipment()
        {
            return new CompletedShipment(
              this.TrackingCode,
              this.Description,
              this.Weight,
              this.DeliveryFee,
              this.Destination
            );
        }
    }
}