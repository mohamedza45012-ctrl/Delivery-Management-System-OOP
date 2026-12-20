using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_Classes_Inheritance;

namespace Delivary_OOP2_3_Classes_Inheritance
{
    public static class ShipmentExtensions 
    {
        public static string GetSummary( this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.GetType().Name} {shipment.Weight} KG | {shipment.trackingStatus}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if(shipment.trackingStatus == TrackingStatus.Delivered)
            {
               return true;   
            } 

            return false;  
        }
        
    }
}