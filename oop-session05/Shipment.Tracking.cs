using System;

namespace oop_session05
{
    internal partial class Shipment
    {
        public string TrackingStatus { get; protected set; } = "In Transit";

        public string GetTrackingStatus() => TrackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
