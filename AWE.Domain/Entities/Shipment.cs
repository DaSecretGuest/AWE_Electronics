namespace AWE.Domain.Entities
{
    public class Shipment
    {
        public int ShipmentId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public DateTime ShippedAt { get; set; } // REQUIRED
        public string Carrier { get; set; }
        public string TrackingNumber { get; set; }
    }
}
