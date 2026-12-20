using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_3_Classes_Inheritance;

namespace Delivary_OOP2_Classes_Inheritance
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
      public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
      : base(trackingCode, description, weight, deliveryFee, destination)
      {
      }
      public override void PrintShipment()
      {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} kg");
        Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
        Console.WriteLine($"EstimatedCost: ${EstimatedCost}");
      }
      public override decimal EstimatedCost
      {
          get
            {
                return DeliveryFee + (Weight * 5);
            }
      }
      public string GetTrackingStatus()
      {
        return "Ready";
      }
      public decimal CalculateInsurance()
      {
          return EstimatedCost * 0.05m;
      }
      public override Shipment CopyShipment()
      {
          return new StandardShipment(
            this.TrackingCode,
            this.Description,
            this.Weight,
            this.DeliveryFee,
            this.Destination
          );
      }
    }
}