using System;

namespace oop_session05
{
    internal abstract partial class Shipment
    {
        private static int totalShipmentsCreated;

        public static int TotalShipmentsCreated => totalShipmentsCreated;

        static Shipment()
        {
            totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress deliveryAddress { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!(string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!(string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value >= 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value >= 0)
                    deliveryFee = value;
            }
        }

        public abstract decimal EstimatedCost();

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "UnKnown";
            Weight = 1;
            DeliveryFee = 50;
            TrackingStatus = "In Transit";
            totalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            TrackingStatus = "In Transit";
            totalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated() => totalShipmentsCreated;

        // 1. Object Copying
        public Shipment CopyShipment() => ShallowCopy();

        // 2. Shallow Copy
        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

        // 3. Deep Copy
        public virtual Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.deliveryAddress = new DeliveryAddress(
                deliveryAddress.BuildingNumber,
                deliveryAddress.Street,
                deliveryAddress.City
            );
            return copy;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        public abstract void PrintShipment();
    }
}
