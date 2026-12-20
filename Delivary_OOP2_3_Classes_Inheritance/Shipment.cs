using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Delivary_OOP2_3_Classes_Inheritance;

namespace Delivary_OOP2_Classes_Inheritance
{
    public abstract partial class Shipment
    {
        private string _TrackingCode = string.Empty;
        private string _Description = string.Empty;
        private decimal _Weight; 
        private decimal _DeliveryFee;    
        public DeliveryAddress Destination{ get; private set; }
        public static int _totalShipmentCreated;
      
        

        public string TrackingCode
        {
            get { return _TrackingCode; }
            private set
            {
              if(string.IsNullOrWhiteSpace(value))
              {
                // Invalid value. Keep the last valid value.
              }
              else
              {
                _TrackingCode = value;
              }
            }
        }
        public string Description
        {
            get{return _Description;}
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _Description = value;
                }
            }
        }
        public decimal Weight
        {
            get { return _Weight; }
            set
            {
                if (value <= 0)
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _Weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return _DeliveryFee; }
            private set
            {
                if (value <= 0)
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _DeliveryFee = value;
                }
            }
        }
        public abstract decimal EstimatedCost
        {
            get;
        }
        public Shipment(string trackingCode)
        {
            if(string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            } 
            TrackingCode = trackingCode;
            Description = "unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("unknown", "unknown", 0);
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if(string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            }
            if(string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.");
            }
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be a positive value.");
            }
            
            if (deliveryFee <= 0)
            {
                throw new ArgumentException("Delivery fee must be a positive value.");
            }
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            _totalShipmentCreated++;
        }   
        static Shipment()
        {
           _totalShipmentCreated = 0; 
           Console.WriteLine("Shipment System initializeed");
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if(newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public abstract void PrintShipment();

        public void UpdateWeight(decimal newWeight)
        {
            if(newWeight > 0)
            {
                Weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight )
        {
            if(newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
            }
        }
        public abstract Shipment CopyShipment();

        public Shipment SHalloCopy()
        {
           Shipment shipment = (Shipment)this.MemberwiseClone();
           return shipment;
        }
        public Shipment DeepCopy()
        {
            Shipment shipment = (Shipment)this.MemberwiseClone();

            shipment.Destination = new DeliveryAddress(
                this.Destination.City,
                this.Destination.Street,
                this.Destination.BuildingNumber
            );

            return shipment;
        }
        public static int GetTotalShipmentsCreated()
        {
            return _totalShipmentCreated;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}