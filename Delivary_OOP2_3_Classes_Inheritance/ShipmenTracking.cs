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
        public TrackingStatus trackingStatus{get; set;} = TrackingStatus.InTransit;

        public void UpdateTrackingStatus(TrackingStatus newStatus)
        {
            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus.ToString());
        }
        partial void OnTrackingStatusChanged(string newStatus);
    }
}

    
    